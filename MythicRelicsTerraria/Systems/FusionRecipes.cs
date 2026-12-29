using System;
using System.Collections.Generic;
using System.Linq;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public static class FusionRecipes
{
    public static int ItemType(RelicId relic) => ModContent.GetInstance<MythicRelicsTerraria>().Find<ModItem>(relic.ToString()).Type;
    public static bool HasCatalyst(Player player) => player.inventory.Take(58).Any(item => DivineSparkProgress.IsSpark(item) && SparkProgression.CanCatalyze(item.GetGlobalItem<DivineSparkProgress>().Stage));
    public static int CatalystConsumption(int type, int requested) => type == ItemType(RelicId.DivineSpark) ? 0 : requested;
    public static void AddAuthorityRecipe(ModItem item, RelicFusion fusion)
    {
        var recipe = item.CreateRecipe();
        foreach (RelicId component in fusion.Components) recipe.AddIngredient(ItemType(component));
        recipe.AddIngredient(ItemType(RelicId.DivineSpark)).AddIngredient(ItemID.LunarBar, RelicFusion.LunarBars)
            .AddIngredient(ItemID.Search.GetId(fusion.Fragment), RelicFusion.FragmentCount).AddTile(TileID.LunarCraftingStation)
            .AddCondition(new Condition(Language.GetText("Mods.MythicRelicsTerraria.UI.AuthorityMoonLord"), () => NPC.downedMoonlord))
            .AddCondition(new Condition(Language.GetText("Mods.MythicRelicsTerraria.UI.SparkCatalyst"), () => HasCatalyst(Main.LocalPlayer)));
        recipe.AddConsumeIngredientCallback((Recipe _, int type, ref int amount, bool decrafting) => { if (!decrafting) amount = CatalystConsumption(type, amount); });
        recipe.AddOnCraftCallback((Recipe _, Item output, List<Item> consumed, Item destination) => PreserveUpgrades(output, consumed));
        recipe.DisableDecraft(); recipe.Register();
    }
    public static void AddSparkRecipe(ModItem item) => item.CreateRecipe().AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.GoldBar, 5)
        .AddIngredient(ItemID.LifeCrystal).AddIngredient(ItemID.ManaCrystal).AddTile(TileID.Anvils).DisableDecraft().Register();
    public static void PreserveUpgrades(Item output, IReadOnlyList<Item> consumed)
    {
        if (output.ModItem is not CatalogRelic relic || !FusionCatalog.ById.TryGetValue(relic.Definition.Id, out var fusion)) return;
        int level = 0;
        var training=output.GetGlobalItem<RelicTrainingItem>();
        foreach (Item item in consumed)
            if (item.stack > 0 && item.ModItem is Common.RelicAccessory && Enum.TryParse<RelicId>(item.ModItem.Name, out var source) && fusion.Components.Contains(source))
                {
                level = Math.Max(level, item.GetGlobalItem<MythicInscription>().Level);
                var component=item.GetGlobalItem<RelicTrainingItem>();
                training.ComponentIdentities[source]=component.Identity;
                foreach(var pair in component.ComponentIdentities)training.ComponentIdentities[pair.Key]=pair.Value;
                training.Components[source]=component.Training.Copy(TrainingCatalog.All[source]);
                foreach(var pair in component.Components)training.Components[pair.Key]=pair.Value.Copy(TrainingCatalog.All[pair.Key]);
                foreach(var pair in component.Cooldowns)training.Cooldowns[pair.Key]=Math.Max(training.Cooldowns.GetValueOrDefault(pair.Key),pair.Value);
            }
        output.GetGlobalItem<MythicInscription>().Level = Math.Clamp(level, 0, 10);
    }
}
