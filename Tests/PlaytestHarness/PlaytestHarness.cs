using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using Mono.Cecil.Cil;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using MythicRelicsTerraria.UI;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.GameContent.UI.Elements;
using Terraria.DataStructures;
using Terraria.Localization;

namespace PlaytestHarness;

public sealed class PlaytestHarness : Mod { }

// A separate, opt-in test mod. Never enabled in the player's normal profile.
public sealed class PlaytestSystem : ModSystem
{
    private string role, area;
    private int handled, ticks, pendingId, wait;
    private JsonElement command;
    private readonly List<object> checks = new();
    private int batch = -1, batchFrame;
    private string screenshot;
    private int screenshotFrames;
    private bool quitAfterResult;
    private int holdFrames;
    private string holdArea;
    private int holdSlot;
    public bool BatchActive => batch >= 0;
    private bool Enabled => role != null;
    private static readonly BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    public override void Load()
    {
        if (!Program.LaunchParameters.TryGetValue("-mythicplaytest", out role)) return;
        area = Path.GetFullPath(Main.SavePath);
        if (!area.Contains(Path.DirectorySeparatorChar + ".artifacts" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Playtest requires a disposable .artifacts profile");
        Directory.CreateDirectory(area);
        if(role=="solo")IL_Main.DoUpdate+=BackgroundSolo;
    }
    private void BackgroundSolo(ILContext il)
    {
        var cursor=new ILCursor(il);
        if(!cursor.TryGotoNext(MoveType.After,instruction=>instruction.MatchStsfld<Main>(nameof(Main.hasFocus))))throw new InvalidOperationException("Unsupported solo pause hook");
        cursor.Emit(OpCodes.Ldc_I4_1);cursor.Emit(OpCodes.Stsfld,typeof(Main).GetField(nameof(Main.hasFocus)));
    }
    public override void Unload(){if(role=="solo")IL_Main.DoUpdate-=BackgroundSolo;}
    public override void PostSetupContent()
    {
        if (!Enabled) return;
        var types = new[] { typeof(PlayerFileData), typeof(Player), typeof(Recipe), typeof(Main), typeof(Netplay) };
        File.WriteAllText(Path.Combine(area, "api.json"), JsonSerializer.Serialize(types.ToDictionary(t => t.FullName,
            t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance).Where(m =>
                m.Name.Contains("Save") || m.Name.Contains("Create") || m.Name.Contains("Craft") || m.Name.Contains("Recipe") || m.Name.Contains("Connect") || m.Name.Contains("Join")).Select(m => m.ToString()).ToArray())));
    }
    public override void PostAddRecipes()
    {
        if(Enabled&&!Main.dedServ&&!Program.LaunchParameters.ContainsKey("-join"))
        _=System.Threading.Tasks.Task.Run(async()=>
        {
            var loading=typeof(ModLoader).GetField("isLoading",BindingFlags.Static|BindingFlags.NonPublic);
            for(int i=0;i<600;i++)
            {
                if(!(bool)loading.GetValue(null))break;
                await System.Threading.Tasks.Task.Delay(100);
            }
            await System.Threading.Tasks.Task.Delay(1000);
            Main.QueueMainThreadAction(()=>{if(!booted){booted=true;BootClient();}});
        });
    }
    private bool booted;
    private int bootTicks;
    public override void PostUpdateInput()
    {
        if (!Enabled || Main.dedServ || booted || !Main.gameMenu || Main.menuMode != 0 || ++bootTicks < 60) return;
        booted = true; BootClient();
    }
    private void BootClient()
    {
        Main.QueueMainThreadAction(() =>
        {
        Directory.CreateDirectory(Main.PlayerPath);
        string name = role == "client-a" ? "MythicA" : role == "client-b" ? "MythicB" : "MythicSolo";
        string path = Path.Combine(Main.PlayerPath, name + ".plr");
        PlayerFileData file;
        if (File.Exists(path)) file = Player.GetFileData(path, false);
        else
        {
            Player player = new() { name = name, statLifeMax = 500, statLife = 500, statManaMax = 200, statMana = 200 };
            player.inventory[0] = new(ItemID.TerraBlade); player.inventory[1] = new(ItemID.IronPickaxe);
            player.inventory[2] = new(ItemID.Wood, 77); player.inventory[3] = new(ItemID.IronHelmet);
            player.inventory[54] = new(ItemID.PlatinumCoin, 500);
            RelicId[] available = { RelicId.CreationAuthority, RelicId.CelestialAuthority, RelicId.DeathAuthority, RelicId.IllusionAuthority,
                RelicId.ArsenalAuthority, RelicId.TsukumogamiArmor, RelicId.TsukumogamiSword, RelicId.DioscuriBond, RelicId.DivineSpark };
            for (int i = 0; i < available.Length; i++) player.inventory[10 + i] = new(FusionRecipes.ItemType(available[i]));
            file = PlayerFileData.CreateAndSave(player);
        }
        file = Player.GetFileData(file.Path, false);
        file.SetAsActive();
        if (role == "solo")
        { Main.LoadWorlds(); Main.WorldList.First(world => Path.GetFullPath(world.Path).StartsWith(area + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)).SetAsActive(); WorldGen.playWorld(); }
        else
        { Netplay.SetRemoteIP("127.0.0.1"); Netplay.ListenPort = 17889; Main.menuMode = 10; Netplay.StartTcpClient(); }
        Write("prepared.json", new { role, path });
        });
    }
    public override void OnWorldLoad()
    {
        if (!Enabled) return;
        ticks = 0;
        if (Main.dedServ || role == "solo")
        {
            Main.hardMode = NPC.downedMoonlord = NPC.downedGolemBoss = NPC.downedPlantBoss = true;
            NPC.downedBoss1=NPC.downedBoss2=NPC.downedBoss3=true;
            NPC.downedMechBoss1 = NPC.downedMechBoss2 = NPC.downedMechBoss3 = true;
        }
    }
    private void Write(string file, object value) => File.WriteAllText(Path.Combine(area, file), JsonSerializer.Serialize(value));
    private void Check(bool ok, string name, object detail = null) => checks.Add(new { ok, name, detail });
    private static object Get(object instance, string field) => instance.GetType().GetField(field, Members)?.GetValue(instance);
    private static void Call(object instance, string method, params object[] args) => instance.GetType().GetMethod(method, Members)?.Invoke(instance, args);
    public override void PostUpdateEverything()
    {
        if (!Enabled || !Main.dedServ && Main.gameMenu) return;
        ticks++;
        try
        {
            if (!Main.dedServ)
            {
                var p = Main.LocalPlayer;
                p.statLife = p.statLifeMax2; p.statMana = p.statManaMax2; p.immune = true; p.immuneTime = 60;
                p.position = new Vector2(Main.spawnTileX * 16, Main.spawnTileY * 16 - 80); p.velocity = Vector2.Zero;
                Main.autoPause = false;
                if (batch >= 0) RunBatch();
            }
            if (ticks % 60 == 0) Write("heartbeat.json", Snapshot());
            if(holdFrames>0)RunHeldRight();
            if (pendingId != 0 && batch < 0 && --wait <= 0) { Finish(); return; }
            if (pendingId != 0 || batch >= 0) return;
            string path = Path.Combine(area, "command.json"); if (!File.Exists(path)) return;
            JsonElement parsed; try { parsed = JsonDocument.Parse(File.ReadAllText(path)).RootElement.Clone(); } catch (JsonException) { return; } catch (IOException) { return; }
            int id = parsed.GetProperty("id").GetInt32(); if (id <= handled) return;
            command = parsed; handled = pendingId = id; checks.Clear(); Execute(); wait = Math.Max(30,holdFrames+5);
        }
        catch (Exception error)
        {
            Check(false, "exception", error.ToString()); batch = -1;holdFrames=0;
            Write("result.json", new { id = pendingId, role, checks }); pendingId = 0;
        }
    }
    private string Arg(string name, string fallback = "") => command.TryGetProperty(name, out var value) ? value.GetString() : fallback;
    private int Number(string name, int fallback = 0) => command.TryGetProperty(name, out var value) ? value.GetInt32() : fallback;
    private UIElement StorageCell(object menu,string area,int slot)=>Descendants((UIElement)menu).First(e=>e.GetType().Name=="RelicItemSlot"&&(string)e.GetType().GetProperty("SlotArea").GetValue(e)==area&&(int)e.GetType().GetProperty("SlotIndex").GetValue(e)==slot);
    private void RunHeldRight()
    {
        var menu=Get(ModContent.GetInstance<RelicWorkbenchUI>(),"menu");
        UIElement cell=StorageCell(menu,holdArea,holdSlot);
        bool previousRight=Main.mouseRight,previousRelease=Main.mouseRightRelease;
        try
        {
            cell.MouseOver(new UIMouseEvent(cell,cell.GetDimensions().Center()));
            Main.mouseRight=true;Main.mouseRightRelease=false;
            // Traverse the actual root and its children. Direct click tests do not exercise
            // a repeat callback rebuilding its parent during UIElement.Update enumeration.
            ((UIElement)menu).Update(new GameTime());
            if(--holdFrames==0)Check(true,"held_right_completed_without_ui_exception");
        }
        finally{Main.mouseRight=previousRight;Main.mouseRightRelease=previousRelease;}
    }
    private void Execute()
    {
        string op = Arg("op");
        if (op == "snapshot") return;
        if(op=="hold_slot")
        {holdArea=Arg("area","vault");holdSlot=Number("slot");holdFrames=Math.Clamp(Number("frames",45),1,180);return;}
        if(op=="loot")
        {
            Player owner=Main.player.First(p=>p.active);
            var before=Main.item.Select(i=>i.active&&RelicTrainingItem.TryId(i,out _)).ToArray();
            int index=NPC.NewNPC(new EntitySource_Misc("MythicLootFixture"),(int)owner.position.X,(int)owner.position.Y,ModContent.NPCType<PlaytestTarget>());
            NPC npc=Main.npc[index];npc.value=10000;npc.boss=true;npc.StrikeInstantKill();
            var drops=Main.item.Where((item,i)=>item.active&&!before[i]&&RelicTrainingItem.TryId(item,out _)).ToArray();
            Check(drops.Length==1&&drops.All(item=>RelicTrainingItem.TryId(item,out var id)&&RelicAcquisition.All.ContainsKey(id)),"native_exploration_loot_hook");return;
        }
        if(op=="cursor")
        {RelicCursorNetwork.Request(Enum.Parse<RelicWorkbench>(Arg("kind")),Number("slot"),Number("one")!=0,Number("blade")!=0);return;}
        if(op=="cursor_replay")
        {
            var old=(WorkbenchCommand)typeof(RelicCursorNetwork).GetField("pending",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
            var packet=ModLoader.GetMod("MythicRelicsTerraria").GetPacket();RelicWire.Write(packet,new(RelicMessage.Workbench,(byte)Main.myPlayer,Command:old));packet.Send();return;
        }
        if(op=="inventory_button")
        {
            RelicMenus.CloseAll();Main.playerInventory=true;
            var root=(UIElement)Get(ModContent.GetInstance<RelicAccessButtons>(),"state");
            root.Update(new GameTime());
            var button=Descendants(root).OfType<UITextPanel<string>>().First(e=>e.Text.Contains(Arg("text"),StringComparison.Ordinal));
            button.LeftClick(new UIMouseEvent(button,button.GetDimensions().Center()));return;
        }
        if(op=="cell")
        {
            var menu=Get(ModContent.GetInstance<RelicWorkbenchUI>(),"menu");
            var kind=(RelicWorkbench)Get(menu,"kind");int count=RelicWorkbenchSystem.VisibleStorageSlots(Main.LocalPlayer,kind);
            int offset=Arg("area")=="inventory"?count:Arg("area")=="blade"?count+50:0;
            var cell=Descendants((UIElement)menu).First(e=>e.GetType().Name=="RelicItemSlot"&&(string)e.GetType().GetProperty("SlotArea").GetValue(e)==Arg("area")&&(int)e.GetType().GetProperty("SlotIndex").GetValue(e)==Number("slot"));
            var ev=new UIMouseEvent(cell,cell.GetDimensions().Center());if(Number("one")!=0)cell.RightClick(ev);else cell.LeftClick(ev);
            Check(true,"cell_event",new{area=Arg("area"),slot=Number("slot"),cursor=Main.mouseItem.type,inventory=Main.LocalPlayer.inventory[Number("slot")].type,shift=Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftShift)});
            screenshot=Arg("capture","cursor");return;
        }
        if (op == "scale") { typeof(Main).GetField("_uiScaleWanted",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,Number("percent",100)/100f);Main.FixUIScale(); return; }
        if (op == "combat")
        {
            NPC.NewNPC(new EntitySource_Misc("MythicPlaytest"), Main.spawnTileX * 16 + 220, Main.spawnTileY * 16 - 80, ModContent.NPCType<PlaytestTarget>());
            return;
        }
        if (op == "hurt")
        {
            Main.LocalPlayer.immune = false; Array.Clear(Main.LocalPlayer.hurtCooldowns);
            Main.LocalPlayer.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral("Mythic playtest")), 10000, 0); return;
        }
        if (op == "quit") { Player.SavePlayer(Main.ActivePlayerFileData); quitAfterResult = true; return; }
        if (op == "click")
        {
            var menu = Menus().First(m => (bool?)(m.menu.GetType().GetProperty("Visible", Members)?.GetValue(m.menu) ?? Get(m.menu,"open")) == true);
            var element = Descendants((UIElement)menu.menu).OfType<UITextPanel<string>>().First(e => e.Text.Contains(Arg("text"), StringComparison.Ordinal));
            element.LeftClick(new UIMouseEvent(element, element.GetDimensions().Center())); return;
        }
        if(op=="training")
        {
            Item item=Main.LocalPlayer.armor[3];RelicTrainingItem.TryId(item,out var id);
            RelicTrainingSystem.Request(item,Enum.Parse<TrainingOperation>(Arg("action")),Number("node"),command.TryGetProperty("source",out var source)?Enum.Parse<RelicId>(source.GetString()):id);return;
        }
        if(op=="fixture_item")
        {
            Player player=Main.dedServ?Main.player.First(p=>p.active&&p.name==Arg("player")):Main.LocalPlayer;
            int slot=Number("slot",2);int type=Enum.TryParse<RelicId>(Arg("item"),out var relic)?FusionRecipes.ItemType(relic):ItemID.Search.GetId(Arg("item","Wood"));player.inventory[slot]=new(type,Number("stack",77));
            RelicWorkbenchSystem.SyncInventory(player,slot);RelicWorkbenchNetwork.Sync(player);return;
        }
        if(op=="fixture_training")
        {
            Player player=Main.dedServ?Main.player.First(p=>p.active&&p.name==Arg("player")):Main.LocalPlayer;
            Item item=player.armor[3];RelicTrainingItem.TryId(item,out var id);var data=item.GetGlobalItem<RelicTrainingItem>();
            data.Training.Award(Number("xp",4970),TrainingCatalog.All[id]);
            player.GetModPlayer<RelicTrainingPlayer>().Award(10);RelicTrainingLedger.Remember(item,true);RelicTrainingSystem.Sync(player,item);return;
        }
        if(op=="select_inventory")
        {var menu=Get(ModContent.GetInstance<RelicWorkbenchUI>(),"menu");menu.GetType().GetField("selectedInventory",Members).SetValue(menu,Number("slot"));Call(menu,"Refresh");return;}
        if (op == "batch") { batch = batchFrame = 0; wait = int.MaxValue; return; }
        if (op == "ui")
        {
            if(Arg("relic")=="Journal"){ModContent.GetInstance<RelicJournalSystem>().Open();}
            else if (Arg("relic") == "Effects")
            { Main.playerInventory = true; Call(Get(ModContent.GetInstance<EffectMenuSystem>(), "menu"), "Open"); }
            else RelicInteractionSystem.Open(Main.LocalPlayer, Enum.Parse<RelicId>(Arg("relic")));
            screenshot = Arg("capture", "ui"); return;
        }
        if (op == "close")
        {
            foreach (object menu in Menus().Select(m => m.menu)) Call(menu, "Close");
            Main.playerInventory = false; return;
        }
        if (op == "equip")
        {
            RelicId relic = Enum.Parse<RelicId>(Arg("relic"));
            Main.LocalPlayer.armor[3] = new(FusionRecipes.ItemType(relic));
            NetMessage.SendData(MessageID.SyncEquipment, number: Main.myPlayer, number2: 59 + 3); return;
        }
        if (op == "toggle")
        { var r = Main.LocalPlayer.GetModPlayer<RelicPlayer>(); r.Preferences.Set(Enum.Parse<EffectId>(Arg("effect")), Number("enabled") != 0); return; }
        if (op == "workbench")
        {
            var kind = Enum.Parse<RelicWorkbench>(Arg("kind")); var player = Main.LocalPlayer; int slot = Number("inventory", 2);
            Item item = player.inventory[slot]; var vault = kind == RelicWorkbench.Hermes ? RelicWorkbenchSystem.Instance.Shared : RelicWorkbenchSystem.Instance.For(player);
            RelicWorkbenchNetwork.Request(new(kind, Enum.Parse<WorkbenchOperation>(Arg("action")), vault.Revision, slot,
                Number("slot"), Number("option"), item.type, item.prefix, item.stack, RelicWorkbenchSystem.Fingerprint(item))); return;
        }
        if (op == "interaction") { RelicInteractionSystem.Request(Enum.Parse<RelicInteraction>(Arg("action")), Number("target", -1)); return; }
        if (op == "save") { if (Main.dedServ) WorldFile.SaveWorld(); else Player.SavePlayer(Main.ActivePlayerFileData); return; }
        if (op == "craft") { Craft(); return; }
        throw new InvalidDataException("Unknown playtest operation " + op);
    }
    private void RunBatch()
    {
        var rows = RelicRuntimeCatalog.All.OrderBy(r => r.CatalogNumber).ToArray();
        if (batch >= rows.Length) { batch = -1; wait = 1; return; }
        var row = rows[batch]; var player = Main.LocalPlayer;
        if (batchFrame++ == 0)
        {
            player.armor[3] = new(FusionRecipes.ItemType(row.Id));
            NetMessage.SendData(MessageID.SyncEquipment, number: Main.myPlayer, number2: 62);
            player.controlUseItem = true; player.selectedItem = 0;
        }
        if (batchFrame < 24) return;
        var relics = player.GetModPlayer<RelicPlayer>();
        Check(FusionCatalog.SourcesFor(row.Id).All(source => EffectCatalog.ByRelic[source].All(relics.Enabled)), "equipped_" + row.Id);
        Check(player.statLifeMax2 > 0 && player.statManaMax2 >= 0 && float.IsFinite(player.moveSpeed), "attributes_" + row.Id);
        var art = ModContent.Request<Texture2D>(RelicArtCatalog.Get(row.Id).TexturePath, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
        Check(art.Width == 48 && art.Height == 48, "texture_" + row.Id);
        Write("batch-progress.json", new { completed = batch + 1, total = rows.Length, failed = checks.Count(c => JsonSerializer.Serialize(c).Contains("\"ok\":false")) });
        batch++; batchFrame = 0;
    }
    private void Craft()
    {
        if(!FusionCatalog.ById.ContainsKey(Enum.Parse<RelicId>(Arg("relic")))){CraftCommon();return;}
        var id = Enum.Parse<RelicId>(Arg("relic")); var fusion = FusionCatalog.ById[id]; var player = Main.LocalPlayer;
        for (int i = 20; i < 50; i++) player.inventory[i] = new();
        int slot = 20; foreach (var component in fusion.Components) player.inventory[slot++] = new(FusionRecipes.ItemType(component));
        player.inventory[slot++] = new(ItemID.LunarBar, 10); player.inventory[slot++] = new(ItemID.Search.GetId(fusion.Fragment), 20);
        var spark = new Item(FusionRecipes.ItemType(RelicId.DivineSpark)); spark.GetGlobalItem<DivineSparkProgress>().Stage = 7; player.inventory[slot++] = spark;
        player.adjTile[TileID.LunarCraftingStation] = true;
        Recipe.FindRecipes(); var recipe = Main.recipe.Take(Recipe.numRecipes).Single(r => r.createItem.type == FusionRecipes.ItemType(id));
        Check(Terraria.ModLoader.RecipeLoader.RecipeAvailable(recipe), "fusion_available_" + id);
        // The native crafting entry point is selected from the installed API, never simulated by consuming items here.
        Main.mouseItem = new(); Main.CraftItem(recipe);
        Check(Main.mouseItem.type == FusionRecipes.ItemType(id), "native_craft_result_" + id);
        Check(fusion.Components.All(c => !player.inventory.Any(i => i.type == FusionRecipes.ItemType(c))), "components_consumed_" + id);
        Check(spark.stack == 1 && spark.GetGlobalItem<DivineSparkProgress>().Stage == 7, "catalyst_preserved_" + id);
    }
    private void CraftCommon()
    {
        var id=Enum.Parse<RelicId>(Arg("relic"));var player=Main.LocalPlayer;
        for(int i=20;i<50;i++)player.inventory[i]=new();
        int cost=RelicAcquisition.CraftCost(id),fragmentType=ModContent.ItemType<DivineFragment>();player.inventory[20]=new(fragmentType,cost);
        int before=player.inventory.Where(item=>item.type==fragmentType).Sum(item=>item.stack);
        foreach(int station in new[]{TileID.Anvils,TileID.MythrilAnvil,TileID.LunarCraftingStation})player.adjTile[station]=true;
        Recipe.FindRecipes();var recipe=Main.recipe.Take(Recipe.numRecipes).Single(r=>r.createItem.type==FusionRecipes.ItemType(id));
        bool available=RecipeLoader.RecipeAvailable(recipe);Check(available,"fragment_recipe_available_"+id);if(!available)return;
        Main.mouseItem=new();Main.CraftItem(recipe);
        Check(Main.mouseItem.type==FusionRecipes.ItemType(id),"native_fragment_craft_"+id);
        Check(player.inventory.Where(item=>item.type==fragmentType).Sum(item=>item.stack)==before-cost,"fragment_cost_consumed_"+id);
    }
    private IEnumerable<(string name, object menu)> Menus()
    {
        yield return ("Journal",Get(ModContent.GetInstance<RelicJournalSystem>(),"menu"));
        yield return ("Effects", Get(ModContent.GetInstance<EffectMenuSystem>(), "menu"));
        yield return ("Workbench", Get(ModContent.GetInstance<RelicWorkbenchUI>(), "menu"));
        yield return ("Selection", Get(ModContent.GetInstance<RelicSelectionSystem>(), "menu"));
        yield return ("Fusion", Get(ModContent.GetInstance<FusionInterfaceMenu>(), "state"));
    }
    private static IEnumerable<UIElement> Descendants(UIElement root)
    {
        yield return root;
        var children = typeof(UIElement).GetField("Elements", Members)?.GetValue(root) as IEnumerable<UIElement>;
        if (children != null) foreach (UIElement child in children) foreach (var element in Descendants(child)) yield return element;
    }
    private object Snapshot() => new
    {
        role, ticks, mode = Main.netMode, rendered = frames, viewport = new { width = Main.screenWidth / Main.UIScale, height = Main.screenHeight / Main.UIScale },
        targets = Enumerable.Range(0, Main.maxNPCs).Select(i => Main.npc[i]).Where(n => n.active && n.ModNPC is PlaytestTarget).Select(n => new { hits = ((PlaytestTarget)n.ModNPC).Hits, life = n.life }).ToArray(),
        players = Enumerable.Range(0, Main.maxPlayers).Select(i => Main.player[i]).Where(p => p.active).Select(p => new { index = p.whoAmI, p.name, ready = p.GetModPlayer<RelicPlayer>().NetworkReady,
            trainingReady=p.GetModPlayer<RelicTrainingPlayer>().TrainingReady,
            identity = p.GetModPlayer<RelicPlayer>().Identity, equipped = p.armor[3].ModItem?.Name,
            effects = p.GetModPlayer<RelicPlayer>().Equipped.Mask.ToString(), disabled = p.GetModPlayer<RelicPlayer>().Preferences.DisabledMask.ToString(),
            bond = p.GetModPlayer<ExpandedRelicPlayer>().BondPartner, offer = p.GetModPlayer<ExpandedRelicPlayer>().PendingOffer,
            morph = p.GetModPlayer<ExpandedRelicPlayer>().MorphType, timers = p.GetModPlayer<ExpandedRelicPlayer>().Timers.Saved().ToArray(),
            phoenix = p.GetModPlayer<RelicSurvivalPlayer>().State.PhoenixTicks,
            inventory = p.inventory.Take(59).Select((item, slot) => new { slot, item.type, item.stack, item.prefix, name = item.ModItem?.Name,
                inscription = item.TryGetGlobalItem<MythicInscription>(out var upgrade) ? upgrade.Level : 0 }).Where(x => x.type != 0).ToArray(),
            training=p.GetModPlayer<RelicTrainingPlayer>().AccessibleItems().Select(item=>{RelicTrainingItem.TryId(item,out var id);var data=item.GetGlobalItem<RelicTrainingItem>();return new {id=id.ToString(),identity=data.Identity,level=data.Training.Level,xp=data.Training.Experience,spent=data.Training.Spent,cooldowns=data.Cooldowns,components=data.Components.ToDictionary(pair=>pair.Key.ToString(),pair=>pair.Value.Experience)};}).ToArray(),
            blades=Main.projectile.Count(projectile=>projectile.active&&projectile.owner==p.whoAmI&&projectile.ModProjectile is MythicRelicsTerraria.Content.Projectiles.ArsenalBlade),
            pool=p.GetModPlayer<RelicTrainingPlayer>().ExperiencePool, knowledge=p.GetModPlayer<RelicTrainingPlayer>().Knowledge.Select(id=>id.ToString()).ToArray(),
            vaultRevision = RelicWorkbenchSystem.Instance.For(p).Revision,
            vault = RelicWorkbenchSystem.Instance.For(p).Items.Select((item, slot) => new { slot, item.type, item.stack }).Where(x => x.type != 0).ToArray()
        }).ToArray(),
        cursor=Main.dedServ?null:new{Main.mouseItem.type,Main.mouseItem.stack,pending=RelicCursorNetwork.Pending},
        hudLoaded=ModLoader.GetMod("MythicRelicsTerraria").GetContent<ModSystem>().Any(system=>system is RelicPowerHud),
        sharedRevision = RelicWorkbenchSystem.Instance.Shared.Revision,
        shared = RelicWorkbenchSystem.Instance.Shared.Items.Select((item, slot) => new { slot, item.type, item.stack }).Where(x => x.type != 0).ToArray(),
        menus = Main.dedServ ? null : Menus().Select(m => new { m.name, visible = (bool?)(m.menu.GetType().GetProperty("Visible", Members)?.GetValue(m.menu) ?? Get(m.menu, "open")),
            status=Get(m.menu,"status") as string,
            slots = Descendants((UIElement)m.menu).Count(e=>e.GetType().Name=="RelicItemSlot"),
            paragraphs=Descendants((UIElement)m.menu).Where(e=>e.GetType().Name=="RelicParagraph").Select(e=>Get(e,"text")).ToArray(),
            panel = (Get(m.menu, "panel") as UIElement)?.GetDimensions().ToRectangle().ToString(),
            rows = Descendants((UIElement)m.menu).OfType<UIList>().Select(list => (Get(list,"_items") as IEnumerable<UIElement>)?.Select(e => e is UITextPanel<string> text ? text.Text : e.GetType().Name).ToArray()).ToArray() }).ToArray()
    };
    private void Finish()
    { Write("result.json", new { id = pendingId, role, checks, state = Snapshot() }); pendingId = 0; if (quitAfterResult) Main.instance.Exit(); }
    private int frames;
    public override void PostDrawInterface(SpriteBatch spriteBatch)
    {
        if (!Enabled || Main.gameMenu) return;
        frames++;
        if (screenshot == null){screenshotFrames=0;return;}if(++screenshotFrames<4)return;
        // Save a UI render from the game's own graphics device for visual inspection.
        try
        {
            var device = Main.instance.GraphicsDevice; var data = new Color[device.PresentationParameters.BackBufferWidth * device.PresentationParameters.BackBufferHeight];
            device.GetBackBufferData(data);
            using var image = new Texture2D(device, device.PresentationParameters.BackBufferWidth, device.PresentationParameters.BackBufferHeight);
            image.SetData(data); using var output = File.Create(Path.Combine(area, screenshot + ".png")); image.SaveAsPng(output, image.Width, image.Height);
        }
        catch (Exception error) { Write("capture-error.json", new { error = error.ToString() }); }
        screenshot = null;screenshotFrames=0;
    }
}

public sealed class PlaytestControls : ModPlayer
{
    public override void SetControls()
    {
        if (Player.whoAmI == Main.myPlayer && Program.LaunchParameters.ContainsKey("-mythicplaytest") && ModContent.GetInstance<PlaytestSystem>().BatchActive)
        { Player.controlUseItem = true; Player.selectedItem = 0; Main.mouseX = (int)(Main.spawnTileX*16+220-Main.screenPosition.X); Main.mouseY=(int)(Main.spawnTileY*16-80-Main.screenPosition.Y); }
    }
}

public sealed class PlaytestTarget : ModNPC
{
    public int Hits;
    public override string Texture => "Terraria/Images/NPC_1";
    public override void SetDefaults()
    { NPC.width=32; NPC.height=24; NPC.lifeMax=1000000; NPC.damage=0; NPC.defense=0; NPC.knockBackResist=0; NPC.aiStyle=-1; NPC.noGravity=true; NPC.noTileCollide=true; }
    public override void AI()
    { NPC.Center=new Vector2(Main.spawnTileX*16+220,Main.spawnTileY*16-80); NPC.life=NPC.lifeMax; NPC.velocity=Vector2.Zero; }
    public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => Hits++;
    public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => Hits++;
}
