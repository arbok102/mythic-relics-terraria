using System;
using System.Linq;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

internal static class RelicAcquisitionChecks
{
    public static void Run(Action<bool,string> check)
    {
        check(RelicAcquisition.All.Count==109,"discovery_109_common_relics");
        foreach(var entry in RelicAcquisition.All.Values)
        {
            var recipe=Main.recipe.Take(Recipe.numRecipes).Single(r=>r.createItem.type==FusionRecipes.ItemType(entry.Id));
            check(recipe.requiredItem.Count(i=>!i.IsAir)==1&&recipe.requiredItem.Any(i=>i.type==ModContent.ItemType<DivineFragment>()&&i.stack==entry.CraftCost)&&recipe.DecraftDisabled,"fragment_recipe_"+entry.Id);
            check(entry.SalvageYield>0&&entry.SalvageYield<entry.CraftCost&&RelicAcquisition.Pool(entry.Habitat,entry.Tier).Contains(entry.Id),"discovery_and_no_fragment_profit_"+entry.Id);
        }
        int mode=Main.netMode;Main.netMode=NetmodeID.SinglePlayer;
        try
        {
            var system=new RelicWorkbenchSystem();var player=new Player{whoAmI=0};
            player.inventory[0]=new(FusionRecipes.ItemType(RelicId.HermesBoots));
            WorkbenchCommand Command(WorkbenchOperation op,int inv=58,int slot=0,RelicWorkbench kind=RelicWorkbench.Hermes)
            {Item item=player.inventory[inv];return new(kind,op,kind==RelicWorkbench.Hermes?system.Shared.Revision:system.For(player).Revision,inv,slot,0,item.type,item.prefix,item.stack,RelicWorkbenchSystem.Fingerprint(item),Guid.NewGuid());}
            player.inventory[58]=new(ItemID.CopperOre,10);
            check(system.Execute(player,Command(WorkbenchOperation.CursorLeft))=="Success"&&player.inventory[58].IsAir&&system.Shared.Items[0].stack==10,"cursor_places_stack");
            var take=Command(WorkbenchOperation.CursorRight);
            check(system.Execute(player,take)=="Success"&&player.inventory[58].stack==1&&system.Shared.Items[0].stack==9,"cursor_right_picks_one");
            check(system.Execute(player,take)=="Stale"&&player.inventory[58].stack==1,"cursor_replay_no_duplicate");
            check(system.Execute(player,Command(WorkbenchOperation.CursorLeft))=="Success"&&player.inventory[58].IsAir&&system.Shared.Items[0].stack==10,"cursor_merge_conserves_stack");
            player.inventory[58]=new(ItemID.TerraBlade);player.inventory[58].Prefix(PrefixID.Legendary);player.inventory[58].GetGlobalItem<MythicInscription>().Level=4;
            check(system.Execute(player,Command(WorkbenchOperation.CursorLeft))=="Success"&&player.inventory[58].type==ItemID.CopperOre&&player.inventory[58].stack==10&&system.Shared.Items[0].prefix==PrefixID.Legendary&&system.Shared.Items[0].GetGlobalItem<MythicInscription>().Level==4,"cursor_swap_preserves_metadata");
            check(system.Execute(player,Command(WorkbenchOperation.CursorRight))=="InvalidItem"&&player.inventory[58].stack==10,"cursor_right_never_swaps");
            var changed=Command(WorkbenchOperation.CursorLeft);player.inventory[58].stack--;
            check(system.Execute(player,changed)=="InvalidItem"&&system.Shared.Items[0].type==ItemID.TerraBlade,"cursor_stale_source_rejected");
            player.inventory[1]=new(FusionRecipes.ItemType(RelicId.GilgameshBelt));
            check(system.Execute(player,Command(WorkbenchOperation.CursorLeft,kind:RelicWorkbench.Arsenal))=="InvalidItem"&&player.inventory[58].stack==9,"arsenal_rejects_ore_cursor");
            player.inventory[2]=new(FusionRecipes.ItemType(RelicId.GiantHeart));
            var salvage=Command(WorkbenchOperation.SalvageRelic,2,kind:RelicWorkbench.Salvage);
            int yield=RelicAcquisition.SalvageYield(RelicId.GiantHeart);
            check(system.Execute(player,salvage)=="Success"&&player.inventory[2].type==ModContent.ItemType<DivineFragment>()&&player.inventory[2].stack==yield,"salvage_consumes_relic_and_creates_fragments");
            check(system.Execute(player,salvage)=="Stale"&&player.inventory[2].stack==yield,"salvage_replay_no_profit");
            for(int i=0;i<50;i++)player.inventory[i]=new(ItemID.CopperOre,9999);
            player.inventory[3]=new(FusionRecipes.ItemType(RelicId.GiantHeart));player.inventory[3].stack=2;
            check(system.Execute(player,Command(WorkbenchOperation.SalvageRelic,3,kind:RelicWorkbench.Salvage))=="NoSpace"&&player.inventory[3].stack==2,"salvage_full_inventory_is_atomic");
        }
        finally{Main.netMode=mode;}
    }
}
