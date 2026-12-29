using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

[Autoload(Side = ModSide.Client)]
public sealed class RelicWorkbenchUI : ModSystem
{
    private UserInterface controller;
    private WorkbenchMenu menu;
    private GameTime time = new();
    public override void Load() { menu = new(); menu.Activate(); controller = new(); controller.SetState(menu); }
    public void Open(RelicWorkbench kind) { RelicMenus.CloseAll(); menu.Open(kind); }
    public void Close() => menu?.Close();
    public void Result(string status) => menu.Result(status);
    public override void UpdateUI(GameTime gameTime)
    {
        time = gameTime;
        if (Main.gameMenu || !Main.playerInventory || Main.LocalPlayer.dead) { menu.Close(); return; }
        if (menu.Visible) controller.Update(gameTime);
    }
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        layers.Insert(index < 0 ? layers.Count : index, new LegacyGameInterfaceLayer("MythicRelics: Workbench", () =>
        { if (!Main.gameMenu && Main.playerInventory && menu.Visible) controller.Draw(Main.spriteBatch, time); return true; }, InterfaceScaleType.UI));
    }
    public override void OnWorldUnload() => menu?.Close();
}

internal sealed class WorkbenchMenu : UIState
{
    private readonly UIPanel panel = new() { HAlign = .5f, VAlign = .5f };
    private RelicWorkbench kind;
    private int selectedInventory = -1, selectedVault, selectedOption, revision = -1;
    private bool confirm, busy;
    private ulong timeout;
    private string status = "Ready";
    private static string T(string key) => Language.GetTextValue("Mods.MythicRelicsTerraria.UI.Workbench." + key);
    private RelicVault Vault => kind == RelicWorkbench.Hermes ? RelicWorkbenchSystem.Instance.Shared : RelicWorkbenchSystem.Instance.For(Main.LocalPlayer);
    public bool Visible { get; private set; }
    public void Open(RelicWorkbench value)
    {
        kind = value; selectedInventory = -1; selectedVault = selectedOption = 0; confirm = busy = false;
        Main.playerInventory = Visible = true; status = "Ready"; RemoveAllChildren(); Append(panel); Refresh();
        Send(WorkbenchOperation.Open);
    }
    public void Close() { Visible = false; RemoveAllChildren(); }
    public void Result(string value) { busy = false; status = value; if (Visible) Refresh(); }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (panel.IsMouseHovering) Main.LocalPlayer.mouseInterface = true;
        if (busy && Main.GameUpdateCount > timeout) { busy = false; status = "Retry"; Refresh(); }
        if (revision != Vault.Revision) Refresh();
    }
    private void Send(WorkbenchOperation operation, int slot = -1, int option = -1)
    {
        if (busy) return;
        Item item = selectedInventory >= 0 ? Main.LocalPlayer.inventory[selectedInventory] : new();
        busy = true; timeout = Main.GameUpdateCount + 180;
        RelicWorkbenchNetwork.Request(new(kind, operation, Vault.Revision, selectedInventory,
            slot < 0 ? selectedVault : slot, option < 0 ? selectedOption : option, item.type, item.prefix, item.stack, RelicWorkbenchSystem.Fingerprint(item)));
    }
    private void Refresh()
    {
        if (selectedInventory >= 0 && Main.LocalPlayer.inventory[selectedInventory].IsAir && kind is not (RelicWorkbench.Hermes or RelicWorkbench.Arsenal)) selectedInventory = -1;
        revision = Vault.Revision; panel.RemoveAllChildren();
        float width = Math.Max(480, Math.Min(860, Main.screenWidth / Main.UIScale - 30));
        float height = Math.Max(380, Math.Min(610, Main.screenHeight / Main.UIScale - 30));
        panel.Width.Set(width, 0); panel.Height.Set(height, 0);
        Label(T(kind.ToString()), 0, 0, .95f); Button("×", width - 70, 0, 35, Close);
        Label(T(status), 0, 33, .7f);
        Label(T("Inventory") + (selectedInventory >= 0 ? " · " + Main.LocalPlayer.inventory[selectedInventory].Name : ""), 0, 60, .7f);
        var left = List(0, 90, (width - 45) * .44f, height - 190);
        for (int i = 0; i < 58; i++)
        {
            int index = i; Item item = Main.LocalPlayer.inventory[i];
            Row(left, (selectedInventory == i ? "[x] " : "") + (i + 1) + ": " + (item.IsAir ? T("Empty") : item.Name + " ×" + item.stack),
                () => { selectedInventory = index; confirm = false; Refresh(); });
        }
        float rightX = (width - 45) * .47f;
        var right = List(rightX, 90, (width - 45) * .51f, height - 190);
        switch (kind)
        {
            case RelicWorkbench.Hermes:
            case RelicWorkbench.Arsenal:
                for (int i = 0; i < RelicWorkbenchSystem.VisibleStorageSlots(Main.LocalPlayer, kind); i++)
                {
                    int index = i; Item item = Vault.Items[i];
                    Row(right, (selectedVault == i ? "[x] " : "") + (i + 1) + ": " + (item.IsAir ? T("Empty") : item.Name + " ×" + item.stack) +
                        (kind == RelicWorkbench.Arsenal ? Vault.Selected[i] ? " ✓" : " —" : ""), () => { selectedVault = index; Refresh(); });
                }
                Button(T("Deposit"), 0, height - 90, 130, () => Send(WorkbenchOperation.Deposit));
                Button(T("Withdraw"), 140, height - 90, 130, () => Send(WorkbenchOperation.Withdraw));
                if (kind == RelicWorkbench.Arsenal)
                {
                    Button(T("Toggle"), 280, height - 90, 110, () => Send(WorkbenchOperation.ToggleWeapon));
                    Button(T("Mode") + ": " + T("Mode" + Vault.ArsenalMode), rightX, height - 53, width - rightX - 45,
                        () => Send(WorkbenchOperation.ConfigureArsenal, option: (Vault.ArsenalMode + 1) % 5));
                }
                break;
            case RelicWorkbench.Forge:
                if (selectedInventory >= 0 && !Main.LocalPlayer.inventory[selectedInventory].IsAir)
                {
                    Item source = Main.LocalPlayer.inventory[selectedInventory];
                    for (int i = 1; i < PrefixLoader.PrefixCount; i++)
                    {
                        int prefix = i;
                        var tag = ItemIO.Save(source); tag.Remove("prefix"); tag.Remove("modPrefixMod"); tag.Remove("modPrefixName");
                        Item clean = ItemIO.Load(tag);
                        if (!clean.CanRollPrefix(prefix) || !clean.Prefix(prefix)) continue;
                        Row(right, (selectedOption == i ? "[x] " : "") + clean.AffixName(), () => { selectedOption = prefix; Refresh(); });
                    }
                    Label(T("Price") + " " + RelicWorkbenchSystem.ReforgeCost(source, Main.LocalPlayer) + " " + T("Copper"), 0, height - 53, .7f);
                }
                Button(T("Reforge"), 0, height - 90, 200, () => Send(WorkbenchOperation.Reforge)); break;
            case RelicWorkbench.Seshat:
                Row(right, T("UpgradeNote"), () => { });
                if (selectedInventory >= 0)
                {
                    Item item = Main.LocalPlayer.inventory[selectedInventory]; int level = item.GetGlobalItem<MythicInscription>().Level;
                    Row(right, T("Level") + " " + level + "/10", () => { });
                    Row(right, T("Price") + " " + RelicWorkbenchSystem.UpgradeCost(Main.LocalPlayer, item, level) + " " + T("Copper"), () => { });
                }
                Button(T("Upgrade"), 0, height - 90, 220, () => Send(WorkbenchOperation.Upgrade)); break;
            case RelicWorkbench.Armor:
            case RelicWorkbench.Weapon:
                var traits = kind == RelicWorkbench.Armor ? Vault.ArmorTraits : Vault.WeaponTraits;
                var active = kind == RelicWorkbench.Armor ? Vault.ActiveArmor : Vault.ActiveWeapons;
                for (int i = 0; i < traits.Count; i++)
                {
                    int index = i;
                    Row(right, (active.Contains(i) ? "[x] " : "[ ] ") + ItemIO.Load(traits[i].GetCompound("item")).Name,
                        () => Send(WorkbenchOperation.ToggleTrait, index));
                }
                Label(T("AssimilateNote"), 0, height - 53, .64f);
                Button(T(confirm ? "ConfirmDestroy" : "Assimilate"), 0, height - 90, 330, () =>
                { if (!confirm) { confirm = true; Refresh(); } else { confirm = false; Send(WorkbenchOperation.Assimilate); } }); break;
            case RelicWorkbench.Legion:
                Button(T("LegionSlot") + " " + (selectedVault + 1), 0, height - 90, 220, () => { selectedVault = (selectedVault + 1) % RelicWorkbenchSystem.VisibleLegionSlots(Main.LocalPlayer); Refresh(); });
                Row(right, T("Empty"), () => Send(WorkbenchOperation.SelectCreature, selectedVault, 0));
                foreach (int type in Main.LocalPlayer.GetModPlayer<Common.ExpandedRelicPlayer>().Captured.OrderBy(t => Lang.GetNPCNameValue(t)))
                {
                    int npc = type; Row(right, (Vault.Legion[selectedVault] == type ? "[x] " : "") + Lang.GetNPCNameValue(type),
                        () => Send(WorkbenchOperation.SelectCreature, selectedVault, npc));
                }
                break;
            case RelicWorkbench.Mining:
                Row(right, T("Width") + " " + Vault.MiningWidth, () => Mining(width: Vault.MiningWidth % 9 + 1));
                Row(right, T("Height") + " " + Vault.MiningHeight, () => Mining(height: Vault.MiningHeight % 9 + 1));
                Row(right, T("Area") + " " + Vault.AreaMining, () => Mining(area: !Vault.AreaMining));
                Row(right, T("Veins") + " " + Vault.Veins, () => Mining(veins: !Vault.Veins));
                Row(right, T("Limit") + " " + Vault.VeinLimit, () => Mining(limit: Vault.VeinLimit >= 160 ? 4 : Vault.VeinLimit + 4));
                Row(right, T("MiningNote"), () => { }); break;
        }
    }
    private void Mining(int? width = null, int? height = null, bool? area = null, bool? veins = null, int? limit = null)
        => Send(WorkbenchOperation.ConfigureMining, (limit ?? Vault.VeinLimit) / 4,
            (width ?? Vault.MiningWidth) | ((height ?? Vault.MiningHeight) << 4) | ((veins ?? Vault.Veins) ? 256 : 0) | ((area ?? Vault.AreaMining) ? 512 : 0));
    private void Label(string text, float x, float y, float scale)
    { var label = new UIText(text, scale); label.Left.Set(x, 0); label.Top.Set(y, 0); panel.Append(label); }
    private void Button(string text, float x, float y, float width, Action action)
    {
        var button = new UITextPanel<string>(text, .7f); button.Left.Set(x, 0); button.Top.Set(y, 0);
        button.Width.Set(width, 0); button.Height.Set(30, 0); button.OnLeftClick += (_, _) => { if (!busy) action(); }; panel.Append(button);
    }
    private UIList List(float x, float y, float width, float height)
    {
        var list = new UIList { ListPadding = 3, ManualSortMethod = _ => { } }; list.Left.Set(x, 0); list.Top.Set(y, 0); list.Width.Set(width - 18, 0); list.Height.Set(height, 0); panel.Append(list);
        var bar = new UIScrollbar(); bar.Left.Set(x + width - 16, 0); bar.Top.Set(y, 0); bar.Height.Set(height, 0); bar.SetView(100, 1000); panel.Append(bar); list.SetScrollbar(bar); return list;
    }
    private void Row(UIList list, string text, Action action)
    {
        var row = new UITextPanel<string>(text, .65f); row.Width.Set(0, 1); row.Height.Set(34, 0);
        row.OnLeftClick += (_, _) => { if (!busy) action(); }; list.Add(row);
    }
}
