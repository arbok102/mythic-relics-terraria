using System;
using System.Collections.Generic;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

// A server's accepted item state survives owner inventory echoes, transfers and reconnects.
public sealed class RelicTrainingLedger : ModSystem
{
    private readonly Dictionary<Guid,TagCompound> items=new();
    private readonly Dictionary<Guid,(RelicTrainingItem Data,ulong Tick)> live=new();
    private readonly Dictionary<Guid,TagCompound> players=new();
    public static void Reconcile(Item item,bool network=false)
    {
        if(Main.netMode!=NetmodeID.Server||!RelicTrainingItem.TryId(item,out _))return;
        var data=item.GetGlobalItem<RelicTrainingItem>();var ledger=ModContent.GetInstance<RelicTrainingLedger>();
        bool known=ledger.live.TryGetValue(data.Identity,out var accepted);
        if(ledger.items.TryGetValue(data.Identity,out var saved)&&(!known||network||!ReferenceEquals(accepted.Data,data)))
        {
            data.LoadData(item,saved);
            int elapsed=known?(int)Math.Min(36000,Main.GameUpdateCount-accepted.Tick):0;
            foreach(string key in data.Cooldowns.Keys.ToArray())data.Cooldowns[key]=Math.Max(0,data.Cooldowns[key]-elapsed);
        }
        if(!known&&!ledger.items.ContainsKey(data.Identity))
        {
            foreach(var pair in data.ComponentIdentities)
                if(ledger.items.TryGetValue(pair.Value,out var component)&&component.GetString("root")==pair.Key.ToString())
                {
                    data.Components[pair.Key]=RelicTrainingItem.LoadState(component.GetCompound("training"),Core.TrainingCatalog.All[pair.Key]);
                    var liveComponent=ledger.live.GetValueOrDefault(pair.Value);
                    int elapsed=liveComponent.Data==null?0:(int)Math.Min(36000,Main.GameUpdateCount-liveComponent.Tick);
                    foreach(var cooldown in component.GetList<TagCompound>("cooldowns"))
                    {string key=cooldown.GetString("id");data.Cooldowns[key]=Math.Max(data.Cooldowns.GetValueOrDefault(key),Math.Max(0,cooldown.GetInt("ticks")-elapsed));}
                }
        }
        ledger.live[data.Identity]=(data,known?accepted.Tick:Main.GameUpdateCount);
        if(!ledger.items.ContainsKey(data.Identity))Remember(item,true);
    }
    public static void Remember(Item item,bool force=false)
    {
        if(Main.netMode!=NetmodeID.Server||!RelicTrainingItem.TryId(item,out _))return;
        var data=item.GetGlobalItem<RelicTrainingItem>();var ledger=ModContent.GetInstance<RelicTrainingLedger>();
        if(!force&&ledger.live.TryGetValue(data.Identity,out var prior)&&ReferenceEquals(prior.Data,data)&&Main.GameUpdateCount-prior.Tick<120)return;
        ledger.items[data.Identity]=data.Snapshot();ledger.live[data.Identity]=(data,Main.GameUpdateCount);
    }
    public static void Bind(Player player)
    {
        var ledger=ModContent.GetInstance<RelicTrainingLedger>();
        if(ledger.players.TryGetValue(player.GetModPlayer<RelicPlayer>().Identity,out var tag))player.GetModPlayer<RelicTrainingPlayer>().LoadData(tag);
    }
    public override void OnWorldLoad(){items.Clear();live.Clear();players.Clear();}
    public override void OnWorldUnload()=>OnWorldLoad();
    public override void SaveWorldData(TagCompound tag)
    {
        foreach(var player in Main.ActivePlayers)if(player.GetModPlayer<RelicPlayer>().NetworkReady)Capture(player);
        foreach(var pair in live)items[pair.Key]=pair.Value.Data.Snapshot();
        tag["items"]=items.Select(pair=>new TagCompound{{"id",pair.Key.ToString()},{"state",pair.Value}}).ToList();
        tag["players"]=players.Select(pair=>new TagCompound{{"id",pair.Key.ToString()},{"state",pair.Value}}).ToList();
    }
    public static void Capture(Player player)
    {var tag=new TagCompound();player.GetModPlayer<RelicTrainingPlayer>().SaveData(tag);ModContent.GetInstance<RelicTrainingLedger>().players[player.GetModPlayer<RelicPlayer>().Identity]=tag;}
    public override void LoadWorldData(TagCompound tag)
    {
        OnWorldLoad();
        foreach(var entry in tag.GetList<TagCompound>("items").Take(16384))if(Guid.TryParse(entry.GetString("id"),out var id)&&id!=Guid.Empty)items[id]=entry.GetCompound("state");
        foreach(var entry in tag.GetList<TagCompound>("players").Take(4096))if(Guid.TryParse(entry.GetString("id"),out var id)&&id!=Guid.Empty)players[id]=entry.GetCompound("state");
    }
}
