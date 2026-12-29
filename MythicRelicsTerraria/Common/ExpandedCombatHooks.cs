using System;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

public sealed partial class ExpandedRelicPlayer
{
    public float FallingSpeed;
    public int MarkedTarget = -1;
    private bool pendingSoul;
    private int[] priorBuffTimes = Array.Empty<int>();
    private uint[] priorBuffSeen = Array.Empty<uint>();
    private uint buffPass;
    public override void ModifyLuck(ref float luck) => luck += Value(PassiveKind.Luck);
    public override void GetHealLife(Item item, bool quickHeal, ref int healValue) => healValue = (int)(healValue * (1 + Value(PassiveKind.HealBoost)));
    public override bool CanConsumeAmmo(Item weapon, Item ammo)
    {
        float conservation = 0;
        foreach (var rule in Rules)
            if (rule.Kind == PassiveKind.AmmoEconomy && Relics.Enabled(rule.Id) &&
                (rule.Relic != RelicId.ArtemisQuiver || ammo.ammo == AmmoID.Arrow)) conservation += rule.Value;
        return Main.rand.NextFloat() >= Math.Clamp(conservation, 0, .8f);
    }
    public override void ModifyItemScale(Item item, ref float scale)
    {
        if (!item.noMelee && item.DamageType.CountsAsClass(DamageClass.Melee)) scale *= 1 + Value(PassiveKind.MeleeSize);
    }
    public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        if (item.useAmmo == AmmoID.Arrow && LocalOwner)
        {
            NPC target = CatalogUtility.Target(this);
            foreach (var rule in Rules)
                if (rule.Kind == PassiveKind.ArrowShot && Relics.Enabled(rule.Id) && target != null && Timers.TryStart(rule.Id, rule.Interval))
                    CatalogCombat.Fire(Player, rule, target, origin: position);
        }
        return true;
    }
    public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        => CatalogCombat.OnHit(Player, this, target, hit, damageDone, item.DamageType);
    public override void OnHitNPCWithProj(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (!CatalogCombat.Generated(projectile)) CatalogCombat.OnHit(Player, this, target, hit, damageDone, projectile.DamageType);
    }
    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        if (Has(PassiveKind.HeavyTarget) && target.knockBackResist == 0) modifiers.FinalDamage *= 1 + Value(PassiveKind.HeavyTarget);
        if (CounterTicks > 0) modifiers.FinalDamage *= 1 + Value(PassiveKind.CounterPower);
        if (Has(PassiveKind.StillStealth) && CombatTicks == 0) modifiers.FinalDamage *= 1.2f;
        if (Has(PassiveKind.Execute) && !target.friendly && !target.dontTakeDamage)
        {
            if (!target.boss && target.realLife < 0 && target.life <= target.lifeMax * .1f) modifiers.SetInstantKill();
            else if (target.boss && target.life <= target.lifeMax * .25f) modifiers.FinalDamage *= 1.15f;
        }
    }
    public override void ModifyHurt(ref Player.HurtModifiers modifiers)
    {
        AdvancedModifyHurt(ref modifiers);
        pendingSoul = false;
        foreach (var rule in Rules)
        {
            if (!Relics.Enabled(rule.Id)) continue;
            if (rule.Kind == PassiveKind.DamageResistance) modifiers.FinalDamage *= 1 - rule.Value;
            if (rule.Kind == PassiveKind.RestWard && CombatTicks == 0) modifiers.FinalDamage *= 1 - rule.Value;
            if (rule.Kind == PassiveKind.DiversityWard && System.Numerics.BitOperations.PopCount((uint)RuneMask) >= 3) modifiers.FinalDamage *= 1 - rule.Value;
            if (rule.Kind == PassiveKind.SoulGuard && SoulCharges > 0 && !modifiers.PvP)
            { modifiers.FinalDamage *= .8f; pendingSoul = true; }
        }
    }
    public override bool ConsumableDodge(Player.HurtInfo info)
    {
        if (!OwnerReady || !info.Dodgeable || info.PvP) return false;
        if (ProtectedThisTick) return false;
        if (WardDodge(info)) { MarkProtection(); return true; }
        foreach (var rule in Rules)
            if (rule.Kind == PassiveKind.EmergencyWard && Relics.Enabled(rule.Id) && Player.statLife - info.Damage < Player.statLifeMax2 * rule.Value && Timers.TryStart(rule.Id, rule.Interval))
            { Immunity(60); MarkProtection(); return true; }
        foreach (var rule in Rules)
            if (rule.Kind is PassiveKind.Dodge or PassiveKind.Block && Relics.Enabled(rule.Id) && Timers.Ready(rule.Id) && Main.rand.NextFloat() < rule.Value)
            {
                Timers.TryStart(rule.Id, rule.Interval); Immunity(30); CounterTicks = 180; MarkProtection(); return true;
            }
        return false;
    }
    public override void OnHurt(Player.HurtInfo info)
    {
        CommitWard();
        CombatTicks = 300; Combo = 0;
        if (pendingSoul && SoulCharges > 0) { SoulCharges--; CatalogUtility.Heal(Player, (int)Value(PassiveKind.SoulGuard)); pendingSoul = false; }
        if (!LocalOwner || info.PvP) return;
        NPC target = CatalogUtility.Target(this);
        foreach (var rule in Rules)
            if (rule.Kind == PassiveKind.ReactiveShot && Relics.Enabled(rule.Id) && target != null && Timers.TryStart(rule.Id, rule.Interval))
                CatalogCombat.Fire(Player, rule, target, 3);
    }
    public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
    {
        if (!OwnerReady || pvp) return true;
        if (RescuedThisTick) return false;
        if (!HasSafePosition || SafePositionAge > 18000 || Player.DistanceSQ(SafePosition) > 2500 * 2500 ||
            Collision.SolidCollision(SafePosition, Player.width, Player.height) || CatalogUtility.BossActive()) return true;
        foreach (var rule in Rules)
            if (rule.Kind == PassiveKind.SafeReturn && Relics.Enabled(rule.Id) && Timers.TryStart(rule.Id, rule.Interval))
            {
                LastRescueTick = Main.GameUpdateCount; HasSafePosition = false;
                Player.statLife = Math.Max(1, (int)(Player.statLifeMax2 * rule.Value));
                Player.Teleport(SafePosition, 0); Immunity(120); playSound = genDust = false;
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    NetMessage.SendData(MessageID.TeleportEntity, number: 0, number2: Player.whoAmI, number3: SafePosition.X, number4: SafePosition.Y);
                    NetMessage.SendData(MessageID.PlayerLifeMana, number: Player.whoAmI);
                }
                return false;
            }
        return true;
    }
    public override void PostUpdateBuffs()
    {
        if (priorBuffTimes.Length != BuffLoader.BuffCount)
        { priorBuffTimes = new int[BuffLoader.BuffCount]; priorBuffSeen = new uint[BuffLoader.BuffCount]; }
        buffPass++;
        float extension = Value(PassiveKind.BuffDuration);
        for (int i = 0; i < Player.buffTime.Length; i++)
        {
            int type = Player.buffType[i];
            if (type <= 0 || type >= priorBuffTimes.Length) continue;
            int previous = priorBuffSeen[type] == buffPass - 1 ? priorBuffTimes[type] : 0;
            if (extension > 0 && !Main.debuff[type] && Player.buffTime[i] > 60 && Player.buffTime[i] > previous + 2)
                Player.buffTime[i] = Math.Max(Player.buffTime[i], (int)Math.Min(36000L, (long)(Player.buffTime[i] * (1 + extension))));
            if (Main.debuff[type] && CatalogUtility.CleanseBuffs.Contains(type) && previous == 0 && Value(PassiveKind.DebuffResistance) > 0)
                Player.buffTime[i] = Math.Max(1, (int)(Player.buffTime[i] * (1 - Value(PassiveKind.DebuffResistance))));
            priorBuffTimes[type] = Player.buffTime[i]; priorBuffSeen[type] = buffPass;
        }
    }
    private void Immunity(int ticks)
    {
        Player.immune = true; Player.immuneTime = Math.Max(Player.immuneTime, ticks);
        for (int i = 0; i < Player.hurtCooldowns.Length; i++) Player.hurtCooldowns[i] = Math.Max(Player.hurtCooldowns[i], ticks);
    }
}
