using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

[Autoload(Side=ModSide.Client)]
public sealed class RelicPowerHud : ModSystem
{
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index=layers.FindIndex(layer=>layer.Name=="Vanilla: Mouse Text");
        layers.Insert(index<0?layers.Count:index,new LegacyGameInterfaceLayer("MythicRelics: Power HUD",()=>
        {
            if(Main.gameMenu||Main.playerInventory||Main.LocalPlayer.dead||!Main.LocalPlayer.GetModPlayer<RelicPlayer>().ShowVisuals)return true;
            var owner=Main.LocalPlayer.GetModPlayer<RelicTrainingPlayer>();
            Item item=owner.Equipped.FirstOrDefault(item=>RelicTrainingItem.TryId(item,out var id)&&id==owner.Selected)??owner.Equipped.FirstOrDefault();
            if(item==null)return true;RelicTrainingItem.TryId(item,out var root);
            RelicId source=FusionCatalog.Grants(root,owner.SelectedSource)?owner.SelectedSource:root;
            var data=item.GetGlobalItem<RelicTrainingItem>();var state=data.StateFor(source);
            float y=Main.screenHeight/Main.UIScale-52;
            var bounds=new Rectangle(18,(int)y,290,40);RelicTheme.Box(Main.spriteBatch,"panel",bounds);
            RelicTheme.Item(Main.spriteBatch,item,new(20,(int)y+2,36,36));
            var actions=RelicActivePowers.For(source);int action=Math.Clamp(owner.SelectedAction,0,Math.Max(0,actions.Length-1));
            int cooldown=actions.Length==0?0:data.Cooldowns.GetValueOrDefault(source+"/"+actions[action].Id);
            string keys=string.Join("/",RelicKeybinds.Universal.GetAssignedKeys());
            Utils.DrawBorderString(Main.spriteBatch,$"{state.Level}/100 · {state.Available} pts · [{keys}] {(cooldown>0?((cooldown+59)/60)+"s":"◆")}",new(62,y+7),RelicTheme.Gold,.65f);
            double low=RelicTrainingState.Threshold(state.Level),high=RelicTrainingState.Threshold(Math.Min(100,state.Level+1));
            float progress=state.Level==100?1:(float)((state.Experience-low)/Math.Max(.01,high-low));
            RelicTheme.Fill(Main.spriteBatch,new(62,(int)y+29,225,3),RelicTheme.Selection);
            RelicTheme.Fill(Main.spriteBatch,new(62,(int)y+29,(int)(225*progress),3),new Color(163,75,224));
            return true;
        },InterfaceScaleType.UI));
    }
}
