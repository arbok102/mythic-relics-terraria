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

public sealed class RelicBolt : ModProjectile
{
    public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DiamondBolt;
    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 14; Projectile.friendly = true; Projectile.DamageType = DamageClass.Generic;
        Projectile.timeLeft = 120; Projectile.penetrate = 2; Projectile.tileCollide = true;
        Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = 20;
    }
    public override void AI()
    {
        if (!RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule)) { Projectile.Kill(); return; }
        Projectile.DamageType = CatalogCombat.AttackClass(rule);
        if (rule.Kind == PassiveKind.LandingShot || rule.Relic == RelicId.HerculesCuirass || rule.Element == "Sound")
        {
            Projectile.velocity = Vector2.Zero; Projectile.tileCollide = false;
            Projectile.Resize(rule.Element == "Sound" ? 180 : 128, rule.Element == "Sound" ? 180 : 80);
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 15);
        }
        else if (rule.Kind == PassiveKind.FlameTrail)
        {
            Projectile.velocity = Vector2.Zero; Projectile.tileCollide = false;
            Projectile.Resize(28, 36); Projectile.timeLeft = Math.Min(Projectile.timeLeft, 60);
        }
        else if (rule.Kind == PassiveKind.DelayedBlast)
        {
            Projectile.velocity = Vector2.Zero; Projectile.tileCollide = false;
            if (Projectile.ai[2] > 0) { Projectile.ai[2]--; Projectile.friendly = false; }
            else { Projectile.friendly = true; Projectile.Resize(72, 72); Projectile.timeLeft = Math.Min(Projectile.timeLeft, 3); }
        }
        else
        {
            int index = (int)Projectile.ai[1];
            if (index >= 0 && index < Main.maxNPCs && Main.npc[index].CanBeChasedBy())
            {
                Vector2 desired = (Main.npc[index].Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, .055f);
            }
            if (rule.Element == "Earth") Projectile.velocity.Y += .12f;
        }
        Projectile.rotation += .18f;
        Player owner = Main.player[Projectile.owner];
        if (!Main.dedServ && owner.GetModPlayer<RelicPlayer>().ShowVisuals)
        {
            Color color = Tint(rule.Element);
            Lighting.AddLight(Projectile.Center, color.ToVector3() * .35f);
            if (owner.GetModPlayer<RelicPlayer>().ShowParticles && Main.rand.NextBool(4))
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemDiamond, newColor: color, Scale: .7f);
        }
    }
    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule) &&
            rule.Element is "Fire" or "Frost" or "Lightning" or "Venom" or "Blood") target.AddBuff(CatalogCombat.Debuff(rule.Element), 120);
        // Deliberately no accessory callbacks or secondary attacks here.
    }
    public override bool PreDraw(ref Color lightColor)
    {
        if (Projectile.owner >= 0 && !Main.player[Projectile.owner].GetModPlayer<RelicPlayer>().ShowVisuals) return false;
        var texture = TextureAssets.Projectile[Type].Value;
        string element = RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule) ? rule.Element : "Arcane";
        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Tint(element), Projectile.rotation,
            texture.Size() * .5f, Projectile.ai[2] > 0 ? .5f : 1, SpriteEffects.None);
        return false;
    }
    public static Color Tint(string element) => element switch
    {
        "Fire" => Color.OrangeRed, "Frost" => Color.LightSkyBlue, "Water" or "Rain" => Color.DeepSkyBlue,
        "Light" or "Star" => Color.Gold, "Moon" => Color.Silver, "Lightning" => Color.Yellow,
        "Blood" => Color.Crimson, "Earth" => Color.SandyBrown, "Venom" => Color.LimeGreen,
        "Wind" => Color.LightCyan, "Soul" => Color.MediumPurple, "Sound" => Color.Pink, _ => Color.Violet
    };
}
