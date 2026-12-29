using System;
using System.IO;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

// Console-only diagnostics for an isolated dedicated test server. Does not grant or create items.
public sealed class RelicCheckCommand : ModCommand
{
    public override string Command => "mythiccheck";
    public override CommandType Type => CommandType.Console;
    public override string Description => "Run Mythic Relics API integration checks on temporary players.";
    public override void Action(CommandCaller caller, string input, string[] args) => Run(message => caller.Reply(message));
    internal static void Run(Action<string> reply)
    {
        int checks = 0;
        void Check(bool success, string name)
        {
            if (!success) throw new InvalidOperationException("MYTHIC_CHECK_FAIL " + name);
            checks++; reply("MYTHIC_CHECK_PASS " + name);
        }
        try
        {
            var first = new Player(); var second = new Player();
            var a = first.GetModPlayer<RelicPlayer>(); var b = second.GetModPlayer<RelicPlayer>();
            Check(!ReferenceEquals(a.Preferences, b.Preferences) && !ReferenceEquals(a.Equipped, b.Equipped), "per_player_effect_isolation");
            var sa = first.GetModPlayer<RelicSurvivalPlayer>(); var sb = second.GetModPlayer<RelicSurvivalPlayer>();
            Check(!ReferenceEquals(sa.State, sb.State), "per_player_survival_isolation");
            Check(!ReferenceEquals(first.GetModPlayer<ExpandedRelicPlayer>().Timers, second.GetModPlayer<ExpandedRelicPlayer>().Timers), "expanded_timer_player_isolation");
            Check(a.Identity != b.Identity, "unique_character_identity");
            a.Preferences.Set(EffectId.GiantLife, false);
            a.ShowParticles = false;
            a.Equip(RelicId.GiantHeart);
            Check(b.Preferences.IsEnabled(EffectId.GiantLife) && !b.Equipped.Has(EffectId.GiantLife), "independent_player_toggles");
            var copy = new Player().GetModPlayer<RelicPlayer>(); a.CopyClientState(copy);
            copy.Preferences.Set(EffectId.GiantLife, true);
            Check(!a.Preferences.IsEnabled(EffectId.GiantLife), "client_clone_isolation");

            sa.State.TryRebirth(true, false, 400, out _);
            sa.State.CommitBarrier(sa.State.PreviewBarrier(10, 20, 400, true, false, true));
            var prefsTag = new TagCompound(); var stateTag = new TagCompound();
            a.SaveData(prefsTag); sa.SaveData(stateTag);
            var container = new TagCompound { ["player"] = prefsTag, ["survival"] = stateTag };
            using var stream = new MemoryStream(); TagIO.ToStream(container, stream); stream.Position = 0;
            var loaded = TagIO.FromStream(stream);
            b.LoadData(loaded.GetCompound("player")); sb.LoadData(loaded.GetCompound("survival"));
            Check(b.Identity == a.Identity && !b.Preferences.IsEnabled(EffectId.GiantLife) && !b.ShowParticles, "tagio_player_roundtrip");
            Check(sb.State.PhoenixTicks == 10800 && sb.State.GiantTicks == 5400 && sb.State.Barrier == 0, "tagio_cooldown_roundtrip");
            sb.LoadData(new TagCompound()); b.LoadData(new TagCompound());
            Check(sb.State.PhoenixTicks == 0 && sb.State.GiantTicks == 0 && b.ShowParticles, "old_empty_save_migration");
            Check(new RelicConfig().Allows(EffectCatalog.Get(EffectId.PhoenixRebirth)) &&
                new RelicConfig().Allows(EffectCatalog.Get(EffectId.BaldurResistance)), "config_defaults");

            // DefenseStat's zero-initialized struct has zero multipliers; mimic the game's stat reset.
            var statsPlayer = new Player { statLifeMax2 = 100, statManaMax2 = 20, statDefense = new() };
            var statsRelics = statsPlayer.GetModPlayer<RelicPlayer>();
            statsRelics.Equip(RelicId.GiantHeart); statsRelics.Equip(RelicId.GiantHeart); statsRelics.Equip(RelicId.MerlinRobe);
            statsRelics.PostUpdateEquips();
            Check(statsPlayer.statLifeMax2 == 140 && statsPlayer.statManaMax2 == 80 && statsPlayer.statDefense == 6,
                $"actual_stats_and_duplicate_sources life={statsPlayer.statLifeMax2} mana={statsPlayer.statManaMax2} defense={statsPlayer.statDefense} " +
                $"giant={statsRelics.Enabled(EffectId.GiantLife)} merlin={statsRelics.Enabled(EffectId.MerlinMana)}");
            statsRelics.Preferences.Set(EffectId.GiantLife, false);
            statsPlayer.statLifeMax2 = 100; statsPlayer.statManaMax2 = 20; statsPlayer.statDefense = new();
            statsRelics.PostUpdateEquips();
            Check(statsPlayer.statLifeMax2 == 100 && statsPlayer.statManaMax2 == 80 && statsPlayer.statDefense == 6,
                "individual_stats_toggle");
            statsRelics.Equip(RelicId.HerculesCuirass); statsRelics.Equip(RelicId.BaldurShield);
            var damage = new Player.HurtModifiers();
            var statsSurvival = statsPlayer.GetModPlayer<RelicSurvivalPlayer>();
            statsSurvival.ModifyHitByNPC(new NPC(), ref damage); statsSurvival.ModifyHurt(ref damage);
            Check(Math.Abs(damage.FinalDamage.ApplyTo(100) - 76.5f) < 0.01f, "contact_and_baldur_mitigation");
            statsRelics.Preferences.Set(EffectId.HerculesContactResistance, false);
            damage = new Player.HurtModifiers();
            statsSurvival.ModifyHitByNPC(new NPC(), ref damage); statsSurvival.ModifyHurt(ref damage);
            Check(Math.Abs(damage.FinalDamage.ApplyTo(100) - 85f) < 0.01f, "individual_damage_toggle");
            statsRelics.ResetEffects();
            Check(statsRelics.Equipped.Mask == 0, "reset_equipped_state");

            var mod = ModContent.GetInstance<MythicRelicsTerraria>();
            int[] types = RelicRuntimeCatalog.All.Select(definition => mod.Find<ModItem>(definition.Key).Type).ToArray();
            Check(types.Length == 128 && types.Distinct().Count() == 128 && types.All(type => type >= Terraria.ID.ItemID.Count), "all_128_items_registered");
            Check(types.All(type => Main.recipe.Take(Recipe.numRecipes).Any(recipe => recipe.createItem.type == type)), "all_128_recipes_registered");
            Check(RelicArtCatalog.All.Count == 128 && RelicArtCatalog.All.Count(art => art.Active) == 128, "all_128_art_entries_128_active");
            Check(RelicArtCatalog.Get(RelicId.GiantHeart).Number == 2 && RelicRuntimeCatalog.ById[RelicId.GiantHeart].Number == 28, "art_number_does_not_change_gameplay_number");
            var packagedFiles = mod.GetFileNames().ToHashSet(StringComparer.OrdinalIgnoreCase);
            reply("MYTHIC_ASSET_FORMAT " + string.Join(", ", packagedFiles.Where(path => path.StartsWith("Assets/Relics/")).Take(3)));
            foreach (var art in RelicArtCatalog.All)
            {
                string path = "Assets/Relics/" + art.Key;
                // tML may convert source PNGs to rawimg while building; dimensions/alpha are checked before packaging.
                Check(packagedFiles.Contains(path + ".png") || packagedFiles.Contains(path + ".rawimg"),
                    "packaged_sprite_" + art.Number.ToString("000") + "_" + art.Key);
            }
            foreach (var definition in RelicRuntimeCatalog.All)
            {
                Item item = new(mod.Find<ModItem>(definition.Key).Type);
                Check(item.ModItem.Texture == RelicArtCatalog.Get(definition.Id).TexturePath, "custom_sprite_binding_" + definition.Key);
                Check(item.accessory && item.stack == 1 && item.ResearchUnlockCount == 1, "accessory_defaults_" + definition.Key);
                item.Prefix(Terraria.ID.PrefixID.Warding);
                Item cloned = item.Clone();
                Check(cloned.ModItem.Name == definition.Key && cloned.prefix == item.prefix, "clone_identity_" + definition.Key);
                Item savedItem = ItemIO.Load(ItemIO.Save(item));
                Check(savedItem.ModItem.Name == definition.Key && savedItem.prefix == item.prefix, "saved_identity_" + definition.Key);
                var wearer = new Player { statDefense = new(), statLifeMax2 = 100, statManaMax2 = 20 };
                var wearerRelics = wearer.GetModPlayer<RelicPlayer>();
                item.ModItem.UpdateAccessory(wearer, false); item.ModItem.UpdateAccessory(wearer, false);
                wearerRelics.PostUpdateEquips(); wearerRelics.PostUpdateRunSpeeds();
                Check(wearerRelics.Equipped.Mask != 0, "equip_effects_" + definition.Key);
                Check(wearer.GetModPlayer<ExpandedRelicPlayer>().Rules.Count == FusionCatalog.SourcesFor(definition.Id).SelectMany(id => RelicRuntimeCatalog.ById[id].Rules).Select(r => r.Id).Distinct().Count(), "deduplicated_rules_" + definition.Key);
            }
            var anantaWearer = new Player(); anantaWearer.armor[3] = new Item(mod.Find<ModItem>("Ananta").Type);
            Check(AnantaAccessorySlot.EnabledCount(anantaWearer) >= 1, "ananta_native_slot_activation");
            anantaWearer.GetModPlayer<RelicPlayer>().Preferences.Set(EffectId.Ananta_NativeSlots, false);
            Check(AnantaAccessorySlot.EnabledCount(anantaWearer) == 0, "ananta_toggle_disables_bonus_slots");
            foreach (var context in Enum.GetValues<AccessorySlotType>())
                Check(!ModContent.GetInstance<AnantaSlotOne>().CanAcceptItem(anantaWearer.armor[3], context), "ananta_no_recursive_equip_" + context);
            var world = new RelicWorldSystem(); var id = Guid.NewGuid();
            world.Ledger.Restore(id, new(450, 800, 0, 0));
            var worldTag = new TagCompound(); world.SaveWorldData(worldTag);
            var reloadedWorld = new RelicWorldSystem(); reloadedWorld.LoadWorldData(worldTag);
            var reconnect = new SurvivalState(); reloadedWorld.Ledger.Bind(id, reconnect);
            Check(reconnect.PhoenixTicks == 450 && reconnect.GiantTicks == 800, "world_ledger_save_adapter");
            var expanded = first.GetModPlayer<ExpandedRelicPlayer>();
            expanded.Timers.TryStart(EffectId.AriadneThread_SafeReturn, 10800);
            var expandedTag = new TagCompound(); expanded.SaveData(expandedTag);
            second.GetModPlayer<ExpandedRelicPlayer>().LoadData(expandedTag);
            Check(second.GetModPlayer<ExpandedRelicPlayer>().Timers[EffectId.AriadneThread_SafeReturn] == 10800, "expanded_timer_tagio_adapter");
            var timerId = Guid.NewGuid(); world.TimerLedger.Capture(timerId, expanded.Timers);
            worldTag = new(); world.SaveWorldData(worldTag); reloadedWorld.LoadWorldData(worldTag);
            var timerReconnect = new EffectTimers(); reloadedWorld.TimerLedger.Bind(timerId, timerReconnect);
            Check(timerReconnect[EffectId.AriadneThread_SafeReturn] == 10800, "expanded_timer_world_adapter");
            var buffPlayer = new Player(); buffPlayer.GetModPlayer<RelicPlayer>().Equip(RelicId.ThothMonocle);
            buffPlayer.buffType[0] = Terraria.ID.BuffID.WellFed; buffPlayer.buffTime[0] = 54000;
            buffPlayer.buffType[1] = Terraria.ID.BuffID.Regeneration; buffPlayer.buffTime[1] = 300;
            buffPlayer.buffType[2] = Terraria.ID.BuffID.Poisoned; buffPlayer.buffTime[2] = 300;
            var buffState = buffPlayer.GetModPlayer<ExpandedRelicPlayer>(); buffState.PostUpdateBuffs();
            Check(buffPlayer.buffTime[0] == 54000 && buffPlayer.buffTime[1] == 375 && buffPlayer.buffTime[2] == 300, "buff_extension_preserves_long_buffs_and_debuffs");
            buffPlayer.buffType[3] = buffPlayer.buffType[1]; buffPlayer.buffTime[3] = buffPlayer.buffTime[1]; buffPlayer.buffType[1] = 0; buffPlayer.buffTime[1] = 0;
            buffState.PostUpdateBuffs(); Check(buffPlayer.buffTime[3] == 375, "buff_slot_reordering_does_not_reextend");
            if (Program.LaunchParameters.ContainsKey("-mythicselftest")) { CheckConsent(Check, mod); RelicWorkbenchChecks.Run(Check, mod); AuthorityChecks.Run(Check, mod); RelicTrainingChecks.Run(Check,mod);RelicAcquisitionChecks.Run(Check); }
            reply($"MYTHIC_CHECK_OK {checks}");
        }
        catch (Exception exception) { reply("MYTHIC_CHECK_FAIL " + exception); }
    }
    private static void CheckConsent(Action<bool, string> check, Mod mod)
    {
        Player[] previous = { Main.player[0], Main.player[1], Main.player[2] }; int netMode = Main.netMode;
        try
        {
            Main.netMode = Terraria.ID.NetmodeID.SinglePlayer;
            for (int i = 0; i < 3; i++)
            {
                Main.player[i] = new Player { active = true, whoAmI = i, name = "MythicCheck" + i };
                Main.player[i].inventory[0] = new Item(mod.Find<ModItem>("DioscuriBond").Type);
            }
            var alice = Main.player[0].GetModPlayer<ExpandedRelicPlayer>(); var bob = Main.player[1].GetModPlayer<ExpandedRelicPlayer>();
            RelicInteractionSystem.Receive(new(RelicMessage.Interaction, 0, Operation: RelicInteraction.Offer, Target: 1), 2);
            check(bob.PendingOffer == -1, "bond_sender_cannot_impersonate_another_player");
            RelicInteractionSystem.Receive(new(RelicMessage.Interaction, 0, Operation: RelicInteraction.Offer, Target: 1), 0);
            check(bob.PendingOffer == 0 && bob.BondPartner == -1 && alice.BondPartner == -1, "bond_offer_never_auto_accepts");
            RelicInteractionSystem.Receive(new(RelicMessage.Interaction, 2, Operation: RelicInteraction.Accept, Target: 0), 2);
            check(alice.BondPartner == -1 && Main.player[2].GetModPlayer<ExpandedRelicPlayer>().BondPartner == -1, "bond_third_party_cannot_accept");
            RelicInteractionSystem.Receive(new(RelicMessage.Interaction, 1, Operation: RelicInteraction.Accept, Target: 0), 1);
            check(alice.BondPartner == 1 && bob.BondPartner == 0, "bond_requires_recipient_acceptance");
            RelicInteractionSystem.Receive(new(RelicMessage.Interaction, 0, Operation: RelicInteraction.Cancel), 0);
            check(alice.BondPartner == -1 && bob.BondPartner == -1, "bond_cancel_clears_both_sides");
        }
        finally { for (int i = 0; i < 3; i++) Main.player[i] = previous[i]; Main.netMode = netMode; }
    }
}

public sealed class RelicHeadlessCheckSystem : ModSystem
{
    private bool checkedWorld;
    public override void OnWorldLoad() => checkedWorld = false;
    public override void PostWorldLoad()
    {
        if (checkedWorld || !Main.dedServ || !Program.LaunchParameters.ContainsKey("-mythicselftest")) return;
        checkedWorld = true;
        RelicCheckCommand.Run(Console.WriteLine);
    }
}
