using System;
using System.Collections.Generic;
using System.Linq;

namespace MythicRelicsTerraria.Core;

public sealed record TrainingNode(string Id,string Power,int Cap,int Unlock,string NamePt,string NameEn);
public sealed record TrainingStat(string Id,string Power,double Initial,double Maximum,string Unit,string Curve);
public sealed record TrainingAction(string Id,int Unlock,string NamePt,string NameEn);
public sealed record TrainingProfile(RelicId Id,double Rate,TrainingNode[] Nodes,TrainingStat[] Stats,TrainingAction[] Actions,string LorePt,string LoreEn);

public sealed class RelicTrainingState
{
    public const int MaxLevel=100;
    public double Experience {get;private set;}
    public Dictionary<string,int> Points {get;}=new(StringComparer.Ordinal);
    public HashSet<string> Automatic {get;}=new(StringComparer.Ordinal);
    private static readonly double[] thresholds=BuildCurve();
    public int Level => LevelFor(Experience);
    public int Spent => Points.Values.Sum();
    public int Available => Math.Max(0,Level-Spent);
    public static double Threshold(int level)=>thresholds[Math.Clamp(level,1,100)];
    public static int LevelFor(double xp)
    { int level=1;while(level<100&&xp>=thresholds[level+1])level++;return level; }
    private static double[] BuildCurve()
    {
        var values=new double[101];double total=0;
        for(int level=1;level<100;level++){double x=level-1;total+=6+.65*x+.005*x*x;values[level+1]=total;}
        for(int level=2;level<=100;level++)values[level]=values[level]/total*4970;
        values[100]=4970;return values;
    }
    public void Restore(double experience,IEnumerable<KeyValuePair<string,int>> points,TrainingProfile profile)
    {
        Experience=double.IsFinite(experience)?Math.Clamp(experience,0,Threshold(100)):0;
        Points.Clear();int budget=Level;
        foreach(var node in profile.Nodes)
        {
            int value=Math.Clamp(points.FirstOrDefault(p=>p.Key==node.Id).Value,0,Math.Min(node.Cap,budget));
            if(Level<node.Unlock)value=0; if(value>0)Points[node.Id]=value;budget-=value;
        }
        Automatic.RemoveWhere(id=>!profile.Nodes.Any(n=>n.Id==id));
    }
    public double Award(double amount,TrainingProfile profile)
    {
        if(!double.IsFinite(amount)||amount<=0)return 0;
        double added=Math.Min(amount,Threshold(100)-Experience);Experience+=added;Distribute(profile);return added;
    }
    public int Invest(TrainingProfile profile,string nodeId,bool all=false)
    {
        var node=profile.Nodes.FirstOrDefault(n=>n.Id==nodeId);
        if(node==null||Level<node.Unlock)return 0;
        int added=Math.Min(all?Available:Math.Min(1,Available),node.Cap-Points.GetValueOrDefault(node.Id));
        if(added>0)Points[node.Id]=Points.GetValueOrDefault(node.Id)+added;return added;
    }
    public void Reset()=>Points.Clear();
    public void Distribute(TrainingProfile profile)
    {
        for(int budget=Available;budget>0;budget--)
        {
            var next=profile.Nodes.Where(n=>Automatic.Contains(n.Id)&&Level>=n.Unlock&&Points.GetValueOrDefault(n.Id)<n.Cap)
                .OrderBy(n=>Points.GetValueOrDefault(n.Id)).FirstOrDefault();
            if(next==null)break;Invest(profile,next.Id);
        }
    }
    public double Growth(TrainingProfile profile,string power,int extra=0)
    {
        var node=profile.Nodes.FirstOrDefault(n=>n.Power==power||n.Id==power);
        if(node==null||Level<node.Unlock)return 0;
        double mastery=Math.Clamp(Points.GetValueOrDefault(node.Id)+extra,0,node.Cap)/(double)Math.Max(1,node.Cap);
        return Math.Clamp(.5*(Level-1)/99.0+.5*mastery,0,1);
    }
    public double Stat(TrainingProfile profile,TrainingStat stat,int extra=0)
    {
        double growth=Growth(profile,stat.Power,extra);
        return stat.Curve=="EXPONENTIAL"&&stat.Initial>0&&stat.Maximum>0?
            stat.Initial*Math.Pow(stat.Maximum/stat.Initial,growth):stat.Initial+(stat.Maximum-stat.Initial)*growth;
    }
    public RelicTrainingState Copy(TrainingProfile profile)
    { var copy=new RelicTrainingState();copy.Restore(Experience,Points,profile);copy.Automatic.UnionWith(Automatic);return copy; }
}
