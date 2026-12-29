using System;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicDiscoverySystem : ModSystem
{
    public static void AddRecipe(ModItem item,RelicId id)
    {
        int cost=RelicAcquisition.CraftCost(id);if(cost<=0)return;
        int tier=RelicRuntimeCatalog.ById[id].Tier;
        var recipe=item.CreateRecipe().AddIngredient<DivineFragment>(cost).AddTile(tier>=6?TileID.LunarCraftingStation:tier>=3?TileID.MythrilAnvil:TileID.Anvils);
        if(tier>0)recipe.AddCondition(new Condition(Terraria.Localization.Language.GetText($"Mods.MythicRelicsTerraria.UI.Tier{tier}"),()=>CatalogRelic.TierUnlocked(tier)));
        recipe.DisableDecraft().Register();
    }
    public static RelicId[] Eligible(RelicHabitat habitat,bool boss=false)
    {
        var config=ModContent.GetInstance<RelicConfig>();
        return RelicAcquisition.All.Values.Where(entry=>(boss||entry.Habitat==habitat)&&CatalogRelic.TierUnlocked(entry.Tier)&&config.AllowsRelic(entry.Id)).Select(entry=>entry.Id).ToArray();
    }
    public static RelicHabitat Habitat(Player player)
    {
        if(player.ZoneDungeon)return RelicHabitat.Dungeon;
        if(player.ZoneUnderworldHeight)return RelicHabitat.Underworld;
        if(player.ZoneBeach)return RelicHabitat.Ocean;
        if(player.ZoneJungle)return RelicHabitat.Jungle;
        if(player.ZoneSnow)return RelicHabitat.Snow;
        if(player.ZoneDesert)return RelicHabitat.Desert;
        if(player.ZoneCorrupt||player.ZoneCrimson)return RelicHabitat.Evil;
        if(player.ZoneHallow)return RelicHabitat.Hallow;
        if(player.ZoneSkyHeight)return RelicHabitat.Space;
        return player.ZoneRockLayerHeight||player.ZoneDirtLayerHeight?RelicHabitat.Cavern:RelicHabitat.Surface;
    }
    public override void PostWorldGen()
    {
        foreach(var chest in Main.chest)
        {
            if(chest==null||!WorldGen.InWorld(chest.x,chest.y)||!WorldGen.genRand.NextBool(4))continue;
            int free=Array.FindIndex(chest.item,item=>item.IsAir);if(free<0)continue;
            // Start with early relics; locked dungeon chests can contain the pre-Hardmode dungeon tier.
            Tile tile=Framing.GetTileSafely(chest.x,chest.y);int style=tile.TileFrameX/36;
            int tier=tile.TileType==TileID.Containers&&style==2?2:0;
            var pool=RelicAcquisition.All.Values.Where(entry=>entry.Tier<=tier&&ModContent.GetInstance<RelicConfig>().AllowsRelic(entry.Id)).ToArray();if(pool.Length==0)continue;
            chest.item[free]=new Item(FusionRecipes.ItemType(pool[WorldGen.genRand.Next(pool.Length)].Id));
        }
    }
}

public sealed class RelicExplorationLoot : GlobalNPC
{
    public override void OnKill(NPC npc)
    {
        if(Main.netMode==NetmodeID.MultiplayerClient||npc.friendly||npc.SpawnedFromStatue||npc.lifeMax<20||npc.value<=0||npc.realLife>=0&&npc.realLife!=npc.whoAmI)return;
        bool boss=npc.boss;if(!boss&&!Main.rand.NextBool(60))return;
        int closest=Player.FindClosest(npc.position,npc.width,npc.height);Player player=Main.player[closest];if(!player.active)return;
        var pool=RelicDiscoverySystem.Eligible(RelicDiscoverySystem.Habitat(player),boss);
        if(pool.Length==0)pool=RelicDiscoverySystem.Eligible(RelicHabitat.Surface,boss);
        if(pool.Length==0)return;
        Item.NewItem(npc.GetSource_Loot(),npc.getRect(),FusionRecipes.ItemType(pool[Main.rand.Next(pool.Length)]));
    }
}
