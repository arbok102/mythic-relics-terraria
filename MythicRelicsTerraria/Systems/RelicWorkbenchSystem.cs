using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicVault
{
    public int Revision;
    public Item[] Items = Enumerable.Range(0, 40).Select(_ => new Item()).ToArray();
    public bool[] Selected = Enumerable.Repeat(true, 40).ToArray();
    public List<TagCompound> ArmorTraits = new(), WeaponTraits = new();
    public HashSet<int> ActiveArmor = new(), ActiveWeapons = new();
    public int MiningWidth = 3, MiningHeight = 3, VeinLimit = 40, ArsenalMode;
    public bool Veins, AreaMining = true;
    public int[] Blades=Enumerable.Repeat(-1,5).ToArray();
    public int BladeMode;
    public int[] Legion = new int[8];
    public string[] LegionNames = new string[8];
    public HashSet<string> Captures = new();
}

public sealed class RelicWorkbenchSystem : ModSystem
{
    private readonly object gate = new();
    private readonly Dictionary<Guid, RelicVault> records = new();
    public RelicVault Shared { get; private set; } = new();
    public static RelicWorkbenchSystem Instance => ModContent.GetInstance<RelicWorkbenchSystem>();
    public void ReceiveVault(Player player, RelicVault vault, bool shared)
    { lock (gate) { if (shared) Shared = vault; else records[player.GetModPlayer<RelicPlayer>().Identity] = vault; } }
    public RelicVault For(Player player) => For(player.GetModPlayer<RelicPlayer>().Identity);
    public RelicVault For(Guid id)
    {
        lock (gate) { if (!records.TryGetValue(id, out var record)) records[id] = record = new(); return record; }
    }
    public static RelicId Required(RelicWorkbench kind) => kind switch
    {
        RelicWorkbench.Hermes => RelicId.HermesBoots, RelicWorkbench.Arsenal => RelicId.GilgameshBelt,
        RelicWorkbench.Forge => RelicId.FlamingGoldenEyes, RelicWorkbench.Seshat => RelicId.SeshatSeal,
        RelicWorkbench.Armor => RelicId.TsukumogamiArmor, RelicWorkbench.Weapon => RelicId.TsukumogamiSword,
        RelicWorkbench.Legion => RelicId.TartarusSeed, _ => RelicId.BrokkBracelet
    };
    public static int SelectedCreature(RelicVault vault, int index, int slots = 5)
    {
        foreach (int type in vault.Legion.Take(slots)) if (type > 0 && index-- == 0) return type;
        return 0;
    }
    private static bool ExpandedCapability(Player player, RelicId authority) => RelicInteractionSystem.Owns(player, authority) &&
        player.GetModPlayer<RelicPlayer>().Preferences.IsEnabled(AuthorityPlayer.Rule(authority).Id) && ModContent.GetInstance<RelicConfig>().Allows(EffectCatalog.Get(AuthorityPlayer.Rule(authority).Id));
    public static int StorageCapacity(Player player, RelicWorkbench kind) => kind == RelicWorkbench.Arsenal && ExpandedCapability(player, RelicId.ArsenalAuthority) ? 40 : 20;
    public static int VisibleStorageSlots(Player player, RelicWorkbench kind)
    {
        if (kind == RelicWorkbench.Hermes) return 20;
        var items = Instance.For(player).Items; int last = Array.FindLastIndex(items, item => !item.IsAir) + 1;
        return Math.Max(StorageCapacity(player, kind), last);
    }
    public static int LegionCapacity(Player player) => ExpandedCapability(player, RelicId.DeathAuthority) ? 8 : 5;
    public static int VisibleLegionSlots(Player player) => Math.Max(LegionCapacity(player), Array.FindLastIndex(Instance.For(player).Legion, type => type > 0) + 1);
    public static bool TryKind(RelicId id, out RelicWorkbench kind)
    {
        foreach (var candidate in Enum.GetValues<RelicWorkbench>()) if (Required(candidate) == id) { kind = candidate; return true; }
        kind = default; return false;
    }
    public override void OnWorldLoad() { lock (gate) { Shared = new(); records.Clear(); } }
    public override void OnWorldUnload() => OnWorldLoad();
    public override void SaveWorldData(TagCompound tag)
    {
        lock (gate)
        {
            tag["version"] = 1; tag["shared"] = SaveVault(Shared);
            tag["players"] = records.Select(pair => new TagCompound { ["id"] = pair.Key.ToString("D"), ["vault"] = SaveVault(pair.Value) }).ToList();
        }
    }
    public override void LoadWorldData(TagCompound tag)
    {
        lock (gate)
        {
            records.Clear(); Shared = LoadVault(tag.GetCompound("shared"));
            foreach (var entry in tag.GetList<TagCompound>("players"))
                if (Guid.TryParse(entry.GetString("id"), out var id) && id != Guid.Empty) records[id] = LoadVault(entry.GetCompound("vault"));
        }
    }
    public static TagCompound SaveVault(RelicVault vault) => new()
    {
        ["blades"]=vault.Blades.ToList(),["bladeMode"]=vault.BladeMode,
        ["revision"] = vault.Revision, ["items"] = vault.Items.Select(ItemIO.Save).ToList(),
        ["selected"] = vault.Selected.ToList(), ["armor"] = vault.ArmorTraits, ["weapons"] = vault.WeaponTraits,
        ["activeArmor"] = vault.ActiveArmor.ToList(), ["activeWeapons"] = vault.ActiveWeapons.ToList(),
        ["width"] = vault.MiningWidth, ["height"] = vault.MiningHeight, ["veinLimit"] = vault.VeinLimit,
        ["veins"] = vault.Veins, ["area"] = vault.AreaMining, ["mode"] = vault.ArsenalMode, ["legion"] = vault.Legion.ToList(), ["legionKeys"] = vault.LegionNames.Select((name, i) => name ?? RelicCreatureRegistry.Key(vault.Legion[i])).ToList(), ["captures"] = vault.Captures.ToList()
    };
    public static RelicVault LoadVault(TagCompound tag)
    {
        var vault = new RelicVault { Revision = Math.Clamp(tag.GetInt("revision"), 0, int.MaxValue - 1) };
        var blades=tag.GetList<int>("blades");for(int i=0;i<Math.Min(5,blades.Count);i++)vault.Blades[i]=Math.Clamp(blades[i],-1,39);
        vault.BladeMode=Math.Clamp(tag.GetInt("bladeMode"),0,2);
        var items = tag.GetList<TagCompound>("items");
        for (int i = 0; i < Math.Min(items.Count, vault.Items.Length); i++) vault.Items[i] = ItemIO.Load(items[i]);
        var selected = tag.GetList<bool>("selected"); for (int i = 0; i < Math.Min(selected.Count, vault.Selected.Length); i++) vault.Selected[i] = selected[i];
        vault.ArmorTraits = tag.GetList<TagCompound>("armor").Take(128).ToList();
        vault.WeaponTraits = tag.GetList<TagCompound>("weapons").Take(128).ToList();
        vault.ActiveArmor = tag.GetList<int>("activeArmor").Where(i => i >= 0 && i < vault.ArmorTraits.Count).ToHashSet();
        vault.ActiveWeapons = tag.GetList<int>("activeWeapons").Where(i => i >= 0 && i < vault.WeaponTraits.Count).ToHashSet();
        vault.MiningWidth = Math.Clamp(tag.GetInt("width"), 1, 9); vault.MiningHeight = Math.Clamp(tag.GetInt("height"), 1, 9);
        vault.VeinLimit = Math.Clamp(tag.GetInt("veinLimit"), 1, 160); vault.Veins = tag.GetBool("veins");
        vault.AreaMining = !tag.ContainsKey("area") || tag.GetBool("area"); vault.ArsenalMode = Math.Clamp(tag.GetInt("mode"), 0, 4);
        var legion = tag.GetList<int>("legion"); for (int i = 0; i < Math.Min(vault.Legion.Length, legion.Count); i++) vault.Legion[i] = Math.Clamp(legion[i], 0, NPCLoader.NPCCount - 1);
        var keys = tag.GetList<string>("legionKeys");
        for (int i = 0; i < Math.Min(vault.LegionNames.Length, keys.Count); i++) { vault.LegionNames[i] = keys[i]; vault.Legion[i] = RelicCreatureRegistry.Resolve(keys[i]); }
        vault.Captures = tag.GetList<string>("captures").Where(k => !string.IsNullOrWhiteSpace(k) && k.Length <= 192).Take(4096).ToHashSet();
        return vault;
    }
    public void Capture(Player player, int type)
    {
        string key = RelicCreatureRegistry.Key(type); if (string.IsNullOrEmpty(key)) return;
        lock (gate) { For(player).Captures.Add(key); }
    }
    public void BindCaptures(Player player, string[] keys = null)
    {
        lock (gate)
        {
            var vault = For(player); var state = player.GetModPlayer<ExpandedRelicPlayer>();
            if (keys != null) foreach (string key in keys) { int type = RelicCreatureRegistry.Resolve(key); if (type > 0 && RelicInteractionSystem.ValidMorph(type)) { vault.Captures.Add(key); state.Captured.Add(type); } }
            foreach (int type in state.Captured) vault.Captures.Add(RelicCreatureRegistry.Key(type));
            foreach (string key in vault.Captures) { int type = RelicCreatureRegistry.Resolve(key); if (type > 0) state.Captured.Add(type); }
        }
    }
    public string Execute(Player player, WorkbenchCommand command)
    {
        if (!WorkbenchRules.Valid(command) || command.Workbench!=RelicWorkbench.Salvage&&!RelicInteractionSystem.Owns(player, Required(command.Workbench))) return "Denied";
        EffectId permission = command.Workbench switch {
            RelicWorkbench.Hermes => EffectId.HermesBoots_SharedStorage, RelicWorkbench.Arsenal => EffectId.GilgameshBelt_ArsenalEcho,
            RelicWorkbench.Forge => EffectId.FlamingGoldenEyes_ControlledReforge, RelicWorkbench.Seshat => EffectId.SeshatSeal_Inscription,
            RelicWorkbench.Armor => EffectId.TsukumogamiArmor_ArmorAssimilation, RelicWorkbench.Weapon => EffectId.TsukumogamiSword_WeaponAssimilation,
            RelicWorkbench.Legion => EffectId.TartarusSeed_CapturedLegion, _ => EffectId.BrokkBracelet_AreaMining };
        if (command.Workbench!=RelicWorkbench.Salvage&&(!player.GetModPlayer<RelicPlayer>().Preferences.IsEnabled(permission) || !ModContent.GetInstance<RelicConfig>().Allows(EffectCatalog.Get(permission)))) return "Denied";
        lock (gate)
        {
            var record = For(player); var vault = command.Workbench == RelicWorkbench.Hermes ? Shared : record;
            if (command.Operation == WorkbenchOperation.Open) return "Ready";
            if (!WorkbenchRules.CanCommit(vault.Revision, command.Revision)) return "Stale";
            string status = Apply(player, command, vault, record);
            if (status == "Success") vault.Revision++;
            return status;
        }
    }
    public static ulong Fingerprint(Item item)
    {
        using var stream = new MemoryStream(); TagIO.ToStream(ItemIO.Save(item), stream, false);
        ulong hash = 14695981039346656037UL;
        foreach (byte value in stream.ToArray()) hash = unchecked((hash ^ value) * 1099511628211UL);
        return hash;
    }
    private static bool Matches(Item item, WorkbenchCommand command) => item.type == command.ExpectedType && item.prefix == command.ExpectedPrefix && item.stack == command.ExpectedStack && Fingerprint(item) == command.Stamp;
    private static string Apply(Player player, WorkbenchCommand c, RelicVault vault, RelicVault record)
    {
        Item source = c.InventorySlot >= 0 ? player.inventory[c.InventorySlot] : null;
        switch (c.Operation)
        {
            case WorkbenchOperation.CursorLeft:case WorkbenchOperation.CursorRight:
            case WorkbenchOperation.CursorBladeLeft:case WorkbenchOperation.CursorBladeRight:
                if(c.Workbench is not (RelicWorkbench.Hermes or RelicWorkbench.Arsenal)||c.InventorySlot!=58||source==null||!Matches(source,c))return "InvalidItem";
                bool bladeMove=c.Operation is WorkbenchOperation.CursorBladeLeft or WorkbenchOperation.CursorBladeRight;
                bool one=c.Operation is WorkbenchOperation.CursorRight or WorkbenchOperation.CursorBladeRight;
                if(!source.IsAir&&c.Workbench==RelicWorkbench.Arsenal&&(source.damage<=0||source.consumable))return "WeaponsOnly";
                if(bladeMove&&!source.IsAir&&!source.DamageType.CountsAsClass(DamageClass.Melee))return "MeleeOnly";
                int storageSlot=c.Slot;
                if(bladeMove)
                {
                    if(c.Workbench!=RelicWorkbench.Arsenal||c.Slot>=5||!BladesUnlocked(player))return "LevelRequired";
                    storageSlot=record.Blades[c.Slot];
                    if(storageSlot<0){if(source.IsAir)return "InvalidItem";storageSlot=Array.FindIndex(vault.Items,0,StorageCapacity(player,c.Workbench),i=>i.IsAir);}
                }
                if(storageSlot<0||storageSlot>=vault.Items.Length)return "NoSpace";
                bool Accepts(Item item)=>storageSlot<StorageCapacity(player,c.Workbench)&&(c.Workbench==RelicWorkbench.Hermes||item.damage>0&&!item.consumable)&&(!bladeMove||item.DamageType.CountsAsClass(DamageClass.Melee));
                Item cursorCandidate=source.Clone(),slotCandidate=vault.Items[storageSlot].Clone();
                if(!RelicStorageMoves.Move(ref cursorCandidate,ref slotCandidate,one,Accepts))return "InvalidItem";
                if(!FitsItem(cursorCandidate)||!FitsItem(slotCandidate))return "TooLarge";
                Item oldSlot=vault.Items[storageSlot];vault.Items[storageSlot]=slotCandidate;
                if(!Fits(vault)||!RelicCursorNetwork.FitsReceipt(player,vault,cursorCandidate)){vault.Items[storageSlot]=oldSlot;return "TooLarge";}
                player.inventory[58]=cursorCandidate;
                if(slotCandidate.IsAir||slotCandidate.type!=oldSlot.type||slotCandidate.prefix!=oldSlot.prefix)
                    for(int i=0;i<5;i++)if(record.Blades[i]==storageSlot)record.Blades[i]=-1;
                if(bladeMove&&!slotCandidate.IsAir)record.Blades[c.Slot]=storageSlot;
                SyncInventory(player,58);return "Success";
            case WorkbenchOperation.SalvageRelic:
                if(c.Workbench!=RelicWorkbench.Salvage||source==null||!Matches(source,c)||!Content.RelicTrainingItem.TryId(source,out var relic))return "InvalidItem";
                int amount=RelicAcquisition.SalvageYield(relic);if(amount<=0)return "InvalidItem";
                int fragmentType=ModContent.ItemType<Content.DivineFragment>();
                int target=Enumerable.Range(0,50).FirstOrDefault(i=>i!=c.InventorySlot&&player.inventory[i].type==fragmentType&&player.inventory[i].stack+amount<=player.inventory[i].maxStack,-1);
                if(target<0)target=Enumerable.Range(0,50).FirstOrDefault(i=>i==c.InventorySlot&&source.stack==1||player.inventory[i].IsAir,-1);
                if(target<0)return "NoSpace";
                source.stack--;if(source.stack<=0)source.TurnToAir();
                if(player.inventory[target].type==fragmentType)player.inventory[target].stack+=amount;else player.inventory[target]=new(fragmentType,amount);
                SyncInventory(player,c.InventorySlot);if(target!=c.InventorySlot)SyncInventory(player,target);return "Success";
            case WorkbenchOperation.Deposit:case WorkbenchOperation.DepositOne:
                if (c.Workbench is not (RelicWorkbench.Hermes or RelicWorkbench.Arsenal) || c.Slot >= vault.Items.Length || source == null || source.IsAir ||
                    !Matches(source, c) || c.Slot >= StorageCapacity(player, c.Workbench)) return "InvalidItem";
                if(c.Workbench==RelicWorkbench.Arsenal&&(source.damage<=0||source.consumable))return "WeaponsOnly";
                Item deposited=source.Clone();Item destination=vault.Items[c.Slot].Clone();
                if(!MoveStack(deposited,ref destination,c.Operation==WorkbenchOperation.DepositOne?1:int.MaxValue))return "InvalidItem";
                if(!FitsItem(destination))return "TooLarge";
                Item prior=vault.Items[c.Slot];vault.Items[c.Slot]=destination;
                if(!Fits(vault)){vault.Items[c.Slot]=prior;return "TooLarge";}
                player.inventory[c.InventorySlot]=deposited;SyncInventory(player,c.InventorySlot);return "Success";
            case WorkbenchOperation.Withdraw:case WorkbenchOperation.WithdrawOne:
                if (c.Workbench is not (RelicWorkbench.Hermes or RelicWorkbench.Arsenal) || c.Slot >= vault.Items.Length || vault.Items[c.Slot].IsAir || source == null || (source.IsAir?c.ExpectedType!=0||c.ExpectedStack!=0:!Matches(source,c))) return "InvalidItem";
                Item withdrawn=vault.Items[c.Slot].Clone();Item receiving=source.Clone();
                if(!MoveStack(withdrawn,ref receiving,c.Operation==WorkbenchOperation.WithdrawOne?1:int.MaxValue))return "InvalidItem";
                if(!FitsItem(receiving))return "TooLarge";
                player.inventory[c.InventorySlot]=receiving;vault.Items[c.Slot]=withdrawn;
                if(withdrawn.IsAir)for(int i=0;i<5;i++)if(record.Blades[i]==c.Slot)record.Blades[i]=-1;
                SyncInventory(player,c.InventorySlot);return "Success";
            case WorkbenchOperation.SortStorage:
                if(c.Workbench is not (RelicWorkbench.Hermes or RelicWorkbench.Arsenal))return "Denied";
                int count=StorageCapacity(player,c.Workbench);
                var ordered=Enumerable.Range(0,count).OrderBy(i=>vault.Items[i].IsAir).ThenBy(i=>vault.Items[i].Name,StringComparer.CurrentCulture).ToArray();
                var sorted=ordered.Select(i=>vault.Items[i]).ToArray();var toggles=ordered.Select(i=>vault.Selected[i]).ToArray();
                for(int i=0;i<count;i++){vault.Items[i]=sorted[i];vault.Selected[i]=toggles[i];}
                for(int i=0;i<5;i++)if(record.Blades[i]>=0&&record.Blades[i]<count)record.Blades[i]=Array.IndexOf(ordered,record.Blades[i]);
                return "Success";
            case WorkbenchOperation.AssignBlade:
                if(c.Workbench!=RelicWorkbench.Arsenal||c.Slot>=5||!BladesUnlocked(player))return "LevelRequired";
                int blade=c.Option-1;
                if(blade>=StorageCapacity(player,c.Workbench)||blade>=0&&(record.Items[blade].IsAir||!record.Items[blade].DamageType.CountsAsClass(DamageClass.Melee)||record.Items[blade].consumable))return "InvalidItem";
                if(blade>=0)for(int i=0;i<5;i++)if(record.Blades[i]==blade)record.Blades[i]=-1;
                record.Blades[c.Slot]=blade;return "Success";
            case WorkbenchOperation.ConfigureBlades:
                if(c.Workbench!=RelicWorkbench.Arsenal||c.Option>2)return "Denied";
                record.BladeMode=c.Option;return "Success";
            case WorkbenchOperation.ToggleWeapon:
                if (c.Workbench != RelicWorkbench.Arsenal || c.Slot >= vault.Selected.Length) return "Denied";
                vault.Selected[c.Slot] = !vault.Selected[c.Slot]; return "Success";
            case WorkbenchOperation.ConfigureArsenal:
                if (c.Workbench != RelicWorkbench.Arsenal || c.Option > 4) return "Denied";
                vault.ArsenalMode = c.Option; return "Success";
            case WorkbenchOperation.Reforge:
                if (c.Workbench != RelicWorkbench.Forge || source == null || source.IsAir || !Matches(source, c) || c.Option < 1 || c.Option >= PrefixLoader.PrefixCount) return "InvalidItem";
                var clean = ItemIO.Save(source); clean.Remove("prefix"); clean.Remove("modPrefixMod"); clean.Remove("modPrefixName");
                Item candidate = ItemIO.Load(clean);
                if (!candidate.CanRollPrefix(c.Option) || !candidate.Prefix(c.Option)) return "Incompatible";
                int price = ReforgeCost(source, player);
                if (!Pay(player, price)) return "NoMoney";
                player.inventory[c.InventorySlot] = candidate; SyncInventory(player, c.InventorySlot); return "Success";
            case WorkbenchOperation.Upgrade:
                if (c.Workbench != RelicWorkbench.Seshat || source == null || source.IsAir || !Matches(source, c) || (source.damage <= 0 && source.defense <= 0 && !source.accessory)) return "InvalidItem";
                var inscription = source.GetGlobalItem<MythicInscription>();
                if (inscription.Level >= 10) return "Maximum";
                if (!Pay(player, UpgradeCost(player, source, inscription.Level))) return "NoMoney";
                inscription.Level++; SyncInventory(player, c.InventorySlot); return "Success";
            case WorkbenchOperation.Assimilate:
                if (c.Workbench is not (RelicWorkbench.Armor or RelicWorkbench.Weapon) || source == null || source.IsAir || !Matches(source, c) ||
                    source.ModItem is RelicAccessory || (c.Workbench == RelicWorkbench.Armor ? source.defense <= 0 || (source.headSlot < 0 && source.bodySlot < 0 && source.legSlot < 0) : source.damage <= 0 || source.consumable)) return "InvalidItem";
                Item living=c.LivingIdentity==Guid.Empty?null:player.GetModPlayer<RelicTrainingPlayer>().Find(c.LivingIdentity);
                if(c.LivingIdentity!=Guid.Empty&&(living==null||!Content.RelicTrainingItem.TryId(living,out var livingId)||!FusionCatalog.Grants(livingId,Required(c.Workbench))))return "InvalidItem";
                var traits = c.Workbench == RelicWorkbench.Armor ? record.ArmorTraits : record.WeaponTraits;
                if (traits.Count >= 128) return "Maximum";
                if (traits.Any(t => ItemIO.Load(t.GetCompound("item")).type == source.type)) return "AlreadyKnown";
                traits.Add(new TagCompound { ["item"] = ItemIO.Save(source), ["defense"] = source.defense,
                    ["damage"] = source.damage, ["crit"] = source.crit, ["speed"] = source.useTime, ["shoot"] = source.shoot });
                if (!Fits(record)) { traits.RemoveAt(traits.Count - 1); return "TooLarge"; }
                int reward=Math.Clamp(1+source.damage/10+source.defense,1,100);
                source.stack--;if(source.stack<=0)source.TurnToAir();
                if(living!=null){living.GetGlobalItem<Content.RelicTrainingItem>().Award(living,reward);RelicTrainingLedger.Remember(living,true);RelicTrainingSystem.Sync(player,living);}
                SyncInventory(player, c.InventorySlot); return "Success";
            case WorkbenchOperation.ToggleTrait:
                if (c.Workbench is not (RelicWorkbench.Armor or RelicWorkbench.Weapon)) return "Denied";
                var list = c.Workbench == RelicWorkbench.Armor ? record.ArmorTraits : record.WeaponTraits;
                var active = c.Workbench == RelicWorkbench.Armor ? record.ActiveArmor : record.ActiveWeapons;
                if (c.Slot >= list.Count) return "InvalidItem";
                if (active.Remove(c.Slot)) return "Success";
                Item next = ItemIO.Load(list[c.Slot].GetCompound("item"));
                if (c.Workbench == RelicWorkbench.Armor)
                    active.RemoveWhere(i => { Item item = ItemIO.Load(list[i].GetCompound("item")); return next.headSlot >= 0 && item.headSlot >= 0 || next.bodySlot >= 0 && item.bodySlot >= 0 || next.legSlot >= 0 && item.legSlot >= 0; });
                if (active.Count >= 3) return "Maximum";
                active.Add(c.Slot); return "Success";
            case WorkbenchOperation.SelectCreature:
                if (c.Workbench != RelicWorkbench.Legion || c.Slot >= record.Legion.Length || c.Option != 0 && (c.Slot >= LegionCapacity(player) || !player.GetModPlayer<ExpandedRelicPlayer>().Captured.Contains(c.Option))) return "Denied";
                record.Legion[c.Slot] = c.Option; record.LegionNames[c.Slot] = RelicCreatureRegistry.Key(c.Option); return "Success";
            case WorkbenchOperation.ConfigureMining:
                if (c.Workbench != RelicWorkbench.Mining) return "Denied";
                record.MiningWidth = Math.Clamp(c.Option & 15, 1, 9); record.MiningHeight = Math.Clamp((c.Option >> 4) & 15, 1, 9);
                record.Veins = (c.Option & 256) != 0; record.AreaMining = (c.Option & 512) != 0;
                record.VeinLimit = Math.Clamp(c.Slot * 4, 4, 160); return "Success";
            default: return "Denied";
        }
    }
    public static bool BladesUnlocked(Player player)=>player.GetModPlayer<RelicTrainingPlayer>().Equipped.Any(item=>Content.RelicTrainingItem.TryId(item,out var id)&&
        FusionCatalog.Grants(id,RelicId.GilgameshBelt)&&item.GetGlobalItem<Content.RelicTrainingItem>().StateFor(RelicId.GilgameshBelt).Level>=100);
    private static bool MoveStack(Item source,ref Item destination,int limit)
    {
        if(source.IsAir)return false;
        int count=Math.Min(source.stack,limit);
        if(destination.IsAir){destination=ItemLoader.TransferWithLimit(source,count);if(source.stack<=0)source.TurnToAir();return !destination.IsAir;}
        if(destination.type!=source.type||destination.stack>=destination.maxStack||!ItemLoader.CanStack(destination,source))return false;
        ItemLoader.StackItems(destination,source,out int moved,false,Math.Min(count,destination.maxStack-destination.stack));
        if(source.stack<=0)source.TurnToAir();return moved>0;
    }
    private static bool FitsItem(Item item){using var stream=new MemoryStream();TagIO.ToStream(ItemIO.Save(item),stream);return stream.Length<=48000;}
    private static bool Fits(RelicVault vault)
    { using var stream = new MemoryStream(); TagIO.ToStream(SaveVault(vault), stream); return stream.Length <= 1000000; }
    public static int ReforgeCost(Item item, Player player) => (int)Math.Clamp((long)(Math.Max(10000L, (long)item.value * 3) *
        (1 - Math.Clamp(player.GetModPlayer<ExpandedRelicPlayer>().Value(PassiveKind.ReforgeDiscount) + player.GetModPlayer<AuthorityPlayer>().CraftDiscount, 0, .65f))), 1, int.MaxValue);
    public static long UpgradeCost(Player player, Item item, int level) => Math.Max(1000L, (long)(Math.Max(10000L, item.value / 2L) * (Math.Clamp(level, 0, 10) + 1) * (1 - player.GetModPlayer<AuthorityPlayer>().CraftDiscount)));
    public static bool Pay(Player player, long price)
    {
        long total = 0; var spaces = new List<int>();
        for (int i = 0; i < 58; i++)
        {
            Item item = player.inventory[i]; int denomination = item.type - ItemID.CopperCoin;
            if (item.IsAir || denomination >= 0 && denomination <= 3)
            { spaces.Add(i); if (!item.IsAir) total += WorkbenchRules.CoinValue(denomination) * item.stack; }
        }
        long[] change = WorkbenchRules.Change(total, price); if (change == null) return false;
        var replacements = new List<Item>();
        for (int d = 3; d >= 0; d--)
            while (change[d] > 0)
            {
                Item coin = new(ItemID.CopperCoin + d); coin.stack = (int)Math.Min(coin.maxStack, change[d]); change[d] -= coin.stack; replacements.Add(coin);
                if (replacements.Count > spaces.Count) return false;
            }
        for (int i = 0; i < spaces.Count; i++)
        { player.inventory[spaces[i]] = i < replacements.Count ? replacements[i] : new Item(); SyncInventory(player, spaces[i]); }
        return true;
    }
    public static void SyncInventory(Player player, int slot)
    {
        if (Main.netMode == NetmodeID.Server)
        {
            RelicWorkbenchNetwork.InventoryChanged(player, slot);
            NetMessage.SendData(MessageID.SyncEquipment, number: player.whoAmI, number2: slot);
        }
    }
}

public sealed class MythicInscription : GlobalItem
{
    public override bool InstancePerEntity => true;
    public int Level;
    public override void SaveData(Item item, TagCompound tag) { if (Level > 0) tag["level"] = Level; }
    public override void LoadData(Item item, TagCompound tag) => Level = Math.Clamp(tag.GetInt("level"), 0, 10);
    public override void NetSend(Item item, BinaryWriter writer) => writer.Write((byte)Level);
    public override void NetReceive(Item item, BinaryReader reader) => Level = Math.Clamp((int)reader.ReadByte(), 0, 10);
    public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage) { if (Level > 0) damage += Level * .02f; }
    public override void UpdateEquip(Item item, Player player)
    { if (item.defense > 0 && Level > 0) player.statDefense += Level; }
    public override void UpdateAccessory(Item item, Player player, bool hideVisual) { if (Level > 0) player.statDefense += Math.Max(1, Level / 2); }
    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    { if (Level > 0) tooltips.Add(new TooltipLine(Mod, "Inscription", Terraria.Localization.Language.GetTextValue("Mods.MythicRelicsTerraria.UI.InscriptionLevel", Level))); }
}
