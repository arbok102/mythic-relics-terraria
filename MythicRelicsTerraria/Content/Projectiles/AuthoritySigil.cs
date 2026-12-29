using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Content.Projectiles;

public sealed class AuthoritySigil : ModProjectile
{
    private Asset<Texture2D> art;
    public override string Texture => "MythicRelicsTerraria/Assets/Relics/SolarAuthority";
    public override void SetDefaults()
    { Projectile.width = Projectile.height = 32; Projectile.friendly = false; Projectile.tileCollide = false; Projectile.penetrate = -1; Projectile.timeLeft = 2; }
    public static void Ensure(Player player, RelicRule rule, int wanted, int duration = 0)
    {
        if (Main.netMode == Terraria.ID.NetmodeID.Server || player.whoAmI != Main.myPlayer || !player.GetModPlayer<RelicPlayer>().ShowVisuals) return;
        int current = 0, total = 0;
        foreach (Projectile p in Main.ActiveProjectiles)
        {
            if (p.owner != player.whoAmI || p.ModProjectile is not AuthoritySigil) continue;
            total++; if ((int)p.ai[0] != (int)rule.Id) continue;
            current++; if (duration > 0) p.timeLeft = Math.Max(p.timeLeft, duration);
        }
        for (int i = current; i < Math.Min(wanted, 3) && total < 12; i++, total++)
        {
            int index = Projectile.NewProjectile(player.GetSource_Misc("MythicRelics:AuthoritySigil"), player.Center, Vector2.Zero,
                ModContent.ProjectileType<AuthoritySigil>(), 0, 0, player.whoAmI, (int)rule.Id, i, duration);
            if (index >= 0 && index < Main.maxProjectiles && duration > 0) Main.projectile[index].timeLeft = duration;
        }
    }
    public override void AI()
    {
        if (Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers || !RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule)) { Projectile.Kill(); return; }
        Player owner = Main.player[Projectile.owner]; var relics = owner.GetModPlayer<RelicPlayer>();
        if (!owner.active || owner.dead || !relics.Enabled(rule.Id) || !relics.ShowVisuals) { Projectile.Kill(); return; }
        if (Projectile.ai[2] == 0) Projectile.timeLeft = 2;
        float angle = (float)(Main.GameUpdateCount * .025 + Projectile.ai[1] * 2.1);
        Vector2 desired = owner.Center + new Vector2(90, 0).RotatedBy(angle) - new Vector2(0, 25);
        Projectile.velocity = (desired - Projectile.Center) * .2f;
    }
    public override bool PreDraw(ref Color lightColor)
    {
        if (!RelicRuntimeCatalog.ByEffect.TryGetValue((EffectId)(int)Projectile.ai[0], out var rule)) return false;
        art ??= ModContent.Request<Texture2D>(RelicArtCatalog.Get(rule.Relic).TexturePath);
        float scale = rule.Relic == RelicId.SolarAuthority ? .9f : .65f;
        Main.EntitySpriteDraw(art.Value, Projectile.Center - Main.screenPosition, null, Color.White * .75f, 0,
            art.Value.Size() * .5f, scale, SpriteEffects.None);
        return false;
    }
}
