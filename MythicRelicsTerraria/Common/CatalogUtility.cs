using System;
using System.Linq;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;

namespace MythicRelicsTerraria.Common;

internal static class CatalogUtility
{
    public static readonly int[] CleanseBuffs = { BuffID.Poisoned, BuffID.Darkness, BuffID.Confused,
        BuffID.Silenced, BuffID.Slow, BuffID.Weak, BuffID.Bleeding };
    private static readonly int[] HerbSeeds = { ItemID.DaybloomSeeds, ItemID.MoonglowSeeds, ItemID.BlinkrootSeeds,
        ItemID.DeathweedSeeds, ItemID.WaterleafSeeds, ItemID.FireblossomSeeds, ItemID.ShiverthornSeeds };

    public static void Update(Player player, ExpandedRelicPlayer state)
    {
        if (Main.netMode == NetmodeID.Server && !state.Relics.NetworkReady) return;
        RefreshTargets(player, state);
        if (state.SafePositionAge < int.MaxValue) state.SafePositionAge++;
        foreach (var rule in state.Rules)
        {
            if (!state.Relics.Enabled(rule.Id)) continue;
            switch (rule.Kind)
            {
                case PassiveKind.Light:
                    if (state.Relics.ShowVisuals && Main.netMode != NetmodeID.Server) Lighting.AddLight(player.Center, .8f * rule.Value, .65f * rule.Value, .3f * rule.Value);
                    break;
                case PassiveKind.Purify:
                    if (state.OwnerReady && state.Timers.TryStart(rule.Id, rule.Interval))
                    { foreach (Player ally in Main.ActivePlayers) if (Ally(player, ally) && player.DistanceSQ(ally.Center) <= 600 * 600) foreach (int buff in CleanseBuffs) ally.ClearBuff(buff);
                      if (state.Has(PassiveKind.PurityWard)) state.CounterTicks = Math.Max(state.CounterTicks, 120); }
                    break;
                case PassiveKind.HealAura:
                    if (Main.netMode != NetmodeID.MultiplayerClient && state.Timers.TryStart(rule.Id, rule.Interval))
                        foreach (Player ally in Main.ActivePlayers)
                            if (Ally(player, ally) && player.DistanceSQ(ally.Center) <= 900 * 900) Heal(ally, (int)rule.Value);
                    break;
                case PassiveKind.ManaAura:
                    if (Main.netMode != NetmodeID.MultiplayerClient && state.Timers.TryStart(rule.Id, rule.Interval))
                        foreach (Player ally in Main.ActivePlayers)
                            if (Ally(player, ally) && player.DistanceSQ(ally.Center) <= 900 * 900)
                            {
                                ally.statMana = Math.Min(ally.statManaMax2, ally.statMana + (int)rule.Value);
                                if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.PlayerLifeMana, number: ally.whoAmI);
                            }
                    break;
                case PassiveKind.HerbHarvest:
                    if (Main.netMode != NetmodeID.MultiplayerClient && state.Timers.TryStart(rule.Id, rule.Interval)) Harvest(player);
                    break;
                case PassiveKind.HerbGrowth:
                    if (Main.netMode != NetmodeID.MultiplayerClient && state.Timers.TryStart(rule.Id, rule.Interval))
                    {
                        Point center = player.Center.ToTileCoordinates();
                        for (int x = center.X - 3; x <= center.X + 3; x++) for (int y = center.Y - 3; y <= center.Y + 3; y++)
                        {
                            if (!WorldGen.InWorld(x, y, 10)) continue; Tile tile = Framing.GetTileSafely(x, y);
                            if (tile.HasTile && tile.TileType == TileID.ImmatureHerbs) { tile.TileType = TileID.MatureHerbs; WorldGen.SquareTileFrame(x, y); if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, x, y, 1); x = center.X + 4; break; }
                        }
                    }
                    break;
                case PassiveKind.SafeReturn:
                    if (state.LocalOwner && Main.GameUpdateCount % 120 == 0 && player.velocity.Y == 0 && !player.wet &&
                        !Collision.SolidCollision(player.position, player.width, player.height) && !BossActive())
                    { state.SafePosition = player.position; state.HasSafePosition = true; state.SafePositionAge = 0; }
                    break;
                case PassiveKind.Provision:
                    if (Main.netMode != NetmodeID.MultiplayerClient && state.Timers.TryStart(rule.Id, rule.Interval))
                    {
                        Provide(player, ItemID.Apple);
                        if (player.statLife < player.statLifeMax2) Provide(player, ItemID.Heart);
                        if (player.statMana < player.statManaMax2) Provide(player, ItemID.Star);
                    }
                    break;
                case PassiveKind.Reflect:
                case PassiveKind.SlowProjectiles:
                    if (Main.netMode != NetmodeID.MultiplayerClient && Main.GameUpdateCount % 10 == 0) Projectiles(player, state, rule);
                    break;
                case PassiveKind.OverhealReserve:
                    if (Main.netMode != NetmodeID.Server && state.OwnerReady && state.Overheal > 0 && player.statLife < player.statLifeMax2 / 2 &&
                        state.Timers.TryStart(rule.Id, 120))
                    {
                        int release = Math.Min(25, state.Overheal); state.Overheal -= release; Heal(player, release);
                    }
                    break;
            }
        }
        if (state.BondPartner > player.whoAmI && state.BondPartner < Main.maxPlayers && Main.netMode != NetmodeID.MultiplayerClient &&
            state.Has(PassiveKind.ConsentBond) && Main.GameUpdateCount % 180 == 0)
        {
            Player partner = Main.player[state.BondPartner];
            if (partner.active && !partner.dead && partner.GetModPlayer<ExpandedRelicPlayer>().Has(PassiveKind.ConsentBond) &&
                player.DistanceSQ(partner.Center) <= 1200 * 1200)
            { Heal(player, 3); Heal(partner, 3); }
        }
    }
    public static bool Ally(Player owner, Player target) => !target.dead && (owner.whoAmI == target.whoAmI ||
        (!owner.hostile && !target.hostile && owner.team > 0 && target.team == owner.team));
    public static bool BossActive()
    {
        foreach (NPC npc in Main.ActiveNPCs) if (npc.boss) return true;
        return false;
    }
    public static void Heal(Player player, int amount)
    {
        if (amount <= 0 || player.dead) return;
        int healed = Math.Min(amount, Math.Max(0, player.statLifeMax2 - player.statLife));
        if (healed == 0) return;
        player.statLife += healed; player.HealEffect(healed);
        if (Main.netMode != NetmodeID.SinglePlayer) NetMessage.SendData(MessageID.PlayerLifeMana, number: player.whoAmI);
    }
    public static void RefreshTargets(Player player, ExpandedRelicPlayer state)
    {
        if (Main.GameUpdateCount < state.TargetRefresh) return;
        state.TargetRefresh = Main.GameUpdateCount + 30; state.TargetIndex = -1; state.EnemyCount = 0;
        float nearest = 800 * 800;
        foreach (NPC npc in Main.ActiveNPCs)
        {
            if (!npc.CanBeChasedBy()) continue;
            float distance = player.DistanceSQ(npc.Center);
            if (distance <= 480 * 480 && state.EnemyCount < 8) state.EnemyCount++;
            if (distance < nearest) { nearest = distance; state.TargetIndex = npc.whoAmI; }
        }
    }
    public static NPC Target(ExpandedRelicPlayer state)
    {
        if (state.TargetIndex < 0 || state.TargetIndex >= Main.maxNPCs) return null;
        NPC npc = Main.npc[state.TargetIndex]; return npc.CanBeChasedBy() ? npc : null;
    }
    private static void Provide(Player player, int type)
    {
        int count = 0;
        foreach (Item item in Main.ActiveItems)
            if (item.type == type && player.DistanceSQ(item.Center) < 160 * 160) count += item.stack;
        if (count < 3) Item.NewItem(player.GetSource_Misc("MythicRelics:Provision"), player.getRect(), type);
    }
    private static void Harvest(Player player)
    {
        Point center = player.Center.ToTileCoordinates();
        for (int x = center.X - 2; x <= center.X + 2; x++)
        for (int y = center.Y - 2; y <= center.Y + 2; y++)
        {
            if (!WorldGen.InWorld(x, y, 10)) continue;
            Tile tile = Framing.GetTileSafely(x, y);
            if (!tile.HasTile || tile.TileType != TileID.BloomingHerbs) continue;
            int style = tile.TileFrameX / 18;
            WorldGen.KillTile(x, y);
            if (Framing.GetTileSafely(x, y).HasTile) continue;
            if (style >= 0 && style < HerbSeeds.Length)
                for (int slot = 0; slot < 58; slot++)
                    if (player.inventory[slot].type == HerbSeeds[style] && player.inventory[slot].stack > 0)
                    {
                        WorldGen.PlaceTile(x, y, TileID.ImmatureHerbs, mute: true, plr: player.whoAmI, style: style);
                        if (Framing.GetTileSafely(x, y).HasTile)
                        {
                            player.inventory[slot].stack--;
                            if (player.inventory[slot].stack == 0) player.inventory[slot].TurnToAir();
                            if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncEquipment, number: player.whoAmI, number2: slot);
                        }
                        break;
                    }
            if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, x, y, 1);
            return; // One plant per interval: bounded work and no mass harvesting spikes.
        }
    }
    private static void Projectiles(Player player, ExpandedRelicPlayer state, RelicRule rule)
    {
        foreach (Projectile projectile in Main.ActiveProjectiles)
        {
            // Explicit vanilla whitelist: never rewrite boss attacks or arbitrary mod AI.
            if (!projectile.hostile || projectile.type != ProjectileID.WoodenArrowHostile || player.DistanceSQ(projectile.Center) > 160 * 160) continue;
            if (rule.Kind == PassiveKind.SlowProjectiles)
            {
                if (projectile.velocity.LengthSquared() > 4) { projectile.velocity *= .9f; projectile.netUpdate = true; }
            }
            else if (state.Timers.TryStart(rule.Id, rule.Interval))
            {
                projectile.hostile = false; projectile.friendly = true; projectile.owner = player.whoAmI;
                NPC target = Target(state);
                projectile.velocity = target == null ? -projectile.velocity : (target.Center - projectile.Center).SafeNormalize(Vector2.UnitX) * 10;
                projectile.netUpdate = true;
                break;
            }
        }
    }
}
