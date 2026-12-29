using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Systems;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Map;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace MythicRelicsTerraria.UI;

[Autoload(Side=ModSide.Client)]
public sealed class RelicJournalSystem : ModSystem
{
    private UserInterface controller;
    private RelicJournal menu;
    private GameTime time=new();
    public bool IsOpen=>menu?.Visible==true;
    public override void Load(){menu=new();menu.Activate();controller=new();controller.SetState(menu);}
    public void Open(){RelicMenus.CloseAll();Main.playerInventory=true;menu.Open();}
    public void Close()=>menu?.Close();
    public override void UpdateUI(GameTime gameTime)
    {time=gameTime;if(Main.gameMenu||!Main.playerInventory||Main.LocalPlayer.dead){Close();return;}if(menu.Visible)controller.Update(gameTime);}
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index=layers.FindIndex(layer=>layer.Name=="Vanilla: Mouse Text");
        layers.Insert(index<0?layers.Count:index,new LegacyGameInterfaceLayer("MythicRelics: Journal",()=>
        {if(!Main.gameMenu&&menu.Visible)controller.Draw(Main.spriteBatch,time);return true;},InterfaceScaleType.UI));
    }
    public override void OnWorldUnload()=>Close();
}

internal sealed class RelicParagraph : UIElement
{
    private readonly string text;
    private readonly float scale;
    private readonly Color color;
    public RelicParagraph(string text,float width,float scale=.7f,Color? color=null)
    {this.text=text;this.scale=scale;this.color=color??RelicTheme.Text;Width.Set(width,0);Height.Set(Lines(width).Count*22*scale+6,0);}
    private List<string> Lines(float width)
    {
        var lines=new List<string>();
        foreach(string paragraph in text.Split('\n'))
        {
            string line="";
            foreach(string word in paragraph.Split(' '))
            {
                string candidate=line.Length==0?word:line+" "+word;
                if(line.Length>0&&FontAssets.MouseText.Value.MeasureString(candidate).X*scale>width){lines.Add(line);line=word;}else line=candidate;
            }
            lines.Add(line);
        }
        return lines;
    }
    protected override void DrawSelf(SpriteBatch batch)
    {
        var bounds=GetDimensions();float y=bounds.Y;
        foreach(string line in Lines(bounds.Width)){Utils.DrawBorderString(batch,line,new(bounds.X,y),color,scale);y+=22*scale;}
    }
}

internal sealed class RelicExperienceBar : UIElement
{
    private readonly Func<RelicTrainingState> state;
    private readonly Func<float> progress;
    public RelicExperienceBar(Func<RelicTrainingState> state){this.state=state;Height.Set(22,0);}
    public RelicExperienceBar(Func<float> progress){this.progress=progress;Height.Set(22,0);}
    protected override void DrawSelf(SpriteBatch batch)
    {
        var bounds=GetDimensions().ToRectangle();var value=state?.Invoke()??new RelicTrainingState();
        double low=RelicTrainingState.Threshold(value.Level),high=RelicTrainingState.Threshold(Math.Min(100,value.Level+1));
        float fraction=progress!=null?progress():value.Level==100?1:(float)((value.Experience-low)/Math.Max(.001,high-low));
        RelicTheme.Box(batch,"xp_frame",bounds);
        if(fraction>0)RelicTheme.Box(batch,"xp_fill",new(bounds.X+4,bounds.Y+4,(int)((bounds.Width-8)*fraction),bounds.Height-8),2);
        Utils.DrawBorderString(batch,$"{fraction:P0}",new(bounds.Center.X,bounds.Center.Y),RelicTheme.Text,.65f,.5f,.5f);
    }
}

internal sealed class RelicJournal : UIState
{
    private readonly RelicPanel panel=new("frame"){HAlign=.5f,VAlign=.5f};
    private Guid selected;
    private RelicId source;
    private int tab,refresh;
    private UIScrollbar contentBar;
    private float width,height;
    public bool Visible{get;private set;}
    private RelicTrainingPlayer Owner=>Main.LocalPlayer.GetModPlayer<RelicTrainingPlayer>();
    internal static string T(string key,params object[] args)=>Language.GetTextValue("Mods.MythicRelicsTerraria.UI.Training."+key,args);
    private static bool Pt=>Language.ActiveCulture.Name=="pt-BR";
    private static string Name(RelicId id)=>Language.GetTextValue($"Mods.MythicRelicsTerraria.Items.{id}.DisplayName");
    public void Open(){Visible=true;RemoveAllChildren();Append(panel);refresh=0;}
    public void Close(){Visible=false;RemoveAllChildren();}
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);if(panel.IsMouseHovering)Main.LocalPlayer.mouseInterface=true;
        if(--refresh<=0||width!=Math.Min(1080,Main.screenWidth/Main.UIScale-24)||height!=Math.Min(620,Main.screenHeight/Main.UIScale-24))Refresh();
    }
    private void Refresh()
    {
        refresh=60;float scroll=contentBar?.ViewPosition??0;
        width=Math.Min(1080,Main.screenWidth/Main.UIScale-24);height=Math.Min(620,Main.screenHeight/Main.UIScale-24);
        panel.Width.Set(width,0);panel.Height.Set(height,0);panel.RemoveAllChildren();
        var items=Owner.AccessibleItems().GroupBy(item=>item.GetGlobalItem<RelicTrainingItem>().Identity).Select(group=>group.First())
            .OrderByDescending(item=>Owner.Equipped.Contains(item)).ThenBy(item=>{RelicTrainingItem.TryId(item,out var id);return RelicArtCatalog.Get(id).Number;}).ToArray();
        Item selectedItem=items.FirstOrDefault(item=>item.GetGlobalItem<RelicTrainingItem>().Identity==selected)??items.FirstOrDefault();
        Label("MYTHIC RELICS",8,2,1,RelicTheme.Gold);Button("×",width-66,0,30,Close);
        if(selectedItem==null){Label(T("NoRelics"),8,60,.8f);return;}
        selected=selectedItem.GetGlobalItem<RelicTrainingItem>().Identity;RelicTrainingItem.TryId(selectedItem,out var root);
        var sources=FusionCatalog.SourcesFor(root).ToArray();if(!sources.Contains(source))source=root;
        var data=selectedItem.GetGlobalItem<RelicTrainingItem>();var state=data.StateFor(source);var profile=TrainingCatalog.All[source];
        var icon=new RelicItemSlot(()=>selectedItem);icon.Left.Set(4,0);icon.Top.Set(31,0);panel.Append(icon);
        var name=new RelicParagraph(Name(root),width*.45f-60,.75f);name.Left.Set(54,0);name.Top.Set(38,0);panel.Append(name);
        float left=Math.Clamp(width*.25f,155,250),right=width-left-46;
        bool milestone=root is RelicId.DivineSpark or RelicId.Ananta;
        int stage=root==RelicId.DivineSpark?selectedItem.GetGlobalItem<DivineSparkProgress>().Stage:1+(Main.hardMode?1:0)+(NPC.downedPlantBoss?1:0)+(NPC.downedGolemBoss?1:0)+(NPC.downedMoonlord?1:0);
        Label(milestone?(root==RelicId.DivineSpark?Language.GetTextValue("Mods.MythicRelicsTerraria.UI.SparkStage",stage,Language.GetTextValue("Mods.MythicRelicsTerraria.UI.SparkStage"+stage)):T("AnantaProgress",stage)):T("Level",state.Level,state.Available),width*.48f,2,.72f,RelicTheme.Gold);
        var xp=milestone?new RelicExperienceBar(()=>(float)stage/(root==RelicId.DivineSpark?7:5)):new RelicExperienceBar(()=>data.StateFor(source));
        xp.Left.Set(width*.48f,0);xp.Top.Set(29,0);xp.Width.Set(width*.48f-22,0);panel.Append(xp);
        Label(milestone?T("BossProgress"):T("Experience",Math.Floor(state.Experience).ToString("0"),Math.Ceiling(RelicTrainingState.Threshold(Math.Min(100,state.Level+1))).ToString("0")),width*.48f,56,.62f,RelicTheme.Muted);
        Label(T("SparkSlots",Main.LocalPlayer.inventory.Concat(Main.LocalPlayer.armor).Where(DivineSparkProgress.IsSpark).Select(i=>i.GetGlobalItem<DivineSparkProgress>().Stage).DefaultIfEmpty(0).Max(),AnantaAccessorySlot.EnabledCount(Main.LocalPlayer)),8,83,.64f,RelicTheme.Muted);
        var sidebar=List(0,112,left-8,height-188,out _);
        foreach(Item item in items)
        {
            var current=item;RelicTrainingItem.TryId(item,out var id);
            var row=new RelicButton((Owner.Equipped.Contains(item)?"◆ ":"")+Name(id),.66f){Selected=current==selectedItem};
            row.Width.Set(0,1);row.Height.Set(42,0);row.OnLeftClick+=(_,_)=>{selected=current.GetGlobalItem<RelicTrainingItem>().Identity;source=id;contentBar=null;Refresh();};sidebar.Add(row);
        }
        string[] tabs={"Upgrades","Details","Synergies","Locations"};
        for(int i=0;i<4;i++){int index=i;var b=Button(T(tabs[i]),left+i*(right/4+2),84,right/4-2,()=>{tab=index;contentBar=null;Refresh();});b.Selected=tab==i;b.IconName=tabs[i].ToLowerInvariant();}
        var list=List(left,126,right,height-209,out contentBar);
        void Text(string text,Color? color=null)=>list.Add(new RelicParagraph(text,right-24,.72f,color));
        void Row(string text,Action click,bool enabled=true){var b=new RelicButton(text,.7f){Enabled=enabled};b.Width.Set(0,1);b.Height.Set(32,0);b.OnLeftClick+=(_,_)=>click();list.Add(b);}
        void Request(TrainingOperation op,int node=0){RelicTrainingSystem.Request(selectedItem,op,node,source);refresh=10;}
        if(root!=source)Text(T("Inherited",Name(source)),RelicTheme.Gold);
        if(sources.Length>1)Row(T("Source",Name(source)),()=>{source=sources[(Array.IndexOf(sources,source)+1)%sources.Length];Refresh();});
        if(root==RelicId.DivineSpark&&tab==0)
        {
            Text(Language.GetTextValue("Mods.MythicRelicsTerraria.UI.SparkStage",stage,Language.GetTextValue("Mods.MythicRelicsTerraria.UI.SparkStage"+stage)),RelicTheme.Gold);
            Text(Language.GetTextValue("Mods.MythicRelicsTerraria.UI."+(stage==7?"SparkReady":"SparkNext"+stage)));
            Text(T("SparkHelp"));
        }
        else if(tab==0)
        {
            Text(T("TrainingNote"),RelicTheme.Muted);
            for(int i=0;i<profile.Nodes.Length;i++)
            {
                int index=i;var node=profile.Nodes[i];bool unlocked=state.Level>=node.Unlock;
                var card=new RelicPanel("card");card.Width.Set(0,1);card.SetPadding(9);
                var effects=RelicRuntimeCatalog.ById[source].Rules.Where(rule=>TrainingScaling.Node(profile,rule.Id)?.Id==node.Id&&TrainingScaling.Numeric(rule.Kind)).ToArray();
                string Preview(EffectId effect,Func<int,float> evaluate,bool percent)
                {
                    float current=evaluate(0),next=evaluate(1);int needed=1;
                    int remaining=Math.Max(0,node.Cap-state.Points.GetValueOrDefault(node.Id));
                    while(next<=current+.00001f&&needed<remaining)next=evaluate(++needed);
                    string Format(float value,bool signed=false)=>((double)value*(percent?100:1)).ToString(signed?"+0;-0;0":"0")+(percent?"%":"");
                    string line=Language.GetTextValue($"Mods.MythicRelicsTerraria.Effects.{EffectCatalog.Get(effect).Key}.Name")+": "+Format(current);
                    if(next>current+.00001f&&remaining>0)line+=T(needed==1?"WholePreview":"MilestonePreview",Format(next),Format(next-current,true),needed);
                    return line;
                }
                var lines=effects.Select(rule=>Preview(rule.Id,extra=>TrainingScaling.Evaluate(rule,state,extra,node.Id).Value,TrainingScaling.Percent(rule))).ToList();
                foreach(var effect in EffectCatalog.ByRelic[source].Where(effect=>TrainingScaling.LegacyBase(effect)!=null&&TrainingScaling.Node(profile,effect)?.Id==node.Id))
                    lines.Add(Preview(effect,extra=>TrainingScaling.LegacyValue(effect,state,extra,node.Id),TrainingScaling.LegacyPercent(effect)));
                string values=string.Join("\n",lines);
                string caption=(node.Id.StartsWith("effect_")?Language.GetTextValue($"Mods.MythicRelicsTerraria.Effects.{EffectCatalog.Get(EffectCatalog.ByRelic[source][Math.Min(index,EffectCatalog.ByRelic[source].Length-1)]).Key}.Name"):Pt?node.NamePt:node.NameEn)+"\n"+T("Node",state.Points.GetValueOrDefault(node.Id),node.Cap,node.Unlock)+"\n"+(values.Length==0?T("UtilityNode"):values);
                var description=new RelicParagraph(caption,right-110,.69f,unlocked?RelicTheme.Text:RelicTheme.Muted);card.Append(description);card.Height.Set(Math.Max(104,description.Height.Pixels+22),0);
                void Small(string caption,float y,Action click,bool enabled){var b=new RelicButton(caption,.65f){Enabled=enabled};b.Width.Set(43,0);b.Height.Set(26,0);b.HAlign=1;b.Top.Set(y,0);b.OnLeftClick+=(_,_)=>click();card.Append(b);}
                bool can=unlocked&&state.Available>0&&state.Points.GetValueOrDefault(node.Id)<node.Cap;
                Small("+",0,()=>Request(TrainingOperation.Invest,index),can);
                Small("++",28,()=>Request(TrainingOperation.InvestAll,index),can);
                Small(state.Automatic.Contains(node.Id)?"A ✓":"A",56,()=>Request(TrainingOperation.Automatic,index),true);list.Add(card);
            }
        }
        else if(tab==1)
        {
            Text(Pt?profile.LorePt:profile.LoreEn,RelicTheme.Gold);
            foreach(var action in RelicActivePowers.For(source).Select((action,index)=>(action,index)))
            {
                int cooldown=data.Cooldowns.GetValueOrDefault(source+"/"+action.action.Id);
                Text((Pt?action.action.NamePt:action.action.NameEn)+" · "+T("Unlock",action.action.Unlock)+" · "+T("CooldownTime",(cooldown+59)/60));
                Row(T("Activate"),()=>Request(TrainingOperation.Activate,action.index),Owner.Equipped.Contains(selectedItem)&&state.Level>=action.action.Unlock&&cooldown==0);
                Row(T("BindUniversal"),()=>Request(TrainingOperation.Select,action.index));
            }
            foreach(var effect in EffectCatalog.ByRelic[source].Select(EffectCatalog.Get))
            {
                Row((Main.LocalPlayer.GetModPlayer<RelicPlayer>().Preferences.IsEnabled(effect.Id)?"✓ ":"○ ")+Language.GetTextValue($"Mods.MythicRelicsTerraria.Effects.{effect.Key}.Name"),()=>
                {var preferences=Main.LocalPlayer.GetModPlayer<RelicPlayer>().Preferences;preferences.Set(effect.Id,!preferences.IsEnabled(effect.Id));Refresh();});
                Text(Language.GetTextValue($"Mods.MythicRelicsTerraria.Effects.{effect.Key}.Description"));
            }
        }
        else if(tab==2)
        {
            Text(T("SynergyNote"));
            foreach(var fusion in FusionCatalog.All.Where(f=>f.Components.Contains(source)||f.Id==source))
            {Text(Name(fusion.Id),RelicTheme.Gold);Text(string.Join(" + ",fusion.Components.Select(Name)));Text(T("FusionCost",RelicFusion.LunarBars,RelicFusion.FragmentCount,Lang.GetItemNameValue(ItemID.Search.GetId(fusion.Fragment))));}
        }
        else if(tab==3)
        {
            if(RelicAcquisition.All.TryGetValue(root,out var discovery))
            {
                Text(T("Discovery",T("Habitat"+discovery.Habitat)),RelicTheme.Gold);
                Text(T("ChestDiscovery"));
                Text(T("FragmentRecipe",discovery.CraftCost,discovery.SalvageYield));
            }
            int type=FusionRecipes.ItemType(root);bool found=false;
            foreach(var recipe in Main.recipe.Take(Recipe.numRecipes).Where(r=>r.createItem.type==type))
            {found=true;Text(string.Join(" + ",recipe.requiredItem.Where(i=>!i.IsAir).Select(i=>i.Name+" ×"+i.stack)),RelicTheme.Gold);Text(string.Join(", ",recipe.requiredTile.Where(t=>t>=0).Select(t=>Lang.GetMapObjectName(MapHelper.TileToLookup(t,0)))));foreach(var condition in recipe.Conditions)Text(condition.Description.Value);}
            if(!found)Text(T("NoRecipe"));
            Text(T("LocationsNote"));
        }
        else if(tab==4)
        {
            Owner.Practice.TryGetValue(source,out var practice);bool known=Owner.Knowledge.Contains(source);
            Text(T(known?"Researched":"ResearchGoal",practice.Uses,Math.Floor(practice.Xp).ToString("0")),known?RelicTheme.Green:RelicTheme.Text);
            Row(T("Research"),()=>Request(TrainingOperation.Research),!known&&practice.Uses>=5&&practice.Xp>=10);
            if(known)Text((Pt?profile.LorePt:profile.LoreEn)+"\n"+T("ResearchResult"));
        }
        else Text(T("HelpText"));
        contentBar.ViewPosition=scroll;
        Button(T("Reset"),0,height-65,left-8,()=>Request(TrainingOperation.Reset));
        double cost=state.Level>=100?0:RelicTrainingState.Threshold(state.Level+1)-state.Experience;
        Button(T("Evolve",Math.Ceiling(cost)),left,height-65,Math.Min(230,right*.43f),()=>Request(TrainingOperation.ConvertExperience)).Enabled=profile.Nodes.Length>0&&cost>0&&Owner.ExperiencePool+1e-6>=Math.Ceiling(cost);
        Button(T("Research"),left+right*.46f,height-65,right*.29f,()=>{tab=4;Refresh();});
        Button("?",left+right*.77f,height-65,32,()=>{tab=5;Refresh();});
        Button("...",left+right*.77f+36,height-65,32,()=>ModContent.GetInstance<EffectMenuSystem>().Open());
        Label(T("Pool",Math.Floor(Owner.ExperiencePool).ToString("0"))+" · "+T(RelicTrainingSystem.Status.Length==0?"Ready":RelicTrainingSystem.Status.StartsWith("open:")?"Success":RelicTrainingSystem.Status),left,height-28,.6f,RelicTheme.Muted);
        Recalculate();
    }
    private void Label(string text,float x,float y,float scale,Color? color=null){var label=new UIText(text,scale){TextColor=color??RelicTheme.Text};label.Left.Set(x,0);label.Top.Set(y,0);panel.Append(label);}
    private RelicButton Button(string text,float x,float y,float width,Action action){var b=new RelicButton(text,.7f);b.Left.Set(x,0);b.Top.Set(y,0);b.Width.Set(width,0);b.Height.Set(30,0);b.OnLeftClick+=(_,_)=>action();panel.Append(b);return b;}
    private UIList List(float x,float y,float width,float height,out UIScrollbar bar)
    {var list=new UIList{ListPadding=6,ManualSortMethod=_=>{}};list.Left.Set(x,0);list.Top.Set(y,0);list.Width.Set(width-18,0);list.Height.Set(height,0);panel.Append(list);bar=new RelicScrollbar();bar.Left.Set(x+width-16,0);bar.Top.Set(y,0);bar.Height.Set(height,0);panel.Append(bar);list.SetScrollbar(bar);return list;}
}
