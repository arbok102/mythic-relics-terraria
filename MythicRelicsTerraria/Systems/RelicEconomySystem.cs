using System;
using System.IO;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicEconomySystem : ModSystem
{
    public override void PostAddRecipes()
    {
        for (int i = 0; i < Recipe.numRecipes; i++)
        {
            Recipe recipe = Main.recipe[i];
            // Preserving currency, permanent upgrades or equipment would create crafting loops.
            if (recipe.createItem.ModItem is Common.RelicAccessory || recipe.createItem.value <= 0 || recipe.createItem.maxStack == 1) continue;
            Item output = recipe.createItem;
            if (output.healLife <= 0 && output.healMana <= 0 && output.buffType <= 0 && output.ammo <= 0) continue;
            recipe.DisableDecraft();
            recipe.AddConsumeIngredientCallback((Recipe _, int type, ref int amount, bool decrafting) =>
            {
                if (decrafting || Main.dedServ || type >= ItemLoader.ItemCount || amount < 2) return;
                Item ingredient = ContentSamples.ItemsByType[type];
                if (ingredient.damage > 0 || ingredient.accessory || ingredient.defense > 0 || ingredient.type >= ItemID.CopperCoin && ingredient.type <= ItemID.PlatinumCoin) return;
                float economy = Main.LocalPlayer.GetModPlayer<ExpandedRelicPlayer>().Value(PassiveKind.CraftEconomy) + Main.LocalPlayer.GetModPlayer<AuthorityPlayer>().CraftEconomy;
                int saved = 0; for (int count = 0; count < Math.Min(amount - 1, 9999); count++) if (Main.rand.NextFloat() < economy) saved++;
                amount = Math.Max(1, amount - saved);
            });
        }
    }
}

public sealed class RelicConsumables : GlobalItem
{
    public override bool ConsumeItem(Item item, Player player)
    {
        bool eligible = item.consumable && item.damage == 0 && item.createTile == -1 && item.createWall == -1 && item.makeNPC <= 0 && !item.questItem &&
            (item.healLife > 0 || item.healMana > 0 || item.buffType > 0 && !Main.buffNoTimeDisplay[item.buffType] && !Main.debuff[item.buffType]);
        return !eligible || Main.rand.NextFloat() >= player.GetModPlayer<ExpandedRelicPlayer>().Value(PassiveKind.ConsumeEconomy);
    }
}

public sealed class PandoraBlessing : GlobalItem
{
    public override bool InstancePerEntity => true;
    public int Variant;
    public override void OnCreated(Item item, ItemCreationContext context)
    { if (item.ModItem?.Name == nameof(RelicId.PandoraBox)) Variant = Main.rand.Next(4); }
    public override void UpdateAccessory(Item item, Player player, bool hideVisual)
    { if (item.ModItem?.Name == nameof(RelicId.PandoraBox)) player.GetModPlayer<ExpandedRelicPlayer>().PandoraVariant = Variant; }
    public override void SaveData(Item item, TagCompound tag) { if (Variant > 0) tag["variant"] = Variant; }
    public override void LoadData(Item item, TagCompound tag) => Variant = Math.Clamp(tag.GetInt("variant"), 0, 3);
    public override void NetSend(Item item, BinaryWriter writer) => writer.Write((byte)Variant);
    public override void NetReceive(Item item, BinaryReader reader) => Variant = Math.Clamp((int)reader.ReadByte(), 0, 3);
}

public sealed class FishingRewards : ModPlayer
{
    public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
    {
        if (itemDrop <= 0 || itemDrop >= ItemLoader.ItemCount || ContentSamples.ItemsByType[itemDrop].questItem || npcSpawn > 0) return;
        float chance = Math.Min(.6f, Player.GetModPlayer<ExpandedRelicPlayer>().Value(PassiveKind.FishingBonus) + Player.GetModPlayer<AuthorityPlayer>().FishingBonus);
        if (chance > 0 && Main.rand.NextFloat() < chance) Player.QuickSpawnItem(Player.GetSource_Misc("MythicRelics:Fishing"), itemDrop);
    }
}
