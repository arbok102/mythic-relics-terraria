using System;
using System.Linq;

namespace MythicRelicsTerraria.Core;

// Terraria units and safety limits. The same evaluator drives combat and the journal preview.
public static class TrainingScaling
{
    public static TrainingNode Node(TrainingProfile profile, EffectId effect)
    {
        if(profile.Nodes.Length==0)return null;
        string kind=RelicRuntimeCatalog.ByEffect.TryGetValue(effect,out var rule)?rule.Kind.ToString():effect.ToString();
        return profile.Nodes.FirstOrDefault(node=>node.Power.Equals(kind,StringComparison.OrdinalIgnoreCase)) ??
            profile.Nodes[Math.Max(0,Array.IndexOf(EffectCatalog.ByRelic[profile.Id],effect))%profile.Nodes.Length];
    }
    public static bool Percent(PassiveKind kind)=>kind is PassiveKind.AirSpeed or PassiveKind.AllyWard or PassiveKind.AmmoEconomy or PassiveKind.Amplification or
        PassiveKind.ArmorEcho or PassiveKind.ArsenalEcho or PassiveKind.BarrierPool or PassiveKind.BindHit or PassiveKind.Block or PassiveKind.BuffDuration or
        PassiveKind.CoinValue or PassiveKind.CombatFlame or PassiveKind.ComboPower or PassiveKind.ConsumeEconomy or PassiveKind.CounterPower or PassiveKind.CraftEconomy or
        PassiveKind.CrowdPower or PassiveKind.DamageResistance or PassiveKind.DebuffResistance or PassiveKind.DiversityWard or PassiveKind.Dodge or PassiveKind.ElementResistance or
        PassiveKind.EmergencyWard or PassiveKind.Execute or PassiveKind.ExposeMark or PassiveKind.FishingBonus or PassiveKind.HealBoost or PassiveKind.HealingPower or
        PassiveKind.HeavyGuard or PassiveKind.HeavyTarget or PassiveKind.JumpBoost or PassiveKind.KillPower or PassiveKind.LowLifeFrenzy or PassiveKind.Luck or
        PassiveKind.MeleeDamage or PassiveKind.MeleeSize or PassiveKind.MeleeSpeed or PassiveKind.MiningSpeed or PassiveKind.MoveSpeed or PassiveKind.NightPower or
        PassiveKind.OreBonus or PassiveKind.OverhealReserve or PassiveKind.PandoraPower or PassiveKind.PrefixPower or PassiveKind.Pull or PassiveKind.RainPower or
        PassiveKind.RangedDamage or PassiveKind.Reflect or PassiveKind.ReforgeDiscount or PassiveKind.ResetChance or PassiveKind.ResourceLuck or PassiveKind.RestWard or
        PassiveKind.RuneBarrier or PassiveKind.SafeReturn or PassiveKind.SlowProjectiles or PassiveKind.StillStealth or PassiveKind.SummonDamage or PassiveKind.TemporalRate or
        PassiveKind.VerticalFlight or PassiveKind.WaterMove or PassiveKind.WeaponEcho or PassiveKind.Light;
    public static bool Percent(RelicRule rule)=>Percent(rule.Kind)||rule.Kind==PassiveKind.AuthoritySynergy&&rule.Value<1;
    public static bool LegacyPercent(EffectId effect)=>effect is EffectId.HermesMovement or EffectId.HermesAcceleration or EffectId.MerlinDamage or EffectId.MerlinEconomy;
    public static float Whole(float value,bool percent)=> (float)(Math.Floor((double)value*(percent?100:1)+.0001)/(percent?100:1));
    public static float LegacyScale(EffectId effect,float value,double growth)=>Whole(value*(1+.5f*(float)growth),LegacyPercent(effect));
    public static float? LegacyBase(EffectId effect)=>effect switch {
        EffectId.GiantLife=>40,EffectId.GiantDefense=>6,EffectId.HermesMovement=>.1f,EffectId.HermesRunning=>6,EffectId.HermesAcceleration=>.2f,
        EffectId.MerlinMana=>60,EffectId.MerlinDamage=>.12f,EffectId.MerlinEconomy=>.15f,EffectId.HerculesDefense=>15,EffectId.BaldurDefense=>12,_=>null};
    public static float LegacyValue(EffectId effect,RelicTrainingState state,int extra=0,string extraNode=null)
    {
        var profile=TrainingCatalog.All[EffectCatalog.Get(effect).Relic];var node=Node(profile,effect);
        return LegacyScale(effect,LegacyBase(effect).GetValueOrDefault(),node==null?0:state.Growth(profile,node.Power,node.Id==extraNode?extra:0));
    }
    public static bool Numeric(PassiveKind kind)=>kind is not (PassiveKind.NativeSlots or PassiveKind.InfiniteWings or PassiveKind.FallImmunity or
        PassiveKind.FireImmunity or PassiveKind.KnockbackImmunity or PassiveKind.Information or PassiveKind.CreatureSight or
        PassiveKind.TreasureSight or PassiveKind.TrapSight or PassiveKind.NightVision or PassiveKind.Morph or PassiveKind.ControlledReforge or
        PassiveKind.Inscription or PassiveKind.SharedStorage or PassiveKind.ConsentBond or PassiveKind.SparkEvolution or PassiveKind.WallSlide or
        PassiveKind.ArmorAssimilation or PassiveKind.WeaponAssimilation or PassiveKind.CapturedLegion or PassiveKind.AreaMining or PassiveKind.Glide or PassiveKind.Reflect or PassiveKind.SlowProjectiles);
    public static RelicRule Evaluate(RelicRule rule, RelicTrainingState state, int extra=0, string extraNode=null)
    {
        var profile=TrainingCatalog.All[rule.Relic];var node=Node(profile,rule.Id);
        if(node==null||rule.Value<=0||!Numeric(rule.Kind))return rule;
        double growth=state.Growth(profile,node.Power,extraNode==null||node.Id==extraNode?extra:0);
        // Native Terraria adapter: increases are expressed in the implemented effect's own units.
        double gain=rule.Kind switch {
            PassiveKind.Dodge or PassiveKind.Block or PassiveKind.ResetChance or PassiveKind.AmmoEconomy or PassiveKind.CraftEconomy or PassiveKind.ConsumeEconomy => (1-rule.Value)*.25,
            PassiveKind.ExtraJumps or PassiveKind.Minions or PassiveKind.Sentries => 1,
            PassiveKind.DamageResistance or PassiveKind.DebuffResistance or PassiveKind.ElementResistance => Math.Min(.15,.75-rule.Value),
            PassiveKind.MoveSpeed or PassiveKind.AirSpeed or PassiveKind.MeleeSpeed or PassiveKind.MiningSpeed or PassiveKind.WaterMove => rule.Value*.5,
            PassiveKind.Crit or PassiveKind.ArmorPenetration or PassiveKind.HealBoost or PassiveKind.HealingPower => rule.Value*.75,
            _ => rule.Value
        };
        float value=(float)(rule.Value+Math.Max(0,gain)*growth);
        if(rule.Kind is PassiveKind.ExtraJumps or PassiveKind.Minions or PassiveKind.Sentries)value=Math.Min(12,(int)value);
        return rule with {Value=Whole(value,Percent(rule))};
    }
}
