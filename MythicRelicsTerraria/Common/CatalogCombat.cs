using System;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Content.Projectiles;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

internal static class CatalogCombat
{
    public static bool Generated(Projectile projectile) => projectile.GetGlobalProjectile<global::MythicRelicsTerraria.Systems.RelicEchoOrigin>().Generated || projectile.ModProjectile is RelicBolt or RelicCompanion or DivineStrike or AuthoritySigil or ArsenalBlade || projectile.type == ProjectileID.WoodenArrowHostile;
    public static void Update(Player player, ExpandedRelicPlayer state)
    {
        if (!state.OwnerReady) return;
        NPC target = CatalogUtility.Target(state);
        foreach (var rule in state.Rules)
        {
            if (!state.Relics.Enabled(rule.Id)) continue;
            if ((rule.Kind is PassiveKind.Companions or PassiveKind.CapturedLegion or PassiveKind.Collector) && Main.GameUpdateCount % 60 == 0)
                EnsureCompanions(player, state, rule);
            if (target == null) continue;
            bool shoot = rule.Kind switch
            {
                PassiveKind.PeriodicShot => true,
                PassiveKind.RunShot => Math.Abs(player.velocity.X) >= 3,
                PassiveKind.FlyShot => player.velocity.Y != 0 && player.controlJump,
                PassiveKind.LandingShot => state.FallingSpeed > 6 && player.velocity.Y == 0,
                PassiveKind.ManaRecoveryShot => player.statMana > state.LastMana + 2,
                PassiveKind.ArsenalEcho => true,
                _ => false
            };
            if (shoot && state.Timers.TryStart(rule.Id, Math.Max(20, rule.Interval)))
            { if (rule.Kind == PassiveKind.ArsenalEcho) state.Arsenal(rule, target); else Fire(player, rule, target); }
        }
        state.FallingSpeed = player.velocity.Y;
    }
    public static void OnHit(Player player, ExpandedRelicPlayer state, NPC target, NPC.HitInfo hit, int damageDone, DamageClass damageClass)
    {
        if (!state.OwnerReady || damageDone <= 0 || target.friendly) return;
        state.CombatTicks = 300; state.Combo = Math.Min(10, state.Combo + 1);
        state.RuneMask |= damageClass.CountsAsClass(DamageClass.Melee) ? 1 : damageClass.CountsAsClass(DamageClass.Ranged) ? 2 :
            damageClass.CountsAsClass(DamageClass.Magic) ? 4 : damageClass.CountsAsClass(DamageClass.Summon) ? 8 : 16;
        bool killed = target.life <= 0;
        if (killed && !target.boss && !target.SpawnedFromStatue && target.type > NPCID.None && target.type < NPCLoader.NPCCount)
            state.Captured.Add(target.type);
        foreach (var rule in state.Rules)
        {
            if (!state.Relics.Enabled(rule.Id)) continue;
            switch (rule.Kind)
            {
                case PassiveKind.DebuffHit: target.AddBuff(Debuff(rule.Element), 180); break;
                case PassiveKind.ExposeMark: target.AddBuff(ModContent.BuffType<DivineExposure>(), 240); break;
                case PassiveKind.HomingMark: state.MarkedTarget = target.whoAmI; break;
                case PassiveKind.BindHit:
                    target.AddBuff(BuffID.Ichor, 180);
                    if (!target.boss && target.realLife < 0 && target.knockBackResist > 0) target.velocity *= .5f;
                    break;
                case PassiveKind.Pull:
                    if (!target.boss && target.realLife < 0 && target.knockBackResist > 0)
                        target.velocity += (player.Center - target.Center).SafeNormalize(Vector2.Zero) * rule.Value;
                    break;
                case PassiveKind.HitShot:
                case PassiveKind.DelayedBlast:
                    if (state.Timers.TryStart(rule.Id, rule.Interval))
                    { if (rule.Relic is RelicId.WukongSash or RelicId.KaliHands or RelicId.CronosRing) state.EchoHeld(rule, target, player.Center); else Fire(player, rule, target); } break;
                case PassiveKind.CritShot:
                    if (hit.Crit && state.Timers.TryStart(rule.Id, rule.Interval)) Fire(player, rule, target); break;
                case PassiveKind.LifeSteal:
                    if (player.lifeSteal > 0 && state.Timers.TryStart(rule.Id, rule.Interval))
                    { player.lifeSteal -= rule.Value; CatalogUtility.Heal(player, Math.Min((int)rule.Value, Math.Max(1, damageDone / 10))); }
                    break;
                case PassiveKind.ChargeAttack:
                    state.Charge++;
                    if (state.Charge >= rule.Interval && state.Timers.TryStart(rule.Id, 120))
                    { state.Charge = 0; Fire(player, rule, target, 3); }
                    break;
                case PassiveKind.HealOnKill:
                    if (killed && !target.SpawnedFromStatue && state.Timers.TryStart(rule.Id, rule.Interval)) CatalogUtility.Heal(player, (int)rule.Value);
                    break;
                case PassiveKind.SoulGuard:
                    if (killed && !target.SpawnedFromStatue) state.SoulCharges = Math.Min(player.GetModPlayer<AuthorityPlayer>().SoulCapacity, state.SoulCharges + 1);
                    break;
                case PassiveKind.KillPower: if (killed) state.KillPowerTicks = rule.Interval; break;
                case PassiveKind.KillShot:
                    if (killed && state.Timers.TryStart(rule.Id, rule.Interval))
                    {
                        NPC next = CatalogUtility.Target(state);
                        if (next != null && next.whoAmI != target.whoAmI) Fire(player, rule, next);
                    }
                    break;
            }
        }
        state.AdvancedHit(target, hit, damageDone);
        if (state.CounterTicks > 0) state.CounterTicks = 0;
    }
    public static int Debuff(string element) => element switch
    {
        "Fire" => BuffID.OnFire, "Frost" => BuffID.Frostburn, "Lightning" => BuffID.Electrified,
        "Venom" => BuffID.Venom, "Midas" => BuffID.Midas, "Blood" => ModContent.BuffType<RelicBleeding>(),
        "Earth" => BuffID.BrokenArmor, _ => BuffID.OnFire
    };
    public static void Fire(Player player, RelicRule rule, NPC target, int count = 1, Vector2? origin = null)
    {
        if (Main.netMode == NetmodeID.Server || player.whoAmI != Main.myPlayer || target == null || !target.active) return;
        int existing = player.ownedProjectileCounts[ModContent.ProjectileType<RelicBolt>()];
        if (existing >= 48) return;
        Vector2 start = origin ?? player.Center;
        float baseDamage = rule.Kind == PassiveKind.ArsenalEcho ? Math.Clamp(player.HeldItem.damage * rule.Value, 1, 2000) : rule.Value;
        baseDamage *= player.GetModPlayer<AuthorityPlayer>().ElementMultiplier(rule.Element);
        int damage = Math.Max(1, (int)player.GetTotalDamage(AttackClass(rule)).ApplyTo(baseDamage));
        count = Math.Clamp(count, 1, Math.Min(5, 48 - existing));
        for (int i = 0; i < count; i++)
        {
            Vector2 velocity = (target.Center - start).SafeNormalize(Vector2.UnitX).RotatedBy((i - (count - 1) * .5f) * .12f) * 11;
            Projectile.NewProjectile(player.GetSource_Misc("MythicRelics:" + rule.Id),
                rule.Kind == PassiveKind.DelayedBlast ? target.Center : start,
                rule.Kind == PassiveKind.DelayedBlast ? Vector2.Zero : velocity,
                ModContent.ProjectileType<RelicBolt>(), damage, 2, player.whoAmI, (int)rule.Id, target.whoAmI,
                rule.Kind == PassiveKind.DelayedBlast ? 30 : 0);
        }
    }
    public static DamageClass AttackClass(RelicRule rule)
    {
        int number = RelicRuntimeCatalog.ById[rule.Relic].Number;
        if (rule.Kind is PassiveKind.Companions or PassiveKind.CapturedLegion || number is >= 72 and <= 82) return DamageClass.Summon;
        if (rule.Kind == PassiveKind.ArrowShot) return DamageClass.Ranged;
        if (number is >= 43 and <= 53) return DamageClass.Melee;
        if (number is >= 54 and <= 71) return DamageClass.Magic;
        return DamageClass.Generic;
    }
    private static void EnsureCompanions(Player player, ExpandedRelicPlayer state, RelicRule rule)
    {
        int wanted = rule.Kind == PassiveKind.Collector ? 1 : rule.Kind == PassiveKind.CapturedLegion ? global::MythicRelicsTerraria.Systems.RelicWorkbenchSystem.Instance.For(player).Legion.Take(player.GetModPlayer<AuthorityPlayer>().CombatLegionSlots).Count(t => t > 0) : (int)rule.Value;
        int current = 0;
        foreach (Projectile projectile in Main.ActiveProjectiles)
            if (projectile.owner == player.whoAmI && projectile.ModProjectile is RelicCompanion && (int)projectile.ai[0] == (int)rule.Id) current++;
        int total = player.ownedProjectileCounts[ModContent.ProjectileType<RelicCompanion>()];
        for (int i = current; i < wanted && total < 24; i++, total++)
            Projectile.NewProjectile(player.GetSource_Misc("MythicRelics:Companion"), player.Center, Vector2.Zero,
                ModContent.ProjectileType<RelicCompanion>(), rule.Kind == PassiveKind.Collector ? 0 :
                    (int)player.GetTotalDamage(DamageClass.Summon).ApplyTo(16 + RelicRuntimeCatalog.ById[rule.Relic].Tier * 6),
                1, player.whoAmI, (int)rule.Id, i);
    }
}

public sealed class DivineExposure : ModBuff
{
    public override string Texture => "Terraria/Images/Buff_" + BuffID.Ichor;
    public override void SetStaticDefaults() { Main.debuff[Type] = true; Main.buffNoSave[Type] = true; }
}
public sealed class RelicBleeding : ModBuff
{
    public override string Texture => "Terraria/Images/Buff_" + BuffID.Bleeding;
    public override void SetStaticDefaults() { Main.debuff[Type] = true; Main.buffNoSave[Type] = true; }
}
