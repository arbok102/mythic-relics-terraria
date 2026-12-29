using System;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public sealed class CatalogItemHooks : GlobalItem
{
    public override void GrabRange(Item item, Player player, ref int grabRange)
    {
        var state = player.GetModPlayer<ExpandedRelicPlayer>();
        grabRange = Math.Max(grabRange, (int)Math.Max(state.Value(PassiveKind.PickupRange), state.Value(PassiveKind.Collector)));
    }
    public override bool GrabStyle(Item item, Player player)
    {
        var state = player.GetModPlayer<ExpandedRelicPlayer>();
        float range = Math.Max(state.Value(PassiveKind.PickupRange), state.Value(PassiveKind.Collector));
        if (range <= 0 || player.DistanceSQ(item.Center) > range * range) return false;
        item.velocity = Vector2.Lerp(item.velocity, (player.Center - item.Center).SafeNormalize(Vector2.Zero) * 12, .18f);
        return true;
    }
    public override bool ReforgePrice(Item item, ref int price, ref bool canApplyDiscount)
    {
        price = Math.Max(1, (int)(price * (1 - Math.Clamp(Main.LocalPlayer.GetModPlayer<ExpandedRelicPlayer>().Value(PassiveKind.ReforgeDiscount) + Main.LocalPlayer.GetModPlayer<AuthorityPlayer>().CraftDiscount, 0, .65f))));
        return true;
    }
    public override void OnConsumeItem(Item item, Player player)
    {
        var state = player.GetModPlayer<ExpandedRelicPlayer>();
        if (item.healLife > 0 && state.Has(PassiveKind.OverhealReserve))
        {
            int excess = Math.Max(0, item.healLife - Math.Max(0, player.statLifeMax2 - state.LastLife));
            state.Overheal = Math.Min(player.statLifeMax2 / 2, state.Overheal + excess / 2);
        }
    }
}

public sealed class CatalogTileHooks : GlobalTile
{
    public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        if (fail || effectOnly || noItem || Main.netMode == NetmodeID.MultiplayerClient) return;
        Player owner = null; float nearest = 160 * 160;
        Vector2 position = new(i * 16, j * 16);
        foreach (Player player in Main.ActivePlayers)
        {
            if (player.dead) continue;
            float distance = player.DistanceSQ(position);
            if (distance < nearest) { nearest = distance; owner = player; }
        }
        if (owner == null) return;
        if(owner.HeldItem.pick>0&&!RelicMiningSystem.Processing)owner.GetModPlayer<RelicTrainingPlayer>().Award(.2);
        var state = owner.GetModPlayer<ExpandedRelicPlayer>();
        RelicMiningSystem.Schedule(owner, i, j, type);
        if (type == TileID.BloomingHerbs && state.Has(PassiveKind.CropHealing)) CatalogUtility.Heal(owner, (int)state.Value(PassiveKind.CropHealing));
        if (type == TileID.BloomingHerbs)
        {
            Tile herb = Framing.GetTileSafely(i, j); int style = herb.TileFrameX / 18;
            int[] herbs = { ItemID.Daybloom, ItemID.Moonglow, ItemID.Blinkroot, ItemID.Deathweed, ItemID.Waterleaf, ItemID.Fireblossom, ItemID.Shiverthorn };
            if (state.Has(PassiveKind.HerbYield) && style >= 0 && style < herbs.Length) Item.NewItem(owner.GetSource_Misc("MythicRelics:Harvest"), new Rectangle(i * 16, j * 16, 16, 16), herbs[style]);
            if (state.Has(PassiveKind.CropProvision) && state.Timers.TryStart(EffectId.LonoSeed_CropProvision, 180))
            { Item.NewItem(owner.GetSource_Misc("MythicRelics:Harvest"), owner.getRect(), ItemID.Apple); CatalogUtility.Heal(owner, 5); }
        }
        float chance = Math.Clamp(state.Value(PassiveKind.OreBonus), 0, .5f);
        chance = Math.Min(.6f, chance + state.Value(PassiveKind.ResourceLuck) + owner.GetModPlayer<AuthorityPlayer>().OreBonus);
        if (chance == 0 || Main.rand.NextFloat() >= chance) return;
        int ore = type switch
        {
            TileID.Copper => ItemID.CopperOre, TileID.Tin => ItemID.TinOre, TileID.Iron => ItemID.IronOre,
            TileID.Lead => ItemID.LeadOre, TileID.Silver => ItemID.SilverOre, TileID.Tungsten => ItemID.TungstenOre,
            TileID.Gold => ItemID.GoldOre, TileID.Platinum => ItemID.PlatinumOre, TileID.Demonite => ItemID.DemoniteOre,
            TileID.Crimtane => ItemID.CrimtaneOre, TileID.Cobalt => ItemID.CobaltOre, TileID.Palladium => ItemID.PalladiumOre,
            TileID.Mythril => ItemID.MythrilOre, TileID.Orichalcum => ItemID.OrichalcumOre,
            TileID.Adamantite => ItemID.AdamantiteOre, TileID.Titanium => ItemID.TitaniumOre,
            TileID.Chlorophyte => ItemID.ChlorophyteOre, TileID.Amethyst => ItemID.Amethyst,
            TileID.Topaz => ItemID.Topaz, TileID.Sapphire => ItemID.Sapphire, TileID.Emerald => ItemID.Emerald,
            TileID.Ruby => ItemID.Ruby, TileID.Diamond => ItemID.Diamond, _ => 0
        };
        if (ore > 0) Item.NewItem(owner.GetSource_Misc("MythicRelics:OreBonus"), new Rectangle(i * 16, j * 16, 16, 16), ore);
    }
}
