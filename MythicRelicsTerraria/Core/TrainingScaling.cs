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
    public static float? LegacyBase(EffectId effect)=>effect switch {
        EffectId.GiantLife=>40,EffectId.GiantDefense=>6,EffectId.HermesMovement=>.1f,EffectId.HermesRunning=>6,EffectId.HermesAcceleration=>.2f,
        EffectId.MerlinMana=>60,EffectId.MerlinDamage=>.12f,EffectId.MerlinEconomy=>.15f,EffectId.HerculesDefense=>15,EffectId.BaldurDefense=>12,_=>null};
    public static float LegacyValue(EffectId effect,RelicTrainingState state,int extra=0,string extraNode=null)
    {
        var profile=TrainingCatalog.All[EffectCatalog.Get(effect).Relic];var node=Node(profile,effect);
        return LegacyBase(effect).GetValueOrDefault()*(1+.5f*(float)(node==null?0:state.Growth(profile,node.Power,node.Id==extraNode?extra:0)));
    }
    public static bool Numeric(PassiveKind kind)=>kind is not (PassiveKind.NativeSlots or PassiveKind.InfiniteWings or PassiveKind.FallImmunity or
        PassiveKind.FireImmunity or PassiveKind.KnockbackImmunity or PassiveKind.Information or PassiveKind.CreatureSight or
        PassiveKind.TreasureSight or PassiveKind.TrapSight or PassiveKind.NightVision or PassiveKind.Morph or PassiveKind.ControlledReforge or
        PassiveKind.Inscription or PassiveKind.SharedStorage or PassiveKind.ConsentBond or PassiveKind.SparkEvolution or PassiveKind.WallSlide or
        PassiveKind.ArmorAssimilation or PassiveKind.WeaponAssimilation or PassiveKind.CapturedLegion or PassiveKind.AreaMining or PassiveKind.Glide);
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
        return rule with {Value=value};
    }
}
