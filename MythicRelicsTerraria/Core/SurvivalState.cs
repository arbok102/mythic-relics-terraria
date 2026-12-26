using System;

namespace MythicRelicsTerraria.Core;

public readonly record struct SurvivalSnapshot(int PhoenixTicks, int GiantTicks, int Barrier, int BarrierTicks);
public readonly record struct BarrierHit(int Damage, int LifeBefore, int MaxLife, bool Dodgeable,
    bool Activated, int Absorbed, int RemainingDamage, int RemainingBarrier)
{
    public bool FullyAbsorbed => Absorbed > 0 && RemainingDamage == 0;
}

public sealed class SurvivalState
{
    public const int PhoenixDuration = 180 * 60;
    public const int GiantDuration = 90 * 60;
    public const int BarrierDuration = 10 * 60;
    public const int MaxSupportedLife = 1_000_000;
    public int PhoenixTicks { get; private set; }
    public int GiantTicks { get; private set; }
    public int Barrier { get; private set; }
    public int BarrierTicks { get; private set; }
    public SurvivalSnapshot Snapshot => new(PhoenixTicks, GiantTicks, Barrier, BarrierTicks);

    public void Tick()
    {
        if (PhoenixTicks > 0) PhoenixTicks--;
        if (GiantTicks > 0) GiantTicks--;
        if (BarrierTicks > 0 && --BarrierTicks == 0) ClearBarrier();
    }

    public void ClearBarrier() { Barrier = 0; BarrierTicks = 0; }
    public void RestoreCooldowns(int phoenixTicks, int giantTicks)
    {
        PhoenixTicks = Math.Clamp(phoenixTicks, 0, PhoenixDuration);
        GiantTicks = Math.Clamp(giantTicks, 0, GiantDuration);
        ClearBarrier(); // Temporary protection is never refilled by logging in.
    }
    public void ApplySnapshot(SurvivalSnapshot snapshot)
    {
        RestoreCooldowns(snapshot.PhoenixTicks, snapshot.GiantTicks);
        Barrier = Math.Clamp(snapshot.Barrier, 0, MaxSupportedLife / 5);
        BarrierTicks = Math.Clamp(snapshot.BarrierTicks, 0, BarrierDuration);
        if (BarrierTicks == 0 || GiantTicks == 0 || Barrier == 0) ClearBarrier();
    }
    public void MergeCooldownFloor(SurvivalSnapshot saved)
    {
        RestoreCooldowns(Math.Max(PhoenixTicks, saved.PhoenixTicks), Math.Max(GiantTicks, saved.GiantTicks));
    }
    public bool TryRebirth(bool enabled, bool pvp, int maxLife, out int restoredLife)
    {
        restoredLife = 0;
        if (!enabled || pvp || PhoenixTicks != 0) return false;
        PhoenixTicks = PhoenixDuration;
        restoredLife = Math.Max(1, Math.Clamp(maxLife, 1, MaxSupportedLife) * 3 / 10);
        return true;
    }

    // Pure preview: free dodges and other mods can cancel the hit without spending this barrier.
    public BarrierHit PreviewBarrier(int damage, int life, int maxLife, bool enabled, bool pvp, bool dodgeable)
    {
        maxLife = Math.Clamp(maxLife, 1, MaxSupportedLife);
        life = Math.Clamp(life, 1, maxLife);
        if (damage <= 0 || !enabled || pvp)
            return new(damage, life, maxLife, dodgeable, false, 0, damage, Barrier);

        int capacity = Math.Max(1, maxLife / 5);
        bool activated = Barrier == 0 && GiantTicks == 0 && (long)life - damage <= capacity;
        int available = activated ? capacity : Math.Min(Barrier, capacity);
        // tML never permits HurtInfo.Damage < 1. Full absorption uses ConsumableDodge only on dodgeable hits.
        int absorbed = Math.Min(available, dodgeable ? damage : Math.Max(0, damage - 1));
        return new(damage, life, maxLife, dodgeable, activated, absorbed, damage - absorbed, available - absorbed);
    }
    public void CommitBarrier(BarrierHit hit)
    {
        if (hit.Activated) { GiantTicks = GiantDuration; BarrierTicks = BarrierDuration; }
        Barrier = hit.RemainingBarrier;
        if (Barrier == 0) ClearBarrier();
    }
}
