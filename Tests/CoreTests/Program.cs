using MythicRelicsTerraria.Core;

Console.OutputEncoding = new System.Text.UTF8Encoding(false);

if (args.Length == 2 && args[0] == "--hjson")
{
    Console.WriteLine(Hjson.HjsonValue.Load(args[1]).ToString(Hjson.Stringify.Plain));
    return 0;
}

var tests = new Dictionary<string, Action>
{
    ["rebirth_once"] = () => {
        var s = new SurvivalState();
        Check(s.TryRebirth(true, false, 440, out int life) && life == 132, "30% restoration");
        Check(!s.TryRebirth(true, false, 440, out _), "Repeated fatal damage must not revive twice");
        Check(s.PhoenixTicks == 10800, "180 seconds");
    },
    ["rebirth_disabled_pvp"] = () => {
        var s = new SurvivalState();
        Check(!s.TryRebirth(false, false, 100, out _), "Disabled");
        Check(!s.TryRebirth(true, true, 100, out _), "PvP");
        Check(s.PhoenixTicks == 0, "No consumption");
    },
    ["cooldowns_roundtrip"] = () => {
        var s = new SurvivalState(); s.TryRebirth(true, false, 100, out _);
        s.CommitBarrier(s.PreviewBarrier(80, 100, 100, true, false, true));
        for (int i = 0; i < 77; i++) s.Tick();
        var loaded = new SurvivalState(); loaded.RestoreCooldowns(s.PhoenixTicks, s.GiantTicks);
        Check(loaded.PhoenixTicks == 10723 && loaded.GiantTicks == 5323, "Persist exact remaining ticks");
        Check(loaded.Barrier == 0, "No temporary barrier on reload");
    },
    ["cooldowns_expiry"] = () => {
        var s = new SurvivalState(); s.RestoreCooldowns(2, 1); s.Tick();
        Check(s.PhoenixTicks == 1 && s.GiantTicks == 0, "Tick"); s.Tick(); s.Tick();
        Check(s.PhoenixTicks == 0 && s.GiantTicks == 0, "No underflow");
        Check(s.TryRebirth(true, false, 1, out int life) && life == 1, "Minimum life");
    },
    ["cooldowns_untrusted_bounds"] = () => {
        var s = new SurvivalState(); s.RestoreCooldowns(int.MaxValue, -20);
        Check(s.PhoenixTicks == 10800 && s.GiantTicks == 0, "Defensive load");
    },
    ["barrier_partial"] = () => {
        var s = new SurvivalState(); var hit = s.PreviewBarrier(150, 180, 400, true, false, true);
        Check(hit.Activated && hit.Absorbed == 80 && hit.RemainingDamage == 70, "Capacity 20% of max");
        Check(s.GiantTicks == 0, "Preview must be side-effect free"); s.CommitBarrier(hit);
        Check(s.GiantTicks == 5400 && s.Barrier == 0, "Consume exactly once");
    },
    ["barrier_full"] = () => {
        var s = new SurvivalState(); var hit = s.PreviewBarrier(20, 60, 400, true, false, true);
        Check(hit.FullyAbsorbed && hit.RemainingBarrier == 60, "Fully absorbs small hit"); s.CommitBarrier(hit);
        var second = s.PreviewBarrier(50, 60, 400, true, false, true); s.CommitBarrier(second);
        Check(second.FullyAbsorbed && s.Barrier == 10, "Remaining pool consumed, not refilled");
        var third = s.PreviewBarrier(30, 60, 400, true, false, true); s.CommitBarrier(third);
        Check(third.RemainingDamage == 20 && s.Barrier == 0, "Pool exhaustion");
    },
    ["barrier_threshold"] = () => {
        var s = new SurvivalState();
        Check(!s.PreviewBarrier(30, 200, 400, true, false, true).Activated, "Healthy");
        Check(s.PreviewBarrier(120, 200, 400, true, false, true).Activated, "Crossing threshold");
    },
    ["barrier_undodgeable"] = () => {
        var s = new SurvivalState(); var hit = s.PreviewBarrier(20, 20, 400, true, false, false);
        Check(hit.RemainingDamage == 1 && !hit.FullyAbsorbed, "Respect undodgeable tML hits");
    },
    ["barrier_no_pvp_or_disabled"] = () => {
        var s = new SurvivalState();
        Check(s.PreviewBarrier(99, 10, 100, false, false, true).Absorbed == 0, "Disabled");
        Check(s.PreviewBarrier(99, 10, 100, true, true, true).Absorbed == 0, "PvP");
    },
    ["barrier_unequip_no_reset"] = () => {
        var s = new SurvivalState(); s.CommitBarrier(s.PreviewBarrier(10, 20, 400, true, false, true));
        s.ClearBarrier();
        Check(s.GiantTicks == 5400 && s.Barrier == 0, "Unequip clears only temporary barrier");
        Check(!s.PreviewBarrier(10, 20, 400, true, false, true).Activated, "Reequip cannot refill");
    },
    ["barrier_timeout"] = () => {
        var s = new SurvivalState(); s.CommitBarrier(s.PreviewBarrier(10, 20, 400, true, false, true));
        for (int i = 0; i < 600; i++) s.Tick();
        Check(s.Barrier == 0 && s.GiantTicks == 4800, "Barrier expires separately");
    },
    ["barrier_maxlife_change"] = () => {
        var s = new SurvivalState(); s.CommitBarrier(s.PreviewBarrier(10, 20, 400, true, false, true));
        var hit = s.PreviewBarrier(100, 20, 100, true, false, true);
        Check(hit.Absorbed == 20, "Cannot retain larger capacity after max-life reduction");
    },
    ["reconnect_server_floor"] = () => {
        var ledger = new CooldownLedger(); var id = Guid.NewGuid(); var server = new SurvivalState();
        server.RestoreCooldowns(6000, 1000); ledger.Capture(id, server);
        var joining = new SurvivalState(); ledger.Bind(id, joining);
        Check(joining.PhoenixTicks == 6000 && joining.GiantTicks == 1000, "Empty client cannot erase server floor");
        joining.Tick(); ledger.Capture(id, joining); var again = new SurvivalState(); ledger.Bind(id, again);
        Check(again.PhoenixTicks == 5999, "Active ticks reduce ledger, offline entries frozen");
    },
    ["ledger_roundtrip"] = () => {
        var ledger = new CooldownLedger(); var id = Guid.NewGuid(); ledger.Restore(id, new(500, 800, 999, 20));
        var reloaded = new CooldownLedger(); foreach (var entry in ledger.Entries) reloaded.Restore(entry.Key, entry.Value);
        var s = new SurvivalState(); s.RestoreCooldowns(1000, 20); reloaded.Bind(id, s);
        Check(s.PhoenixTicks == 1000 && s.GiantTicks == 800 && s.Barrier == 0, "Conservative merge per cooldown");
    },
    ["effects_deduplicate_origins"] = () => {
        var equipped = new EquippedEffects(); equipped.Equip(RelicId.GiantHeart); equipped.Equip(RelicId.GiantHeart);
        equipped.Add(EffectId.GiantLife, RelicId.BaldurShield);
        Check(FlagCount(equipped.Mask) == 4, "Apply one copy");
        Check(FlagCount(equipped.Origins(EffectId.GiantLife)) == 2, "Retain two origins");
        equipped.Reset(); Check(equipped.Mask == 0 && equipped.Origins(EffectId.GiantLife) == 0, "Reset only equipped state");
    },
    ["preferences_roundtrip_unknown"] = () => {
        var p = new EffectPreferences(); p.Load(new[] { "GiantLife", "FutureEffect" });
        var loaded = new EffectPreferences(); loaded.Load(p.Disabled);
        Check(!loaded.IsEnabled(EffectId.GiantLife) && loaded.IsEnabled(EffectId.GiantDefense), "Individual preferences");
        loaded.DisabledMask = 0; Check(loaded.Disabled.Contains("FutureEffect"), "Unknown saved preference survives network mask");
        loaded.RestoreDefaults(); Check(!loaded.Disabled.Any(), "Defaults");
    },
    ["catalog_unique_stable_ids"] = () => {
        Check(EffectCatalog.All.Select(e => e.Key).Distinct().Count() == EffectCatalog.All.Count, "Unique IDs");
        for (int i = 0; i < EffectCatalog.All.Count; i++) Check((int)EffectCatalog.All[i].Id == i, "Stable wire index");
        Check(EffectCatalog.All.Count > 128 && RelicWire.Version == 7, "Cursor transactions use protocol v7");
    },
    ["wire_roundtrip"] = () => {
        var packets = new[] {
            new RelicPacket(RelicMessage.Hello, 3, Identity: Guid.NewGuid(), DisabledMask: 3, State: new(100, 200, 0, 0)),
            new RelicPacket(RelicMessage.Preferences, 3, DisabledMask: 5),
            new RelicPacket(RelicMessage.Rebirth, 3, 1),
            new RelicPacket(RelicMessage.BarrierHit, 3, 2, Damage: 150, LifeBefore: 160, Dodgeable: false),
            new RelicPacket(RelicMessage.Snapshot, 3, 2, DisabledMask: 2, State: new(100, 200, 50, 300)) };
        foreach (var packet in packets) Check(Roundtrip(packet) == packet, packet.Kind.ToString());
    },
    ["wire_malformed"] = () => {
        ExpectInvalid(new byte[] { 255, 0, 1 }); ExpectInvalid(new byte[] { RelicWire.Version, 255, 1 });
        ExpectInvalid(new byte[] { RelicWire.Version, 0, 255 }); ExpectInvalid(new byte[] { RelicWire.Version, 0, 1 });
        using var bytes = new MemoryStream(); using var writer = new BinaryWriter(bytes);
        RelicWire.Write(writer, new(RelicMessage.Snapshot, 1, State: new(-1, 0, 0, 0)));
        ExpectInvalid(bytes.ToArray());
    },
    ["wire_flags_and_sequence_bounds"] = () => {
        foreach (var packet in new[] { new RelicPacket(RelicMessage.Rebirth, 1, -1),
            new RelicPacket(RelicMessage.BarrierHit, 1, 1, Damage: -5, LifeBefore: 1) }) {
            using var bytes = new MemoryStream(); using var writer = new BinaryWriter(bytes); RelicWire.Write(writer, packet);
            ExpectInvalid(bytes.ToArray());
        }
    },
    ["flags_beyond_64_and_128"] = () => {
        var equipped = new EquippedEffects();
        var last = EffectCatalog.All.Last(); equipped.Equip(last.Relic);
        Check(equipped.Has(last.Id), "Last catalog effect remains equipped");
        Check(equipped.Origins(last.Id) == EffectCatalog.SourceFlag(last.Relic), "Origin beyond 64 has no alias");
        Check(equipped.Origins(last.Id) != EffectCatalog.SourceFlag(RelicId.GiantHeart), "High origin does not wrap");
        var prefs = new EffectPreferences(); prefs.Set(last.Id, false); prefs.Set(EffectId.GiantLife, false);
        var packet = new RelicPacket(RelicMessage.Preferences, 1, DisabledMask: prefs.DisabledMask);
        var loaded = new EffectPreferences { DisabledMask = Roundtrip(packet).DisabledMask };
        Check(!loaded.IsEnabled(last.Id) && !loaded.IsEnabled(EffectId.GiantLife) && loaded.IsEnabled(EffectId.GiantDefense), "High and old preferences roundtrip");
        Check(Roundtrip(packet with { DisabledMask = EffectCatalog.KnownMask }).DisabledMask == EffectCatalog.KnownMask, "Full catalog flags roundtrip");
    },
    ["flags_oversized_and_truncated"] = () => {
        using var bytes = new MemoryStream(); using var writer = new BinaryWriter(bytes);
        writer.Write(RelicWire.Version); writer.Write((byte)RelicMessage.Preferences); writer.Write((byte)1);
        writer.Write((ushort)65535); ExpectInvalid(bytes.ToArray());
        bytes.SetLength(3); bytes.Position = 3; writer.Write((ushort)10); writer.Write((byte)1); ExpectInvalid(bytes.ToArray());
    },
    ["all_128_runtime_definitions"] = () => {
        Check(RelicRuntimeCatalog.All.Count == 128 && RelicRuntimeCatalog.All.Select(r => r.Number).SequenceEqual(Enumerable.Range(1,128)), "Complete numbered catalog");
        Check(RelicRuntimeCatalog.All.Count(r => r.Legacy) == 7, "Seven original type names preserved");
        Check(RelicRuntimeCatalog.All.Where(r => !r.Legacy).All(r => r.Rules.Length > 0), "Every new item has runtime rules");
        Check(RelicRuntimeCatalog.All.Select(r => r.Key).Distinct().Count() == 128, "Distinct content names");
    },
    ["effect_timers_persistence_and_exclusions"] = () => {
        var timers = new EffectTimers();
        timers.TryStart(EffectId.AriadneThread_SafeReturn, 10800);
        timers.TryStart(EffectId.TritonTrident_PeriodicShot, 120);
        for (int i = 0; i < 60; i++) timers.Tick(1.5f);
        Check(timers[EffectId.AriadneThread_SafeReturn] == 10740, "Rescue cooldown cannot be accelerated");
        Check(timers[EffectId.TritonTrident_PeriodicShot] == 30, "Eligible attacks accelerate at bounded rate");
        var loaded = new EffectTimers(); foreach (var saved in timers.Saved()) loaded.Restore(saved.Key, saved.Ticks);
        Check(loaded[EffectId.AriadneThread_SafeReturn] == 10740 && !loaded.Ready(EffectId.TritonTrident_PeriodicShot), "Stable timer names survive reload");
    },
    ["expanded_timer_ledger_reconnect"] = () => {
        var ledger = new EffectTimerLedger(); var id = Guid.NewGuid();
        var server = new EffectTimers(); server.TryStart(EffectId.AriadneThread_SafeReturn, 10800); ledger.Capture(id, server);
        var joining = new EffectTimers(); ledger.Bind(id, joining);
        Check(joining[EffectId.AriadneThread_SafeReturn] == 10800, "Empty client cannot reset new rescue cooldown");
        joining.Tick(); ledger.Capture(id, joining); var next = new EffectTimers(); ledger.Bind(id, next);
        Check(next[EffectId.AriadneThread_SafeReturn] == 10799, "Active ticks retained without stale reset");
    },
    ["sparse_timer_wire_roundtrip"] = () => {
        var timers = new EffectTimers(); timers.TryStart(EffectId.AriadneThread_SafeReturn, 9000); timers.TryStart(EffectId.TritonTrident_PeriodicShot, 60);
        var packet = new RelicPacket(RelicMessage.Hello, 1, Identity: Guid.NewGuid(), Timers: timers.Snapshot());
        var received = Roundtrip(packet);
        Check(received.Timers != null && received.Timers.SequenceEqual(packet.Timers), "Sparse high/low timer entries roundtrip");
        Check(Roundtrip(new(RelicMessage.TimerUsed, 1, Effect: (int)EffectId.TritonTrident_PeriodicShot, Duration: 60)).Duration == 60, "Timer mirror packet");
        Check(Roundtrip(new(RelicMessage.Interaction, 1, Operation: RelicInteraction.Accept, Target: 0)).Operation == RelicInteraction.Accept, "Consent operation remains typed");
    }
};
string? selected = args.FirstOrDefault();
tests["workbench_command_wire"] = () => {
    var c = new WorkbenchCommand(RelicWorkbench.Forge, WorkbenchOperation.Reforge, 75, 10, 0, 81, 3507, 81, 1, 123456789UL);
    Check(Roundtrip(new(RelicMessage.Workbench, 2, Command: c)).Command == c, "Workbench fields roundtrip");
    foreach (var invalid in new[] { c with { Revision = -1 }, c with { InventorySlot = 59 }, c with { Slot = 128 }, c with { Workbench = (RelicWorkbench)255 }, c with { ExpectedStack = -1 } })
    { using var bytes = new MemoryStream(); using var writer = new BinaryWriter(bytes); RelicWire.Write(writer, new(RelicMessage.Workbench, 2, Command: invalid)); ExpectInvalid(bytes.ToArray()); }
};
tests["vault_chunk_wire_bounds"] = () => {
    var body = Enumerable.Range(0, 9000).Select(i => (byte)i).ToArray();
    var decoded = Roundtrip(new(RelicMessage.VaultChunk, 2, 31, Target: 0, Argument: 1, Body: body));
    Check(decoded.Body.SequenceEqual(body), "Chunk bytes survive wire");
    foreach (var invalid in new[] { new RelicPacket(RelicMessage.VaultChunk, 2, -1, Target: 0, Argument: 1, Body: Array.Empty<byte>()),
        new RelicPacket(RelicMessage.VaultChunk, 2, 1, Target: 128, Argument: 128, Body: Array.Empty<byte>()),
        new RelicPacket(RelicMessage.VaultChunk, 2, 1, Target: 0, Argument: 129, Body: Array.Empty<byte>()) })
    { using var bytes = new MemoryStream(); using var writer = new BinaryWriter(bytes); RelicWire.Write(writer, invalid); ExpectInvalid(bytes.ToArray()); }
};
tests["workbench_revisions"] = () => {
    Check(WorkbenchRules.CanCommit(20, 20), "Matching revision accepted");
    Check(!WorkbenchRules.CanCommit(21, 20) && !WorkbenchRules.CanCommit(int.MaxValue, int.MaxValue), "Stale and overflowing revision rejected");
};
tests["inventory_coin_change"] = () => {
    var change = WorkbenchRules.Change(2010304, 1000303);
    Check(change.SequenceEqual(new long[] { 1, 0, 1, 1 }), "Exact denomination change");
    Check(WorkbenchRules.Change(100, 101) == null && WorkbenchRules.Change(100, -1) == null, "Insufficient funds and negative price rejected");
    var large = WorkbenchRules.Change(4000000000L, 3000000001L);
    Check(large.Select((n, d) => n * WorkbenchRules.CoinValue(d)).Sum() == 999999999L, "No 32-bit overflow");
};

tests["art_catalog_separates_public_numbers"] = () => {
    Check(RelicArtCatalog.All.Count == 128 && RelicArtCatalog.All.Count(a => a.Active) == 128, "128 artworks and 128 playable relics");
    Check(RelicArtCatalog.Get(RelicId.GiantHeart).Number == 2 && RelicRuntimeCatalog.ById[RelicId.GiantHeart].Number == 28, "Art numbering must not change gameplay classification");
    Check(RelicArtCatalog.Get(RelicId.BaldurShield).Number == 83 && RelicArtCatalog.Get(RelicId.IcarusWings).Number == 90, "Supplied atlas ordering");
    Check(RelicArtCatalog.ByNumber[128].Key == "DivineSpark" && RelicArtCatalog.ByNumber[128].Active, "Progression artwork is playable");
};
tests["art_catalog_all_item_textures"] = () => {
    foreach (RelicId id in Enum.GetValues<RelicId>()) {
        var art = RelicArtCatalog.Get(id);
        Check(art.Active && art.Key == id.ToString(), "Every stable item key has its own sprite");
        Check(art.TexturePath == "MythicRelicsTerraria/Assets/Relics/" + id, "Stable texture path");
    }
    Check(RelicArtCatalog.All.Select(a => a.Number).SequenceEqual(Enumerable.Range(1,128)), "No missing or duplicated public numbers");
};

tests["fusion_graph_components_and_interfaces"] = () => {
    Check(FusionCatalog.All.Count == 18, "18 authorities");
    foreach (var fusion in FusionCatalog.All) {
        var closure = FusionCatalog.SourcesFor(fusion.Id);
        Check(closure.Count == fusion.Components.Count + 1 && closure.Distinct().Count() == closure.Count, "Acyclic nonduplicated inheritance");
        Check(closure[0] == fusion.Id && fusion.Components.All(c => FusionCatalog.Grants(fusion.Id,c)), "Every recipe component is inherited");
        Check(!FusionCatalog.Grants(fusion.Id,RelicId.DivineSpark), "Catalyst is not inherited as an extra accessory");
    }
    Check(RelicInterfaces.For(RelicId.CreationAuthority).Order().SequenceEqual(new[]{RelicId.BrokkBracelet,RelicId.FlamingGoldenEyes,RelicId.SeshatSeal}.Order()), "All three forge/mining menus inherited");
    Check(RelicInterfaces.For(RelicId.DeathAuthority).Single() == RelicId.TartarusSeed, "Legion menu inherited");
    Check(RelicInterfaces.For(RelicId.CelestialAuthority).Single() == RelicId.HermesBoots, "Shared vault inherited");
};
tests["fusion_effects_deduplicate_and_retain_origins"] = () => {
    var equipped = new EquippedEffects(); equipped.Equip(RelicId.TempestAuthority);
    var expected = FusionCatalog.SourcesFor(RelicId.TempestAuthority).SelectMany(s => EffectCatalog.ByRelic[s]).Distinct().ToArray();
    Check(FlagCount(equipped.Mask) == expected.Length, "Every inherited effect appears once");
    var inherited = RelicRuntimeCatalog.ById[RelicId.ZeusNecklace].Rules[0].Id;
    Check(equipped.Origins(inherited) == EffectCatalog.SourceFlag(RelicId.TempestAuthority), "Origin is the actual fusion");
    equipped.Equip(RelicId.ZeusNecklace); equipped.Equip(RelicId.TempestAuthority);
    Check(FlagCount(equipped.Mask) == expected.Length, "Component plus fusion never duplicates effects");
    Check(equipped.Origins(inherited) == (EffectCatalog.SourceFlag(RelicId.TempestAuthority) | EffectCatalog.SourceFlag(RelicId.ZeusNecklace)), "Both real origins retained");
    equipped.Reset(); Check(equipped.Mask == 0 && equipped.Origins(inherited) == 0, "No inherited state after unequip");
};
tests["spark_progression_is_monotonic_and_bounded"] = () => {
    var stages = new[]{new SparkMilestones(), new SparkMilestones(FirstBoss:true),new SparkMilestones(EvilOrDungeon:true),new SparkMilestones(Hardmode:true),new SparkMilestones(MechanicalBosses:true),new SparkMilestones(Plantera:true),new SparkMilestones(Golem:true),new SparkMilestones(MoonLord:true)};
    for (int i = 0; i < stages.Length; i++) Check(SparkProgression.WorldStage(stages[i]) == i, "Correct boss milestone");
    Check(SparkProgression.Observe(7,default) == 7 && SparkProgression.Observe(2,stages[6]) == 6, "Retains stage in older world and advances");
    Check(SparkProgression.Clamp(-1) == 0 && SparkProgression.Clamp(255) == 7, "Untrusted saved values bounded");
    Check(!SparkProgression.CanCatalyze(6) && SparkProgression.CanCatalyze(7), "Only ascended stage catalyzes");
};
tests["spark_benefits_follow_stage_unlocks"] = () => {
    for (int i = 1; i <= 7; i++) {
        var prior = SparkProgression.Benefits(i-1); var now = SparkProgression.Benefits(i);
        Check(now.Life > prior.Life && now.Mana > prior.Mana && now.Defense > prior.Defense && now.Damage > prior.Damage, "Monotonic equipped benefits");
    }
    Check(SparkProgression.Benefits(2).PulseDamage == 0 && SparkProgression.Benefits(3).PulseDamage > 0, "Light pulse unlock");
    Check(SparkProgression.Benefits(3).AuraHealing == 0 && SparkProgression.Benefits(4).AuraHealing > 0, "Healing aura unlock");
};
tests["authority_rescue_cooldowns_never_accelerate"] = () => {
    var timers = new EffectTimers();
    timers.TryStart(EffectId.EternityAuthority_AuthoritySynergy,18000); timers.TryStart(EffectId.ImmortalityAuthority_AuthoritySynergy,900);
    timers.TryStart(EffectId.TempestAuthority_AuthoritySynergy,900);
    for (int i=0;i<100;i++) timers.Tick(1.5f);
    Check(timers[EffectId.EternityAuthority_AuthoritySynergy] == 17900 && timers[EffectId.ImmortalityAuthority_AuthoritySynergy] == 800, "Defensive cooldowns preserve time");
    Check(timers[EffectId.TempestAuthority_AuthoritySynergy] == 750, "Offensive synergy can accelerate");
};

tests["training_curve_and_budgets"] = () => {
    var profile=TrainingCatalog.All[RelicId.LokiCrown];var state=new RelicTrainingState();
    Check(state.Level==1&&state.Available==1,"Initial point");
    Check(RelicTrainingState.Threshold(100)==4970,"Authored cumulative total");
    for(int level=1;level<=100;level++){Check(RelicTrainingState.LevelFor(RelicTrainingState.Threshold(level))==level,"Exact threshold");if(level<100)Check(RelicTrainingState.Threshold(level+1)>RelicTrainingState.Threshold(level),"Strictly increasing curve");}
    foreach(var node in profile.Nodes)state.Invest(profile,node.Id,true);
    Check(state.Spent<=1,"Cannot overspend or use a locked node");
    state.Award(999999,profile);foreach(var node in profile.Nodes)state.Invest(profile,node.Id,true);
    Check(state.Level==100&&state.Spent<=100&&state.Points.All(p=>p.Value<=profile.Nodes.Single(n=>n.Id==p.Key).Cap),"Total and individual caps");
    var copy=state.Copy(profile);copy.Reset();Check(state.Spent>0&&copy.Spent==0,"Deep copy of mutable points");
};
tests["training_restore_and_auto"] = () => {
    foreach(var profile in TrainingCatalog.All.Values){
        var state=new RelicTrainingState();
        state.Restore(double.NaN,profile.Nodes.Select(n=>new KeyValuePair<string,int>(n.Id,int.MaxValue)),profile);
        Check(state.Level==1&&state.Spent<=1,"Malformed state bounded");
        state.Automatic.UnionWith(profile.Nodes.Select(n=>n.Id));state.Award(4970,profile);
        Check(state.Spent<=state.Level&&state.Points.All(p=>p.Value>=0),"Automatic allocation obeys budget");
        state.Reset();Check(state.Available==100,"Free redistribution preserves XP");
    }
};
tests["training_real_previews"] = () => {
    foreach(var profile in TrainingCatalog.All.Values){
        var state=new RelicTrainingState();state.Award(4970,profile);
        foreach(var rule in RelicRuntimeCatalog.ById[profile.Id].Rules){
            if(rule.Kind is PassiveKind.Reflect or PassiveKind.SlowProjectiles)
                Check(TrainingScaling.Evaluate(rule,state,100).Value==rule.Value,"Binary projectile controls never advertise numeric growth");
            var node=TrainingScaling.Node(profile,rule.Id);if(node==null)continue;
            float before=TrainingScaling.Evaluate(rule,state,1,node.Id).Value;
            state.Invest(profile,node.Id);float actual=TrainingScaling.Evaluate(rule,state).Value;
            Check(Math.Abs(before-actual)<.0001,"Displayed next value equals runtime after investment");state.Reset();
        }
    }
};
tests["training_wire_bounds"] = () => {
    var request=new RelicPacket(RelicMessage.Training,1,Sequence:3,Identity:Guid.NewGuid(),Target:(int)TrainingOperation.Invest,Argument:0,Effect:(int)RelicId.LokiCrown);
    Check(Roundtrip(request)==request,"Training request roundtrip");
    foreach(int node in new[]{-1,256}){using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);RelicWire.Write(writer,request with {Argument=node});ExpectInvalid(stream.ToArray());}
    var sync=Roundtrip(new(RelicMessage.TrainingSync,1,Body:new byte[48000]));Check(sync.Body!.Length==48000,"Bounded snapshot");
};

tests["whole_training_values"] = () => {
    foreach(var profile in TrainingCatalog.All.Values){
        var state=new RelicTrainingState();state.Award(4970,profile);
        foreach(var rule in RelicRuntimeCatalog.ById[profile.Id].Rules.Where(r=>TrainingScaling.Numeric(r.Kind))){
            float value=TrainingScaling.Evaluate(rule,state).Value;
            Check(value+.0001>=rule.Value,"Base effect must not be lost: "+rule.Id);
            float units=value*(TrainingScaling.Percent(rule)?100:1);
            Check(Math.Abs(units-Math.Round(units))<.001,"Whole displayed units: "+rule.Id);
        }
    }
};
tests["acquisition_economy"] = () => {
    Check(RelicAcquisition.All.Count==109,"109 common relics found and crafted");
    foreach(var entry in RelicAcquisition.All.Values){
        Check(RelicAcquisition.Pool(entry.Habitat,entry.Tier).Contains(entry.Id),"Discoverable in own habitat");
        Check(!FusionCatalog.IsFusion(entry.Id)&&entry.CraftCost>entry.SalvageYield&&entry.SalvageYield>=1,"No fragment profit loop");
        Check(!RelicAcquisition.Pool(entry.Habitat,entry.Tier-1).Contains(entry.Id),"Tier-gated discovery");
    }
};
tests["cursor_slot_is_reserved"] = () => {
    foreach(var operation in Enum.GetValues<WorkbenchOperation>()){
        var command=new WorkbenchCommand(RelicWorkbench.Hermes,operation,0,58,0,0,0,0,0);
        bool cursor=operation is WorkbenchOperation.CursorLeft or WorkbenchOperation.CursorRight or WorkbenchOperation.CursorBladeLeft or WorkbenchOperation.CursorBladeRight;
        Check(WorkbenchRules.Valid(command)==cursor,"Only cursor moves may consume the native mouse slot: "+operation);
    }
};
foreach (var test in tests.Where(t => selected == null || t.Key == selected))
{
    try { test.Value(); Console.WriteLine($"PASS {test.Key}"); }
    catch (Exception e) { Console.Error.WriteLine($"FAIL {test.Key}: {e}"); return 1; }
}
if (selected != null && !tests.ContainsKey(selected)) return 2;
return 0;

static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
static int FlagCount(System.Numerics.BigInteger value)
{
    int count = 0; while (value > 0) { if (!value.IsEven) count++; value >>= 1; } return count;
}
static RelicPacket Roundtrip(RelicPacket packet)
{
    using var bytes = new MemoryStream(); using var writer = new BinaryWriter(bytes);
    RelicWire.Write(writer, packet); bytes.Position = 0; return RelicWire.Read(new BinaryReader(bytes));
}
static void ExpectInvalid(byte[] bytes)
{
    try { RelicWire.Read(new BinaryReader(new MemoryStream(bytes))); }
    catch (EndOfStreamException) { return; }
    catch (InvalidDataException) { return; }
    throw new Exception("Malformed packet accepted");
}
