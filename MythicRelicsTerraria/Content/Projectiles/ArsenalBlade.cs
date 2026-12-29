using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Content.Projectiles;

public sealed class ArsenalBlade : ModProjectile
{
    public override string Texture=>"Terraria/Images/Item_"+Terraria.ID.ItemID.CopperShortsword;
    public override void SetDefaults()
    {Projectile.width=Projectile.height=30;Projectile.friendly=true;Projectile.penetrate=-1;Projectile.tileCollide=false;Projectile.timeLeft=90;Projectile.DamageType=DamageClass.Melee;Projectile.usesLocalNPCImmunity=true;Projectile.localNPCHitCooldown=30;}
    public override void AI()
    {
        Player owner=Main.player[Projectile.owner];int slot=(int)Projectile.ai[0];var vault=RelicWorkbenchSystem.Instance.For(owner);
        if(!owner.active||owner.dead||slot<0||slot>=5||!owner.GetModPlayer<RelicPlayer>().Enabled(EffectId.GilgameshBelt_ArsenalEcho)||(Main.netMode!=Terraria.ID.NetmodeID.MultiplayerClient||Projectile.owner==Main.myPlayer)&&!RelicWorkbenchSystem.BladesUnlocked(owner)||(Main.netMode!=Terraria.ID.NetmodeID.MultiplayerClient||Projectile.owner==Main.myPlayer)&&(vault.Blades[slot]<0||vault.Items[vault.Blades[slot]].IsAir)){Projectile.Kill();return;}
        bool remote=Main.netMode==Terraria.ID.NetmodeID.MultiplayerClient&&Projectile.owner!=Main.myPlayer;
        Item weapon=remote?new Item((int)Projectile.ai[1]):vault.Items[vault.Blades[slot]];
        if(!remote){Projectile.ai[1]=weapon.type;Projectile.ai[2]=vault.BladeMode;}
        int mode=(int)Projectile.ai[2];Projectile.timeLeft=90;Projectile.damage=Math.Max(1,(int)(owner.GetWeaponDamage(weapon)*.5f));Projectile.knockBack=weapon.knockBack*.5f;
        var targets=Main.npc.Where(n=>n.active&&n.CanBeChasedBy()&&n.DistanceSQ(owner.Center)<700*700&&Collision.CanHitLine(owner.position,owner.width,owner.height,n.position,n.width,n.height)).OrderBy(n=>n.DistanceSQ(owner.Center)).ToArray();
        NPC target=targets.Length==0?null:targets[mode==1?slot%targets.Length:0];
        float angle=(float)(Main.GameUpdateCount*.035+slot*MathHelper.TwoPi/5),phase=(float)(Main.GameUpdateCount%120)/120;
        Vector2 home=owner.Center+new Vector2(70,-20).RotatedBy(angle),destination=home;
        Projectile.friendly=target!=null;
        if(target!=null)
        {
            destination=mode switch {
                0=>target.Center+new Vector2(54,0).RotatedBy(angle*3),
                1=>target.Center+new Vector2((slot-2)*18,-180+phase*360),
                _=>phase<.35f?Vector2.Lerp(home,target.Center,phase/.35f):phase<.7f?target.Center+new Vector2(50,0).RotatedBy(angle*2):Vector2.Lerp(target.Center,home,(phase-.7f)/.3f)
            };
        }
        Projectile.velocity=(destination-Projectile.Center)*.2f;Projectile.rotation=Projectile.velocity.ToRotation()+MathHelper.PiOver4;
        if(Projectile.DistanceSQ(owner.Center)>1200*1200)Projectile.Center=home;
    }
    public override bool PreDraw(ref Color lightColor)
    {
        Player owner=Main.player[Projectile.owner];if(!owner.GetModPlayer<RelicPlayer>().ShowVisuals)return false;
        var vault=RelicWorkbenchSystem.Instance.For(owner);int slot=(int)Projectile.ai[0];if(slot<0||slot>=5||(int)Projectile.ai[1]<=0)return false;
        Item weapon=new((int)Projectile.ai[1]);if(weapon.IsAir)return false;Main.instance.LoadItem(weapon.type);
        var texture=TextureAssets.Item[weapon.type].Value;var frame=Main.itemAnimations[weapon.type]?.GetFrame(texture)??texture.Frame();
        Main.EntitySpriteDraw(texture,Projectile.Center-Main.screenPosition,frame,Color.White,Projectile.rotation,frame.Size()*.5f,Math.Min(1,40f/Math.Max(frame.Width,frame.Height)),SpriteEffects.None);return false;
    }
}

public sealed class ArsenalBladePlayer : ModPlayer
{
    public override void PostUpdate()
    {
        if(!Player.GetModPlayer<ExpandedRelicPlayer>().OwnerReady||Player.dead||!Player.GetModPlayer<RelicPlayer>().Enabled(EffectId.GilgameshBelt_ArsenalEcho)||!RelicWorkbenchSystem.BladesUnlocked(Player))return;
        var vault=RelicWorkbenchSystem.Instance.For(Player);int type=ModContent.ProjectileType<ArsenalBlade>();
        for(int i=0;i<5;i++)if(vault.Blades[i]>=0&&!Main.projectile.Any(p=>p.active&&p.owner==Player.whoAmI&&p.type==type&&(int)p.ai[0]==i))
            Projectile.NewProjectile(Player.GetSource_Misc("MythicRelicBlade"),Player.Center,Vector2.Zero,type,1,0,Player.whoAmI,i,vault.Items[vault.Blades[i]].type,vault.BladeMode);
    }
}
