using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicMiningSystem : ModSystem
{
    private sealed record Job(int Owner, Point Origin, Queue<Point> Tiles);
    private static readonly Queue<Job> jobs = new();
    private static readonly HashSet<int> queued = new();
    internal static bool Processing;
    public static void Schedule(Player player, int x, int y, int type)
    {
        if (Processing || queued.Contains(player.whoAmI) || player.HeldItem.pick <= 0 || !player.GetModPlayer<ExpandedRelicPlayer>().Has(PassiveKind.AreaMining)) return;
        var vault = RelicWorkbenchSystem.Instance.For(player); var points = new Queue<Point>(); var visited = new HashSet<Point>();
        bool ore = type >= 0 && type < TileID.Sets.Ore.Length && TileID.Sets.Ore[type];
        if (vault.Veins && ore)
        {
            var frontier = new Queue<Point>(); frontier.Enqueue(new(x, y)); visited.Add(new(x, y));
            while (frontier.Count > 0 && points.Count < vault.VeinLimit)
            {
                Point current = frontier.Dequeue();
                foreach (Point step in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) })
                {
                    Point next = current + step;
                    if (!WorldGen.InWorld(next.X, next.Y, 10) || Math.Abs(next.X - x) > 20 || Math.Abs(next.Y - y) > 20 || !visited.Add(next)) continue;
                    Tile tile = Framing.GetTileSafely(next);
                    if (tile.HasTile && tile.TileType == type) { frontier.Enqueue(next); points.Enqueue(next); if (points.Count >= vault.VeinLimit) break; }
                }
            }
        }
        else if (vault.AreaMining)
            for (int i = 0; i < vault.MiningWidth; i++)
                for (int j = 0; j < vault.MiningHeight; j++)
                { Point point = new(x + i - vault.MiningWidth / 2, y + j - vault.MiningHeight / 2); if (point.X != x || point.Y != y) points.Enqueue(point); }
        if (points.Count == 0) return;
        queued.Add(player.whoAmI); jobs.Enqueue(new(player.whoAmI, new(x, y), points));
    }
    public override void PostUpdateWorld()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient || jobs.Count == 0) return;
        Job job = jobs.Peek(); Player player = Main.player[job.Owner];
        if (!player.active || player.dead || player.HeldItem.pick <= 0 || Framing.GetTileSafely(job.Origin).HasTile || !player.GetModPlayer<ExpandedRelicPlayer>().Has(PassiveKind.AreaMining))
        { jobs.Dequeue(); queued.Remove(job.Owner); return; }
        Processing = true;
        try
        {
            for (int n = 0; n < 24 && job.Tiles.Count > 0; n++)
            {
                Point point = job.Tiles.Dequeue();
                if (!WorldGen.InWorld(point.X, point.Y, 10) || player.DistanceSQ(point.ToVector2() * 16) > 400 * 400) continue;
                Tile tile = Framing.GetTileSafely(point);
                if (!tile.HasTile || !Main.tileSolid[tile.TileType] || Main.tileFrameImportant[tile.TileType] || tile.TileType == TileID.LihzahrdBrick && !NPC.downedGolemBoss) continue;
                // Native PickTile retains pick power, progression and mod CanKillTile checks.
                for (int hit = 0; hit < 4 && Framing.GetTileSafely(point).HasTile; hit++) player.PickTile(point.X, point.Y, player.HeldItem.pick);
                if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, point.X, point.Y, 1);
            }
        }
        finally { Processing = false; }
        if (job.Tiles.Count == 0) { jobs.Dequeue(); queued.Remove(job.Owner); }
    }
    public override void OnWorldLoad() { jobs.Clear(); queued.Clear(); Processing = false; }
    public override void OnWorldUnload() => OnWorldLoad();
}
