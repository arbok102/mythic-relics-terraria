using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.ID;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Common;

public sealed partial class ExpandedRelicPlayer
{
    public int Ward, WardLife, TimeCharge, PandoraVariant;
    private bool pendingWardFull;
    private int pendingWard, cachedRevision = -1, arsenalIndex;
    private Item[] armorMemory = Array.Empty<Item>(), weaponMemory = Array.Empty<Item>();
    private ulong lastBondShare;
    private Dictionary<int, int> electricMarks = new();
    private static readonly int[] ElementalDebuffs = { BuffID.OnFire, BuffID.Frostburn, BuffID.Poisoned, BuffID.Venom, BuffID.Electrified };

    internal void AdvancedEquipment()
    {
        var vault = RelicWorkbenchSystem.Instance.For(Player);
        if (cachedRevision != vault.Revision)
        {
            cachedRevision = vault.Revision;
            armorMemory = vault.ActiveArmor.Where(i => i >= 0 && i < vault.ArmorTraits.Count).Take(3).Select(i => ItemIO.Load(vault.ArmorTraits[i].GetCompound("item"))).ToArray();
            weaponMemory = vault.ActiveWeapons.Where(i => i >= 0 && i < vault.WeaponTraits.Count).Take(3).Select(i => ItemIO.Load(vault.WeaponTraits[i].GetCompound("item"))).ToArray();
        }
        if (Has(PassiveKind.ArmorAssimilation))
        {
            Item[] prior = Player.armor.Take(3).ToArray();
            try
            {
                foreach (Item item in armorMemory)
                {
                    if (prior.Any(i => i.type == item.type)) continue;
                    Player.GrantArmorBenefits(item);
                }
                if (armorMemory.Length == 3)
                {
                    Item head = armorMemory.FirstOrDefault(i => i.headSlot >= 0), body = armorMemory.FirstOrDefault(i => i.bodySlot >= 0), legs = armorMemory.FirstOrDefault(i => i.legSlot >= 0);
                    if (head != null && body != null && legs != null && !prior.Select(i => i.type).SequenceEqual(new[] { head.type, body.type, legs.type }))
                    { Player.armor[0] = head; Player.armor[1] = body; Player.armor[2] = legs; Player.UpdateArmorSets(Player.whoAmI); }
                }
            }
            finally { for (int i = 0; i < 3; i++) Player.armor[i] = prior[i]; }
        }
        if (Has(PassiveKind.WeaponAssimilation))
            foreach (Item item in weaponMemory)
            { Player.GetCritChance(item.DamageType) += Math.Min(5, item.crit); Player.GetArmorPenetration(item.DamageType) += Math.Min(5, item.ArmorPenetration); }
        if (Has(PassiveKind.ControlImmunity))
            foreach (int buff in CatalogUtility.CleanseBuffs) Player.buffImmune[buff] = true;
        if (Has(PassiveKind.PurityWard) && CounterTicks > 0)
            foreach (int buff in CatalogUtility.CleanseBuffs) Player.buffImmune[buff] = true;
        if (Has(PassiveKind.UnderwaterMining) && Player.wet) Player.pickSpeed *= .75f;
        if (Has(PassiveKind.TemporalCharge)) Player.manaRegenBonus += TimeCharge / 60;
        if (Has(PassiveKind.PandoraVariant))
        {
            switch (PandoraVariant)
            {
                case 1: Player.GetDamage(DamageClass.Generic) += .12f; Player.lifeRegen -= 6; break;
                case 2: Player.statDefense += 24; Player.moveSpeed -= .15f; break;
                case 3: Player.GetCritChance(DamageClass.Generic) += 15; Player.statLifeMax2 = Math.Max(100, Player.statLifeMax2 - 60); break;
                default: Player.GetAttackSpeed(DamageClass.Generic) += .15f; Player.statDefense -= 8; break;
            }
        }
        if (Has(PassiveKind.AllyWard) && !Player.hostile)
            foreach (Player ally in Main.ActivePlayers)
                if (ally.whoAmI != Player.whoAmI && CatalogUtility.Ally(Player, ally) && Player.DistanceSQ(ally.Center) < 600 * 600)
                    ally.endurance = Math.Max(ally.endurance, Value(PassiveKind.AllyWard));
    }
    internal void AdvancedUpdate()
    {
        if (Has(PassiveKind.TemporalCharge)) TimeCharge = Math.Min(300, TimeCharge + (CombatTicks > 0 ? 1 : 0)); else TimeCharge = 0;
        if (!Has(PassiveKind.BarrierPool) && !Has(PassiveKind.RuneBarrier)) Ward = 0;
        if (OwnerReady)
            foreach (var rule in Rules)
            {
                if (!Relics.Enabled(rule.Id)) continue;
                if ((rule.Kind == PassiveKind.BarrierPool && CombatTicks == 0 || rule.Kind == PassiveKind.RuneBarrier && System.Numerics.BitOperations.PopCount((uint)RuneMask) >= 3) && Ward == 0 && Timers.TryStart(rule.Id, rule.Interval))
                { Ward = Math.Max(1, (int)(Player.statLifeMax2 * rule.Value)); WardLife = 600; if (rule.Kind == PassiveKind.RuneBarrier) RuneMask = 0; }
                if (rule.Kind == PassiveKind.ResetChance && Timers.Ready(rule.Id) && Main.rand.NextFloat() < rule.Value / 60)
                {
                    var eligible = Rules.Where(r => r.Id != rule.Id && r.Interval > 0 && Timers[r.Id] > 0 && EffectCatalog.Get(r.Id).Trigger is "Hit" or "CriticalHit" or "Periodic").ToArray();
                    if (eligible.Length > 0 && Timers.TryStart(rule.Id, rule.Interval))
                    { var chosen = eligible[Main.rand.Next(eligible.Length)]; Timers.Restore(EffectCatalog.Get(chosen.Id).Key, Math.Max(1, Timers[chosen.Id] / 2)); }
                }
                if (rule.Kind == PassiveKind.CompanionSupport && Timers.TryStart(rule.Id, rule.Interval))
                { CatalogUtility.Heal(Player, (int)rule.Value); CounterTicks = Math.Max(CounterTicks, 60); }
                if (rule.Kind == PassiveKind.FortuneProc && CombatTicks > 0 && Timers.TryStart(rule.Id, rule.Interval))
                { Player.AddBuff(Main.rand.NextBool() ? BuffID.Lucky : BuffID.Wrath, 120); }
                if (rule.Kind == PassiveKind.FlameTrail && Math.Abs(Player.velocity.X) > 3 && Timers.TryStart(rule.Id, rule.Interval))
                {
                    NPC target = CatalogUtility.Target(this); if (target != null) CatalogCombat.Fire(Player, rule, target, origin: Player.Bottom);
                }
                if (rule.Kind == PassiveKind.SeasonAura && Timers.TryStart(rule.Id, rule.Interval))
                {
                    int season = (int)(Main.GameUpdateCount / 900 % 4);
                    if (season == 0) CatalogUtility.Heal(Player, 5);
                    foreach (NPC npc in Main.ActiveNPCs)
                        if (npc.CanBeChasedBy() && Player.DistanceSQ(npc.Center) < 450 * 450)
                            npc.AddBuff(season == 1 ? BuffID.OnFire : season == 2 ? BuffID.Ichor : BuffID.Frostburn, 180);
                }
            }
        if (Ward > 0 && --WardLife <= 0) Ward = 0;
        if (Has(PassiveKind.Glide) && Player.controlJump && Player.velocity.Y > 2) Player.velocity.Y = 2;
        if (Has(PassiveKind.VerticalFlight) && Player.controlJump && Player.wingTime > 0 && Player.velocity.Y < 0) Player.velocity.Y *= 1.025f;
        if (Has(PassiveKind.SharedBuffs) && BondPartner >= 0 && BondPartner < Main.maxPlayers && Main.netMode != NetmodeID.MultiplayerClient && Main.GameUpdateCount - lastBondShare >= 180)
        {
            lastBondShare = Main.GameUpdateCount; Player partner = Main.player[BondPartner];
            if (partner.active && !partner.dead && partner.GetModPlayer<ExpandedRelicPlayer>().BondPartner == Player.whoAmI && partner.GetModPlayer<ExpandedRelicPlayer>().Has(PassiveKind.ConsentBond) && Player.DistanceSQ(partner.Center) < 1200 * 1200)
                for (int i = 0; i < Player.buffType.Length; i++)
                {
                    int buff = Player.buffType[i];
                    if (buff <= 0 || buff >= BuffID.Count || Main.debuff[buff] || Main.buffNoTimeDisplay[buff] || Main.vanityPet[buff] || Main.lightPet[buff] || Player.buffTime[i] < 60) continue;
                    if (!partner.HasBuff(buff)) { partner.AddBuff(buff, Math.Min(600, Player.buffTime[i] / 2), quiet: false); break; }
                }
        }
    }
    internal void AdvancedHit(NPC target, NPC.HitInfo hit, int damageDone)
    {
        foreach (var rule in Rules)
        {
            if (!Relics.Enabled(rule.Id)) continue;
            if (rule.Kind == PassiveKind.LightningStack)
            {
                electricMarks.TryGetValue(target.whoAmI, out int stacks);
                if (++stacks >= rule.Interval) { stacks = 0; CatalogCombat.Fire(Player, rule, target, 2); }
                electricMarks[target.whoAmI] = stacks;
            }
            if (rule.Kind is PassiveKind.ChainLightning or PassiveKind.ChainBlast && Timers.TryStart(rule.Id, rule.Interval))
            {
                int count = 0;
                foreach (NPC other in Main.ActiveNPCs)
                    if (other.whoAmI != target.whoAmI && other.CanBeChasedBy() && other.DistanceSQ(target.Center) < 300 * 300)
                    { CatalogCombat.Fire(Player, rule, other, origin: target.Center); if (++count >= 3) break; }
            }
            if (rule.Kind == PassiveKind.WeaponAssimilation && Timers.TryStart(rule.Id, rule.Interval))
                foreach (Item weapon in weaponMemory) EchoWeapon(weapon, target, rule, .35f, Player.Center);
        }
    }
    internal void Arsenal(RelicRule rule, NPC target)
    {
        var vault = RelicWorkbenchSystem.Instance.For(Player);
        var slots = Enumerable.Range(0, Player.GetModPlayer<AuthorityPlayer>().CombatArsenalSlots).Where(i => vault.Selected[i] && !vault.Items[i].IsAir).ToArray();
        if (slots.Length == 0) return;
        int chosen = slots[arsenalIndex++ % slots.Length]; Item weapon = vault.Items[chosen];
        if (vault.ArsenalMode == 1 && Player.itemAnimation == 0 || vault.ArsenalMode == 2 && weapon.DamageType.CountsAsClass(DamageClass.Melee) == false || vault.ArsenalMode == 3 && !weapon.DamageType.CountsAsClass(DamageClass.Ranged) || vault.ArsenalMode == 4 && !weapon.DamageType.CountsAsClass(DamageClass.Magic)) return;
        Vector2 origin = Player.Center + new Vector2(90, 0).RotatedBy(Main.GameUpdateCount * .025 + chosen);
        EchoWeapon(weapon, target, rule, .5f, origin);
    }
    internal void EchoHeld(RelicRule rule, NPC target, Vector2 origin, float scale = .3f)
    { if (Player.HeldItem.damage > 0 && !Player.HeldItem.consumable) EchoWeapon(Player.HeldItem, target, rule, scale, origin); }
    private void EchoWeapon(Item weapon, NPC target, RelicRule rule, float scale, Vector2 origin)
    {
        if (!OwnerReady || target == null || Player.ownedProjectileCounts[ModContent.ProjectileType<Content.Projectiles.RelicBolt>()] >= 48) return;
        if (weapon.mana > 0 && !Player.CheckMana(weapon, -1, true)) return;
        float speed = Math.Max(8, weapon.shootSpeed); int damage = Math.Max(1, (int)(Player.GetWeaponDamage(weapon) * scale));
        if (weapon.useAmmo > 0)
        {
            if (!Player.PickAmmo(weapon, out _, out speed, out int ammoDamage, out _, out _)) return;
            damage = Math.Max(1, (int)(ammoDamage * scale));
        }
        int count = 0; foreach (Projectile projectile in Main.ActiveProjectiles) if (projectile.owner == Player.whoAmI && CatalogCombat.Generated(projectile)) count++;
        if (count >= 48) return;
        int type = weapon.shoot;
        bool compatible = type > 0 && type < ProjectileLoader.ProjectileCount && ContentSamples.ProjectilesByType.TryGetValue(type, out Projectile sample) && sample.friendly && !sample.minion && !sample.sentry && !weapon.channel && !sample.netImportant && sample.aiStyle != ProjAIStyleID.Spear;
        if (!compatible) type = ModContent.ProjectileType<Content.Projectiles.RelicBolt>();
        int index = Projectile.NewProjectile(Player.GetSource_ItemUse(weapon, "MythicRelicEcho"), origin,
            (target.Center - origin).SafeNormalize(Vector2.UnitX) * Math.Clamp(speed, 6, 24), type, damage, weapon.knockBack * .5f, Player.whoAmI,
            compatible ? 0 : (int)rule.Id, compatible ? 0 : target.whoAmI);
        if (index >= 0 && index < Main.maxProjectiles) { Main.projectile[index].DamageType = weapon.DamageType; Main.projectile[index].netUpdate = true; }
    }
    internal void AdvancedModifyHurt(ref Player.HurtModifiers modifiers)
    {
        pendingWard = 0; pendingWardFull = false;
        if (Has(PassiveKind.ElementResistance) && Player.buffType.Any(b => ElementalDebuffs.Contains(b))) modifiers.FinalDamage *= 1 - Value(PassiveKind.ElementResistance);
        if (Has(PassiveKind.HeavyGuard)) modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) =>
        { if (info.Damage >= Player.statLifeMax2 / 4) info.Damage = Math.Max(1, (int)(info.Damage * (1 - Value(PassiveKind.HeavyGuard)))); };
        if (OwnerReady && Ward > 0 && !modifiers.PvP) modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) =>
        { pendingWardFull = info.Dodgeable && Ward >= info.Damage; pendingWard = Math.Min(Ward, pendingWardFull ? info.Damage : Math.Max(0, info.Damage - 1)); if (!pendingWardFull) info.Damage -= pendingWard; };
    }
    internal bool HasFullWard => pendingWardFull && pendingWard > 0;
    internal bool WardDodge(Player.HurtInfo info)
    {
        if (pendingWard <= 0 || !pendingWardFull || !info.Dodgeable) return false;
        CommitWard(); Immunity(20); return true;
    }
    internal void CommitWard()
    {
        if (pendingWard <= 0) return;
        Ward = Math.Max(0, Ward - pendingWard); pendingWard = 0;
        if (Ward == 0 && Relics.Enabled(EffectId.IshtarAmulet_BarrierPool))
        {
            NPC target = CatalogUtility.Target(this);
            if (target != null) CatalogCombat.Fire(Player, RelicRuntimeCatalog.ByEffect[EffectId.IshtarAmulet_ReactiveShot], target, 5);
        }
    }
}
