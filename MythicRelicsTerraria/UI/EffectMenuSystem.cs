using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

[Autoload(Side = ModSide.Client)]
public sealed class EffectMenuSystem : ModSystem
{
    private UserInterface userInterface;
    private EffectMenu menu;
    private GameTime lastUpdate = new();
    public bool IsOpen=>menu?.IsOpen==true;
    public void Close() => menu?.Close();
    public void Open() { Main.playerInventory=true;menu?.Show(); }
    public override void Load()
    {
        menu = new EffectMenu(); menu.Activate();
        userInterface = new UserInterface(); userInterface.SetState(menu);
    }
    public override void UpdateUI(GameTime gameTime)
    {
        lastUpdate = gameTime;
        if (Main.gameMenu || !Main.playerInventory) { menu.Close(); return; }
        userInterface.Update(gameTime);
    }
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (index < 0) index = layers.Count;
        layers.Insert(index, new LegacyGameInterfaceLayer("MythicRelicsTerraria: Effects", () =>
        {
            if (!Main.gameMenu && Main.playerInventory) userInterface.Draw(Main.spriteBatch, lastUpdate);
            return true;
        }, InterfaceScaleType.UI));
    }
    public override void OnWorldUnload() => menu?.Close();
    public override void Unload() { userInterface = null; menu = null; }
}
