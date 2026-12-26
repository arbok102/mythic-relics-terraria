using System;
using System.Collections.Generic;

namespace MythicRelicsTerraria.Core;

public sealed class EffectTimers
{
    private readonly int[] ticks = new int[EffectCatalog.All.Count];
    private float fraction;
    public Action<EffectId, int> Started { get; set; }
    public int this[EffectId id] => ticks[(int)id];
    public bool Ready(EffectId id) => this[id] == 0;
    public bool TryStart(EffectId id, int duration)
    {
        if (!Ready(id)) return false;
        ticks[(int)id] = Math.Clamp(duration, 1, 36000);
        Started?.Invoke(id, ticks[(int)id]);
        return true;
    }
    public int[] Snapshot() => (int[])ticks.Clone();
    public bool HasActive
    {
        get { foreach (int value in ticks) if (value > 0) return true; return false; }
    }
    public void CopyTo(int[] destination) => Array.Copy(ticks, destination, ticks.Length);
    public void MergeFloor(int[] floor)
    {
        if (floor == null) return;
        for (int i = 0; i < Math.Min(ticks.Length, floor.Length); i++) ticks[i] = Math.Max(ticks[i], Math.Clamp(floor[i], 0, 36000));
    }
    public void Tick(float rate = 1)
    {
        fraction += Math.Clamp(rate, 1, 1.6f) - 1;
        int extra = (int)fraction; fraction -= extra;
        for (int i = 0; i < ticks.Length; i++)
        {
            if (ticks[i] == 0) continue;
            string trigger = EffectCatalog.All[i].Trigger;
            bool eligible = trigger is "Hit" or "CriticalHit" or "Periodic" or "Movement";
            ticks[i] = Math.Max(0, ticks[i] - 1 - (eligible ? extra : 0));
        }
    }
    public IEnumerable<(string Key, int Ticks)> Saved()
    {
        for (int i = 0; i < ticks.Length; i++)
            if (ticks[i] > 0) yield return (EffectCatalog.All[i].Key, ticks[i]);
    }
    public void Restore(string key, int remaining)
    {
        foreach (var effect in EffectCatalog.All)
            if (effect.Key == key) { ticks[(int)effect.Id] = Math.Clamp(remaining, 0, 36000); return; }
    }
}
