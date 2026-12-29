using System;
using System.Collections.Generic;
using System.Linq;

namespace MythicRelicsTerraria.Core;

public enum RelicHabitat { Surface, Cavern, Desert, Snow, Jungle, Ocean, Underworld, Dungeon, Hallow, Evil, Space }
public sealed record RelicDiscovery(RelicId Id,int Tier,RelicHabitat Habitat,int CraftCost,int SalvageYield);

public static class RelicAcquisition
{
    public static readonly IReadOnlyDictionary<RelicId,RelicDiscovery> All=RelicRuntimeCatalog.All
        .Where(row=>!FusionCatalog.IsFusion(row.Id)&&row.Id!=RelicId.DivineSpark)
        .ToDictionary(row=>row.Id,row=>new RelicDiscovery(row.Id,row.Tier,Habitat(row.Id),6+row.Tier*10,Math.Max(1,(6+row.Tier*10)/4)));
    public static int CraftCost(RelicId id)=>id==RelicId.DivineSpark?8:All.TryGetValue(id,out var entry)?entry.CraftCost:0;
    public static int SalvageYield(RelicId id)=>id==RelicId.DivineSpark?1:All.TryGetValue(id,out var entry)?entry.SalvageYield:
        FusionCatalog.ById.TryGetValue(id,out var fusion)?Math.Max(1,fusion.Components.Sum(component=>CraftCost(component))/4):0;
    public static RelicId[] Pool(RelicHabitat habitat,int tier)=>All.Values.Where(entry=>entry.Habitat==habitat&&entry.Tier<=tier).Select(entry=>entry.Id).ToArray();
    private static RelicHabitat Habitat(RelicId id)
    {
        string name=id.ToString();
        if(new[]{"Njord","Poseidon","Maui","Tlaloc","Sobek","Kanaloa","Leviathan","Triton"}.Any(name.Contains))return RelicHabitat.Ocean;
        if(new[]{"Sekhmet","Sphinx","Anubis","Horus","RaEye","Isis","Thoth","Shamash","Khepri","Osiris","Atum","Seshat"}.Any(name.Contains))return RelicHabitat.Desert;
        if(new[]{"Fenrir","Odin","Thor","Gjallarhorn","Baldur","Jormungandr","Loki"}.Any(name.Contains))return RelicHabitat.Snow;
        if(new[]{"Demeter","Brigid","Freya","Nuwa","Inari","Lono","Kane","Persephone","Amaltheia"}.Any(name.Contains))return RelicHabitat.Jungle;
        if(new[]{"Hades","Cerberus","Pele","Shiva","Prometheus","Tartarus"}.Any(name.Contains))return RelicHabitat.Underworld;
        if(new[]{"Nyx","Morrigan","Ereshkigal","Death","Hecate","Thanatos","Tezcatlipoca"}.Any(name.Contains))return RelicHabitat.Evil;
        if(new[]{"Icarus","Zeus","Heimdall","Chang","Raijin","Apollo","HouYi"}.Any(name.Contains))return RelicHabitat.Space;
        if(new[]{"Merlin","Solomon","Ouroboros","Chronos","Diachronic","Kairos","Moirai","Ananta"}.Any(name.Contains))return RelicHabitat.Dungeon;
        if(new[]{"Amaterasu","Lakshmi","Ishtar","HolyGrail","Dioscuri"}.Any(name.Contains))return RelicHabitat.Hallow;
        if(new[]{"Brokk","Sindri","Hephaestus","Magnes","Ganesha","Tlaltecuhtli","Gilgamesh"}.Any(name.Contains))return RelicHabitat.Cavern;
        return RelicHabitat.Surface;
    }
}
