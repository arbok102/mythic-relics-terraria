using System;
using System.IO;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.UI;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicWorkbenchNetwork : ModSystem
{
    private static int outgoing, incoming = -1;
    private static byte[][] pending;
    private static ulong expires;
    private static readonly ulong[] nextRequest = new ulong[256];
    private static readonly System.Collections.Generic.HashSet<int>[] changedInventory = Enumerable.Range(0, 256)
        .Select(_ => new System.Collections.Generic.HashSet<int>()).ToArray();
    public static void InventoryChanged(Player player, int slot)
    {
        if (Main.netMode == NetmodeID.Server && slot >= 0 && slot < 59) changedInventory[player.whoAmI].Add(slot);
    }
    public static void Request(WorkbenchCommand command)
    {
        Player player = Main.LocalPlayer;
        if (Main.netMode == NetmodeID.SinglePlayer)
        {
            string status = RelicWorkbenchSystem.Instance.Execute(player, command);
            ModContent.GetInstance<RelicWorkbenchUI>().Result(status); return;
        }
        if (player.GetModPlayer<RelicPlayer>().NetworkReady)
            RelicNetwork.Send(new(RelicMessage.Workbench, (byte)player.whoAmI, Command: command));
    }
    public static void Receive(RelicPacket packet, int sender)
    {
        if (Main.netMode == NetmodeID.Server)
        {
            if (packet.Kind != RelicMessage.Workbench || sender != packet.Player) return;
            Player player = Main.player[sender];
            if (!player.GetModPlayer<RelicPlayer>().NetworkReady) return;
            if(RelicCursorNetwork.IsMove(packet.Command.Operation)||packet.Command.Operation==WorkbenchOperation.CursorAck)
            {RelicCursorNetwork.Server(player,packet.Command);return;}
            if(RelicCursorNetwork.PendingFor(player)||Main.GameUpdateCount < nextRequest[sender])return;
            nextRequest[sender] = Main.GameUpdateCount + 6;
            string status = RelicWorkbenchSystem.Instance.Execute(player, packet.Command);
            Sync(player, packet.Command.Workbench, status);
            return;
        }
        if (Main.netMode != NetmodeID.MultiplayerClient || packet.Kind != RelicMessage.VaultChunk || packet.Player != Main.myPlayer) return;
        if (Main.GameUpdateCount > expires) { incoming = -1; pending = null; }
        if (packet.Sequence < incoming) return;
        if (packet.Sequence != incoming)
        { incoming = packet.Sequence; pending = new byte[packet.Argument][]; expires = Main.GameUpdateCount + 600; }
        if (pending == null || pending.Length != packet.Argument) return;
        pending[packet.Target] = packet.Body;
        if (pending.Any(part => part == null)) return;
        using var stream = new MemoryStream(); foreach (byte[] part in pending) stream.Write(part);
        pending = null; stream.Position = 0;
        try
        {
            TagCompound tag = TagIO.FromStream(stream);
            int kind = tag.GetInt("kind"); if (kind < 0 || kind > 8||!RelicCursorNetwork.Accept(tag)) return;
            var vault = RelicWorkbenchSystem.LoadVault(tag.GetCompound("vault"));
            // Normal equipment sync can be ignored for the owning client. Apply the committed
            // transaction's changed slots before acknowledging it to the UI, including GlobalItem data.
            var updates = tag.GetList<TagCompound>("inventory");
            if (updates.Count > 59 || updates.Any(update => update.GetInt("slot") < 0 || update.GetInt("slot") >= 59) ||
                updates.Select(update => update.GetInt("slot")).Distinct().Count() != updates.Count) return;
            var items = updates.Select(update => (slot: update.GetInt("slot"), item: ItemIO.Load(update.GetCompound("item")))).ToArray();
            foreach (var update in items) Main.LocalPlayer.inventory[update.slot] = update.item;
            RelicWorkbenchSystem.Instance.ReceiveVault(Main.LocalPlayer, vault, kind == (int)RelicWorkbench.Hermes);
            foreach (string key in tag.GetList<string>("captured")) { int type = RelicCreatureRegistry.Resolve(key); if (type > 0) Main.LocalPlayer.GetModPlayer<ExpandedRelicPlayer>().Captured.Add(type); }
            foreach (string key in vault.Captures) { int type = RelicCreatureRegistry.Resolve(key); if (type > 0) Main.LocalPlayer.GetModPlayer<ExpandedRelicPlayer>().Captured.Add(type); }
            RelicCursorNetwork.Apply(tag);
            ModContent.GetInstance<RelicWorkbenchUI>().Result(tag.GetString("status"));
        }
        catch (IOException) { }
    }
    public static void Sync(Player player, RelicWorkbench kind = RelicWorkbench.Mining, string status = "Ready")
    {
        if (Main.netMode != NetmodeID.Server) return;
        var vault = kind == RelicWorkbench.Hermes ? RelicWorkbenchSystem.Instance.Shared : RelicWorkbenchSystem.Instance.For(player);
        using var stream = new MemoryStream();
        var changes = changedInventory[player.whoAmI];
        var data=new TagCompound { ["kind"] = (int)kind, ["status"] = status, ["vault"] = RelicWorkbenchSystem.SaveVault(vault),
            ["inventory"] = changes.OrderBy(slot => slot).Select(slot => new TagCompound { ["slot"] = slot, ["item"] = ItemIO.Save(player.inventory[slot]) }).ToList(),
            ["captured"] = player.GetModPlayer<ExpandedRelicPlayer>().Captured.Select(RelicCreatureRegistry.Key).ToList() };
        SendTag(player,data);changes.Clear();
    }
    public static void SendTag(Player player,TagCompound data)
    {
        if(Main.netMode!=NetmodeID.Server)return;
        using var stream=new MemoryStream();TagIO.ToStream(data,stream);
        byte[] bytes = stream.ToArray(); int chunks = (bytes.Length + 8999) / 9000;
        if (chunks > 128) return;
        int transfer = ++outgoing;
        for (int i = 0; i < chunks; i++)
            RelicNetwork.Send(new(RelicMessage.VaultChunk, (byte)player.whoAmI, transfer, Target: i, Argument: chunks,
                Body: bytes.Skip(i * 9000).Take(9000).ToArray()), player.whoAmI);
    }
    public override void OnWorldLoad() { incoming = -1; pending = null; expires = 0; Array.Clear(nextRequest); foreach (var changes in changedInventory) changes.Clear(); }
    public override void OnWorldUnload() => OnWorldLoad();
}
