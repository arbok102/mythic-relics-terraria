using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Content.Projectiles;

public sealed class RelicCompanion : ModProjectile
{
    public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ImpFireball;
    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 24; Projectile.friendly = true; Projectile.minion = true;
        Projectile.minionSlots = 0; Projectile.DamageType = DamageClass.Summon; Projectile.timeLeft = 120;
        Projectile.tileCollide = false; Projectile.penetrate = -1;
        Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = 40;
    }
    public override void AI()
    {
        Player owner = Main.player[Projectile.owner];
        if (!owner.active || owner.dead || !RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule) ||
            !owner.GetModPlayer<RelicPlayer>().Enabled(rule.Id)) { Projectile.Kill(); return; }
        Projectile.timeLeft = 120;
        var evolution = owner.GetModPlayer<ExpandedRelicPlayer>();
        if (rule.Relic == RelicId.KitsuneScroll && evolution.Has(PassiveKind.FoxEvolution)) Projectile.scale = 1 + Math.Min(8, evolution.Captured.Count / 5) * .05f;
        float angle = (float)(Main.GameUpdateCount * .025 + Projectile.ai[1] * 2.1 + (int)rule.Id * .3);
        Vector2 destination = owner.Center + new Vector2(70, 0).RotatedBy(angle) + new Vector2(0, -32);
        Projectile.velocity = (destination - Projectile.Center) * .14f;
        var state = owner.GetModPlayer<ExpandedRelicPlayer>();
        if (rule.Kind == PassiveKind.CapturedLegion && state.OwnerReady)
        {
            int selected = global::MythicRelicsTerraria.Systems.RelicWorkbenchSystem.SelectedCreature(global::MythicRelicsTerraria.Systems.RelicWorkbenchSystem.Instance.For(owner), (int)Projectile.ai[1], owner.GetModPlayer<AuthorityPlayer>().CombatLegionSlots);
            if (selected == 0) { Projectile.Kill(); return; }
            if (Projectile.ai[2] != selected) { Projectile.ai[2] = selected; Projectile.netUpdate = true; }
        }
        if (rule.Kind == PassiveKind.Collector) { Projectile.friendly = false; return; }
        NPC target = CatalogUtility.Target(state);
        if (rule.Relic == RelicId.HecateLantern && Projectile.ai[1] > 0) { Projectile.friendly = false; return; }
        if (rule.Relic == RelicId.MonkeyKingGourd && owner.itemAnimation == 0) { Projectile.friendly = false; return; }
        if (rule.Relic == RelicId.Gjallarhorn && Projectile.ai[1] == 0 && target != null && owner.DistanceSQ(target.Center) < 450 * 450)
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 12, .2f);
        if (state.OwnerReady && target != null && ++Projectile.localAI[0] >= Math.Max(30, rule.Interval))
        {
            Projectile.localAI[0] = 0;
            if (rule.Relic == RelicId.MonkeyKingGourd) { state.EchoHeld(rule, target, Projectile.Center); return; }
            int damage = 18 + RelicRuntimeCatalog.ById[rule.Relic].Tier * 7;
            CatalogCombat.Fire(owner, rule with { Value = damage }, target, origin: Projectile.Center);
        }
    }
    public override bool PreDraw(ref Color lightColor)
    {
        Player owner = Main.player[Projectile.owner];
        if (!owner.GetModPlayer<RelicPlayer>().ShowVisuals || !RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule)) return false;
        if (rule.Kind == PassiveKind.Collector || rule.Relic == RelicId.KitsuneScroll)
        {
            Main.instance.LoadProjectile(ProjectileID.FennecFox);
            Texture2D fox = TextureAssets.Projectile[ProjectileID.FennecFox].Value;
            int foxHeight = fox.Height / Math.Max(1, Main.projFrames[ProjectileID.FennecFox]);
            Rectangle foxFrame = new(0, 0, fox.Width, foxHeight);
            Main.EntitySpriteDraw(fox, Projectile.Center - Main.screenPosition, foxFrame, Color.White * .85f, 0,
                foxFrame.Size() * .5f, .8f, owner.direction < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
        int npcType = rule.Kind == PassiveKind.CapturedLegion ? (int)Projectile.ai[2] :
            rule.Relic == RelicId.CerberusWrath ? NPCID.Hellhound : rule.Element switch
            { "Fire" => NPCID.FireImp, "Water" => NPCID.Goldfish, "Light" => NPCID.Pixie, _ => NPCID.Ghost };
        if (npcType <= 0 || npcType >= NPCLoader.NPCCount) npcType = NPCID.BlueSlime;
        Main.instance.LoadNPC(npcType);
        Texture2D texture = TextureAssets.Npc[npcType].Value;
        int height = texture.Height / Math.Max(1, Main.npcFrameCount[npcType]);
        Rectangle frame = new(0, 0, texture.Width, height);
        float scale = Math.Min(1, 42f / Math.Max(frame.Width, frame.Height));
        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Color.White * .8f, 0,
            frame.Size() * .5f, scale, owner.direction < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
        return false;
    }
}
