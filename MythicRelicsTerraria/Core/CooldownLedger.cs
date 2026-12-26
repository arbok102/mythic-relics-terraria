using System;
using System.Collections.Generic;

namespace MythicRelicsTerraria.Core;

// World-scoped server floors. Offline entries are frozen; only active characters tick.
public sealed class CooldownLedger
{
    private readonly Dictionary<Guid, SurvivalSnapshot> entries = new();
    private readonly object gate = new();
    public IEnumerable<KeyValuePair<Guid, SurvivalSnapshot>> Entries
    { get { lock (gate) return new List<KeyValuePair<Guid, SurvivalSnapshot>>(entries); } }
    public void Clear() { lock (gate) entries.Clear(); }
    public void Capture(Guid identity, SurvivalState state)
    {
        lock (gate)
        {
            if (identity == Guid.Empty) return;
            if (state.PhoenixTicks == 0 && state.GiantTicks == 0) entries.Remove(identity);
            else entries[identity] = state.Snapshot with { Barrier = 0, BarrierTicks = 0 };
        }
    }
    public void Restore(Guid identity, SurvivalSnapshot saved)
    {
        var state = new SurvivalState();
        state.RestoreCooldowns(saved.PhoenixTicks, saved.GiantTicks);
        lock (gate)
        {
            if (entries.TryGetValue(identity, out var existing)) state.MergeCooldownFloor(existing);
            Capture(identity, state);
        }
    }
    public void Bind(Guid identity, SurvivalState joining)
    {
        lock (gate)
        {
            if (entries.TryGetValue(identity, out var saved)) joining.MergeCooldownFloor(saved);
            Capture(identity, joining);
        }
    }
}
