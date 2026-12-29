using System;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Content;

[Autoload(false)]
public sealed class CatalogRelic : RelicAccessory
{
    private readonly RelicId relic;
    public RelicDefinition Definition => RelicRuntimeCatalog.ById[relic];
    public CatalogRelic(RelicId relic) => this.relic = relic;
    protected override bool CloneNewInstances => true;
    public override string Name => relic.ToString();


    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
    public override void SetDefaults()
    {
        Item.width = 28; Item.height = 28; Item.accessory = true; Item.maxStack = 1;
        Item.rare = Math.Min(ItemRarityID.Red, ItemRarityID.Blue + Definition.Tier);
        Item.value = Item.buyPrice(gold: FusionCatalog.IsFusion(relic) ? 80 : 2 + Definition.Tier * 2);
        if (FusionCatalog.IsFusion(relic)) Item.rare = ItemRarityID.Red;
    }
    public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RelicPlayer>().Equip(relic);
    public override bool CanRightClick() => RelicInterfaces.For(relic).Length > 0;
    public override bool ConsumeItem(Player player) => false;
    public override void RightClick(Player player) => RelicInteractionSystem.Open(player, relic);
    public override void AddRecipes()
    {
        if (FusionCatalog.ById.TryGetValue(relic, out var fusion)) { FusionRecipes.AddAuthorityRecipe(this, fusion); return; }
        if (relic == RelicId.DivineSpark) { FusionRecipes.AddSparkRecipe(this); return; }
        RelicDiscoverySystem.AddRecipe(this,relic);
    }
    public static bool TierUnlocked(int tier) => tier switch
    {
        0 => true, 1 => NPC.downedBoss1, 2 => NPC.downedBoss3, 3 => Main.hardMode,
        4 => NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3,
        5 => NPC.downedPlantBoss, _ => NPC.downedMoonlord
    };
}

public sealed class CatalogRecipeGroups : ModSystem
{
    public override void AddRecipeGroups()
    {
        RecipeGroup.RegisterGroup("MythicRelicsTerraria:EvilBars", new RecipeGroup(
            () => Language.GetTextValue("Mods.MythicRelicsTerraria.UI.EvilBars"), ItemID.DemoniteBar, ItemID.CrimtaneBar));
        RecipeGroup.RegisterGroup("MythicRelicsTerraria:MythrilBars", new RecipeGroup(
            () => Language.GetTextValue("Mods.MythicRelicsTerraria.UI.MythrilBars"), ItemID.MythrilBar, ItemID.OrichalcumBar));
    }
}
