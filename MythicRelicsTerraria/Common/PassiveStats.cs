using System;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

internal static class PassiveStats
{
    private static float Scale(Player player,EffectId effect,float value)=>TrainingScaling.LegacyScale(effect,value,player.GetModPlayer<RelicTrainingPlayer>().GrowthFor(effect));
    public static void Apply(Player player, RelicPlayer relics)
    {
        if (relics.Enabled(EffectId.GiantLife)) player.statLifeMax2 += (int)Scale(player,EffectId.GiantLife,40);
        if (relics.Enabled(EffectId.GiantDefense)) player.statDefense += (int)Scale(player,EffectId.GiantDefense,6);
        if (relics.Enabled(EffectId.GiantKnockback)) player.noKnockback = true;
        if (relics.Enabled(EffectId.HermesMovement)) player.moveSpeed += Scale(player,EffectId.HermesMovement,.1f);
        if (relics.Enabled(EffectId.HermesTerrain)) player.autoJump = true;
        if (relics.Enabled(EffectId.NjordBreathing)) player.gills = true;
        if (relics.Enabled(EffectId.NjordSwimming)) player.accFlipper = true;
        if (relics.Enabled(EffectId.NjordLiquidMovement)) player.ignoreWater = true;
        if (relics.Enabled(EffectId.NjordRegeneration) && player.wet && !player.lavaWet && !player.honeyWet)
            player.lifeRegen += 2;
        if (relics.Enabled(EffectId.MerlinMana)) player.statManaMax2 += (int)Scale(player,EffectId.MerlinMana,60);
        if (relics.Enabled(EffectId.MerlinDamage)) player.GetDamage(DamageClass.Magic) += Scale(player,EffectId.MerlinDamage,.12f);
        if (relics.Enabled(EffectId.MerlinEconomy)) player.manaCost -= Scale(player,EffectId.MerlinEconomy,.15f);
        if (relics.Enabled(EffectId.HerculesDefense)) player.statDefense += (int)Scale(player,EffectId.HerculesDefense,15);
        if (relics.Enabled(EffectId.HerculesKnockback)) player.noKnockback = true;
        if (relics.Enabled(EffectId.BaldurDefense)) player.statDefense += (int)Scale(player,EffectId.BaldurDefense,12);
    }
    public static void ApplyMovement(Player player, RelicPlayer relics)
    {
        if (relics.Enabled(EffectId.HermesRunning)) player.accRunSpeed = Math.Max(player.accRunSpeed, Scale(player,EffectId.HermesRunning,6f));
        if (relics.Enabled(EffectId.HermesAcceleration)) player.runAcceleration *= 1+Scale(player,EffectId.HermesAcceleration,.2f);
        if (relics.Enabled(EffectId.NjordLiquidMovement) && player.wet && !player.lavaWet && !player.honeyWet)
        {
            player.maxRunSpeed *= 1.3f;
            player.accRunSpeed *= 1.3f;
        }
    }
}
