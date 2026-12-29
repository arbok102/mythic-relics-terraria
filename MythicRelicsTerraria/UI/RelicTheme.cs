using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

// Original Mythic Relics GUI components, imported unchanged from the user's Minecraft project.
internal static class RelicTheme
{
    public static readonly Color Gold = new(229,191,104), Text = new(224,223,237), Muted = new(171,165,191),
        Green = new(145,209,125), Background = new(16,19,34), Selection = new(48,33,63);
    private static readonly Dictionary<string, Asset<Texture2D>> textures = new();
    public static Texture2D Texture(string name)
    {
        if (!textures.TryGetValue(name,out var texture)) textures[name] = texture = ModContent.Request<Texture2D>("MythicRelicsTerraria/Assets/UI/Original/"+name,AssetRequestMode.ImmediateLoad);
        return texture.Value;
    }
    public static void Box(SpriteBatch batch, string name, Rectangle destination, int border = 6)
    {
        if (destination.Width<=0 || destination.Height<=0) return;
        var texture=Texture(name); int b=Math.Min(border,Math.Min(destination.Width,destination.Height)/2);
        int[] sx={0,b,texture.Width-b}, sy={0,b,texture.Height-b}, sw={b,texture.Width-2*b,b}, sh={b,texture.Height-2*b,b};
        int[] dx={destination.X,destination.X+b,destination.Right-b}, dy={destination.Y,destination.Y+b,destination.Bottom-b},
            dw={b,destination.Width-2*b,b}, dh={b,destination.Height-2*b,b};
        for (int y=0;y<3;y++) for(int x=0;x<3;x++)
            if(dw[x]>0&&dh[y]>0&&sw[x]>0&&sh[y]>0) batch.Draw(texture,new Rectangle(dx[x],dy[y],dw[x],dh[y]),new Rectangle(sx[x],sy[y],sw[x],sh[y]),Color.White);
    }
    public static void Icon(SpriteBatch batch,string name,Rectangle bounds,Color? tint=null) => batch.Draw(Texture(name),bounds,tint??Color.White);
    public static void Fill(SpriteBatch batch,Rectangle bounds,Color color) => batch.Draw(TextureAssets.MagicPixel.Value,bounds,color);
    public static void Divider(SpriteBatch batch,Rectangle bounds)
    {
        Fill(batch,new(bounds.X,bounds.Y+4,bounds.Width,1),new(129,96,60));
        Icon(batch,"divider_gem",new(bounds.Center.X-4,bounds.Y,8,8));
    }
    public static void Slot(SpriteBatch batch,Rectangle bounds,bool selected=false,bool locked=false)
    {
        Fill(batch,bounds,selected?Gold:new Color(81,77,101));
        Fill(batch,new(bounds.X+2,bounds.Y+2,bounds.Width-4,bounds.Height-4),selected?Selection:new Color(37,35,54));
        if(locked)
        {
            int x=bounds.Center.X,y=bounds.Center.Y;
            Fill(batch,new(x-5,y,10,8),Muted);Fill(batch,new(x-3,y-5,6,2),Muted);
            Fill(batch,new(x-4,y-4,2,6),Muted);Fill(batch,new(x+2,y-4,2,6),Muted);
        }
    }
    public static void Item(SpriteBatch batch,Item item,Rectangle bounds,float opacity=1)
    {
        if(item==null||item.IsAir)return;
        Main.instance.LoadItem(item.type);
        var texture=TextureAssets.Item[item.type].Value;
        var frame=Main.itemAnimations[item.type]?.GetFrame(texture)??texture.Frame();
        float scale=Math.Min(1,Math.Min((bounds.Width-8)/(float)frame.Width,(bounds.Height-8)/(float)frame.Height));
        batch.Draw(texture,bounds.Center.ToVector2(),frame,Color.White*opacity,0,frame.Size()*.5f,scale,SpriteEffects.None,0);
        if(item.stack>1)Utils.DrawBorderString(batch,item.stack.ToString(),new(bounds.X+3,bounds.Bottom-14),Text,.62f);
    }
}

internal class RelicPanel : UIPanel
{
    public string Skin {get;set;}="panel";
    public Color? EyeTint {get;set;}
    public RelicPanel(string skin="panel") { Skin=skin;BackgroundColor=RelicTheme.Background;BorderColor=RelicTheme.Gold;SetPadding(12); }
    protected override void DrawSelf(SpriteBatch batch)
    {
        var bounds=GetDimensions().ToRectangle();RelicTheme.Box(batch,Skin,bounds,Skin=="frame"?16:6);
        if(EyeTint is Color color)
        {for(int i=0;i<2;i++){int x=bounds.X+22+i*10;RelicTheme.Fill(batch,new(x,bounds.Y+7,7,3),color);RelicTheme.Fill(batch,new(x+3,bounds.Y+6,2,5),RelicTheme.Background);}}
    }
}

internal sealed class RelicButton : UITextPanel<string>
{
    private readonly float fontScale;
    public bool Enabled {get;set;}=true;
    public bool Selected {get;set;}
    public string IconName {get;set;}
    public RelicButton(string text,float scale=.75f,bool large=false):base(text,scale,large)
    { fontScale=scale;TextColor=RelicTheme.Text;SetPadding(6); }
    protected override void DrawSelf(SpriteBatch batch)
    {
        var bounds=GetDimensions().ToRectangle();
        RelicTheme.Box(batch,!Enabled?"button_disabled":Selected?"selected":IsMouseHovering?"button_hover":"button",bounds);
        if(IconName!=null)RelicTheme.Icon(batch,IconName,new(bounds.X+7,bounds.Center.Y-7,14,14));
        TextColor=!Enabled?RelicTheme.Muted:Selected?RelicTheme.Gold:RelicTheme.Text;
        string caption=Text;int available=bounds.Width-(IconName==null?14:34);
        while(caption.Length>1&&FontAssets.MouseText.Value.MeasureString(caption).X*fontScale>available)caption=caption[..^1];
        Utils.DrawBorderString(batch,caption,new(bounds.Center.X+(IconName==null?0:8),bounds.Center.Y),TextColor,fontScale,.5f,.5f);
    }
    public override void LeftClick(UIMouseEvent evt) { if(Enabled)base.LeftClick(evt); }
    public override void RightClick(UIMouseEvent evt) { if(Enabled)base.RightClick(evt); }
}

internal sealed class RelicItemSlot : UIElement
{
    private readonly Func<Item> item;
    private readonly Action<bool> click;
    public bool Selected {get;set;}
    public bool Locked {get;set;}
    public bool RepeatRight {get;set;}
    public string SlotArea {get;set;}
    public int SlotIndex {get;set;}
    // The same physical hold survives panel rebuilds and moving over another slot.
    private static ulong nextRight;
    internal static void ResetRepeatDelay()=>nextRight=0;
    public RelicItemSlot(Func<Item> item,Action<bool> click=null,int size=42)
    { this.item=item;this.click=click;Width.Set(size,0);Height.Set(size,0); }
    public override void LeftClick(UIMouseEvent evt) { base.LeftClick(evt);if(!Locked)click?.Invoke(false); }
    public override void RightClick(UIMouseEvent evt) { base.RightClick(evt);if(!Locked){nextRight=Main.GameUpdateCount+18;click?.Invoke(true);} }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if(!RepeatRight||Locked||!IsMouseHovering||!Main.mouseRight||Main.mouseRightRelease)return;
        Item current=item();
        bool stackable=current.IsAir?!Main.mouseItem.IsAir&&Main.mouseItem.maxStack>1:
            current.maxStack>1&&(Main.mouseItem.IsAir||Main.mouseItem.type==current.type);
        if(stackable&&Main.GameUpdateCount>=nextRight)
        {nextRight=Main.GameUpdateCount+8;click?.Invoke(true);}
    }
    protected override void DrawSelf(SpriteBatch batch)
    {
        var bounds=GetDimensions().ToRectangle();RelicTheme.Slot(batch,bounds,Selected,Locked);
        Item current=item();RelicTheme.Item(batch,current,bounds,Locked?.35f:1);
        if(IsMouseHovering)
        {
            Main.LocalPlayer.mouseInterface=true;
            if(current!=null&&!current.IsAir){Main.HoverItem=current.Clone();Main.hoverItemName=current.Name;}
        }
    }
}

internal sealed class RelicScrollbar : UIScrollbar
{
    protected override void DrawSelf(SpriteBatch batch)
    {
        var bounds=GetDimensions().ToRectangle();RelicTheme.Box(batch,"panel",bounds,3);
        float fraction=MaxViewSize<=0?1:Math.Clamp(ViewSize/MaxViewSize,0,1);
        int height=Math.Max(18,(int)((bounds.Height-4)*fraction));
        int offset=(int)((bounds.Height-height-4)*Math.Clamp(ViewPosition/Math.Max(1,MaxViewSize-ViewSize),0,1));
        RelicTheme.Box(batch,"selected",new(bounds.X+2,bounds.Y+2+offset,Math.Max(1,bounds.Width-4),height),3);
    }
}
