using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

internal sealed class SearchInput : RelicPanel
{
    public string Value { get; private set; } = "";
    private bool focused;
    private readonly Action changed;
    private readonly UIText label = new("", 0.8f);
    public SearchInput(Action changed)
    {
        this.changed = changed;
        SetPadding(6); Append(label);
    }
    public override void LeftClick(UIMouseEvent evt)
    {
        base.LeftClick(evt); focused = true; Main.clrInput();
    }
    public void Blur()
    {
        if (focused) Main.blockInput = false;
        focused = false;
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (focused && Main.mouseLeft && !ContainsPoint(Main.MouseScreen / Main.UIScale)) Blur();
        if (focused) { Main.blockInput = true; PlayerInput.WritingText = true; Main.LocalPlayer.mouseInterface = true; }
        label.SetText(Value.Length == 0 ? EffectMenu.Text("Search") : Value);
    }
    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        if (!focused) return;
        Main.instance.HandleIME();
        string next = Main.GetInputText(Value);
        if (next.Length > 80) next = next[..80];
        if (next != Value) { Value = next; changed(); }
        if (Main.inputTextEnter || Main.inputTextEscape) Blur();
    }
}
