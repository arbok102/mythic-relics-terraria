using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Content;

public sealed class RelicTrainingItem : GlobalItem
{
    public override bool InstancePerEntity=>true;
    public Guid Identity=Guid.NewGuid();
    public RelicId Root;
    public RelicTrainingState Training=new();
    public Dictionary<RelicId,RelicTrainingState> Components=new();
    public Dictionary<RelicId,Guid> ComponentIdentities=new();
    public Dictionary<string,int> Cooldowns=new(StringComparer.Ordinal);
    private ulong windowStart;
    private double windowAward;
    public static bool TryId(Item item,out RelicId id)
    { id=default;if(item?.ModItem is not RelicAccessory||!Enum.TryParse(item.ModItem.Name,out id))return false;item.GetGlobalItem<RelicTrainingItem>().Root=id;return true; }
    public override GlobalItem Clone(Item from,Item to)
    {
        var copy=(RelicTrainingItem)base.Clone(from,to);
        if(TryId(from,out var id))copy.Training=Training.Copy(TrainingCatalog.All[id]);
        copy.Components=Components.ToDictionary(pair=>pair.Key,pair=>pair.Value.Copy(TrainingCatalog.All[pair.Key]));
        copy.ComponentIdentities=new(ComponentIdentities);copy.Cooldowns=new(Cooldowns,StringComparer.Ordinal);return copy;
    }
    public RelicTrainingState StateFor(RelicId source)
    {if(source==Root)return Training;if(!Components.TryGetValue(source,out var state))Components[source]=state=new();return state;}
    public double Award(Item item,double amount)
    {
        if(!TryId(item,out var id)||!double.IsFinite(amount)||amount<=0)return 0;
        if(Main.GameUpdateCount-windowStart>=300){windowStart=Main.GameUpdateCount;windowAward=0;}
        amount=Math.Min(Math.Max(0,250-windowAward),amount*TrainingCatalog.All[id].Rate*Efficiency(TrainingCatalog.All[id],Training));
        double granted=Training.Award(amount,TrainingCatalog.All[id]);windowAward+=amount;
        foreach(var pair in Components)pair.Value.Award(amount,TrainingCatalog.All[pair.Key]);
        return granted;
    }
    public static double Efficiency(TrainingProfile profile,RelicTrainingState state,int extra=0,string extraNode=null)=>
        1+.5*(profile.Nodes.Length==0?0:profile.Nodes.Average(node=>state.Growth(profile,node.Power,node.Id==extraNode?extra:0)));
    public void TickCooldowns()
    { foreach(string key in Cooldowns.Keys.ToArray())if(Cooldowns[key]<=1)Cooldowns.Remove(key);else Cooldowns[key]--; }
    public override void UpdateAccessory(Item item,Player player,bool hideVisual)
    { if(TryId(item,out _))player.GetModPlayer<RelicTrainingPlayer>().Register(item); }
    public override void SaveData(Item item,TagCompound tag)
    {
        if(!TryId(item,out _))return;
        foreach(var pair in Snapshot())tag[pair.Key]=pair.Value;
    }
    public TagCompound Snapshot()
    {
        var tag=new TagCompound();
        tag["root"]=Root.ToString();tag["componentIdentities"]=ComponentIdentities.Select(pair=>new TagCompound{{"id",pair.Key.ToString()},{"identity",pair.Value.ToString()}}).ToList();
        tag["version"]=1;tag["identity"]=Identity.ToString("D");tag["training"]=SaveState(Training);
        tag["components"]=Components.Select(pair=>new TagCompound{{"id",pair.Key.ToString()},{"state",SaveState(pair.Value)}}).ToList();
        tag["cooldowns"]=Cooldowns.Where(pair=>pair.Value>0).Take(64).Select(pair=>new TagCompound{{"id",pair.Key},{"ticks",Math.Clamp(pair.Value,0,36000)}}).ToList();
        return tag;
    }
    public override void LoadData(Item item,TagCompound tag)
    {
        if(!TryId(item,out var id))return;
        if(Guid.TryParse(tag.GetString("identity"),out var identity)&&identity!=Guid.Empty)Identity=identity;
        Training=LoadState(tag.GetCompound("training"),TrainingCatalog.All[id]);Components=new();ComponentIdentities=new();
        foreach(var entry in tag.GetList<TagCompound>("componentIdentities").Take(128))
            if(Enum.TryParse<RelicId>(entry.GetString("id"),out var source)&&Enum.IsDefined(source)&&FusionCatalog.Grants(id,source)&&Guid.TryParse(entry.GetString("identity"),out var componentId)&&componentId!=Guid.Empty)ComponentIdentities[source]=componentId;
        Cooldowns=new(StringComparer.Ordinal);
        foreach(var entry in tag.GetList<TagCompound>("components").Take(128))
            if(Enum.TryParse<RelicId>(entry.GetString("id"),out var source)&&Enum.IsDefined(source)&&FusionCatalog.Grants(id,source))Components[source]=LoadState(entry.GetCompound("state"),TrainingCatalog.All[source]);
        foreach(var entry in tag.GetList<TagCompound>("cooldowns").Take(64))
        { string key=entry.GetString("id");if(key.Length<=96)Cooldowns[key]=Math.Clamp(entry.GetInt("ticks"),0,36000); }
    }
    public static TagCompound SaveState(RelicTrainingState state)=>new()
    {
        ["xp"]=state.Experience,["points"]=state.Points.Select(pair=>new TagCompound{{"id",pair.Key},{"value",pair.Value}}).ToList(),
        ["automatic"]=state.Automatic.Take(32).ToList()
    };
    public static RelicTrainingState LoadState(TagCompound tag,TrainingProfile profile)
    {
        var result=new RelicTrainingState();
        result.Restore(tag.GetDouble("xp"),tag.GetList<TagCompound>("points").Take(32).Select(entry=>new KeyValuePair<string,int>(entry.GetString("id"),entry.GetInt("value"))),profile);
        result.Automatic.UnionWith(tag.GetList<string>("automatic").Where(id=>profile.Nodes.Any(node=>node.Id==id)).Take(32));return result;
    }
    public override void NetSend(Item item,BinaryWriter writer)
    {
        if(!TryId(item,out _))return;
        var tag=new TagCompound();SaveData(item,tag);using var stream=new MemoryStream();TagIO.ToStream(tag,stream);
        if(stream.Length>48000)throw new InvalidDataException("Relic training data exceeds supported size");
        writer.Write((ushort)stream.Length);writer.Write(stream.ToArray());
    }
    public override void NetReceive(Item item,BinaryReader reader)
    {
        if(!TryId(item,out _))return;
        int length=reader.ReadUInt16();if(length>48000)throw new InvalidDataException("Oversized relic training data");
        byte[] bytes=reader.ReadBytes(length);if(bytes.Length!=length)throw new EndOfStreamException();
        using var stream=new MemoryStream(bytes);LoadData(item,TagIO.FromStream(stream));RelicTrainingLedger.Reconcile(item,true);
    }
    public override void ModifyTooltips(Item item,List<TooltipLine> tooltips)
    {
        if(!TryId(item,out var id)||id==RelicId.DivineSpark)return;
        tooltips.Add(new TooltipLine(Mod,"RelicTraining",Terraria.Localization.Language.GetTextValue("Mods.MythicRelicsTerraria.UI.Training.Level",Training.Level,Training.Available)));
    }
}
