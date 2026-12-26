using MythicRelicsTerraria.Common;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicCreatureRegistry : GlobalNPC
{
    public static string Key(int type) => type > 0 && type < NPCID.Count ? "Terraria/" + NPCID.Search.GetName(type) : NPCLoader.GetNPC(type)?.FullName ?? "";
    public static int Resolve(string key)
    {
        if (string.IsNullOrEmpty(key) || !key.Contains('/')) return 0;
        if (key.StartsWith("Terraria/") && NPCID.Search.TryGetId(key[9..], out int type)) return type;
        return ModContent.TryFind<ModNPC>(key, out var npc) ? npc.Type : 0;
    }
    public override void OnKill(NPC npc)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient || npc.boss || npc.friendly || npc.SpawnedFromStatue) return;
        foreach (Player player in Main.ActivePlayers)
            if (npc.playerInteraction[player.whoAmI] || npc.lastInteraction == player.whoAmI)
            { player.GetModPlayer<ExpandedRelicPlayer>().Captured.Add(npc.type); RelicWorkbenchSystem.Instance.Capture(player, npc.type); }
    }
}
