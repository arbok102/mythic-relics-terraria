using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

[Autoload(Side=ModSide.Client)]
public sealed class RelicAccessButtons : ModSystem
{
    private UserInterface controller;
    private RelicAccessState state;
    private GameTime time=new();
    public override void Load(){state=new();state.Activate();controller=new();controller.SetState(state);}
    public override void UpdateUI(GameTime gameTime)
    {time=gameTime;if(!Main.gameMenu&&Main.playerInventory&&!RelicMenus.AnyOpen)controller.Update(gameTime);}
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index=layers.FindIndex(layer=>layer.Name=="Vanilla: Mouse Text");
        layers.Insert(index<0?layers.Count:index,new LegacyGameInterfaceLayer("MythicRelics: Inventory buttons",()=>
        {if(!Main.gameMenu&&Main.playerInventory&&!RelicMenus.AnyOpen)controller.Draw(Main.spriteBatch,time);return true;},InterfaceScaleType.UI));
    }
}

internal sealed class RelicAccessState : UIState
{
    public override void OnInitialize()
    {
        Add("Arsenal",58,()=>ModContent.GetInstance<RelicWorkbenchUI>().Open(RelicWorkbench.Arsenal),()=>RelicInteractionSystem.Owns(Main.LocalPlayer,RelicId.GilgameshBelt));
        Add("Salvage",94,()=>ModContent.GetInstance<RelicWorkbenchUI>().Open(RelicWorkbench.Salvage),()=>true);
    }
    private void Add(string key,float y,System.Action action,System.Func<bool> allowed)
    {
        var button=new RelicButton("",.7f);button.Width.Set(190,0);button.Height.Set(32,0);button.Top.Set(y,0);
        button.OnUpdate+=_=>
        {
            button.Left.Set(System.Math.Min(520,System.Math.Max(12,Main.screenWidth/Main.UIScale-205)),0);
            button.SetText(Language.GetTextValue("Mods.MythicRelicsTerraria.UI.Workbench."+key));button.Enabled=allowed();
            button.Recalculate();
            if(button.IsMouseHovering)Main.LocalPlayer.mouseInterface=true;
        };
        button.OnLeftClick+=(_,_)=>{if(allowed()&&!RelicCursorNetwork.Pending)action();};Append(button);
    }
}
