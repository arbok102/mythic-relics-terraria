using System;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

internal static class PassiveStats
{
    public static void Apply(Player player, RelicPlayer relics)
    {
        if (relics.Enabled(EffectId.GiantLife)) player.statLifeMax2 += 40;
        if (relics.Enabled(EffectId.GiantDefense)) player.statDefense += 6;
        if (relics.Enabled(EffectId.GiantKnockback)) player.noKnockback = true;
        if (relics.Enabled(EffectId.HermesMovement)) player.moveSpeed += 0.1f;
        if (relics.Enabled(EffectId.HermesTerrain)) player.autoJump = true;
        if (relics.Enabled(EffectId.NjordBreathing)) player.gills = true;
        if (relics.Enabled(EffectId.NjordSwimming)) player.accFlipper = true;
        if (relics.Enabled(EffectId.NjordLiquidMovement)) player.ignoreWater = true;
        if (relics.Enabled(EffectId.NjordRegeneration) && player.wet && !player.lavaWet && !player.honeyWet)
            player.lifeRegen += 2;
        if (relics.Enabled(EffectId.MerlinMana)) player.statManaMax2 += 60;
        if (relics.Enabled(EffectId.MerlinDamage)) player.GetDamage(DamageClass.Magic) += 0.12f;
        if (relics.Enabled(EffectId.MerlinEconomy)) player.manaCost -= 0.15f;
        if (relics.Enabled(EffectId.HerculesDefense)) player.statDefense += 15;
        if (relics.Enabled(EffectId.HerculesKnockback)) player.noKnockback = true;
        if (relics.Enabled(EffectId.BaldurDefense)) player.statDefense += 12;
    }
    public static void ApplyMovement(Player player, RelicPlayer relics)
    {
        if (relics.Enabled(EffectId.HermesRunning)) player.accRunSpeed = Math.Max(player.accRunSpeed, 6f);
        if (relics.Enabled(EffectId.HermesAcceleration)) player.runAcceleration *= 1.2f;
        if (relics.Enabled(EffectId.NjordLiquidMovement) && player.wet && !player.lavaWet && !player.honeyWet)
        {
            player.maxRunSpeed *= 1.3f;
            player.accRunSpeed *= 1.3f;
        }
    }
}
