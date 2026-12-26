using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.UI;

[Autoload(Side = ModSide.Client)]
public sealed class RelicEnemyInspector : ModSystem
{
    public override void PostDrawInterface(SpriteBatch spriteBatch)
    {
        if (Main.gameMenu || Main.LocalPlayer.dead) return;
        var state = Main.LocalPlayer.GetModPlayer<ExpandedRelicPlayer>();
        if (!state.Has(PassiveKind.EnemyAnalysis)) return;
        NPC npc = CatalogUtility.Target(state); if (npc == null) return;
        string text = Language.GetTextValue("Mods.MythicRelicsTerraria.UI.EnemyAnalysis", npc.FullName, npc.life, npc.lifeMax, npc.defense,
            (int)(Main.LocalPlayer.Distance(npc.Center) / 16));
        Utils.DrawBorderString(spriteBatch, text, new Vector2(24, Main.screenHeight - 78), Color.Gold, .75f);
    }
}
