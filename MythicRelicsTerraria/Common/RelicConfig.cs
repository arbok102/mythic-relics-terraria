using System.Collections.Generic;
using System.ComponentModel;
using MythicRelicsTerraria.Core;
using Terraria.ModLoader.Config;

namespace MythicRelicsTerraria.Common;

public sealed class RelicConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;
    // Preserve old config field names.
    [DefaultValue(true)] public bool GiantHeartEnabled = true;
    [DefaultValue(true)] public bool HermesEnabled = true;
    [DefaultValue(true)] public bool NjordEnabled = true;
    [DefaultValue(true)] public bool MerlinEnabled = true;
    [DefaultValue(true)] public bool HerculesEnabled = true;
    [DefaultValue(true)] public bool PhoenixEnabled = true;
    [DefaultValue(true)] public bool BaldurEnabled = true;
    [DefaultValue(true)] public bool CatalogRelicsEnabled = true;
    [DefaultValue(true)] public bool AuthoritiesEnabled = true;
    [DefaultValue(true)] public bool DivineSparkEnabled = true;
    public List<string> DisabledRelics = new();
    public List<string> DisabledEffects = new();

    public bool Allows(EffectDefinition effect) => AllowsRelic(effect.Relic) && (DisabledEffects == null || !DisabledEffects.Contains(effect.Key));
    public bool AllowsRelic(RelicId relic)
    {
        bool enabled = relic switch
        {
            RelicId.GiantHeart => GiantHeartEnabled,
            RelicId.HermesBoots => HermesEnabled,
            RelicId.NjordRing => NjordEnabled,
            RelicId.MerlinRobe => MerlinEnabled,
            RelicId.HerculesCuirass => HerculesEnabled,
            RelicId.PhoenixFeather => PhoenixEnabled,
            RelicId.BaldurShield => BaldurEnabled,
            _ => CatalogRelicsEnabled
        };
        return enabled && (!FusionCatalog.IsFusion(relic) || AuthoritiesEnabled) && (relic != RelicId.DivineSpark || DivineSparkEnabled) &&
            (DisabledRelics == null || !DisabledRelics.Contains(relic.ToString()));
    }
}
