using System;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.UI;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicInteractionSystem : ModSystem
{
    private static readonly ulong[] nextOffer = new ulong[256];
    public static void Open(Player player, RelicId relic)
    {
        if (Main.dedServ || player.whoAmI != Main.myPlayer) return;
        if (FusionCatalog.IsFusion(relic))
        {
            var inherited = RelicInterfaces.For(relic);
            if (inherited.Length == 1) Open(player, inherited[0]);
            else if (inherited.Length > 1) ModContent.GetInstance<FusionInterfaceMenu>().Open(relic);
            return;
        }
        if (relic is RelicId.LokiCrown or RelicId.TartarusSeed) Request(RelicInteraction.Bestiary);
        if (RelicWorkbenchSystem.TryKind(relic, out var kind)) ModContent.GetInstance<RelicWorkbenchUI>().Open(kind);
        else ModContent.GetInstance<RelicSelectionSystem>().Open(relic);
    }
    public static bool Owns(Player player, RelicId relic)
    {
        var config = ModContent.GetInstance<RelicConfig>();
        if (!config.AllowsRelic(relic)) return false;
        foreach (EffectId effect in EffectCatalog.ByRelic[relic]) if (player.GetModPlayer<RelicPlayer>().Enabled(effect)) return true;
        foreach (Item item in player.inventory) if (Grants(item, relic, config)) return true;
        foreach (Item item in player.armor) if (Grants(item, relic, config)) return true;
        return false;
    }
    private static bool Grants(Item item, RelicId capability, RelicConfig config) => item.ModItem?.Mod is MythicRelicsTerraria &&
        Enum.TryParse<RelicId>(item.ModItem.Name, out var source) && FusionCatalog.Grants(source, capability) && config.AllowsRelic(source);
    public static void Request(RelicInteraction operation, int target = -1)
    {
        var packet = new RelicPacket(RelicMessage.Interaction, (byte)Main.myPlayer, Operation: operation, Target: target);
        if (Main.netMode == NetmodeID.SinglePlayer) Receive(packet, Main.myPlayer);
        else RelicNetwork.Send(packet);
    }
    public static void Receive(RelicPacket packet, int sender)
    {
        Player player = Main.player[packet.Player];
        var state = player.GetModPlayer<ExpandedRelicPlayer>();
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            if (packet.Operation == RelicInteraction.State)
            {
                state.BondPartner = packet.Target >= 0 && packet.Target < Main.maxPlayers ? packet.Target : -1;
                state.PendingOffer = packet.Argument >= 0 && packet.Argument < Main.maxPlayers ? packet.Argument : -1;
            }
            if (packet.Operation == RelicInteraction.MorphState && ValidMorph(packet.Target)) state.MorphType = packet.Target;
            return;
        }
        if (sender != packet.Player || !player.active) return;
        if (packet.Operation == RelicInteraction.Bestiary)
        { if (Owns(player, RelicId.LokiCrown) || Owns(player, RelicId.TartarusSeed)) RelicWorkbenchNetwork.Sync(player); return; }
        if (packet.Operation == RelicInteraction.SelectMorph)
        {
            if (ValidMorph(packet.Target) && (packet.Target == NPCID.Bunny || state.Captured.Contains(packet.Target)) && Owns(player, RelicId.LokiCrown))
            {
                state.MorphType = packet.Target;
                if (Main.netMode == NetmodeID.Server) RelicNetwork.Send(packet with { Operation = RelicInteraction.MorphState });
            }
            return;
        }
        if (packet.Operation == RelicInteraction.Cancel) { Disconnect(player.whoAmI); return; }
        if (!Owns(player, RelicId.DioscuriBond)) return;
        if (packet.Target < 0 || packet.Target >= Main.maxPlayers || packet.Target == player.whoAmI) return;
        Player target = Main.player[packet.Target];
        if (!target.active || !Owns(target, RelicId.DioscuriBond) || player.hostile || target.hostile || player.DistanceSQ(target.Center) > 2400 * 2400) return;
        var other = target.GetModPlayer<ExpandedRelicPlayer>();
        if (packet.Operation == RelicInteraction.Offer && state.BondPartner < 0 && other.BondPartner < 0 && Main.GameUpdateCount >= nextOffer[player.whoAmI])
        {
            nextOffer[player.whoAmI] = Main.GameUpdateCount + 300;
            other.PendingOffer = player.whoAmI; Publish(target);
        }
        if (packet.Operation == RelicInteraction.Accept && state.PendingOffer == target.whoAmI && state.BondPartner < 0 && other.BondPartner < 0)
        {
            state.PendingOffer = other.PendingOffer = -1;
            state.BondPartner = target.whoAmI; other.BondPartner = player.whoAmI;
            Publish(player); Publish(target);
        }
    }
    public static bool ValidMorph(int type) => type > 0 && type < NPCLoader.NPCCount && Terraria.ID.ContentSamples.NpcsByNetId.TryGetValue(type, out var npc) && !npc.boss && !npc.townNPC;
    private static void Publish(Player player)
    {
        if (Main.netMode != NetmodeID.Server) return;
        var state = player.GetModPlayer<ExpandedRelicPlayer>();
        RelicNetwork.Send(new(RelicMessage.Interaction, (byte)player.whoAmI, Operation: RelicInteraction.State,
            Target: state.BondPartner, Argument: state.PendingOffer));
    }
    public static void Disconnect(int slot)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient || slot < 0 || slot >= Main.maxPlayers) return;
        var state = Main.player[slot].GetModPlayer<ExpandedRelicPlayer>();
        int partner = state.BondPartner; state.BondPartner = state.PendingOffer = -1; Publish(Main.player[slot]);
        if (partner >= 0 && partner < Main.maxPlayers)
        {
            var other = Main.player[partner].GetModPlayer<ExpandedRelicPlayer>();
            if (other.BondPartner == slot) { other.BondPartner = -1; Publish(Main.player[partner]); }
        }
        foreach (Player player in Main.ActivePlayers)
            if (player.GetModPlayer<ExpandedRelicPlayer>().PendingOffer == slot)
            { player.GetModPlayer<ExpandedRelicPlayer>().PendingOffer = -1; Publish(player); }
    }
    public override void OnWorldLoad() => Array.Clear(nextOffer, 0, nextOffer.Length);
}
