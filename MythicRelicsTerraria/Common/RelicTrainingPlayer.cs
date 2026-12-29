using System;
using System.Collections.Generic;
using System.Linq;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MythicRelicsTerraria.Common;

public sealed class RelicTrainingPlayer : ModPlayer
{
    private List<Item> equipped=new();
    public double ExperiencePool;
    public bool TrainingReady;
    public RelicId Selected=RelicId.HermesBoots, SelectedSource=RelicId.HermesBoots;
    public int SelectedAction;
    public Dictionary<RelicId,(int Uses,double Xp)> Practice=new();
    public HashSet<RelicId> Knowledge=new();
    public IReadOnlyList<Item> Equipped=>equipped;
    public override void Initialize(){equipped=new();Practice=new();Knowledge=new();ExperiencePool=0;TrainingReady=false;}
    public override void ResetEffects()=>equipped.Clear();
    public void Register(Item item){if(!equipped.Contains(item))equipped.Add(item);}
    public IEnumerable<Item> AccessibleItems()=>Player.inventory.Concat(Player.armor).Concat(equipped).Where(item=>RelicTrainingItem.TryId(item,out _)).Distinct();
    public Item Find(Guid identity)=>AccessibleItems().FirstOrDefault(item=>item.GetGlobalItem<RelicTrainingItem>().Identity==identity);
    public double GrowthFor(EffectId effect,int extra=0)
    {
        RelicId source=EffectCatalog.Get(effect).Relic;double best=0;
        foreach(Item item in equipped)
        {
            RelicTrainingItem.TryId(item,out var id);if(!FusionCatalog.Grants(id,source))continue;
            var profile=TrainingCatalog.All[source];var node=TrainingScaling.Node(profile,effect);if(node==null)continue;
            best=Math.Max(best,item.GetGlobalItem<RelicTrainingItem>().StateFor(source).Growth(profile,node.Power,extra));
        }
        return best;
    }
    public RelicRule Adjust(RelicRule rule)
    {
        RelicRule best=rule;
        foreach(Item item in equipped)
        {
            RelicTrainingItem.TryId(item,out var id);if(!FusionCatalog.Grants(id,rule.Relic))continue;
            var evaluated=TrainingScaling.Evaluate(rule,item.GetGlobalItem<RelicTrainingItem>().StateFor(rule.Relic));
            if(evaluated.Value>best.Value)best=evaluated;
        }
        return best;
    }
    public void Award(double amount)
    {
        if(Main.netMode==NetmodeID.MultiplayerClient||!double.IsFinite(amount)||amount<=0)return;
        ExperiencePool=Math.Clamp(ExperiencePool+amount,0,1000000);
        var practiced=new HashSet<RelicId>();
        foreach(Item item in equipped)
        {
            var data=item.GetGlobalItem<RelicTrainingItem>();data.Award(item,amount);
            RelicTrainingItem.TryId(item,out var id);
            foreach(var source in FusionCatalog.SourcesFor(id))if(practiced.Add(source))
            {var old=Practice.GetValueOrDefault(source);Practice[source]=(Math.Min(1000000,old.Uses+1),Math.Min(1000000,old.Xp+amount));}
            Systems.RelicTrainingLedger.Remember(item,true);
        }
    }
    public override void PostUpdate()
    {
        foreach(Item item in AccessibleItems())
        {if(Main.netMode==NetmodeID.Server)Systems.RelicTrainingLedger.Reconcile(item);item.GetGlobalItem<RelicTrainingItem>().TickCooldowns();if(Main.netMode==NetmodeID.Server)Systems.RelicTrainingLedger.Remember(item);}
        if(Main.netMode!=NetmodeID.MultiplayerClient&&Main.GameUpdateCount%120==0&&Player.velocity.LengthSquared()>4)Award(.15);
        if(Main.netMode==NetmodeID.Server&&Player.GetModPlayer<RelicPlayer>().NetworkReady&&Main.GameUpdateCount%120==0)
            foreach(Item item in (equipped.Count>0?equipped:AccessibleItems().Take(1)))Systems.RelicTrainingSystem.Sync(Player,item);
    }
    public override void SaveData(TagCompound tag)
    {
        tag["trainingPool"]=ExperiencePool;tag["selectedRelic"]=Selected.ToString();tag["selectedSource"]=SelectedSource.ToString();tag["selectedAction"]=SelectedAction;
        tag["practice"]=Practice.Select(pair=>new TagCompound{{"id",pair.Key.ToString()},{"uses",pair.Value.Uses},{"xp",pair.Value.Xp}}).ToList();
        tag["knowledge"]=Knowledge.Select(id=>id.ToString()).ToList();
    }
    public override void LoadData(TagCompound tag)
    {
        double value=tag.GetDouble("trainingPool");ExperiencePool=double.IsFinite(value)?Math.Clamp(value,0,1000000):0;
        if(Enum.TryParse(tag.GetString("selectedRelic"),out RelicId id)&&Enum.IsDefined(id))Selected=id;
        if(Enum.TryParse(tag.GetString("selectedSource"),out RelicId source)&&Enum.IsDefined(source))SelectedSource=source;
        SelectedAction=Math.Clamp(tag.GetInt("selectedAction"),0,255);Practice=new();Knowledge=new();
        foreach(var entry in tag.GetList<TagCompound>("practice").Take(128))
            if(Enum.TryParse(entry.GetString("id"),out RelicId relic)&&Enum.IsDefined(relic))
            {double xp=entry.GetDouble("xp");Practice[relic]=(Math.Clamp(entry.GetInt("uses"),0,1000000),double.IsFinite(xp)?Math.Clamp(xp,0,1000000):0);}
        foreach(string key in tag.GetList<string>("knowledge").Take(128))if(Enum.TryParse(key,out RelicId relic)&&Enum.IsDefined(relic))Knowledge.Add(relic);
    }
}

public sealed class RelicTrainingLoot : GlobalNPC
{
    public override void OnKill(NPC npc)
    {
        if(Main.netMode==NetmodeID.MultiplayerClient||npc.friendly||npc.SpawnedFromStatue||npc.lifeMax<=5||npc.lastInteraction<0||npc.lastInteraction>=Main.maxPlayers)return;
        Player owner=Main.player[npc.lastInteraction];if(!owner.active)return;
        owner.GetModPlayer<RelicTrainingPlayer>().Award(Math.Clamp(npc.lifeMax/100.0,1,npc.boss?100:10));
    }
}
