using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

internal static class RelicTrainingChecks
{
    public static void Run(Action<bool,string> check,Mod mod)
    {
        var identities=new HashSet<Guid>();
        foreach(var profile in TrainingCatalog.All.Values)
        {
            Item item=new(FusionRecipes.ItemType(profile.Id));RelicTrainingItem.TryId(item,out _);var data=item.GetGlobalItem<RelicTrainingItem>();
            check(identities.Add(data.Identity),"training_unique_item_"+profile.Id);
            data.Training.Award(4970,profile);foreach(var node in profile.Nodes)data.Training.Invest(profile,node.Id,true);
            Item clone=item.Clone();clone.GetGlobalItem<RelicTrainingItem>().Training.Reset();
            check(profile.Nodes.Length==0||data.Training.Spent>0,"training_clone_isolated_"+profile.Id);
            var loaded=ItemIO.Load(ItemIO.Save(item)).GetGlobalItem<RelicTrainingItem>();
            check(loaded.Identity==data.Identity&&loaded.Training.Level==100&&loaded.Training.Spent==data.Training.Spent,"training_itemio_"+profile.Id);
            using var stream=new MemoryStream();ItemIO.Send(item,new BinaryWriter(stream),true,true);stream.Position=0;
            Item received=ItemIO.Receive(new BinaryReader(stream),true,true);var receivedData=received.GetGlobalItem<RelicTrainingItem>();
            check(receivedData.Identity==data.Identity&&receivedData.Training.Level==100,"training_network_item_"+profile.Id);
        }
        foreach(var fusion in FusionCatalog.All)
        {
            Item output=new(FusionRecipes.ItemType(fusion.Id));
            var consumed=fusion.Components.Select(source=>{Item item=new(FusionRecipes.ItemType(source));RelicTrainingItem.TryId(item,out _);item.GetGlobalItem<RelicTrainingItem>().Training.Award(1700,TrainingCatalog.All[source]);return item;}).ToArray();
            FusionRecipes.PreserveUpgrades(output,consumed);var data=output.GetGlobalItem<RelicTrainingItem>();
            check(fusion.Components.All(source=>data.Components.TryGetValue(source,out var state)&&Math.Abs(state.Experience-1700)<.001),"training_fusion_preserves_components_"+fusion.Id);
        }
        int previousMode=Main.netMode;var previousPlayer=Main.player[0];
        void ClearThrottle()=>((ulong[])typeof(RelicTrainingSystem).GetField("nextRequest",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).GetValue(null))[0]=0;
        try
        {
            Main.netMode=NetmodeID.Server;
            var rpc=new Player{active=true,whoAmI=0};Main.player[0]=rpc;rpc.GetModPlayer<RelicPlayer>().NetworkReady=true;
            rpc.armor[3]=new(FusionRecipes.ItemType(RelicId.SusanooSandals));RelicTrainingItem.TryId(rpc.armor[3],out var id);
            var data=rpc.armor[3].GetGlobalItem<RelicTrainingItem>();data.Training.Award(4970,TrainingCatalog.All[id]);rpc.GetModPlayer<RelicTrainingPlayer>().Register(rpc.armor[3]);
            RelicTrainingSystem.ResetPlayer(0);
            var request=new RelicPacket(RelicMessage.Training,0,1,Identity:data.Identity,Target:(int)TrainingOperation.Invest,Argument:0,Effect:(int)id);
            RelicTrainingSystem.Receive(request,1);check(data.Training.Spent==0,"training_rpc_rejects_wrong_sender");
            RelicTrainingSystem.Receive(request with {Identity=Guid.NewGuid()},0);check(data.Training.Spent==0,"training_rpc_rejects_unowned_item");
            ClearThrottle();RelicTrainingSystem.Receive(request with {Sequence=2},0);check(data.Training.Spent==1,"training_rpc_invests_owned_item");
            ClearThrottle();RelicTrainingSystem.Receive(request with {Sequence=2},0);check(data.Training.Spent==1,"training_rpc_replay_rejected");
            var stale=rpc.armor[3].Clone();stale.GetGlobalItem<RelicTrainingItem>().Training=new();
            using var stream=new MemoryStream();stale.GetGlobalItem<RelicTrainingItem>().NetSend(stale,new BinaryWriter(stream));stream.Position=0;
            data.NetReceive(rpc.armor[3],new BinaryReader(stream));
            check(data.Training.Level==100&&data.Training.Spent==1,"training_rpc_owner_echo_cannot_rollback");
        }
        finally{Main.netMode=previousMode;Main.player[0]=previousPlayer;RelicTrainingSystem.ResetPlayer(0);}
        var player=new Player{active=true};player.inventory[0]=new(FusionRecipes.ItemType(RelicId.HermesBoots));player.inventory[1]=new(ItemID.Wood,99);player.inventory[2]=new(ItemID.Wood,5);
        var vaults=new RelicWorkbenchSystem();
        WorkbenchCommand Command(WorkbenchOperation op,int inv)=>new(RelicWorkbench.Hermes,op,vaults.Shared.Revision,inv,0,0,player.inventory[inv].type,player.inventory[inv].prefix,player.inventory[inv].stack,RelicWorkbenchSystem.Fingerprint(player.inventory[inv]));
        check(vaults.Execute(player,Command(WorkbenchOperation.Deposit,1))=="Success","storage_stack_seed");
        check(vaults.Execute(player,Command(WorkbenchOperation.DepositOne,2))=="Success"&&player.inventory[2].stack==4&&vaults.Shared.Items[0].stack==100,"storage_deposit_single_preserves_total");
        check(vaults.Execute(player,Command(WorkbenchOperation.WithdrawOne,2))=="Success"&&player.inventory[2].stack==5&&vaults.Shared.Items[0].stack==99,"storage_withdraw_single_preserves_total");
        var owner=new Player{active=true};owner.inventory[0]=new(FusionRecipes.ItemType(RelicId.TsukumogamiSword));owner.inventory[1]=new(ItemID.WoodenSword);
        RelicTrainingItem.TryId(owner.inventory[0],out _);var livingData=owner.inventory[0].GetGlobalItem<RelicTrainingItem>();
        var donor=owner.inventory[1];var absorb=new WorkbenchCommand(RelicWorkbench.Weapon,WorkbenchOperation.Assimilate,vaults.For(owner).Revision,1,0,0,donor.type,donor.prefix,donor.stack,RelicWorkbenchSystem.Fingerprint(donor),Guid.NewGuid());
        check(vaults.Execute(owner,absorb)=="InvalidItem"&&!donor.IsAir,"living_rejects_foreign_target_without_consuming");
        absorb=absorb with {LivingIdentity=livingData.Identity};
        check(vaults.Execute(owner,absorb)=="Success"&&owner.inventory[1].IsAir&&livingData.Training.Experience>0,"living_selected_item_gains_absorption_xp");
    }
}
