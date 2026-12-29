using System;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public sealed class CatalogNpcHooks : GlobalNPC
{
    public override bool InstancePerEntity => true;
    private bool coinAdjusted;
    public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
    {
        if (npc.HasBuff<DivineExposure>()) modifiers.FinalDamage *= 1.1f;
    }
    public override void UpdateLifeRegen(NPC npc, ref int damage)
    {
        if (npc.HasBuff<RelicBleeding>()) { if (npc.lifeRegen > 0) npc.lifeRegen = 0; npc.lifeRegen -= 16; damage = Math.Max(damage, 4); }
    }
    public override bool PreKill(NPC npc)
    {
        if (coinAdjusted || npc.friendly || npc.SpawnedFromStatue || Main.netMode == NetmodeID.MultiplayerClient) return true;
        coinAdjusted = true;
        int index = npc.lastInteraction;
        if (index >= 0 && index < Main.maxPlayers && Main.player[index].active)
            npc.value *= 1 + Math.Clamp(Main.player[index].GetModPlayer<ExpandedRelicPlayer>().Value(PassiveKind.CoinValue) + Main.player[index].GetModPlayer<AuthorityPlayer>().CoinBonus, 0, 1);
        return true;
    }
}

public sealed class CatalogProjectileHooks : GlobalProjectile
{
    public override void AI(Projectile projectile)
    {
        if (!projectile.friendly || !projectile.arrow || projectile.ModProjectile != null || projectile.owner < 0 || projectile.owner >= Main.maxPlayers || CatalogCombat.Generated(projectile)) return;
        var state = Main.player[projectile.owner].GetModPlayer<ExpandedRelicPlayer>();
        int index = state.MarkedTarget;
        if (!state.LocalOwner || !state.Has(PassiveKind.HomingMark) || index < 0 || index >= Main.maxNPCs) return;
        NPC target = Main.npc[index];
        if (!target.CanBeChasedBy() || projectile.DistanceSQ(target.Center) > 640 * 640) return;
        projectile.velocity = Microsoft.Xna.Framework.Vector2.Lerp(projectile.velocity,
            (target.Center - projectile.Center).SafeNormalize(Microsoft.Xna.Framework.Vector2.UnitX) * projectile.velocity.Length(), .04f);
    }
}
