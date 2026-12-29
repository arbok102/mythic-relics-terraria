using System;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Common;

public sealed class RelicSurvivalPlayer : ModPlayer
{
    public SurvivalState State { get; private set; } = new();
    private BarrierHit pendingHit;
    private bool hasPendingHit;
    private RelicPlayer Relics => Player.GetModPlayer<RelicPlayer>();
    private bool LocalAuthority => Player.whoAmI == Main.myPlayer && Main.netMode != NetmodeID.Server;
    private bool Ready => Main.netMode != NetmodeID.MultiplayerClient || Relics.NetworkReady;

    public override void Initialize() { State = new(); hasPendingHit = false; }

    public override void SaveData(TagCompound tag)
    {
        tag["dataVersion"] = 1;
        tag["phoenixTicks"] = State.PhoenixTicks;
        tag["giantTicks"] = State.GiantTicks;
    }
    public override void LoadData(TagCompound tag) => State.RestoreCooldowns(tag.GetInt("phoenixTicks"), tag.GetInt("giantTicks"));
    public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
    {
        if (Relics.Enabled(EffectId.HerculesContactResistance)) modifiers.FinalDamage *= 0.9f;
    }
    public override void ModifyHurt(ref Player.HurtModifiers modifiers)
    {
        hasPendingHit = false;
        if (Relics.Enabled(EffectId.BaldurResistance)) modifiers.FinalDamage *= 0.85f;
        if (LocalAuthority && Ready && !modifiers.PvP && Relics.Enabled(EffectId.GiantBarrier))
            modifiers.ModifyHurtInfo += PreviewBarrier;
    }
    private void PreviewBarrier(ref Player.HurtInfo info)
    {
        if (Player.GetModPlayer<ExpandedRelicPlayer>().HasFullWard) return;
        pendingHit = State.PreviewBarrier(info.Damage, Player.statLife, Player.statLifeMax2,
            Relics.Enabled(EffectId.GiantBarrier), info.PvP, info.Dodgeable);
        hasPendingHit = pendingHit.Absorbed > 0;
        if (hasPendingHit && !pendingHit.FullyAbsorbed) info.Damage = pendingHit.RemainingDamage;
    }
    public override bool ConsumableDodge(Player.HurtInfo info)
    {
        if (Player.GetModPlayer<ExpandedRelicPlayer>().ProtectedThisTick) { hasPendingHit = false; return false; }
        if (!LocalAuthority || !hasPendingHit || !pendingHit.FullyAbsorbed) return false;
        CommitBarrier();
        GrantImmunity(20); Player.GetModPlayer<ExpandedRelicPlayer>().MarkProtection();
        return true;
    }
    public override void OnHurt(Player.HurtInfo info)
    {
        if (LocalAuthority && hasPendingHit) CommitBarrier();
    }
    private void CommitBarrier()
    {
        State.CommitBarrier(pendingHit);
        Player.GetModPlayer<ExpandedRelicPlayer>().CommitWard();
        hasPendingHit = false;
        if (Main.netMode == NetmodeID.MultiplayerClient) RelicNetwork.SendBarrierHit(Player, pendingHit);
    }
    public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound,
        ref bool genDust, ref PlayerDeathReason damageSource)
    {
        if (LocalAuthority && Player.GetModPlayer<ExpandedRelicPlayer>().RescuedThisTick) return false;
        if (!LocalAuthority || !Ready || !State.TryRebirth(Relics.Enabled(EffectId.PhoenixRebirth), pvp,
            Player.statLifeMax2, out int life)) return true;
        Player.statLife = life;
        if (Relics.Enabled(EffectId.PhoenixFeather_ResurrectionBlast))
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy() && Player.DistanceSQ(npc.Center) < 450 * 450)
                    CatalogCombat.Fire(Player, RelicRuntimeCatalog.ByEffect[EffectId.PhoenixFeather_ResurrectionBlast], npc);
        Player.GetModPlayer<ExpandedRelicPlayer>().LastRescueTick = Main.GameUpdateCount;
        playSound = genDust = false;
        GrantImmunity(180);
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            RelicNetwork.SendRebirth(Player);
            NetMessage.SendData(MessageID.PlayerLifeMana, number: Player.whoAmI);
        }
        if (Relics.ShowVisuals && Relics.ShowParticles && !Main.dedServ)
            for (int i = 0; i < 24; i++) Dust.NewDust(Player.position, Player.width, Player.height, DustID.Torch);
        return false;
    }
    private void GrantImmunity(int ticks)
    {
        Player.immune = true;
        Player.immuneTime = Math.Max(Player.immuneTime, ticks);
        for (int i = 0; i < Player.hurtCooldowns.Length; i++)
            Player.hurtCooldowns[i] = Math.Max(Player.hurtCooldowns[i], ticks);
    }
    public override void UpdateDead() { State.ClearBarrier(); hasPendingHit = false; }
}
