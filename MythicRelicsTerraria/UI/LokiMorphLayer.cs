using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.UI;

public sealed class LokiMorphLayer : PlayerDrawLayer
{
    public override Position GetDefaultPosition() => PlayerDrawLayers.AfterLastVanillaLayer;
    public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetModPlayer<ExpandedRelicPlayer>().Has(PassiveKind.Morph);
    protected override void Draw(ref PlayerDrawSet drawInfo)
    {
        Player player = drawInfo.drawPlayer;
        var state = player.GetModPlayer<ExpandedRelicPlayer>();
        if (!state.Relics.ShowVisuals || drawInfo.shadow != 0) return;
        int type = state.MorphType;
        if (!Systems.RelicInteractionSystem.ValidMorph(type)) return;
        // The character keeps normal controls and collision; only a safe appearance/trait adapter is active.
        drawInfo.DrawDataCache.Clear();
        Main.instance.LoadNPC(type); Texture2D texture = TextureAssets.Npc[type].Value;
        int height = texture.Height / Math.Max(1, Main.npcFrameCount[type]);
        int frameIndex = (int)(Main.GameUpdateCount / 10 % (uint)Math.Max(1, Main.npcFrameCount[type]));
        Rectangle frame = new(0, height * frameIndex, texture.Width, height);
        float scale = Math.Min(1, 46f / Math.Max(frame.Width, frame.Height));
        Vector2 position = drawInfo.Position + new Vector2(player.width * .5f, player.height) - Main.screenPosition;
        drawInfo.DrawDataCache.Add(new DrawData(texture, position, frame, drawInfo.colorArmorBody, 0,
            new Vector2(frame.Width * .5f, frame.Height), scale, player.direction < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0));
    }
}
