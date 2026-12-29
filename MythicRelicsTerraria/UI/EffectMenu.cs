using System;
using System.Collections.Generic;
using System.Linq;
using BigInteger = System.Numerics.BigInteger;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

internal sealed class EffectMenu : UIState
{
    private RelicPanel panel;
    private UIList list;
    private UIScrollbar scrollbar;
    private SearchInput search;
    private UIText status;
    private UITextPanel<string> openButton, equippedButton, categoryButton, visualButton, particleButton, soundButton;
    private bool open, equippedOnly = true, dirty = true;
    private int category;
    private float lastHeight;
    private BigInteger previousMask, previousPreferences;
    private string previousCulture = "";
    private readonly string[] categories = { "All", "Defense", "Movement", "Utility", "Magic", "Combat", "Summoning", "Special", "Authority", "Progression" };
    private List<EffectDefinition> visible = new();
    private RelicPlayer Relics => Main.LocalPlayer.GetModPlayer<RelicPlayer>();
    internal static string Text(string key) => Language.GetTextValue("Mods.MythicRelicsTerraria.UI." + key);
    private static string RelicName(RelicId relic) => RelicArtCatalog.Get(relic).Number.ToString("000") + " — " + Language.GetTextValue($"Mods.MythicRelicsTerraria.Items.{relic}.DisplayName");

    public override void OnInitialize()
    {
        openButton = Button("", 520, 20, 170, () => { if (open) Close(); else ModContent.GetInstance<RelicJournalSystem>().Open(); });
        Append(openButton);
        panel = new RelicPanel("frame") { HAlign = 0.5f, VAlign = 0.5f, BackgroundColor = new Color(24, 31, 58, 245) };
        panel.Width.Set(600, 0); panel.Height.Set(530, 0);
        var title = new UIText(Text("Title"), 1.05f); title.Left.Set(4, 0); title.Top.Set(4, 0);
        title.OnUpdate += _ => title.SetText(Text("Title")); panel.Append(title);
        panel.Append(Button("×", 538, 0, 30, Close));
        search = new SearchInput(() => dirty = true);
        search.Left.Set(0, 0); search.Top.Set(38, 0); search.Width.Set(568, 0); search.Height.Set(34, 0); panel.Append(search);
        equippedButton = Button("", 0, 80, 276, () => { equippedOnly = !equippedOnly; dirty = true; });
        categoryButton = Button("", 284, 80, 284, () => { category = (category + 1) % categories.Length; dirty = true; });
        panel.Append(equippedButton); panel.Append(categoryButton);
        panel.Append(Button(() => Text("EnableVisible"), 0, 120, 184, () => SetVisible(true)));
        panel.Append(Button(() => Text("DisableVisible"), 192, 120, 184, () => SetVisible(false)));
        panel.Append(Button(() => Text("Defaults"), 384, 120, 184, () => { Relics.Preferences.RestoreDefaults(); dirty = true; }));
        list = new UIList { ListPadding = 4, ManualSortMethod = _ => { } };
        list.Left.Set(0, 0); list.Top.Set(164, 0); list.Width.Set(544, 0); list.Height.Set(254, 0); panel.Append(list);
        scrollbar = new RelicScrollbar(); scrollbar.Left.Set(548, 0); scrollbar.Top.Set(164, 0); scrollbar.Height.Set(254, 0);
        scrollbar.SetView(100, 1000); panel.Append(scrollbar); list.SetScrollbar(scrollbar);
        visualButton = Button("", 0, 428, 184, () => { Relics.ShowVisuals = !Relics.ShowVisuals; dirty = true; });
        particleButton = Button("", 192, 428, 184, () => { Relics.ShowParticles = !Relics.ShowParticles; dirty = true; });
        soundButton = Button("", 384, 428, 184, () => { Relics.PlaySounds = !Relics.PlaySounds; dirty = true; });
        panel.Append(visualButton); panel.Append(particleButton); panel.Append(soundButton);
        status = new UIText("", 0.72f); status.Left.Set(0, 0); status.Top.Set(474, 0); panel.Append(status);
    }
    private static UITextPanel<string> Button(object text, float x, float y, float width, Action click)
    {
        string caption = text is Func<string> f ? f() : text.ToString();
        var button = new RelicButton(caption, 0.75f);
        button.Left.Set(x, 0); button.Top.Set(y, 0); button.Width.Set(width, 0); button.Height.Set(32, 0);
        button.OnLeftClick += (_, _) => click();
        if (text is Func<string> dynamicText) button.OnUpdate += _ => button.SetText(dynamicText());
        return button;
    }
    private void Open() { RelicMenus.CloseAll(); open = true; dirty = true; Append(panel); Recalculate(); }
    public void Show()=>Open();
    public void Close()
    {
        if (!open) return;
        open = false; search.Blur(); panel.Remove();
    }
    private void SetVisible(bool enabled)
    {
        foreach (var effect in visible) Relics.Preferences.Set(effect.Id, enabled);
        dirty = true;
    }
    public override void Update(GameTime gameTime)
    {
        float height = Math.Clamp(Main.screenHeight / Main.UIScale - 24, 310, 530);
        if (lastHeight != height)
        {
            lastHeight = height; panel.Height.Set(height, 0); list.Height.Set(height - 276, 0);
            scrollbar.Height.Set(height - 276, 0); openButton.Left.Set(Math.Min(520, Math.Max(12, Main.screenWidth / Main.UIScale - 185)), 0);
            visualButton.Top.Set(height - 102, 0); particleButton.Top.Set(height - 102, 0); soundButton.Top.Set(height - 102, 0);
            status.Top.Set(height - 56, 0); Recalculate();
        }
        base.Update(gameTime);
        openButton.SetText(Text("Open"));
        if (openButton.IsMouseHovering || (open && panel.IsMouseHovering)) Main.LocalPlayer.mouseInterface = true;
        if (!open) return;
        if (Relics.Equipped.Mask != previousMask || Relics.Preferences.DisabledMask != previousPreferences ||
            previousCulture != Language.ActiveCulture.Name) dirty = true;
        if (dirty) Refresh();
        if (Main.GameUpdateCount % 15 == 0)
        {
            var s = Main.LocalPlayer.GetModPlayer<RelicSurvivalPlayer>().State;
            status.SetText(Language.GetTextValue("Mods.MythicRelicsTerraria.UI.Status", (s.PhoenixTicks + 59) / 60,
                (s.GiantTicks + 59) / 60, s.Barrier));
        }
    }
    private void Refresh()
    {
        previousMask = Relics.Equipped.Mask; previousPreferences = Relics.Preferences.DisabledMask;
        previousCulture = Language.ActiveCulture.Name; dirty = false;
        equippedButton.SetText(Text(equippedOnly ? "EquippedOnly" : "AllRelics"));
        categoryButton.SetText(Text(categories[category]));
        visualButton.SetText(Mark(Relics.ShowVisuals) + Text("Visuals"));
        particleButton.SetText(Mark(Relics.ShowParticles) + Text("Particles"));
        soundButton.SetText(Mark(Relics.PlaySounds) + Text("Sounds"));
        visible = EffectCatalog.All.Where(effect =>
            (!equippedOnly || Relics.Equipped.Has(effect.Id)) &&
            (category == 0 || effect.Category == categories[category]) &&
            (RelicName(effect.Relic).Contains(search.Value, StringComparison.CurrentCultureIgnoreCase) ||
             EffectName(effect).Contains(search.Value, StringComparison.CurrentCultureIgnoreCase))).ToList();
        list.Clear();
        foreach (var group in visible.GroupBy(effect => effect.Relic).OrderBy(group => RelicArtCatalog.Get(group.Key).Number))
        {
            var effects = group.ToArray();
            var header = Button(RelicName(group.Key), 0, 0, 536, () =>
            {
                bool enable = effects.Any(e => !Relics.Preferences.IsEnabled(e.Id));
                foreach (var effect in effects) Relics.Preferences.Set(effect.Id, enable);
                dirty = true;
            });
            header.BackgroundColor = new Color(73, 55, 25); list.Add(header);
            foreach (var effect in effects)
            {
                bool allowed = ModContent.GetInstance<RelicConfig>().Allows(effect);
                string suffix = allowed ? "" : " — " + Text("ServerDisabled");
                var row = Button(Mark(Relics.Preferences.IsEnabled(effect.Id)) + EffectName(effect) + suffix,
                    0, 0, 536, () => { Relics.Preferences.Set(effect.Id, !Relics.Preferences.IsEnabled(effect.Id)); dirty = true; });
                if (!allowed) row.BackgroundColor = new Color(65, 65, 65);
                row.OnUpdate += element =>
                {
                    if (!element.IsMouseHovering) return;
                    string description = Language.GetTextValue($"Mods.MythicRelicsTerraria.Effects.{effect.Key}.Description");
                    var origins = Enum.GetValues<RelicId>().Where(id => (Relics.Equipped.Origins(effect.Id) & EffectCatalog.SourceFlag(id)) != 0);
                    Main.instance.MouseText(description + "\n" + Text("Origins") + " " + string.Join(", ", origins.Select(RelicName)));
                };
                list.Add(row);
            }
        }
        if (visible.Count == 0) list.Add(new UIText(Text("NoEffects"), 0.85f));
    }
    private static string EffectName(EffectDefinition effect) => Language.GetTextValue($"Mods.MythicRelicsTerraria.Effects.{effect.Key}.Name");
    private static string Mark(bool enabled) => enabled ? "[x] " : "[ ] ";
}
