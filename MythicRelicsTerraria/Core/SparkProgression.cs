using System;

namespace MythicRelicsTerraria.Core;

public readonly record struct SparkMilestones(bool FirstBoss = false, bool EvilOrDungeon = false, bool Hardmode = false,
    bool MechanicalBosses = false, bool Plantera = false, bool Golem = false, bool MoonLord = false);
public readonly record struct SparkBenefits(int Life, int Mana, int Defense, float Damage, float Light, int AuraHealing, int PulseDamage, int PulseInterval);

public static class SparkProgression
{
    public const int MaxStage = 7;
    public static int Clamp(int stage) => Math.Clamp(stage, 0, MaxStage);
    public static int WorldStage(SparkMilestones progress) => progress.MoonLord ? 7 : progress.Golem ? 6 : progress.Plantera ? 5 :
        progress.MechanicalBosses ? 4 : progress.Hardmode ? 3 : progress.EvilOrDungeon ? 2 : progress.FirstBoss ? 1 : 0;
    public static int Observe(int savedStage, SparkMilestones progress) => Math.Max(Clamp(savedStage), WorldStage(progress));
    public static bool CanCatalyze(int stage) => Clamp(stage) == MaxStage;
    public static SparkBenefits Benefits(int stage)
    {
        stage = Clamp(stage);
        return new(10 + stage * 5, 10 + stage * 5, stage, stage * .01f, .1f + stage * .05f,
            stage < 4 ? 0 : stage - 3, stage < 3 ? 0 : 12 + stage * 8, 300 - stage * 20);
    }
}
