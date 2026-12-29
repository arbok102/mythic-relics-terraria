using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public static class RelicActivePowers
{
    public static TrainingAction[] For(RelicId source)
    {
        if(source is RelicId.GilgameshBelt or RelicId.ArsenalAuthority)return Array.Empty<TrainingAction>();
        var actions=TrainingCatalog.All[source].Actions;
        if(source is RelicId.ReinforcedIcarusWings or RelicId.IcarusWings)
            return new[]{new TrainingAction("icarus_burst",20,"Ímpeto de Ícaro","Icarus burst")};
        if(actions.Length==0&&RelicInterfaces.All.Contains(source))return new[]{new TrainingAction("open_interface",1,"Abrir interface","Open interface")};
        return actions;
    }
    public static string Activate(Player player,Item item,RelicId source,int index)
    {
        var owner=player.GetModPlayer<RelicTrainingPlayer>();
        if(!owner.Equipped.Contains(item)||!ModContent.GetInstance<RelicConfig>().AllowsRelic(source)||!EffectCatalog.ByRelic[source].Any(player.GetModPlayer<RelicPlayer>().Enabled))return "EquipRequired";
        var actions=For(source);if(index<0||index>=actions.Length)return "Unavailable";
        var action=actions[index];var data=item.GetGlobalItem<RelicTrainingItem>();
        if(data.StateFor(source).Level<action.Unlock)return "LevelRequired";
        string key=source+"/"+action.Id;if(data.Cooldowns.GetValueOrDefault(key)>0)return "Cooldown";
        var interfaces=RelicInterfaces.For(source);
        if(interfaces.Length>0)
        {
            if(Main.netMode==NetmodeID.SinglePlayer)RelicInteractionSystem.Open(player,source);
            return "open:"+source;
        }
        var state=player.GetModPlayer<ExpandedRelicPlayer>();int cooldown=180;
        switch(source)
        {
            case RelicId.SleipnirFootsteps:
                if(player.velocity.Y==0)return "AirRequired";
                player.velocity.Y=-10;player.fallStart=(int)(player.position.Y/16);cooldown=30;break;
            case RelicId.ReinforcedIcarusWings:case RelicId.IcarusWings:
                if(player.velocity.Y==0)return "AirRequired";
                player.velocity=new Vector2(player.direction*14,-4);player.wingTime=Math.Max(player.wingTime,30);cooldown=30;break;
            case RelicId.SusanooSandals:case RelicId.WukongSash:case RelicId.NezhaWheels:case RelicId.SobekBelt:
                if(source==RelicId.SobekBelt&&!player.wet)return "WaterRequired";
                Vector2 next=new(player.direction*18,-2);
                if(Collision.SolidCollision(player.position+new Vector2(next.X,0),player.width,player.height))return "Unsafe";
                player.velocity=next;player.immune=true;player.immuneTime=Math.Max(player.immuneTime,15);
                cooldown=source==RelicId.SobekBelt?960:180;break;
            case RelicId.AriadneThread:
                if(!state.HasSafePosition||!WorldGen.InWorld((int)(state.SafePosition.X/16),(int)(state.SafePosition.Y/16),10)||
                    Collision.SolidCollision(state.SafePosition,player.width,player.height))return "Unsafe";
                player.Teleport(state.SafePosition,1);cooldown=3600;
                if(Main.netMode==NetmodeID.Server)NetMessage.SendData(MessageID.TeleportEntity,number:0,number2:player.whoAmI,number3:player.position.X,number4:player.position.Y,number5:1);
                break;
            case RelicId.NyxCloak:
                if(state.CombatTicks>0)return "OutOfCombatRequired";
                player.AddBuff(BuffID.Invisibility,600);cooldown=1800;break;
            case RelicId.OdinVision:case RelicId.ThothMonocle:
                NPC target=CatalogUtility.Target(state);if(target==null)return "NoTargets";
                target.AddBuff(ModContent.BuffType<DivineExposure>(),600);state.MarkedTarget=target.whoAmI;cooldown=600;break;
            default:return "Unavailable";
        }
        data.Cooldowns[key]=Math.Max(1,(int)(cooldown/RelicTrainingItem.Efficiency(TrainingCatalog.All[source],data.StateFor(source))));data.Award(item,1);
        if(Main.netMode==NetmodeID.Server)NetMessage.SendData(MessageID.PlayerControls,number:player.whoAmI);
        return "Success";
    }
}
