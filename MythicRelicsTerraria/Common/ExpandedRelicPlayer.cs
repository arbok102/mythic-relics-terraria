using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Common;

public sealed partial class ExpandedRelicPlayer : ModPlayer
{
    private List<RelicRule> rules = new();
    private System.Numerics.BigInteger sources;
    public IReadOnlyList<RelicRule> Rules => rules;
    public EffectTimers Timers { get; private set; } = new();
    public int SoulCharges, Overheal, CounterTicks, CombatTicks, KillPowerTicks, HealingPowerTicks;
    public int RuneMask, Charge, Combo, CapturedType = NPCID.BlueSlime;
    public int MorphType = NPCID.Bunny;
    public int BondPartner = -1, PendingOffer = -1;
    public Vector2 SafePosition;
    public bool HasSafePosition;
    public int SafePositionAge;
    public int LastLife, LastMana;
    public int TargetIndex = -1, EnemyCount;
    public ulong TargetRefresh;
    public ulong LastRescueTick = ulong.MaxValue;
    public HashSet<int> Captured { get; private set; } = new();
    public RelicPlayer Relics => Player.GetModPlayer<RelicPlayer>();
    public bool LocalOwner => Main.netMode != NetmodeID.Server && Player.whoAmI == Main.myPlayer;
    public bool OwnerReady => LocalOwner && (Main.netMode != NetmodeID.MultiplayerClient || Relics.NetworkReady);
    public ulong LastProtectionTick = ulong.MaxValue;
    public bool ProtectedThisTick => LastProtectionTick == Main.GameUpdateCount;
    public void MarkProtection() => LastProtectionTick = Main.GameUpdateCount;
    public bool RescuedThisTick => LastRescueTick == Main.GameUpdateCount;

    public override void Initialize()
    {
        rules = new(); sources = 0; Timers = NewTimers(); Captured = new();
        SoulCharges = Overheal = CounterTicks = CombatTicks = KillPowerTicks = HealingPowerTicks = 0;
        RuneMask = Charge = Combo = 0; BondPartner = PendingOffer = -1;
        MorphType = NPCID.Bunny; CapturedType = NPCID.BlueSlime;
        HasSafePosition = false; SafePositionAge = 0; LastRescueTick = LastProtectionTick = ulong.MaxValue;
        TargetIndex = MarkedTarget = -1; EnemyCount = 0; TargetRefresh = 0; FallingSpeed = 0;
        Ward = WardLife = TimeCharge = 0; cachedRevision = -1; electricMarks = new(); armorMemory = weaponMemory = Array.Empty<Item>();
        priorBuffTimes = Array.Empty<int>(); priorBuffSeen = Array.Empty<uint>(); buffPass = 0;
    }
    public override void ResetEffects() { rules.Clear(); sources = 0; }
    public override void UpdateDead() { ResetEffects(); SoulCharges = 0; Overheal = 0; Combo = RuneMask = Charge = CounterTicks = Ward = 0; }
    public void Register(RelicId relic)
    {
        var flag = EffectCatalog.SourceFlag(relic);
        if ((sources & flag) != 0) return;
        sources |= flag;
        rules.AddRange(RelicRuntimeCatalog.ById[relic].Rules);
    }
    public void ApplyTraining()
    { var training=Player.GetModPlayer<RelicTrainingPlayer>();for(int i=0;i<rules.Count;i++)rules[i]=training.Adjust(rules[i]); }
    public bool Has(PassiveKind kind)
    {
        foreach (var rule in rules) if (rule.Kind == kind && Relics.Enabled(rule.Id)) return true;
        return false;
    }
    public float Value(PassiveKind kind)
    {
        float value = 0;
        foreach (var rule in rules) if (rule.Kind == kind && Relics.Enabled(rule.Id)) value += rule.Value;
        return value;
    }
    public void ApplyEquipment() { CatalogStats.Apply(Player, this); AdvancedEquipment(); }
    public void ApplyMovement() => CatalogStats.Movement(Player, this);

    public override void SaveData(TagCompound tag)
    {
        tag["dataVersion"] = 1;
        tag["timers"] = Timers.Saved().Select(value => new TagCompound { ["id"] = value.Key, ["ticks"] = value.Ticks }).ToList();
        tag["souls"] = Math.Clamp(SoulCharges, 0, 40);
        tag["overheal"] = Math.Clamp(Overheal, 0, SurvivalState.MaxSupportedLife / 2);
        tag["captured"] = Captured.Take(NPCLoader.NPCCount).ToList();
        tag["capturedKeys"] = Captured.Select(Systems.RelicCreatureRegistry.Key).ToList();
        tag["morphKey"] = Systems.RelicCreatureRegistry.Key(MorphType);
        tag["morph"] = MorphType; tag["legionType"] = CapturedType;
    }
    public override void LoadData(TagCompound tag)
    {
        Timers = NewTimers();
        foreach (var timer in tag.GetList<TagCompound>("timers").Take(EffectCatalog.All.Count))
            Timers.Restore(timer.GetString("id"), timer.GetInt("ticks"));
        SoulCharges = Math.Clamp(tag.GetInt("souls"), 0, 40);
        Overheal = Math.Clamp(tag.GetInt("overheal"), 0, SurvivalState.MaxSupportedLife / 2);
        Captured = tag.GetList<int>("captured").Where(type => type > 0 && type < NPCID.Count).Take(NPCID.Count).ToHashSet();
        foreach (string key in tag.GetList<string>("capturedKeys")) { int type = Systems.RelicCreatureRegistry.Resolve(key); if (type > 0) Captured.Add(type); }
        int morph = tag.ContainsKey("morphKey") ? Systems.RelicCreatureRegistry.Resolve(tag.GetString("morphKey")) : tag.GetInt("morph");
        MorphType = Systems.RelicInteractionSystem.ValidMorph(morph) && (morph == NPCID.Bunny || Captured.Contains(morph)) ? morph : NPCID.Bunny;
        int legion = tag.GetInt("legionType"); CapturedType = Captured.Contains(legion) ? legion : NPCID.BlueSlime;
    }
    public override void PostUpdate()
    {
        if (CounterTicks > 0) CounterTicks--;
        if (CombatTicks > 0) CombatTicks--;
        if (KillPowerTicks > 0) KillPowerTicks--;
        if (HealingPowerTicks > 0) HealingPowerTicks--;
        if (Player.dead) { LastLife = Player.statLife; LastMana = Player.statMana; return; }
        if (Player.statLife > LastLife && Has(PassiveKind.HealingPower)) HealingPowerTicks = 180;
        CatalogUtility.Update(Player, this);
        AdvancedUpdate();
        CatalogCombat.Update(Player, this);
        Player.GetModPlayer<AuthorityPlayer>().UpdatePowers();
        LastLife = Player.statLife; LastMana = Player.statMana;
    }
    public void TickTimers() => Timers.Tick(1 + Value(PassiveKind.TemporalRate) + TimeCharge / 1500f + Player.GetModPlayer<AuthorityPlayer>().TemporalBonus);
    private EffectTimers NewTimers() => new()
    {
        Started = (id, ticks) =>
        {
            if (OwnerReady && Main.netMode == NetmodeID.MultiplayerClient)
                RelicNetwork.Send(new(RelicMessage.TimerUsed, (byte)Player.whoAmI, Effect: (int)id, Duration: ticks));
        }
    };
    public override void PlayerDisconnect() => RelicInteractionSystem.Disconnect(Player.whoAmI);
}
