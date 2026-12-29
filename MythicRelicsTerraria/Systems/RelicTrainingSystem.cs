using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicTrainingSystem : ModSystem
{
    private static readonly int[] received=new int[256];
    private static int outgoing;
    private static readonly ulong[] nextRequest=new ulong[256];
    public static string Status="";
    public static void Request(Item item,TrainingOperation operation,int node=0,RelicId? source=null)
    {
        if(!RelicTrainingItem.TryId(item,out var id))return;
        var packet=new RelicPacket(RelicMessage.Training,(byte)Main.myPlayer,Sequence:++outgoing,Identity:item.GetGlobalItem<RelicTrainingItem>().Identity,
            Target:(int)operation,Argument:node,Effect:(int)(source??id));
        if(Main.netMode==NetmodeID.SinglePlayer)Receive(packet,Main.myPlayer);else RelicNetwork.Send(packet);
    }
    public static void Receive(RelicPacket packet,int sender)
    {
        if(packet.Player>=Main.maxPlayers)return;Player player=Main.player[packet.Player];
        var owner=player.GetModPlayer<RelicTrainingPlayer>();
        if(Main.netMode==NetmodeID.MultiplayerClient)
        {
            if(packet.Kind!=RelicMessage.TrainingSync)return;
            try
            {
                using var stream=new MemoryStream(packet.Body);var tag=TagIO.FromStream(stream);
                if(Guid.TryParse(tag.GetString("identity"),out var identity))
                { Item item=owner.Find(identity);if(item!=null)item.GetGlobalItem<RelicTrainingItem>().LoadData(item,tag.GetCompound("item")); }
                owner.LoadData(tag.GetCompound("owner"));owner.TrainingReady=true;
                if(packet.Player==Main.myPlayer&&tag.GetBool("motion"))
                {player.velocity=new Microsoft.Xna.Framework.Vector2(tag.GetFloat("vx"),tag.GetFloat("vy"));player.immuneTime=Math.Max(player.immuneTime,tag.GetInt("immune"));player.immune=player.immuneTime>0;}
                if(packet.Player==Main.myPlayer){if(tag.GetString("status").Length>0)Status=tag.GetString("status");if(tag.GetString("status").StartsWith("open:",StringComparison.Ordinal)&&Enum.TryParse(tag.GetString("status")[5..],out RelicId capability))RelicInteractionSystem.Open(player,capability);}
            }
            catch(IOException){ }
            return;
        }
        if(packet.Kind!=RelicMessage.Training||sender!=packet.Player||!player.active||player.dead)return;
        if(Main.netMode==NetmodeID.Server&&(!player.GetModPlayer<RelicPlayer>().NetworkReady||Main.GameUpdateCount<nextRequest[sender]))return;
        if(Main.netMode==NetmodeID.Server&&packet.Sequence<=received[sender])return;
        received[sender]=packet.Sequence;nextRequest[sender]=Main.GameUpdateCount+6;
        Item target=owner.Find(packet.Identity);if(target==null||!RelicTrainingItem.TryId(target,out var targetId))return;
        RelicId source=(RelicId)packet.Effect;if(!FusionCatalog.Grants(targetId,source))return;
        var data=target.GetGlobalItem<RelicTrainingItem>();var state=data.StateFor(source);var profile=TrainingCatalog.All[source];
        string status="Unavailable";
        switch((TrainingOperation)packet.Target)
        {
            case TrainingOperation.Invest:case TrainingOperation.InvestAll:
                if(packet.Argument<profile.Nodes.Length&&state.Invest(profile,profile.Nodes[packet.Argument].Id,packet.Target==(int)TrainingOperation.InvestAll)>0)status="Success";
                break;
            case TrainingOperation.Reset:state.Reset();status="Success";break;
            case TrainingOperation.Automatic:
                if(packet.Argument<profile.Nodes.Length)
                { string key=profile.Nodes[packet.Argument].Id;if(!state.Automatic.Add(key))state.Automatic.Remove(key);state.Distribute(profile);status="Success"; }
                break;
            case TrainingOperation.ConvertExperience:
                double cost=RelicTrainingState.Threshold(Math.Min(100,state.Level+1))-state.Experience;
                if(profile.Nodes.Length>0&&state.Level<100&&cost>0&&owner.ExperiencePool+1e-6>=Math.Ceiling(cost))
                { owner.ExperiencePool-=Math.Ceiling(cost);state.Award(cost,profile);status="Success"; }break;
            case TrainingOperation.Select:owner.Selected=targetId;owner.SelectedSource=source;owner.SelectedAction=packet.Argument;status="Success";break;
            case TrainingOperation.Activate:status=RelicActivePowers.Activate(player,target,source,packet.Argument);break;
            case TrainingOperation.Research:
                var practice=owner.Practice.GetValueOrDefault(source);
                if(practice.Uses>=5&&practice.Xp>=10){owner.Knowledge.Add(source);status="Success";}else status="PracticeRequired";break;
        }
        Status=status;
        RelicTrainingLedger.Remember(target,true);
        if(Main.netMode==NetmodeID.Server)Sync(player,target,status,packet.Target==(int)TrainingOperation.Activate&&status=="Success");
    }
    public static void Sync(Player player,Item item,string status="",bool motion=false)
    {
        if(Main.netMode!=NetmodeID.Server||!RelicTrainingItem.TryId(item,out _))return;
        var data=new TagCompound();item.GetGlobalItem<RelicTrainingItem>().SaveData(item,data);
        var playerData=new TagCompound();player.GetModPlayer<RelicTrainingPlayer>().SaveData(playerData);
        var tag=new TagCompound{{"identity",item.GetGlobalItem<RelicTrainingItem>().Identity.ToString("D")},{"item",data},
            {"owner",playerData},{"status",status},{"motion",motion},{"vx",player.velocity.X},{"vy",player.velocity.Y},{"immune",player.immuneTime}};
        using var stream=new MemoryStream();TagIO.ToStream(tag,stream);if(stream.Length>48000)return;
        RelicNetwork.Send(new(RelicMessage.TrainingSync,(byte)player.whoAmI,Body:stream.ToArray()));
    }
    public static void ResetPlayer(int player){received[player]=0;nextRequest[player]=0;}
    public override void OnWorldLoad(){Array.Clear(nextRequest);Array.Clear(received);outgoing=0;}
}
