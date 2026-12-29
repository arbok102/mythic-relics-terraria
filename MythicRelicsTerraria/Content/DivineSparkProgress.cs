using System;
using System.Collections.Generic;
using System.IO;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Content;

public sealed class DivineSparkProgress : GlobalItem
{
    public override bool InstancePerEntity => true;
    public int Stage;
    public static bool IsSpark(Item item) => item.ModItem is CatalogRelic relic && relic.Definition.Id == RelicId.DivineSpark;
    public static SparkMilestones Milestones => new(NPC.downedSlimeKing || NPC.downedBoss1, NPC.downedBoss2 || NPC.downedBoss3,
        Main.hardMode, NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3, NPC.downedPlantBoss, NPC.downedGolemBoss, NPC.downedMoonlord);
    public void Observe(Item item)
    {
        if (!IsSpark(item)) return;
        Stage = SparkProgression.Observe(Stage, Milestones);
        item.rare = Stage == SparkProgression.MaxStage ? ItemRarityID.Red : ItemRarityID.Blue + Stage;
    }
    public override void OnCreated(Item item, ItemCreationContext context) => Observe(item);
    public override void UpdateInventory(Item item, Player player) => Observe(item);
    public override void UpdateAccessory(Item item, Player player, bool hideVisual)
    {
        if (!IsSpark(item)) return;
        Observe(item); var powers = player.GetModPlayer<AuthorityPlayer>(); powers.SparkStage = Math.Max(powers.SparkStage, Stage);
    }
    public override void SaveData(Item item, TagCompound tag) { if (IsSpark(item)) { tag["stage"] = SparkProgression.Clamp(Stage); tag["version"] = 1; } }
    public override void LoadData(Item item, TagCompound tag) => Stage = SparkProgression.Clamp(tag.GetInt("stage"));
    public override void NetSend(Item item, BinaryWriter writer) { if (IsSpark(item)) writer.Write((byte)SparkProgression.Clamp(Stage)); }
    public override void NetReceive(Item item, BinaryReader reader) { if (IsSpark(item)) Stage = SparkProgression.Clamp(reader.ReadByte()); }
    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        if (!IsSpark(item)) return;
        int stage = SparkProgression.Clamp(Stage); SparkBenefits stats = SparkProgression.Benefits(stage);
        string prefix = "Mods.MythicRelicsTerraria.UI.";
        tooltips.Add(new TooltipLine(Mod, "SparkStage", Language.GetTextValue(prefix + "SparkStage", stage, Language.GetTextValue(prefix + "SparkStage" + stage))));
        tooltips.Add(new TooltipLine(Mod, "SparkStats", Language.GetTextValue(prefix + "SparkStats", stats.Life, stats.Mana, stats.Defense, stage)));
        tooltips.Add(new TooltipLine(Mod, "SparkNext", Language.GetTextValue(prefix + (stage == 7 ? "SparkReady" : "SparkNext" + stage))));
    }
}

public sealed class DivineSparkLoot : GlobalNPC
{
    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {
        if (npc.type is NPCID.KingSlime or NPCID.EyeofCthulhu)
            npcLoot.Add(ItemDropRule.Common(Mod.Find<ModItem>(nameof(RelicId.DivineSpark)).Type));
    }
}
