using System;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

internal static class CatalogStats
{
    public static void Apply(Player player, ExpandedRelicPlayer state)
    {
        foreach (var rule in state.Rules)
        {
            if (!state.Relics.Enabled(rule.Id)) continue;
            float value = rule.Value;
            switch (rule.Kind)
            {
                case PassiveKind.MoveSpeed: player.moveSpeed += value; break;
                case PassiveKind.MeleeDamage: player.GetDamage(DamageClass.Melee) += value; break;
                case PassiveKind.MeleeSpeed: player.GetAttackSpeed(DamageClass.Melee) += value; break;
                case PassiveKind.RangedDamage: player.GetDamage(DamageClass.Ranged) += value; break;
                case PassiveKind.SummonDamage: player.GetDamage(DamageClass.Summon) += value; break;
                case PassiveKind.Crit: player.GetCritChance(DamageClass.Generic) += value; break;
                case PassiveKind.ArmorPenetration: player.GetArmorPenetration(DamageClass.Generic) += value; break;
                case PassiveKind.KnockbackImmunity: player.noKnockback = true; break;
                case PassiveKind.FallImmunity: player.noFallDmg = true; break;
                case PassiveKind.WallSlide: player.spikedBoots = Math.Max(player.spikedBoots, 2); break;
                case PassiveKind.ExtraJumps:
                    player.GetJumpState(ExtraJump.CloudInABottle).Enable();
                    if (value >= 2) player.GetJumpState(ExtraJump.BlizzardInABottle).Enable();
                    break;
                case PassiveKind.JumpBoost: player.jumpSpeedBoost += value * 5; break;
                case PassiveKind.MiningSpeed: player.pickSpeed *= 1 - Math.Clamp(value, 0, .6f); break;
                case PassiveKind.Reach: player.blockRange += (int)value; break;
                case PassiveKind.FishingPower: player.fishingSkill += (int)value; break;
                case PassiveKind.ManaRegen: player.manaRegenBonus += (int)value; break;
                case PassiveKind.LifeRegen: player.lifeRegen += (int)value; break;
                case PassiveKind.Minions: player.maxMinions += (int)value; break;
                case PassiveKind.Sentries: player.maxTurrets += (int)value; break;
                case PassiveKind.Discount: player.discountAvailable = true; break;
                case PassiveKind.NightVision: player.nightVision = true; break;
                case PassiveKind.CreatureSight: player.detectCreature = true; player.accThirdEye = true; break;
                case PassiveKind.TreasureSight: player.findTreasure = true; player.accOreFinder = true; break;
                case PassiveKind.TrapSight: player.dangerSense = true; break;
                case PassiveKind.LavaImmunity: player.lavaImmune = true; player.fireWalk = true; break;
                case PassiveKind.FireImmunity:
                    player.buffImmune[BuffID.OnFire] = true; player.buffImmune[BuffID.Burning] = true; break;
                case PassiveKind.Information:
                    player.accWatch = 3; player.accCompass = 1; player.accDepthMeter = 1; player.accFishFinder = true;
                    player.accWeatherRadio = true; player.accThirdEye = true; player.accCalendar = true;
                    player.accJarOfSouls = true; player.accStopwatch = true; player.accOreFinder = true; player.accDreamCatcher = true;
                    break;
                case PassiveKind.Wings: SetWings(player, state, (int)value); break;
                case PassiveKind.InfiniteWings:
                    SetWings(player, state, 180); player.wingTime = player.wingTimeMax; break;
                case PassiveKind.NightPower: if (!Main.dayTime) player.GetDamage(DamageClass.Generic) += value; break;
                case PassiveKind.RainPower: if (Main.raining) player.GetDamage(DamageClass.Magic) += value; break;
                case PassiveKind.LowLifeFrenzy:
                    float missing = 1 - Math.Clamp((float)player.statLife / Math.Max(1, player.statLifeMax2), 0, 1);
                    player.GetDamage(DamageClass.Melee) += missing * value; player.GetAttackSpeed(DamageClass.Melee) += missing * value * .5f;
                    break;
                case PassiveKind.CrowdPower:
                    player.GetDamage(DamageClass.Melee) += state.EnemyCount * value; break;
                case PassiveKind.KillPower: if (state.KillPowerTicks > 0) player.GetDamage(DamageClass.Generic) += value; break;
                case PassiveKind.HealingPower: if (state.HealingPowerTicks > 0) player.GetDamage(DamageClass.Magic) += value; break;
                case PassiveKind.ComboPower: player.GetDamage(DamageClass.Melee) += Math.Min(state.Combo, 10) * value / 10; break;
                case PassiveKind.RestRegeneration: if (state.CombatTicks == 0) player.lifeRegen += (int)value; break;
                case PassiveKind.StillStealth:
                    if (state.CombatTicks == 0) { player.invis = true; player.aggro -= 400; } break;
                case PassiveKind.CombatFlame: player.GetDamage(DamageClass.Generic) += state.CombatTicks > 0 ? value : 0; break;
                case PassiveKind.PandoraPower: player.GetDamage(DamageClass.Generic) += value; player.statDefense -= 10; break;
                case PassiveKind.Seasons:
                    int season = (int)(Main.GameUpdateCount / 900 % 4);
                    if (season == 0) player.lifeRegen += 4;
                    if (season == 1) player.GetDamage(DamageClass.Generic) += .12f;
                    if (season == 2) player.GetArmorPenetration(DamageClass.Generic) += 8;
                    if (season == 3) player.statDefense += 8;
                    break;
                case PassiveKind.SeasonSpirits:
                    if (Main.GameUpdateCount / 600 % 2 == 0) player.lifeRegen += 4;
                    else player.GetDamage(DamageClass.Magic) += .1f;
                    break;
                case PassiveKind.ArmorEcho:
                    int armor = player.armor[0].defense + player.armor[1].defense + player.armor[2].defense;
                    player.statDefense += (int)(Math.Max(0, armor) * value); break;
                case PassiveKind.WeaponEcho:
                    if (player.HeldItem.damage > 0) player.GetDamage(player.HeldItem.DamageType) += value; break;
                case PassiveKind.PrefixPower:
                    if (player.HeldItem.prefix > 0 && player.HeldItem.damage > 0) player.GetDamage(player.HeldItem.DamageType) += value; break;
                case PassiveKind.Morph:
                    player.noFallDmg = true;
                    if (state.MorphType == NPCID.BlueSlime) player.jumpSpeedBoost += 2;
                    else if (state.MorphType == NPCID.CaveBat) SetWings(player, state, 90);
                    else player.moveSpeed += .1f;
                    if (Terraria.ID.ContentSamples.NpcsByNetId.TryGetValue(state.MorphType, out NPC form))
                    { if (form.noGravity) SetWings(player, state, 90); if (form.lavaImmune) { player.lavaImmune = true; player.fireWalk = true; } player.statDefense += Math.Min(8, form.defense / 5); }
                    break;
                case PassiveKind.Amplification:
                    // A single contribution based on current equipment; never feeds back into another amplification pass.
                    player.GetDamage(DamageClass.Generic) += value; player.GetAttackSpeed(DamageClass.Generic) += value;
                    player.moveSpeed += value; player.statLifeMax2 += (int)(player.statLifeMax * value);
                    player.statManaMax2 += (int)(player.statManaMax * value); break;
            }
        }
    }
    public static void Movement(Player player, ExpandedRelicPlayer state)
    {
        float air = state.Value(PassiveKind.AirSpeed);
        if (player.velocity.Y != 0) { player.maxRunSpeed *= 1 + air; player.accRunSpeed *= 1 + air; }
        if (player.wet && !player.lavaWet)
        {
            float water = state.Value(PassiveKind.WaterMove);
            if (water > 0) { player.ignoreWater = true; player.accFlipper = true; player.maxRunSpeed *= 1 + water; player.accRunSpeed *= 1 + water; }
        }
    }
    private static void SetWings(Player player, ExpandedRelicPlayer state, int ticks)
    {
        if (player.wingsLogic == 0) { player.wingsLogic = 1; if (state.Relics.ShowVisuals) player.wings = 1; }
        player.wingTimeMax = Math.Max(player.wingTimeMax, ticks); player.noFallDmg = true;
    }
}
