using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicCursorNetwork : ModSystem
{
    private sealed record Receipt(WorkbenchCommand Command,TagCompound Data);
    private readonly Dictionary<Guid,Receipt> recovery=new();
    private readonly Dictionary<(Guid Owner,Guid Request),Receipt> recent=new();
    private static WorkbenchCommand pending;
    private static bool locked,previousBlock;
    private static ulong retryAt;
    private static readonly HashSet<Guid> applied=new();
    public static bool Pending=>locked;
    private static RelicCursorNetwork Instance=>ModContent.GetInstance<RelicCursorNetwork>();
    public static bool IsMove(WorkbenchOperation operation)=>operation is WorkbenchOperation.CursorLeft or WorkbenchOperation.CursorRight or WorkbenchOperation.CursorBladeLeft or WorkbenchOperation.CursorBladeRight;
    public static bool PendingFor(Player player)=>Main.netMode==NetmodeID.Server?Instance.recovery.ContainsKey(player.GetModPlayer<RelicPlayer>().Identity):player.whoAmI==Main.myPlayer&&Pending;
    public static void Request(RelicWorkbench kind,int slot,bool one,bool blade=false)
    {
        if(Pending||Main.LocalPlayer.dead)return;
        Player player=Main.LocalPlayer;player.inventory[58]=Main.mouseItem;
        var vault=kind==RelicWorkbench.Hermes?RelicWorkbenchSystem.Instance.Shared:RelicWorkbenchSystem.Instance.For(player);
        Item cursor=Main.mouseItem;
        var operation=blade?(one?WorkbenchOperation.CursorBladeRight:WorkbenchOperation.CursorBladeLeft):(one?WorkbenchOperation.CursorRight:WorkbenchOperation.CursorLeft);
        var command=new WorkbenchCommand(kind,operation,vault.Revision,58,slot,0,cursor.type,cursor.prefix,cursor.stack,RelicWorkbenchSystem.Fingerprint(cursor),Guid.NewGuid());
        if(Main.netMode==NetmodeID.SinglePlayer)
        {
            string status=RelicWorkbenchSystem.Instance.Execute(player,command);Main.mouseItem=player.inventory[58];
            ModContent.GetInstance<UI.RelicWorkbenchUI>().Result(status);return;
        }
        if(!player.GetModPlayer<RelicPlayer>().NetworkReady)return;
        pending=command;previousBlock=Main.blockInput;locked=true;retryAt=Main.GameUpdateCount+180;
        // Cursor is the native inventory slot 58. Send the preceding inventory move first.
        for(int i=0;i<59;i++)NetMessage.SendData(MessageID.SyncEquipment,number:player.whoAmI,number2:i);
        RelicNetwork.Send(new(RelicMessage.Workbench,(byte)player.whoAmI,Command:command));
    }
    public static void Server(Player player,WorkbenchCommand command)
    {
        Guid owner=player.GetModPlayer<RelicPlayer>().Identity;var system=Instance;
        if(command.Operation==WorkbenchOperation.CursorAck)
        {
            if(system.recovery.TryGetValue(owner,out var receipt)&&receipt.Command.LivingIdentity==command.LivingIdentity)system.recovery.Remove(owner);
            return;
        }
        if(!IsMove(command.Operation)||command.LivingIdentity==Guid.Empty)return;
        if(!WorkbenchRules.Valid(command)||command.Workbench is not (RelicWorkbench.Hermes or RelicWorkbench.Arsenal))return;
        if(system.recent.TryGetValue((owner,command.LivingIdentity),out var previous))
        {if(previous.Command==command)RelicWorkbenchNetwork.SendTag(player,previous.Data);return;}
        if(system.recovery.ContainsKey(owner)){Resume(player);return;}
        string status=player.dead?"Denied":RelicWorkbenchSystem.Instance.Execute(player,command);
        var vault=command.Workbench==RelicWorkbench.Hermes?RelicWorkbenchSystem.Instance.Shared:RelicWorkbenchSystem.Instance.For(player);
        var data=new TagCompound{{"kind",(int)command.Workbench},{"status",status},{"vault",RelicWorkbenchSystem.SaveVault(vault)},
            {"cursorRequest",command.LivingIdentity.ToString()},{"cursor",ItemIO.Save(player.inventory[58])},
            {"inventory",Enumerable.Range(0,59).Select(i=>new TagCompound{{"slot",i},{"item",ItemIO.Save(player.inventory[i])}}).ToList()}};
        var result=new Receipt(command,data);system.recent[(owner,command.LivingIdentity)]=result;
        if(system.recent.Count>128)system.recent.Remove(system.recent.Keys.First());
        system.recovery[owner]=result;RelicWorkbenchNetwork.SendTag(player,data);
    }
    public static bool Accept(TagCompound tag)
    {
        if(!tag.ContainsKey("cursorRequest"))return true;
        if(!Guid.TryParse(tag.GetString("cursorRequest"),out var id))return false;
        if(applied.Contains(id)){Acknowledge((RelicWorkbench)tag.GetInt("kind"),id);return false;}
        return Pending&&pending.LivingIdentity==id||tag.GetBool("cursorRecovery");
    }
    public static bool FitsReceipt(Player player,RelicVault vault,Item cursor)
    {
        using var stream=new MemoryStream();
        TagIO.ToStream(new TagCompound{{"vault",RelicWorkbenchSystem.SaveVault(vault)},
            {"inventory",Enumerable.Range(0,59).Select(i=>ItemIO.Save(i==58?cursor:player.inventory[i])).ToList()}},stream);
        return stream.Length<1000000;
    }
    public static void Apply(TagCompound tag)
    {
        if(!tag.ContainsKey("cursorRequest"))return;
        Guid id=Guid.Parse(tag.GetString("cursorRequest"));Main.mouseItem=ItemIO.Load(tag.GetCompound("cursor"));Main.LocalPlayer.inventory[58]=Main.mouseItem;
        applied.Add(id);if(applied.Count>128)applied.Remove(applied.First());
        locked=false;Main.blockInput=previousBlock;
        Acknowledge((RelicWorkbench)tag.GetInt("kind"),id);
    }
    private static void Acknowledge(RelicWorkbench kind,Guid id)
    {
        var ack=new WorkbenchCommand(kind,WorkbenchOperation.CursorAck,0,-1,0,0,0,0,0,LivingIdentity:id);
        RelicNetwork.Send(new(RelicMessage.Workbench,(byte)Main.myPlayer,Command:ack));
    }
    public static void Resume(Player player)
    {
        if(!Instance.recovery.TryGetValue(player.GetModPlayer<RelicPlayer>().Identity,out var receipt))return;
        Restore(player,receipt.Data);receipt.Data["cursorRecovery"]=true;RelicWorkbenchNetwork.SendTag(player,receipt.Data);
    }
    private static void Restore(Player player,TagCompound data)
    {foreach(var entry in data.GetList<TagCompound>("inventory")){int slot=entry.GetInt("slot");if(slot>=0&&slot<59)player.inventory[slot]=ItemIO.Load(entry.GetCompound("item"));}}
    public override void PreUpdatePlayers()
    {
        if(Main.netMode!=NetmodeID.Server)return;
        foreach(var player in Main.ActivePlayers)if(recovery.TryGetValue(player.GetModPlayer<RelicPlayer>().Identity,out var receipt))Restore(player,receipt.Data);
    }
    public override void PostUpdateInput()
    {
        if(Main.dedServ||!Pending)return;
        Main.blockInput=true;Main.mouseLeft=Main.mouseRight=false;Main.mouseLeftRelease=Main.mouseRightRelease=false;
        if(Main.GameUpdateCount>=retryAt){retryAt=Main.GameUpdateCount+180;RelicNetwork.Send(new(RelicMessage.Workbench,(byte)Main.myPlayer,Command:pending));}
    }
    public override void OnWorldLoad(){recovery.Clear();recent.Clear();locked=false;applied.Clear();}
    public override void OnWorldUnload(){if(locked)Main.blockInput=previousBlock;OnWorldLoad();}
    public override void SaveWorldData(TagCompound tag)=>tag["cursorRecovery"]=recovery.Select(pair=>new TagCompound{{"owner",pair.Key.ToString()},{"request",pair.Value.Command.LivingIdentity.ToString()},{"data",pair.Value.Data}}).ToList();
    public override void LoadWorldData(TagCompound tag)
    {
        recovery.Clear();
        foreach(var entry in tag.GetList<TagCompound>("cursorRecovery").Take(256))
            if(Guid.TryParse(entry.GetString("owner"),out var owner)&&Guid.TryParse(entry.GetString("request"),out var request))
            {var data=entry.GetCompound("data");if(data.GetList<TagCompound>("inventory").Count==59)recovery[owner]=new(new((RelicWorkbench)data.GetInt("kind"),WorkbenchOperation.CursorLeft,0,58,0,0,0,0,0,LivingIdentity:request),data);}
    }
}

public sealed class RelicCursorPickup : GlobalItem
{
    public override bool CanPickup(Item item,Player player)=>!RelicCursorNetwork.PendingFor(player);
}
