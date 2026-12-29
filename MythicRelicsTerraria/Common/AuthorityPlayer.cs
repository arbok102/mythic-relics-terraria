using System;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Content.Projectiles;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

public sealed class AuthorityPlayer : ModPlayer
{
    public int SparkStage;
    private int warHits, magicCycle;
    private ExpandedRelicPlayer State => Player.GetModPlayer<ExpandedRelicPlayer>();
    private RelicPlayer Relics => Player.GetModPlayer<RelicPlayer>();
    public static RelicRule Rule(RelicId id) => RelicRuntimeCatalog.ById[id].Rules[0];
    public bool Active(RelicId id) => FusionCatalog.IsFusion(id) && Relics.Enabled(Rule(id).Id);
    public float CraftDiscount => Active(RelicId.CreationAuthority) ? .15f : 0;
    public float OreBonus => (Active(RelicId.CreationAuthority) ? .1f : 0) + (Active(RelicId.FortuneAuthority) ? .1f : 0);
    public float CraftEconomy => Active(RelicId.CreationAuthority) ? .1f : 0;
    public float FishingBonus => Active(RelicId.FortuneAuthority) ? .1f : 0;
    public float CoinBonus => Active(RelicId.FortuneAuthority) ? .15f : 0;
    public float TemporalBonus => Active(RelicId.EternityAuthority) ? .15f : 0;
    public int SoulCapacity => Active(RelicId.DeathAuthority) ? 40 : 20;
    public int CombatArsenalSlots => Active(RelicId.ArsenalAuthority) ? 40 : 20;
    public int CombatLegionSlots => Active(RelicId.DeathAuthority) ? 8 : 5;
    public override void Initialize() { SparkStage = warHits = magicCycle = 0; }
    public override void ResetEffects() => SparkStage = 0;
    public override void UpdateDead() { warHits = magicCycle = 0; }
    public float ElementMultiplier(string element) => (Active(RelicId.TempestAuthority) && element == "Lightning" ? 1.1f : 1) *
        (Active(RelicId.SolarAuthority) && Main.dayTime && element is "Light" or "Fire" ? 1.15f : 1);
    public override void ModifyLuck(ref float luck) { if (Active(RelicId.FortuneAuthority)) luck += .25f; }
    public override void GetHealLife(Item item, bool quickHeal, ref int healValue) { if (Active(RelicId.LifeAuthority)) healValue = (int)(healValue * 1.15f); }

    internal void ApplyEquipment()
    {
        if (Relics.Enabled(EffectId.DivineSpark_SparkEvolution) && Rule(RelicId.DivineSpark).Kind == PassiveKind.SparkEvolution)
        {
            var benefits = SparkProgression.Benefits(SparkStage);
            Player.statLifeMax2 += benefits.Life; Player.statManaMax2 += benefits.Mana; Player.statDefense += benefits.Defense;
            Player.GetDamage(DamageClass.Generic) += benefits.Damage;
        }
        if (Active(RelicId.OceanAuthority) && Player.wet && !Player.lavaWet) Player.GetDamage(DamageClass.Generic) += .15f;
        if (Active(RelicId.LunarAuthority) && !Main.dayTime) Player.GetDamage(DamageClass.Ranged) += .15f;
        if (Active(RelicId.DeathAuthority)) { Player.GetDamage(DamageClass.Summon) += .15f; Player.maxMinions++; }
        if (Active(RelicId.WarAuthority))
        { Player.GetArmorPenetration(DamageClass.Melee) += 10; if (State.Combo >= 5) Player.GetAttackSpeed(DamageClass.Melee) += .1f; }
        if (Active(RelicId.CreationAuthority)) { Player.pickSpeed *= .9f; Player.blockRange += 2; }
        if (Active(RelicId.NatureAuthority)) { Player.statLifeMax2 += 50; Player.lifeRegen += 4; }
        if (Active(RelicId.MagicAuthority)) Player.statManaMax2 += 80;
        if (Active(RelicId.CelestialAuthority) && Player.velocity.Y != 0) Player.statDefense += 12;
        if (Active(RelicId.IllusionAuthority))
        {
            Player.aggro -= 300;
            if (State.Has(PassiveKind.Morph)) { Player.GetDamage(DamageClass.Generic) += .1f; Player.jumpSpeedBoost += 1; }
        }
        if (Active(RelicId.LifeAuthority)) Player.lifeRegen += 4;
        if (Active(RelicId.ImmortalityAuthority)) Player.statDefense += 12;
        if (Active(RelicId.ArsenalAuthority)) Player.GetArmorPenetration(DamageClass.Generic) += 4;
        if (Active(RelicId.KnowledgeAuthority))
        {
            Player.GetArmorPenetration(DamageClass.Generic) += 10;
            Player.detectCreature = Player.findTreasure = Player.dangerSense = true;
            Player.accWatch = 3; Player.accCompass = 1; Player.accDepthMeter = 1;
            Player.accFishFinder = Player.accWeatherRadio = Player.accThirdEye = Player.accCalendar = true;
            Player.accJarOfSouls = Player.accStopwatch = Player.accOreFinder = Player.accDreamCatcher = true;
        }
    }
    internal void ApplyMovement()
    {
        if (!Active(RelicId.CelestialAuthority)) return;
        Player.runAcceleration *= 1.2f; Player.maxRunSpeed *= 1.12f; Player.accRunSpeed *= 1.12f;
    }
    internal void UpdatePowers()
    {
        if (Player.dead || Main.netMode == NetmodeID.Server && !Relics.NetworkReady) return;
        if (State.CombatTicks == 0) warHits = 0;
        NPC target = CatalogUtility.Target(State);
        foreach (var fusion in FusionCatalog.All)
        {
            if (!Active(fusion.Id)) continue;
            var rule = Player.GetModPlayer<RelicTrainingPlayer>().Adjust(Rule(fusion.Id)); if (rule.Kind != PassiveKind.AuthoritySynergy) continue;
            if (State.OwnerReady && Main.GameUpdateCount % 60 == 0)
            {
                int sigils = fusion.Id == RelicId.MagicAuthority ? 3 : fusion.Id is RelicId.SolarAuthority or RelicId.LunarAuthority or RelicId.TempestAuthority or
                    RelicId.OceanAuthority or RelicId.CelestialAuthority or RelicId.LifeAuthority or RelicId.NatureAuthority or RelicId.KnowledgeAuthority ? 1 : 0;
                if (sigils > 0) AuthoritySigil.Ensure(Player, rule, sigils);
            }
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (fusion.Id == RelicId.LifeAuthority && State.Timers.TryStart(rule.Id, rule.Interval))
                    foreach (Player ally in Main.ActivePlayers)
                        if (CatalogUtility.Ally(Player, ally) && Player.DistanceSQ(ally.Center) <= 900 * 900)
                        { CatalogUtility.Heal(ally, (int)rule.Value); foreach (int buff in CatalogUtility.CleanseBuffs) ally.ClearBuff(buff); }
                if (fusion.Id == RelicId.NatureAuthority && State.Timers.TryStart(rule.Id, rule.Interval)) GrowSanctuary();
                if (fusion.Id == RelicId.KnowledgeAuthority && State.Timers.TryStart(rule.Id, rule.Interval)) AnalyzeEnemies();
            }
            if (!State.OwnerReady || target == null) continue;
            switch (fusion.Id)
            {
                case RelicId.TempestAuthority:
                    if (State.CombatTicks > 0 && State.Timers.TryStart(rule.Id, rule.Interval))
                    { DivineStrike.Fire(Player, rule, target, 1); Chain(rule, target, 2); }
                    break;
                case RelicId.OceanAuthority:
                    if (State.Timers.TryStart(rule.Id, rule.Interval))
                    { DivineStrike.Fire(Player, rule, target, 3); DivineStrike.Fire(Player, rule, target, 1, variant: 1, origin: target.Center); }
                    break;
                case RelicId.SolarAuthority:
                    if (State.Timers.TryStart(rule.Id, rule.Interval)) DivineStrike.Fire(Player, rule, target, 1, origin: OrbPosition(0));
                    break;
                case RelicId.LunarAuthority:
                    if (State.Timers.TryStart(rule.Id, rule.Interval)) DivineStrike.Fire(Player, rule with { Value = rule.Value * (Main.dayTime ? 1 : 1.35f) }, target, 2, origin: OrbPosition(0));
                    break;
                case RelicId.DeathAuthority:
                    if (State.SoulCharges > 0 && State.Timers.TryStart(rule.Id, rule.Interval)) DivineStrike.Fire(Player, rule, target, 2);
                    break;
                case RelicId.MagicAuthority:
                    if (State.Timers.TryStart(rule.Id, rule.Interval))
                    { int phase = magicCycle++ % 3; for (int i = 0; i < 3; i++) DivineStrike.Fire(Player, rule, target, 1, (phase + i) % 3, OrbPosition(i)); }
                    break;
                case RelicId.CelestialAuthority:
                    if (Player.velocity.Y != 0 && State.Timers.TryStart(rule.Id, rule.Interval)) DivineStrike.Fire(Player, rule, target, 6);
                    break;
                case RelicId.ArsenalAuthority:
                    if (State.Timers.TryStart(rule.Id, rule.Interval)) for (int i = 0; i < 3; i++) State.Arsenal(rule, target);
                    break;
            }
        }
        if (Relics.Enabled(EffectId.DivineSpark_SparkEvolution) && Rule(RelicId.DivineSpark).Kind == PassiveKind.SparkEvolution)
        {
            var benefits = SparkProgression.Benefits(SparkStage); var rule = Rule(RelicId.DivineSpark);
            if (!Main.dedServ && Relics.ShowVisuals) Lighting.AddLight(Player.Center, benefits.Light, benefits.Light * .7f, benefits.Light * .3f);
            if (State.OwnerReady && target != null && benefits.PulseDamage > 0 && State.Timers.TryStart(rule.Id, benefits.PulseInterval))
                DivineStrike.Fire(Player, rule with { Value = benefits.PulseDamage }, target, 1);
            if (Main.netMode != NetmodeID.MultiplayerClient && benefits.AuraHealing > 0 && Main.GameUpdateCount % 180 == 0)
                foreach (Player ally in Main.ActivePlayers)
                    if (CatalogUtility.Ally(Player, ally) && Player.DistanceSQ(ally.Center) < 450 * 450) CatalogUtility.Heal(ally, benefits.AuraHealing);
        }
    }
    private Vector2 OrbPosition(int ordinal) => Player.Center + new Vector2(90, 0).RotatedBy(Main.GameUpdateCount * .025 + ordinal * 2.1) - new Vector2(0, 25);
    private void Chain(RelicRule rule, NPC target, int maximum)
    {
        int count = 0;
        foreach (NPC next in Main.ActiveNPCs)
            if (next.whoAmI != target.whoAmI && next.CanBeChasedBy() && next.DistanceSQ(target.Center) < 400 * 400)
            { DivineStrike.Fire(Player, rule, next, 1, origin: target.Center); if (++count >= maximum) break; }
    }
    public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnOrdinaryHit(target, hit, damageDone);
    public override void OnHitNPCWithProj(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
    { if (!CatalogCombat.Generated(projectile)) OnOrdinaryHit(target, hit, damageDone); }
    internal void OnOrdinaryHit(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (!State.OwnerReady || damageDone <= 0 || target.friendly) return;
        State.CombatTicks = 300;
        if (Active(RelicId.WarAuthority))
        {
            warHits = Math.Min(6, warHits + 1);
            var rule = Player.GetModPlayer<RelicTrainingPlayer>().Adjust(Rule(RelicId.WarAuthority));
            if (warHits >= 6 && State.Timers.TryStart(rule.Id, rule.Interval)) { warHits = 0; DivineStrike.Fire(Player, rule, target, 3, origin: target.Center); }
        }
        if (Active(RelicId.IllusionAuthority))
        {
            var rule = Player.GetModPlayer<RelicTrainingPlayer>().Adjust(Rule(RelicId.IllusionAuthority));
            if (State.Timers.TryStart(rule.Id, rule.Interval))
            { AuthoritySigil.Ensure(Player, rule, 3, 180); for (int i = 0; i < 3; i++) State.EchoHeld(rule, target, OrbPosition(i), .3f); }
        }
        if (Active(RelicId.DestructionAuthority) && Player.velocity.Y == 0)
        {
            var rule = Player.GetModPlayer<RelicTrainingPlayer>().Adjust(Rule(RelicId.DestructionAuthority));
            if (State.Timers.TryStart(rule.Id, rule.Interval))
            { DivineStrike.Fire(Player, rule, target, 5, origin: target.Bottom, variant: 1); DivineStrike.Fire(Player, rule, target, 3, variant: 2); }
        }
        if (target.life <= 0 && !target.SpawnedFromStatue && Active(RelicId.DeathAuthority))
        { State.SoulCharges = Math.Min(SoulCapacity, State.SoulCharges + 1); AuthoritySigil.Ensure(Player, Rule(RelicId.DeathAuthority), 2, 720); }
    }
    public override bool ConsumableDodge(Player.HurtInfo info)
    {
        if (!State.OwnerReady || State.ProtectedThisTick || !info.Dodgeable || info.PvP || !Active(RelicId.ImmortalityAuthority) ||
            info.Damage < Player.statLifeMax2 / 4 && info.Damage < Player.statLife) return false;
        var rule = Rule(RelicId.ImmortalityAuthority);
        if (!State.Timers.TryStart(rule.Id, rule.Interval)) return false;
        State.MarkProtection(); Immunity(30); State.CounterTicks = 180;
        NPC target = CatalogUtility.Target(State); if (target != null) DivineStrike.Fire(Player, rule, target, 5);
        return true;
    }
    public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
    {
        if (!State.OwnerReady || pvp) return true;
        if (State.RescuedThisTick) return false;
        if (!Active(RelicId.EternityAuthority)) return true;
        var rule = Rule(RelicId.EternityAuthority);
        if (!State.Timers.TryStart(rule.Id, rule.Interval)) return true;
        State.LastRescueTick = Main.GameUpdateCount; Player.statLife = Math.Max(1, (int)(Player.statLifeMax2 * rule.Value));
        Immunity(120); playSound = genDust = false;
        if (Main.netMode == NetmodeID.MultiplayerClient) NetMessage.SendData(MessageID.PlayerLifeMana, number: Player.whoAmI);
        return false;
    }
    private void Immunity(int ticks)
    {
        Player.immune = true; Player.immuneTime = Math.Max(Player.immuneTime, ticks);
        for (int i = 0; i < Player.hurtCooldowns.Length; i++) Player.hurtCooldowns[i] = Math.Max(Player.hurtCooldowns[i], ticks);
    }
    private void GrowSanctuary()
    {
        Point center = Player.Center.ToTileCoordinates(); int grown = 0;
        for (int x = center.X - 4; x <= center.X + 4; x++) for (int y = center.Y - 4; y <= center.Y + 4; y++)
        {
            if (grown >= 3 || !WorldGen.InWorld(x, y, 10)) continue;
            Tile tile = Framing.GetTileSafely(x, y);
            if (!tile.HasTile || tile.TileType != TileID.ImmatureHerbs) continue;
            tile.TileType = TileID.MatureHerbs; WorldGen.SquareTileFrame(x, y); grown++;
            if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, x, y, 1);
        }
        foreach (NPC npc in Main.ActiveNPCs)
            if (npc.CanBeChasedBy() && Player.DistanceSQ(npc.Center) < 350 * 350)
            { npc.AddBuff(BuffID.Ichor, 180); if (!npc.boss && npc.realLife < 0 && npc.knockBackResist > 0) npc.velocity *= .65f; }
    }
    private void AnalyzeEnemies()
    {
        NPC selected = null; float nearest = 1200 * 1200;
        foreach (NPC npc in Main.ActiveNPCs)
        {
            if (!npc.CanBeChasedBy()) continue;
            float distance = Player.DistanceSQ(npc.Center);
            if (distance >= nearest) continue;
            nearest = distance; selected = npc;
        }
        if (selected == null) return;
        selected.AddBuff(ModContent.BuffType<DivineExposure>(), 180); State.MarkedTarget = selected.whoAmI;
    }
}
