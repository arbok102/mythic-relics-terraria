using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using Microsoft.Xna.Framework.Input;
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
    public bool IsOpen=>menu?.Visible==true;
    public override void Load() { menu = new(); menu.Activate(); controller = new(); controller.SetState(menu); }
    public void Open(RelicWorkbench kind) { if(RelicCursorNetwork.Pending)return;RelicMenus.CloseAll(); menu.Open(kind); }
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
    public override void OnWorldUnload() {menu?.Close();RelicItemSlot.ResetRepeatDelay();}
}

internal sealed class WorkbenchMenu : UIState
{
    private readonly RelicPanel panel = new("frame") { HAlign = .5f, VAlign = .5f };
    private RelicWorkbench kind;
    private int selectedInventory = -1, selectedVault, selectedOption, revision = -1;
    private bool confirm, busy, storageDirty, divineSkin;
    private bool updatingChildren, refreshPending;
    private Action pendingView;
    private SearchInput storageSearch;
    private int filter;
    private ulong previewStamp;
    private Guid selectedLiving;
    private ulong timeout;
    private string status = "Ready";
    private static string T(string key) => Language.GetTextValue("Mods.MythicRelicsTerraria.UI.Workbench." + key);
    private RelicVault Vault => kind == RelicWorkbench.Hermes ? RelicWorkbenchSystem.Instance.Shared : RelicWorkbenchSystem.Instance.For(Main.LocalPlayer);
    public bool Visible { get; private set; }
    public void Open(RelicWorkbench value)
    {
        if(updatingChildren){pendingView=()=>Open(value);return;}
        pendingView=null;refreshPending=false;
        kind = value; selectedInventory = -1; selectedVault = selectedOption = 0; confirm = busy = false;
        divineSkin=kind==RelicWorkbench.Armor;storageSearch=new SearchInput(()=>storageDirty=true);filter=0;
        Main.playerInventory = Visible = true; status = "Ready"; RemoveAllChildren(); Append(panel); Refresh();
        Send(WorkbenchOperation.Open);
    }
    public void Close()
    {
        if(updatingChildren){Visible=false;pendingView=Close;return;}
        pendingView=null;refreshPending=false;storageSearch?.Blur();Visible=false;RemoveAllChildren();
    }
    public void Result(string value) { busy = false; status = value; if (Visible) Refresh(); }
    public override void Update(GameTime gameTime)
    {
        updatingChildren=true;
        try{base.Update(gameTime);}
        finally
        {
            updatingChildren=false;
            Action view=pendingView;pendingView=null;view?.Invoke();
        }
        if(!Visible)return;
        if (panel.IsMouseHovering) Main.LocalPlayer.mouseInterface = true;
        if (busy && Main.GameUpdateCount > timeout) { busy = false; status = "Retry"; refreshPending=true; }
        if (revision != Vault.Revision||storageDirty){storageDirty=false;refreshPending=true;}
        if(refreshPending)Refresh();
    }
    private void Send(WorkbenchOperation operation, int slot = -1, int option = -1)
    {
        if (busy||RelicCursorNetwork.Pending) return;
        Item item = selectedInventory >= 0 ? Main.LocalPlayer.inventory[selectedInventory] : new();
        busy = true; timeout = Main.GameUpdateCount + 180;
        RelicWorkbenchNetwork.Request(new(kind, operation, Vault.Revision, selectedInventory,
            slot < 0 ? selectedVault : slot, option < 0 ? selectedOption : option, item.type, item.prefix, item.stack, RelicWorkbenchSystem.Fingerprint(item),kind is RelicWorkbench.Armor or RelicWorkbench.Weapon?selectedLiving:Guid.Empty));
    }
    private void Refresh()
    {
        // Repeat callbacks run inside UIElement.Update's child enumeration. Rebuild only
        // after that traversal; clearing the panel here used to abort the whole game tick.
        if(updatingChildren){refreshPending=true;return;}
        refreshPending=false;
        if (selectedInventory >= 0 && Main.LocalPlayer.inventory[selectedInventory].IsAir && kind is not (RelicWorkbench.Hermes or RelicWorkbench.Arsenal)) selectedInventory = -1;
        revision = Vault.Revision; panel.RemoveAllChildren();panel.EyeTint=null;
        if(kind is RelicWorkbench.Hermes or RelicWorkbench.Arsenal){Storage();return;}
        if(kind is RelicWorkbench.Armor or RelicWorkbench.Weapon){Living();return;}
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
            case RelicWorkbench.Salvage:
                if(selectedInventory>=0&&RelicTrainingItem.TryId(Main.LocalPlayer.inventory[selectedInventory],out var relic))
                    Row(right,T("SalvagePreview")+" "+RelicAcquisition.SalvageYield(relic)+" "+T("DivineFragments"),()=>{});
                else Row(right,T("ChooseRelic"),()=>{});
                Label(T("SalvageWarning"),0,height-53,.65f);
                Button(T(confirm?"ConfirmSalvage":"Salvage"),0,height-90,330,()=>{
                    if(selectedInventory<0)return;
                    ulong stamp=RelicWorkbenchSystem.Fingerprint(Main.LocalPlayer.inventory[selectedInventory]);
                    if(!confirm){previewStamp=stamp;confirm=true;Refresh();}
                    else if(previewStamp==stamp){confirm=false;Send(WorkbenchOperation.SalvageRelic);}
                    else{confirm=false;status="Stale";Refresh();}});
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
    private void Storage()
    {
        int count=RelicWorkbenchSystem.VisibleStorageSlots(Main.LocalPlayer,kind),rows=(count+9)/10;
        float height=Math.Min(610,Main.screenHeight/Main.UIScale-24),slot=Math.Clamp((height-260)/(rows+5),22,42);
        float width=Math.Min(Main.screenWidth/Main.UIScale-24,slot*10+140),gridX=kind==RelicWorkbench.Arsenal?58:12;
        panel.Width.Set(width,0);panel.Height.Set(height,0);
        Label(T(kind.ToString()),gridX,0,.92f);Button("×",width-65,0,30,Close);
        Label($"{Vault.Items.Take(RelicWorkbenchSystem.StorageCapacity(Main.LocalPlayer,kind)).Count(i=>i.IsAir)}/{RelicWorkbenchSystem.StorageCapacity(Main.LocalPlayer,kind)} "+T("SlotsAvailable")+(kind==RelicWorkbench.Arsenal?" · "+T("ArsenalItems"):""),gridX,27,.67f);
        storageSearch.Left.Set(gridX,0);storageSearch.Top.Set(51,0);storageSearch.Width.Set(slot*10-82,0);storageSearch.Height.Set(29,0);panel.Append(storageSearch);
        Button(T("Sort"),gridX+slot*10-78,51,74,()=>Send(WorkbenchOperation.SortStorage));
        Button(T("Filter"+filter),gridX,84,slot*5-4,()=>{filter=(filter+1)%5;Refresh();});
        Button(T("QuickTransfer"),gridX+slot*5,84,slot*5-4,()=>{status="CursorHelp";Refresh();});
        bool Matches(Item item)=>item.IsAir||item.Name.Contains(storageSearch.Value,StringComparison.CurrentCultureIgnoreCase)&&filter switch
        {1=>item.damage>0,2=>item.defense>0,3=>item.material,4=>item.consumable,_=>true};
        for(int i=0;i<count;i++)
        {
            int index=i;var cell=new RelicItemSlot(()=>Vault.Items[index],one=>
            {
                if(busy||RelicCursorNetwork.Pending)return;selectedVault=index;
                if(Main.keyState.IsKeyDown(Keys.LeftShift)||Main.keyState.IsKeyDown(Keys.RightShift))Withdraw(index,one);
                else RelicCursorNetwork.Request(kind,index,one);
            },(int)slot){Selected=selectedVault==i,Locked=!Matches(Vault.Items[i]),RepeatRight=true,SlotArea="vault",SlotIndex=i};
            cell.Left.Set(gridX+i%10*slot,0);cell.Top.Set(119+i/10*slot,0);panel.Append(cell);
        }
        float invY=130+rows*slot;Label(T("Inventory"),gridX,invY,.72f);
        for(int i=0;i<50;i++)
        {
            int index=i;var cell=new RelicItemSlot(()=>Main.LocalPlayer.inventory[index],one=>
            {
                if(busy||RelicCursorNetwork.Pending)return;selectedInventory=index;confirm=false;
                if(Main.keyState.IsKeyDown(Keys.LeftShift)||Main.keyState.IsKeyDown(Keys.RightShift)){Deposit(index,one);return;}
                bool left=Main.mouseLeft,right=Main.mouseRight;
                try
                {
                    Main.mouseLeftRelease=true;Main.mouseRightRelease=true;Main.mouseRight=one;Main.mouseLeft=!one;
                    if(one)ItemSlot.RightClick(Main.LocalPlayer.inventory,ItemSlot.Context.InventoryItem,index);
                    else ItemSlot.LeftClick(Main.LocalPlayer.inventory,ItemSlot.Context.InventoryItem,index);
                }
                finally{Main.mouseLeft=left;Main.mouseRight=right;Main.mouseLeftRelease=Main.mouseRightRelease=false;}
                Main.LocalPlayer.inventory[58]=Main.mouseItem;
                if(Main.netMode==NetmodeID.MultiplayerClient){NetMessage.SendData(MessageID.SyncEquipment,number:Main.myPlayer,number2:index);NetMessage.SendData(MessageID.SyncEquipment,number:Main.myPlayer,number2:58);}
            },(int)slot){Selected=selectedInventory==i,RepeatRight=true,SlotArea="inventory",SlotIndex=i};
            cell.Left.Set(gridX+i%10*slot,0);cell.Top.Set(invY+23+i/10*slot,0);panel.Append(cell);
        }
        if(kind==RelicWorkbench.Arsenal)
        {
            Button(T("Toggle"),gridX+slot*6,height-66,slot*4-4,()=>Send(WorkbenchOperation.ToggleWeapon));
            Button(T("Mode")+": "+T("Mode"+Vault.ArsenalMode),gridX,height-99,slot*5-4,()=>Send(WorkbenchOperation.ConfigureArsenal,option:(Vault.ArsenalMode+1)%5));
            Button(T("BladeMode"+Vault.BladeMode),gridX+slot*5,height-99,slot*5-4,()=>Send(WorkbenchOperation.ConfigureBlades,option:(Vault.BladeMode+1)%3));
            bool unlocked=RelicWorkbenchSystem.BladesUnlocked(Main.LocalPlayer);
            for(int i=0;i<5;i++)
            {
                int index=i;var blade=new RelicItemSlot(()=>Vault.Blades[index]>=0?Vault.Items[Vault.Blades[index]]:new Item(),right=>{if(!busy&&!RelicCursorNetwork.Pending)RelicCursorNetwork.Request(kind,index,right,true);},38){Locked=!unlocked,SlotArea="blade",SlotIndex=i};
                blade.Left.Set(4,0);blade.Top.Set(122+i*40,0);blade.OnUpdate+=element=>{if(element.IsMouseHovering)Main.instance.MouseText(T(unlocked?"BladeHelp":"BladeLocked"));};panel.Append(blade);
            }
        }
        Label(T(status),gridX,height-28,.65f);Recalculate();
    }
    private void Deposit(int inventory,bool one)
    {
        Item item=Main.LocalPlayer.inventory[inventory];if(item.IsAir)return;
        int count=RelicWorkbenchSystem.StorageCapacity(Main.LocalPlayer,kind);
        int slot=Enumerable.Range(0,count).FirstOrDefault(i=>!Vault.Items[i].IsAir&&Vault.Items[i].type==item.type&&Vault.Items[i].stack<Vault.Items[i].maxStack&&ItemLoader.CanStack(Vault.Items[i],item),-1);
        if(slot<0)slot=Array.FindIndex(Vault.Items,0,count,i=>i.IsAir);
        if(slot<0){status="Maximum";Refresh();return;}
        selectedInventory=inventory;selectedVault=slot;Send(one?WorkbenchOperation.DepositOne:WorkbenchOperation.Deposit);
    }
    private void Withdraw(int vault,bool one)
    {
        Item item=Vault.Items[vault];if(item.IsAir)return;
        int slot=Enumerable.Range(0,50).FirstOrDefault(i=>!Main.LocalPlayer.inventory[i].IsAir&&Main.LocalPlayer.inventory[i].type==item.type&&Main.LocalPlayer.inventory[i].stack<Main.LocalPlayer.inventory[i].maxStack&&ItemLoader.CanStack(Main.LocalPlayer.inventory[i],item),-1);
        if(slot<0)slot=Array.FindIndex(Main.LocalPlayer.inventory,0,50,i=>i.IsAir);
        if(slot<0){status="Maximum";Refresh();return;}
        selectedInventory=slot;selectedVault=vault;Send(one?WorkbenchOperation.WithdrawOne:WorkbenchOperation.Withdraw);
    }
    private void Living()
    {
        float width=Math.Min(760,Main.screenWidth/Main.UIScale-24),height=Math.Min(610,Main.screenHeight/Main.UIScale-24);
        panel.Width.Set(width,0);panel.Height.Set(height,0);
        panel.EyeTint=divineSkin?new Color(255,239,186):new Color(190,52,71);
        Button(T(divineSkin?"DivineSkin":"DemonicSkin"),width-260,0,180,()=>{divineSkin=!divineSkin;Refresh();});
        var candidates=Main.LocalPlayer.GetModPlayer<RelicTrainingPlayer>().AccessibleItems().Where(item=>RelicTrainingItem.TryId(item,out var id)&&FusionCatalog.Grants(id,RelicWorkbenchSystem.Required(kind))).ToArray();
        var living=candidates.FirstOrDefault(item=>item.GetGlobalItem<RelicTrainingItem>().Identity==selectedLiving)??candidates.FirstOrDefault();
        selectedLiving=living?.GetGlobalItem<RelicTrainingItem>().Identity??Guid.Empty;
        RelicId source=RelicWorkbenchSystem.Required(kind);var state=living?.GetGlobalItem<RelicTrainingItem>().StateFor(source)??new RelicTrainingState();
        var traits=kind==RelicWorkbench.Armor?Vault.ArmorTraits:Vault.WeaponTraits;var active=kind==RelicWorkbench.Armor?Vault.ActiveArmor:Vault.ActiveWeapons;
        Label(T(kind.ToString()),0,0,.95f);Button("×",width-64,0,30,Close);
        var self=new RelicItemSlot(()=>living??new Item(),_=>{if(candidates.Length<2)return;selectedLiving=candidates[(Array.IndexOf(candidates,living)+1)%candidates.Length].GetGlobalItem<RelicTrainingItem>().Identity;confirm=false;Refresh();});self.Left.Set(4,0);self.Top.Set(39,0);panel.Append(self);
        var donor=new RelicItemSlot(()=>selectedInventory>=0?Main.LocalPlayer.inventory[selectedInventory]:new Item());donor.Left.Set(70,0);donor.Top.Set(39,0);panel.Append(donor);
        Button(T("Preview"),130,43,(width-170)/2-8,()=>
        {if(selectedInventory<0||Main.LocalPlayer.inventory[selectedInventory].IsAir)return;
            Item donor=Main.LocalPlayer.inventory[selectedInventory];
            if(donor.ModItem is RelicAccessory||(kind==RelicWorkbench.Armor?donor.defense<=0||(donor.headSlot<0&&donor.bodySlot<0&&donor.legSlot<0):donor.damage<=0||donor.consumable)){confirm=false;status="InvalidItem";Refresh();return;}
            if(traits.Any(trait=>ItemIO.Load(trait.GetCompound("item")).type==donor.type)){confirm=false;status="AlreadyKnown";Refresh();return;}
            previewStamp=RelicWorkbenchSystem.Fingerprint(Main.LocalPlayer.inventory[selectedInventory]);confirm=true;Refresh();});
        var devour=new RelicButton(T("ConfirmDestroy"),.7f){Enabled=confirm&&selectedInventory>=0&&previewStamp==RelicWorkbenchSystem.Fingerprint(Main.LocalPlayer.inventory[selectedInventory])};
        devour.Left.Set(130+(width-170)/2,0);devour.Top.Set(43,0);devour.Width.Set((width-170)/2-8,0);devour.Height.Set(30,0);
        devour.OnLeftClick+=(_,_)=>{if(!confirm||selectedInventory<0||previewStamp!=RelicWorkbenchSystem.Fingerprint(Main.LocalPlayer.inventory[selectedInventory])){confirm=false;Refresh();return;}confirm=false;Send(WorkbenchOperation.Assimilate);};panel.Append(devour);
        var list=List(4,92,width-40,height-421);
        if(confirm&&selectedInventory>=0)
        {
            Item item=Main.LocalPlayer.inventory[selectedInventory];
            list.Add(new RelicParagraph(T("PreviewStats")+" "+item.Name+$"\n{T("Defense")}: {item.defense} · {T("Damage")}: {item.damage} · {T("Critical")}: {item.crit}\n{T("AssimilateNote")}",width-84,.7f,RelicTheme.Gold));
        }
        for(int i=0;i<traits.Count;i++)
        {int index=i;Item item=ItemIO.Load(traits[i].GetCompound("item"));Row(list,(active.Contains(i)?"✓ ":"○ ")+item.Name,()=>Send(WorkbenchOperation.ToggleTrait,index));}
        if(traits.Count==0)list.Add(new RelicParagraph(T("NoTraits"),width-84));
        float infoY=height-310;
        Label(RelicJournal.T("Level",state.Level,state.Available)+$" · {T("Active")}: {active.Count}/3",8,infoY,.72f);
        Label(T("Form")+": "+T("Form"+(state.Level>=100?3:state.Level>=50?2:state.Level>=25?1:0)),8,infoY+23,.72f);
        var bar=new RelicExperienceBar(()=>state);bar.Left.Set(4,0);bar.Top.Set(infoY+48,0);bar.Width.Set(width-40,0);panel.Append(bar);
        float slot=Math.Min(39,(width-40)/10);
        for(int i=0;i<50;i++)
        {int index=i;var cell=new RelicItemSlot(()=>Main.LocalPlayer.inventory[index],_=>{selectedInventory=index;confirm=false;Refresh();},(int)slot){Selected=selectedInventory==i};cell.Left.Set(4+i%10*slot,0);cell.Top.Set(infoY+79+i/10*slot,0);panel.Append(cell);}
        Label(T(status),width-240,height-28,.64f);
        Label(RelicJournal.T("Experience",Math.Floor(state.Experience).ToString("0"),Math.Ceiling(RelicTrainingState.Threshold(Math.Min(100,state.Level+1))).ToString("0")),width*.5f,infoY+23,.64f);Recalculate();
    }
    private void Mining(int? width = null, int? height = null, bool? area = null, bool? veins = null, int? limit = null)
        => Send(WorkbenchOperation.ConfigureMining, (limit ?? Vault.VeinLimit) / 4,
            (width ?? Vault.MiningWidth) | ((height ?? Vault.MiningHeight) << 4) | ((veins ?? Vault.Veins) ? 256 : 0) | ((area ?? Vault.AreaMining) ? 512 : 0));
    private void Label(string text, float x, float y, float scale)
    { var label = new UIText(text, scale){TextColor=y==0?RelicTheme.Gold:RelicTheme.Text}; label.Left.Set(x, 0); label.Top.Set(y, 0); panel.Append(label); }
    private void Button(string text, float x, float y, float width, Action action)
    {
        var button = new RelicButton(text, .7f); button.Left.Set(x, 0); button.Top.Set(y, 0);
        button.Width.Set(width, 0); button.Height.Set(30, 0); button.OnLeftClick += (_, _) => { if (!busy&&!RelicCursorNetwork.Pending) action(); }; panel.Append(button);
    }
    private UIList List(float x, float y, float width, float height)
    {
        var list = new UIList { ListPadding = 3, ManualSortMethod = _ => { } }; list.Left.Set(x, 0); list.Top.Set(y, 0); list.Width.Set(width - 18, 0); list.Height.Set(height, 0); panel.Append(list);
        var bar = new RelicScrollbar(); bar.Left.Set(x + width - 16, 0); bar.Top.Set(y, 0); bar.Height.Set(height, 0); bar.SetView(100, 1000); panel.Append(bar); list.SetScrollbar(bar); return list;
    }
    private void Row(UIList list, string text, Action action)
    {
        var row = new RelicButton(text, .65f); row.Width.Set(0, 1); row.Height.Set(34, 0);
        row.OnLeftClick += (_, _) => { if (!busy) action(); }; list.Add(row);
    }
}
