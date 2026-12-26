using System;
using System.Collections.Generic;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicWorldSystem : ModSystem
{
    public CooldownLedger Ledger { get; } = new();
    public EffectTimerLedger TimerLedger { get; } = new();
    public override void OnWorldLoad() { Ledger.Clear(); TimerLedger.Clear(); }
    public override void OnWorldUnload() { Ledger.Clear(); TimerLedger.Clear(); }
    public void Capture(Player player)
    {
        Guid id = player.GetModPlayer<RelicPlayer>().Identity;
        Ledger.Capture(id, player.GetModPlayer<RelicSurvivalPlayer>().State);
        TimerLedger.Capture(id, player.GetModPlayer<ExpandedRelicPlayer>().Timers);
    }
    public override void PostUpdatePlayers()
    {
        foreach (Player player in Main.ActivePlayers)
        {
            var survival = player.GetModPlayer<RelicSurvivalPlayer>();
            var relics = player.GetModPlayer<RelicPlayer>();
            survival.State.Tick(); // Once per update, including death.
            player.GetModPlayer<ExpandedRelicPlayer>().TickTimers();
            if (player.dead || !relics.Enabled(EffectId.GiantBarrier)) survival.State.ClearBarrier();
            if (Main.netMode == NetmodeID.Server && relics.NetworkReady)
            {
                Capture(player);
                if (Main.GameUpdateCount % 300 == 0) RelicNetwork.SendSnapshot(player);
            }
        }
    }
    public override void SaveWorldData(TagCompound tag)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        if (Main.netMode == NetmodeID.Server)
            foreach (Player player in Main.ActivePlayers)
                if (player.GetModPlayer<RelicPlayer>().NetworkReady) Capture(player);
        var entries = new List<TagCompound>();
        foreach (var entry in Ledger.Entries)
            entries.Add(new TagCompound { ["id"] = entry.Key.ToString("D"),
                ["phoenixTicks"] = entry.Value.PhoenixTicks, ["giantTicks"] = entry.Value.GiantTicks });
        tag["ledgerVersion"] = 1;
        tag["cooldownLedger"] = entries;
        var timerEntries = new List<TagCompound>();
        foreach (var entry in TimerLedger.Entries)
        {
            var values = new List<TagCompound>();
            for (int i = 0; i < entry.Value.Length; i++) if (entry.Value[i] > 0)
                values.Add(new TagCompound { ["id"] = EffectCatalog.All[i].Key, ["ticks"] = entry.Value[i] });
            timerEntries.Add(new TagCompound { ["id"] = entry.Key.ToString("D"), ["values"] = values });
        }
        tag["effectTimerLedger"] = timerEntries;
    }
    public override void LoadWorldData(TagCompound tag)
    {
        Ledger.Clear(); TimerLedger.Clear();
        foreach (TagCompound entry in tag.GetList<TagCompound>("cooldownLedger"))
            if (Guid.TryParse(entry.GetString("id"), out var id) && id != Guid.Empty)
                Ledger.Restore(id, new(entry.GetInt("phoenixTicks"), entry.GetInt("giantTicks"), 0, 0));
        foreach (TagCompound entry in tag.GetList<TagCompound>("effectTimerLedger"))
            if (Guid.TryParse(entry.GetString("id"), out var id) && id != Guid.Empty)
            {
                var values = new List<(string Key, int Ticks)>();
                foreach (TagCompound value in entry.GetList<TagCompound>("values")) values.Add((value.GetString("id"), value.GetInt("ticks")));
                TimerLedger.Restore(id, values);
            }
    }
}
