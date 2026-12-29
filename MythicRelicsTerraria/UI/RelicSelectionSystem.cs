using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

[Autoload(Side = ModSide.Client)]
public sealed class RelicSelectionSystem : ModSystem
{
    private UserInterface interfaceState;
    private RelicSelection menu;
    private GameTime time = new();
    public bool IsOpen=>menu?.Visible==true;
    public override void Load() { menu = new(); menu.Activate(); interfaceState = new(); interfaceState.SetState(menu); }
    public void Open(RelicId relic) { RelicMenus.CloseAll(); Main.playerInventory = true; menu.Open(relic); }
    public void Close() => menu?.Close();
    public override void UpdateUI(GameTime gameTime)
    {
        time = gameTime;
        if (Main.gameMenu || !Main.playerInventory) { menu.Close(); return; }
        if (menu.Visible) interfaceState.Update(gameTime);
    }
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        layers.Insert(index < 0 ? layers.Count : index, new LegacyGameInterfaceLayer("MythicRelics: Configuration", () =>
        { if (!Main.gameMenu && Main.playerInventory && menu.Visible) interfaceState.Draw(Main.spriteBatch, time); return true; }, InterfaceScaleType.UI));
    }
    public override void OnWorldUnload() => menu?.Close();
}

internal sealed class RelicSelection : UIState
{
    private readonly RelicPanel panel = new("frame") { HAlign = .5f, VAlign = .5f };
    private RelicId relic;
    private int nextRefresh;
    private UIScrollbar scrollbar;
    public bool Visible { get; private set; }
    private static string Text(string key) => Language.GetTextValue("Mods.MythicRelicsTerraria.UI." + key);
    public override void OnInitialize() { panel.Width.Set(540, 0); panel.Height.Set(360, 0); }
    public void Open(RelicId id) { relic = id; Visible = true; nextRefresh = 0; RemoveAllChildren(); Append(panel); Refresh(); }
    public void Close() { Visible = false; RemoveAllChildren(); }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (panel.IsMouseHovering) Main.LocalPlayer.mouseInterface = true;
        if (--nextRefresh <= 0) Refresh();
    }
    private void Refresh()
    {
        float scroll = scrollbar?.ViewPosition ?? 0;
        nextRefresh = 120; panel.RemoveAllChildren();
        var title = new UIText(Text(relic == RelicId.LokiCrown ? "MorphTitle" : "BondTitle"), .95f);
        title.Top.Set(6, 0); panel.Append(title);
        Add("×", 465, 0, 35, Close);
        var state = Main.LocalPlayer.GetModPlayer<ExpandedRelicPlayer>();
        if (relic == RelicId.LokiCrown)
        {
            var list = new UIList { ListPadding = 3, ManualSortMethod = _ => { } }; list.Top.Set(55, 0); list.Width.Set(475, 0); list.Height.Set(210, 0); panel.Append(list);
            var bar = new RelicScrollbar(); scrollbar = bar; bar.Left.Set(480, 0); bar.Top.Set(55, 0); bar.Height.Set(210, 0); panel.Append(bar); list.SetScrollbar(bar); bar.ViewPosition = scroll;
            var types = state.Captured.Append(NPCID.Bunny).Where(RelicInteractionSystem.ValidMorph).Distinct().OrderBy(Lang.GetNPCNameValue);
            foreach (int type in types)
            {
                int selected = type;
                var button = new RelicButton(Lang.GetNPCNameValue(type) + (state.MorphType == type ? " [x]" : ""), .75f);
                button.Width.Set(0, 1); button.Height.Set(32, 0); button.OnLeftClick += (_, _) => RelicInteractionSystem.Request(RelicInteraction.SelectMorph, selected); list.Add(button);
            }
            var note = new UIText(Text("MorphNote"), .75f); note.Top.Set(280, 0); panel.Append(note);
        }
        else
        {
            string partner = state.BondPartner >= 0 && state.BondPartner < Main.maxPlayers ? Main.player[state.BondPartner].name : Text("NoBond");
            var label = new UIText(Text("BondCurrent") + " " + partner, .8f); label.Top.Set(45, 0); panel.Append(label);
            if (state.PendingOffer >= 0 && state.PendingOffer < Main.maxPlayers)
            {
                int from = state.PendingOffer;
                Add(Text("AcceptBond") + " " + Main.player[from].name, 0, 75, 500, () => RelicInteractionSystem.Request(RelicInteraction.Accept, from));
            }
            var list = new UIList { ListPadding = 3, ManualSortMethod = _ => { } }; list.Top.Set(120, 0); list.Width.Set(475, 0); list.Height.Set(150, 0); panel.Append(list);
            var bar = new RelicScrollbar(); scrollbar = bar; bar.Left.Set(480, 0); bar.Top.Set(120, 0); bar.Height.Set(150, 0); panel.Append(bar); list.SetScrollbar(bar); bar.ViewPosition = scroll;
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.whoAmI == Main.myPlayer) continue;
                int target = player.whoAmI;
                var button = new RelicButton(Text("OfferBond") + " " + player.name, .75f); button.Width.Set(0, 1); button.Height.Set(32, 0);
                button.OnLeftClick += (_, _) => RelicInteractionSystem.Request(RelicInteraction.Offer, target); list.Add(button);
            }
            Add(Text("CancelBond"), 0, 290, 500, () => RelicInteractionSystem.Request(RelicInteraction.Cancel));
        }
    }
    private void Add(string text, int x, int y, int width, Action action)
    {
        var button = new RelicButton(text, .75f); button.Left.Set(x, 0); button.Top.Set(y, 0);
        button.Width.Set(width, 0); button.Height.Set(32, 0); button.OnLeftClick += (_, _) => action(); panel.Append(button);
    }
}
