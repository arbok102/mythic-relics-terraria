using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

[Autoload(Side = ModSide.Client)]
public sealed class FusionInterfaceMenu : ModSystem
{
    private UserInterface controller;
    private FusionInterfaceState state;
    private GameTime time = new();
    public bool IsOpen=>state?.Visible==true;
    public override void Load() { state = new(); state.Activate(); controller = new(); controller.SetState(state); }
    public void Open(RelicId relic) { RelicMenus.CloseAll(); Main.playerInventory = true; state.Open(relic); }
    public void Close() => state?.Close();
    public override void UpdateUI(GameTime gameTime)
    {
        time = gameTime;
        if (Main.gameMenu || !Main.playerInventory || Main.LocalPlayer.dead) state.Close();
        if (state.Visible) controller.Update(gameTime);
    }
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        layers.Insert(index < 0 ? layers.Count : index, new LegacyGameInterfaceLayer("MythicRelics: Inherited Interfaces", () =>
        { if (!Main.gameMenu && Main.playerInventory && state.Visible) controller.Draw(Main.spriteBatch, time); return true; }, InterfaceScaleType.UI));
    }
    public override void OnWorldUnload() => state?.Close();
}

internal sealed class FusionInterfaceState : UIState
{
    private readonly RelicPanel panel = new("frame") { HAlign = .5f, VAlign = .5f };
    public bool Visible { get; private set; }
    public void Open(RelicId source)
    {
        var interfaces = RelicInterfaces.For(source);
        panel.RemoveAllChildren(); panel.Width.Set(540, 0); panel.Height.Set(110 + interfaces.Length * 45, 0);
        var title = new UIText(Language.GetTextValue("Mods.MythicRelicsTerraria.UI.InheritedInterfaces"), .95f); panel.Append(title);
        var name = new UIText(Language.GetTextValue($"Mods.MythicRelicsTerraria.Items.{source}.DisplayName"), .7f); name.Top.Set(30, 0); panel.Append(name);
        for (int i = 0; i < interfaces.Length; i++)
        {
            RelicId capability = interfaces[i];
            var button = new RelicButton(Language.GetTextValue($"Mods.MythicRelicsTerraria.Items.{capability}.DisplayName"), .75f);
            button.Top.Set(60 + i * 45, 0); button.Width.Set(500, 0); button.Height.Set(34, 0);
            button.OnLeftClick += (_, _) => { Close(); RelicInteractionSystem.Open(Main.LocalPlayer, capability); }; panel.Append(button);
        }
        var close = new RelicButton("×", .8f); close.Left.Set(460, 0); close.Width.Set(36, 0); close.Height.Set(28, 0);
        close.OnLeftClick += (_, _) => Close(); panel.Append(close);
        RemoveAllChildren(); Append(panel); Visible = true;
    }
    public void Close() { Visible = false; RemoveAllChildren(); }
    public override void Update(GameTime gameTime) { base.Update(gameTime); if (panel.IsMouseHovering) Main.LocalPlayer.mouseInterface = true; }
}
