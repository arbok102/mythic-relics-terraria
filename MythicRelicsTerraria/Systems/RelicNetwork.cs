using System;
using System.IO;
using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

internal static class RelicNetwork
{
    internal static void Send(RelicPacket data, int toWho = -1, int ignoreWho = -1)
    {
        ModPacket packet = ModContent.GetInstance<MythicRelicsTerraria>().GetPacket();
        RelicWire.Write(packet, data);
        packet.Send(toWho, ignoreWho);
    }
    public static void SendHello(Player player)
    {
        var relics = player.GetModPlayer<RelicPlayer>();
        Send(new(RelicMessage.Hello, (byte)player.whoAmI, Identity: relics.Identity,
            DisabledMask: relics.Preferences.DisabledMask, State: player.GetModPlayer<RelicSurvivalPlayer>().State.Snapshot,
            Timers: player.GetModPlayer<ExpandedRelicPlayer>().Timers.Snapshot(),
            Captures: player.GetModPlayer<ExpandedRelicPlayer>().Captured.Select(RelicCreatureRegistry.Key).ToArray()));
    }
    public static void SendPreferences(Player player)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            Send(new(RelicMessage.Preferences, (byte)player.whoAmI, DisabledMask: player.GetModPlayer<RelicPlayer>().Preferences.DisabledMask));
    }
    public static void SendRebirth(Player player) => Send(new(RelicMessage.Rebirth, (byte)player.whoAmI,
        ++player.GetModPlayer<RelicPlayer>().SentSequence));
    public static void SendBarrierHit(Player player, BarrierHit hit) => Send(new(RelicMessage.BarrierHit, (byte)player.whoAmI,
        ++player.GetModPlayer<RelicPlayer>().SentSequence, Damage: hit.Damage, LifeBefore: hit.LifeBefore, Dodgeable: hit.Dodgeable));
    public static void SendSnapshot(Player player, int toWho = -1, int ignoreWho = -1)
    {
        var relics = player.GetModPlayer<RelicPlayer>();
        Send(new(RelicMessage.Snapshot, (byte)player.whoAmI, relics.ReceivedSequence,
            DisabledMask: relics.Preferences.DisabledMask, State: player.GetModPlayer<RelicSurvivalPlayer>().State.Snapshot,
            Timers: player.GetModPlayer<ExpandedRelicPlayer>().Timers.Snapshot()), toWho, ignoreWho);
    }
    public static void Receive(BinaryReader reader, int whoAmI)
    {
        RelicPacket packet;
        try { packet = RelicWire.Read(reader); }
        catch (EndOfStreamException) { return; }
        catch (InvalidDataException) { return; }
        if (packet.Player >= Main.maxPlayers) return;
        Player player = Main.player[packet.Player];
        if (!player.active) return;
        var relics = player.GetModPlayer<RelicPlayer>();
        var survival = player.GetModPlayer<RelicSurvivalPlayer>().State;
        if(packet.Kind is RelicMessage.Training or RelicMessage.TrainingSync){RelicTrainingSystem.Receive(packet,whoAmI);return;}
        if (packet.Kind is RelicMessage.Workbench or RelicMessage.VaultChunk) { RelicWorkbenchNetwork.Receive(packet, whoAmI); return; }
        if (packet.Kind == RelicMessage.Interaction) { RelicInteractionSystem.Receive(packet, whoAmI); return; }
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            if (packet.Kind != RelicMessage.Snapshot) return;
            if (packet.Player == Main.myPlayer && packet.Sequence < relics.SentSequence) return;
            survival.ApplySnapshot(packet.State);
            if (!relics.NetworkReady) player.GetModPlayer<ExpandedRelicPlayer>().Timers.MergeFloor(packet.Timers);
            if (packet.Player != Main.myPlayer) relics.Preferences.DisabledMask = packet.DisabledMask;
            relics.NetworkReady = true;
            return;
        }
        if (Main.netMode != NetmodeID.Server || whoAmI != packet.Player || packet.Kind == RelicMessage.Snapshot) return;
        if (packet.Kind == RelicMessage.Hello)
        {
            if (!relics.NetworkReady)
            {
                foreach (Player other in Main.ActivePlayers)
                    if (other.whoAmI != player.whoAmI && other.GetModPlayer<RelicPlayer>().NetworkReady &&
                        other.GetModPlayer<RelicPlayer>().Identity == packet.Identity) return;
                relics.BindIdentity(packet.Identity);
                relics.Preferences.DisabledMask = packet.DisabledMask;
                survival.RestoreCooldowns(packet.State.PhoenixTicks, packet.State.GiantTicks);
                ModContent.GetInstance<RelicWorldSystem>().Ledger.Bind(relics.Identity, survival);
                var timers = player.GetModPlayer<ExpandedRelicPlayer>().Timers;
                timers.MergeFloor(packet.Timers);
                ModContent.GetInstance<RelicWorldSystem>().TimerLedger.Bind(relics.Identity, timers);
                RelicWorkbenchSystem.Instance.BindCaptures(player, packet.Captures);
                RelicTrainingLedger.Bind(player);RelicTrainingSystem.ResetPlayer(player.whoAmI);
                relics.NetworkReady = true;
                relics.ReceivedSequence = 0;
            }
            SendSnapshot(player);
            RelicWorkbenchNetwork.Sync(player);
            RelicCursorNetwork.Resume(player);
            foreach(var item in player.GetModPlayer<RelicTrainingPlayer>().AccessibleItems().Take(1))RelicTrainingSystem.Sync(player,item);
            return;
        }
        if (!relics.NetworkReady) return;
        if (packet.Kind == RelicMessage.TimerUsed)
        {
            var id = (EffectId)packet.Effect;
            if (!RelicRuntimeCatalog.ByEffect.TryGetValue(id, out var rule) || !relics.Enabled(id)) return;
            int allowed = Math.Max(rule.Interval, rule.Kind is PassiveKind.ChargeAttack or PassiveKind.OverhealReserve ? 120 : 60);
            var timers = player.GetModPlayer<ExpandedRelicPlayer>().Timers;
            timers.Restore(EffectCatalog.Get(id).Key, Math.Max(timers[id], Math.Min(packet.Duration, allowed)));
            ModContent.GetInstance<RelicWorldSystem>().Capture(player);
            return;
        }
        if (packet.Kind == RelicMessage.Preferences)
        {
            relics.Preferences.DisabledMask = packet.DisabledMask;
            SendSnapshot(player, ignoreWho: whoAmI);
            return;
        }
        if (packet.Sequence != relics.ReceivedSequence + 1) return;
        relics.ReceivedSequence = packet.Sequence;
        // Terraria's damage calculation is owner-client authoritative; these events mirror consumption.
        if (packet.Kind == RelicMessage.Rebirth)
            survival.TryRebirth(relics.Enabled(EffectId.PhoenixRebirth), false, player.statLifeMax2, out _);
        else if (packet.Kind == RelicMessage.BarrierHit && packet.LifeBefore <= player.statLifeMax2)
        {
            var hit = survival.PreviewBarrier(packet.Damage, packet.LifeBefore, player.statLifeMax2,
                relics.Enabled(EffectId.GiantBarrier), false, packet.Dodgeable);
            if (hit.Absorbed > 0) survival.CommitBarrier(hit);
        }
        ModContent.GetInstance<RelicWorldSystem>().Capture(player);
        SendSnapshot(player);
    }
}
