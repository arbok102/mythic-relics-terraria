using System;
using System.Collections.Generic;

namespace MythicRelicsTerraria.Core;

public sealed class EffectTimerLedger
{
    private readonly Dictionary<Guid, int[]> entries = new();
    private readonly object gate = new();
    public IEnumerable<KeyValuePair<Guid, int[]>> Entries
    {
        get
        {
            lock (gate)
            {
                var snapshot = new List<KeyValuePair<Guid, int[]>>(entries.Count);
                foreach (var entry in entries) snapshot.Add(new(entry.Key, (int[])entry.Value.Clone()));
                return snapshot;
            }
        }
    }
    public void Clear() { lock (gate) entries.Clear(); }
    public void Capture(Guid id, EffectTimers timers)
    {
        lock (gate)
        {
            if (id == Guid.Empty) return;
            if (!timers.HasActive) { entries.Remove(id); return; }
            if (!entries.TryGetValue(id, out var saved)) entries[id] = saved = new int[EffectCatalog.All.Count];
            timers.CopyTo(saved);
        }
    }
    public void Bind(Guid id, EffectTimers timers)
    {
        lock (gate)
        {
            if (entries.TryGetValue(id, out var saved)) timers.MergeFloor(saved);
            Capture(id, timers);
        }
    }
    public void Restore(Guid id, IEnumerable<(string Key, int Ticks)> saved)
    {
        var timers = new EffectTimers();
        foreach (var value in saved) timers.Restore(value.Key, value.Ticks);
        Bind(id, timers);
    }
}
