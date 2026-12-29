using System;
using System.IO;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

internal static class RelicWorkbenchChecks
{
    public static void Run(Action<bool, string> check, Mod mod)
    {
        int netMode = Main.netMode, owner = Main.myPlayer;
        Main.netMode = NetmodeID.SinglePlayer; Main.myPlayer = 0;
        try
        {
            var system = new RelicWorkbenchSystem(); var player = new Player { whoAmI = 0, active = true };
            player.inventory[0] = new(mod.Find<ModItem>("HermesBoots").Type);
            player.inventory[1] = new(ItemID.TerraBlade); player.inventory[1].Prefix(PrefixID.Legendary);
            player.inventory[1].favorited = true; player.inventory[1].GetGlobalItem<MythicInscription>().Level = 3;
            WorkbenchCommand Command(RelicWorkbench kind, WorkbenchOperation op, int inv = -1, int slot = 0, int option = 0) {
                Item item = inv >= 0 ? player.inventory[inv] : new();
                return new(kind, op, kind == RelicWorkbench.Hermes ? system.Shared.Revision : system.For(player).Revision,
                    inv, slot, option, item.type, item.prefix, item.stack, RelicWorkbenchSystem.Fingerprint(item));
            }
            var deposit = Command(RelicWorkbench.Hermes, WorkbenchOperation.Deposit, 1);
            check(system.Execute(player, deposit) == "Success" && player.inventory[1].IsAir, "vault_deposit_consumes_exact_source");
            check(system.Shared.Items[0].prefix == PrefixID.Legendary && system.Shared.Items[0].favorited && system.Shared.Items[0].GetGlobalItem<MythicInscription>().Level == 3, "vault_preserves_prefix_favorite_and_mod_data");
            check(system.Execute(player, deposit) == "Stale" && !system.Shared.Items[0].IsAir, "vault_duplicate_request_rejected");
            var other = new Player(); other.inventory[0] = new(mod.Find<ModItem>("HermesBoots").Type);
            var withdraw = new WorkbenchCommand(RelicWorkbench.Hermes, WorkbenchOperation.Withdraw, system.Shared.Revision, 5, 0, 0, 0, 0, 0);
            check(system.Execute(other, withdraw) == "Success" && system.Shared.Items[0].IsAir && other.inventory[5].type == ItemID.TerraBlade, "shared_vault_transfer_between_characters");
            check(system.Execute(other, withdraw) == "Stale", "vault_withdraw_replay_does_not_duplicate");
            player.inventory[1] = new(ItemID.CopperOre, 14);
            var wrong = Command(RelicWorkbench.Hermes, WorkbenchOperation.Deposit, 1) with { ExpectedStack = 15 };
            check(system.Execute(player, wrong) == "InvalidItem" && player.inventory[1].stack == 14, "vault_changed_source_rejected");
            var changedData = Command(RelicWorkbench.Hermes, WorkbenchOperation.Deposit, 1);
            player.inventory[1].GetGlobalItem<MythicInscription>().Level = 1;
            check(system.Execute(player, changedData) == "InvalidItem" && !player.inventory[1].IsAir, "vault_changed_mod_data_rejected");
            player.GetModPlayer<RelicPlayer>().Preferences.Set(EffectId.HermesBoots_SharedStorage, false);
            check(system.Execute(player, Command(RelicWorkbench.Hermes, WorkbenchOperation.Open)) == "Denied", "workbench_respects_effect_preferences");
            player.GetModPlayer<RelicPlayer>().Preferences.RestoreDefaults();
            player.inventory[2] = new(ItemID.PlatinumCoin, 3); player.inventory[3] = new(ItemID.GoldCoin, 7);
            check(RelicWorkbenchSystem.Pay(player, 1020304), "coin_payment_succeeds");
            long money = player.inventory.Take(58).Where(i => i.type >= ItemID.CopperCoin && i.type <= ItemID.PlatinumCoin).Sum(i => WorkbenchRules.CoinValue(i.type - ItemID.CopperCoin) * i.stack);
            check(money == 2049696 && player.inventory[1].type == ItemID.CopperOre && player.inventory[1].stack == 14, "coin_payment_conserves_value_and_unrelated_items");
            check(!RelicWorkbenchSystem.Pay(player, long.MaxValue) && player.inventory.Take(58).Where(i => i.type >= ItemID.CopperCoin && i.type <= ItemID.PlatinumCoin).Sum(i => WorkbenchRules.CoinValue(i.type - ItemID.CopperCoin) * i.stack) == money, "failed_payment_is_atomic");
            player.inventory[6] = new(mod.Find<ModItem>("TsukumogamiArmor").Type); player.inventory[7] = new(ItemID.MoltenHelmet);
            check(system.Execute(player, Command(RelicWorkbench.Armor, WorkbenchOperation.Assimilate, 7)) == "Success" && player.inventory[7].IsAir, "assimilation_consumes_item_once");
            check(system.For(player).ArmorTraits.Count == 1 && ItemIO.Load(system.For(player).ArmorTraits[0].GetCompound("item")).type == ItemID.MoltenHelmet, "assimilation_retains_item_data");
            check(system.Execute(player, Command(RelicWorkbench.Armor, WorkbenchOperation.ToggleTrait, slot: 0)) == "Success" && system.For(player).ActiveArmor.Contains(0), "assimilation_requires_trait_selection");
            player.inventory[7] = new(ItemID.MoltenHelmet);
            check(system.Execute(player, Command(RelicWorkbench.Armor, WorkbenchOperation.Assimilate, 7)) == "AlreadyKnown" && !player.inventory[7].IsAir, "duplicate_assimilation_preserves_source");
            player.inventory[8] = new(mod.Find<ModItem>("FlamingGoldenEyes").Type); player.inventory[9] = new(ItemID.TerraBlade);
            player.inventory[9].Prefix(PrefixID.Broken); player.inventory[9].GetGlobalItem<MythicInscription>().Level = 4;
            check(system.Execute(player, Command(RelicWorkbench.Forge, WorkbenchOperation.Reforge, 9, option: PrefixID.Legendary)) == "Success" && player.inventory[9].prefix == PrefixID.Legendary && player.inventory[9].GetGlobalItem<MythicInscription>().Level == 4, "controlled_reforge_preserves_mod_data");
            Item expected = new(ItemID.TerraBlade); expected.Prefix(PrefixID.Legendary);
            check(player.inventory[9].damage == expected.damage, "reforge_does_not_stack_old_prefix_stats");
            player.inventory[10] = new(mod.Find<ModItem>("SeshatSeal").Type); player.inventory[11] = new(ItemID.WoodenSword);
            check(system.Execute(player, Command(RelicWorkbench.Seshat, WorkbenchOperation.Upgrade, 11)) == "Success" && player.inventory[11].GetGlobalItem<MythicInscription>().Level == 1, "seshat_upgrade_is_permanent_item_data");
            player.inventory[12] = new(mod.Find<ModItem>("TartarusSeed").Type);
            player.GetModPlayer<ExpandedRelicPlayer>().Captured.Add(NPCID.CaveBat);
            check(system.Execute(player, Command(RelicWorkbench.Legion, WorkbenchOperation.SelectCreature, slot: 4, option: NPCID.CaveBat)) == "Success" && RelicWorkbenchSystem.SelectedCreature(system.For(player), 0) == NPCID.CaveBat, "legion_sparse_slots_select_correct_creature");
            check(system.Execute(player, Command(RelicWorkbench.Legion, WorkbenchOperation.SelectCreature, slot: 4, option: 0)) == "Success" && RelicWorkbenchSystem.SelectedCreature(system.For(player), 0) == 0, "legion_selection_can_be_cleared");
            var tag = new TagCompound(); system.SaveWorldData(tag);
            using var bytes = new MemoryStream(); TagIO.ToStream(tag, bytes); bytes.Position = 0;
            var reloaded = new RelicWorkbenchSystem(); reloaded.LoadWorldData(TagIO.FromStream(bytes));
            check(reloaded.For(player).ArmorTraits.Count == 1 && reloaded.For(player).ActiveArmor.Contains(0), "vault_world_tagio_roundtrip");
            foreach (var kind in Enum.GetValues<RelicWorkbench>().Where(k=>k!=RelicWorkbench.Salvage))
            {
                Item relic = new(mod.Find<ModItem>(RelicWorkbenchSystem.Required(kind).ToString()).Type);
                check(relic.ModItem.CanRightClick() && !relic.ModItem.ConsumeItem(player), "workbench_right_click_non_consuming_" + kind);
            }
            var wardPlayer = new Player { whoAmI = 0, statLifeMax2 = 400 };
            var ward = wardPlayer.GetModPlayer<ExpandedRelicPlayer>(); ward.Ward = 60;
            var modifiers = new Player.HurtModifiers(); ward.AdvancedModifyHurt(ref modifiers);
            var hit = modifiers.ToHurtInfo(100, 0, 0, 0, true);
            check(hit.Damage == 40 && !ward.WardDodge(hit), "finite_ward_partial_absorption_never_becomes_full_dodge");
            ward.CommitWard(); check(ward.Ward == 0, "finite_ward_consumed_once");
            ward.Ward = 60; modifiers = new(); ward.AdvancedModifyHurt(ref modifiers); hit = modifiers.ToHurtInfo(40, 0, 0, 0, true);
            check(ward.WardDodge(hit) && ward.Ward == 20 && !ward.WardDodge(hit), "finite_ward_full_dodge_and_no_double_consumption");
        }
        finally { Main.netMode = netMode; Main.myPlayer = owner; }
    }
}
