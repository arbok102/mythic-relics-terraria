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

public sealed class DivineStrike : ModProjectile
{
    private Vector2 beamEnd;
    public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DiamondBolt;
    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 16; Projectile.friendly = true; Projectile.timeLeft = 120;
        Projectile.penetrate = 4; Projectile.tileCollide = true; Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = 20;
    }
    public static DamageClass AttackClass(RelicId relic) => relic == RelicId.WarAuthority ? DamageClass.Melee : relic == RelicId.DeathAuthority ? DamageClass.Summon :
        relic == RelicId.ArsenalAuthority ? DamageClass.Ranged : relic == RelicId.DivineSpark ? DamageClass.Generic : DamageClass.Magic;
    public static void Fire(Player player, RelicRule rule, NPC target, int count = 1, int variant = 0, Vector2? origin = null)
    {
        if (Main.netMode == NetmodeID.Server || player.whoAmI != Main.myPlayer || target == null || !target.CanBeChasedBy() || player.DistanceSQ(target.Center) > 1600 * 1600) return;
        int existing = 0;
        foreach (Projectile projectile in Main.ActiveProjectiles)
            if (projectile.owner == player.whoAmI && projectile.friendly && CatalogCombat.Generated(projectile)) existing++;
        if (existing >= 48) return;
        count = Math.Clamp(count, 1, Math.Min(6, 48 - existing));
        int damage = Math.Max(1, (int)player.GetTotalDamage(AttackClass(rule.Relic)).ApplyTo(rule.Value * player.GetModPlayer<AuthorityPlayer>().ElementMultiplier(Element(rule, variant))));
        for (int i = 0; i < count; i++)
        {
            Vector2 start = origin ?? player.Center;
            if (rule.Relic == RelicId.DestructionAuthority && variant == 1) start += new Vector2((i - (count - 1) * .5f) * 36, -32);
            Vector2 velocity = (target.Center - start).SafeNormalize(Vector2.UnitX).RotatedBy((i - (count - 1) * .5f) * .13f) * 12;
            if (rule.Relic == RelicId.DestructionAuthority && variant == 2) velocity.Y -= 5;
            int index = Projectile.NewProjectile(player.GetSource_Misc("MythicRelics:Authority:" + rule.Id), start, velocity,
                ModContent.ProjectileType<DivineStrike>(), damage, 2, player.whoAmI, (int)rule.Id, target.whoAmI, variant);
            if (index >= 0 && index < Main.maxProjectiles) Main.projectile[index].DamageType = AttackClass(rule.Relic);
        }
    }
    private static string Element(RelicRule rule, int variant) => rule.Relic == RelicId.MagicAuthority ? variant switch { 0 => "Fire", 1 => "Frost", _ => "Lightning" } :
        rule.Relic == RelicId.DestructionAuthority && variant == 2 ? "Fire" : rule.Element;
    private static bool Beam(RelicRule rule) => rule.Relic is RelicId.SolarAuthority or RelicId.KnowledgeAuthority;
    public override void AI()
    {
        if (Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers || !RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule)) { Projectile.Kill(); return; }
        Player owner = Main.player[Projectile.owner];
        if (!owner.active || owner.dead || !owner.GetModPlayer<RelicPlayer>().Enabled(rule.Id)) { Projectile.Kill(); return; }
        Projectile.DamageType = AttackClass(rule.Relic);
        int index = (int)Projectile.ai[1]; NPC target = index >= 0 && index < Main.maxNPCs && Main.npc[index].CanBeChasedBy() ? Main.npc[index] : null;
        int variant = (int)Projectile.ai[2]; string element = Element(rule, variant);
        if (Beam(rule))
        {
            if (Projectile.localAI[0]++ == 0) beamEnd = target?.Center ?? Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitX) * 500;
            Vector2 beam = beamEnd - Projectile.Center; if (beam.LengthSquared() > 900 * 900) beamEnd = Projectile.Center + beam.SafeNormalize(Vector2.UnitX) * 900;
            Projectile.velocity = Vector2.Zero; Projectile.tileCollide = false; Projectile.timeLeft = Math.Min(12, Projectile.timeLeft);
        }
        else if (rule.Relic == RelicId.OceanAuthority && variant == 1)
        {
            Projectile.velocity = Vector2.Zero; Projectile.tileCollide = false; Projectile.Resize(128, 128); Projectile.timeLeft = Math.Min(60, Projectile.timeLeft);
            if (Main.netMode != NetmodeID.MultiplayerClient && Main.GameUpdateCount % 10 == 0)
                foreach (NPC npc in Main.ActiveNPCs)
                    if (npc.CanBeChasedBy() && !npc.boss && npc.realLife < 0 && npc.knockBackResist > 0 && npc.DistanceSQ(Projectile.Center) < 150 * 150)
                        npc.velocity += (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * .8f;
        }
        else if (rule.Relic == RelicId.WarAuthority || rule.Relic == RelicId.DestructionAuthority && variant == 1)
        {
            Projectile.velocity = Vector2.Zero; Projectile.tileCollide = false;
            Projectile.Resize(rule.Relic == RelicId.WarAuthority ? 88 : 32, rule.Relic == RelicId.WarAuthority ? 88 : 96);
            Projectile.timeLeft = Math.Min(15, Projectile.timeLeft);
        }
        else
        {
            if (target != null)
            {
                float speed = element == "Lightning" ? 17 : 12;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed, .07f);
            }
            if (rule.Relic == RelicId.DestructionAuthority && variant == 2) Projectile.velocity.Y += .2f;
            if (element is "Soul" or "Wind") Projectile.tileCollide = false;
        }
        Projectile.rotation += element == "Water" ? .2f : .12f;
        var preferences = owner.GetModPlayer<RelicPlayer>();
        if (!Main.dedServ && preferences.ShowVisuals)
        {
            Color color = RelicBolt.Tint(element); Lighting.AddLight(Projectile.Center, color.ToVector3() * .35f);
            if (preferences.ShowParticles && Main.rand.NextBool(4)) Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemDiamond, newColor: color, Scale: .8f);
        }
    }
    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        if (!RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule) || !Beam(rule)) return null;
        if (Projectile.localAI[0] == 0) return false;
        float collision = 0;
        return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, beamEnd, 8, ref collision);
    }
    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (!RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule)) return;
        string element = Element(rule, (int)Projectile.ai[2]);
        if (element is "Fire" or "Frost" or "Lightning" or "Blood") target.AddBuff(CatalogCombat.Debuff(element), 180);
        if (rule.Relic is RelicId.SolarAuthority or RelicId.KnowledgeAuthority) target.AddBuff(ModContent.BuffType<DivineExposure>(), 180);
        if (rule.Relic == RelicId.OceanAuthority) target.AddBuff(BuffID.Ichor, 120);
    }
    public override bool PreDraw(ref Color lightColor)
    {
        if (Projectile.owner >= Main.maxPlayers || !Main.player[Projectile.owner].GetModPlayer<RelicPlayer>().ShowVisuals ||
            !RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule)) return false;
        string element = Element(rule, (int)Projectile.ai[2]); Color tint = RelicBolt.Tint(element);
        if (Beam(rule)) { if (Projectile.localAI[0] == 0) return false; Line(Projectile.Center, beamEnd, tint * .7f, 7); Line(Projectile.Center, beamEnd, Color.White * .85f, 2); return false; }
        if (rule.Relic == RelicId.OceanAuthority && (int)Projectile.ai[2] == 1 || element == "Moon")
        {
            int segments = element == "Moon" ? 14 : 28; float radius = element == "Moon" ? 16 : 48;
            for (int i = 0; i < segments; i++)
            {
                float a = Projectile.rotation + i * MathHelper.TwoPi / 28, b = Projectile.rotation + (i + 1) * MathHelper.TwoPi / 28;
                Line(Projectile.Center + new Vector2(radius, 0).RotatedBy(a), Projectile.Center + new Vector2(radius, 0).RotatedBy(b), tint, 3);
            }
            return false;
        }
        Texture2D texture = TextureAssets.Projectile[Type].Value;
        Vector2 scale = rule.Relic == RelicId.DestructionAuthority && (int)Projectile.ai[2] == 1 ? new Vector2(1.2f, 4) :
            rule.Relic == RelicId.WarAuthority ? new Vector2(3, .6f) : Vector2.One;
        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, tint, Projectile.rotation, texture.Size() * .5f, scale, SpriteEffects.None);
        return false;
    }
    private static void Line(Vector2 start, Vector2 end, Color color, float thickness)
    {
        Vector2 difference = end - start;
        Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, start - Main.screenPosition, new Rectangle(0, 0, 1, 1), color,
            difference.ToRotation(), Vector2.Zero, new Vector2(difference.Length(), thickness), SpriteEffects.None);
    }
}
