using System.Linq;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Content;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.UI;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

[Autoload(Side=ModSide.Client)]
public sealed class RelicKeybinds : ModSystem
{
    public static ModKeybind Universal {get;private set;}
    public static ModKeybind Journal {get;private set;}
    public override void Load(){Universal=KeybindLoader.RegisterKeybind(Mod,"UniversalRelicPower","V");Journal=KeybindLoader.RegisterKeybind(Mod,"RelicJournal","P");}
    public override void Unload(){Universal=null;Journal=null;}
}
public sealed class RelicPowerInput : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if(Main.dedServ||Player.whoAmI!=Main.myPlayer||Player.dead||Main.blockInput)return;
        if(RelicKeybinds.Journal?.JustPressed==true){Main.playerInventory=true;ModContent.GetInstance<RelicJournalSystem>().Open();}
        if(RelicKeybinds.Universal?.JustPressed!=true)return;
        var training=Player.GetModPlayer<RelicTrainingPlayer>();
        Item selected=training.Equipped.FirstOrDefault(item=>RelicTrainingItem.TryId(item,out var id)&&id==training.Selected&&FusionCatalog.SourcesFor(id).Any(source=>RelicActivePowers.For(source).Length>0));
        selected??=training.Equipped.FirstOrDefault(item=>RelicTrainingItem.TryId(item,out var id)&&FusionCatalog.SourcesFor(id).Any(source=>RelicActivePowers.For(source).Length>0));
        if(selected==null)return;
        RelicTrainingItem.TryId(selected,out var relic);
        RelicId source=FusionCatalog.Grants(relic,training.SelectedSource)&&RelicActivePowers.For(training.SelectedSource).Length>0?training.SelectedSource:
            FusionCatalog.SourcesFor(relic).FirstOrDefault(source=>RelicActivePowers.For(source).Length>0);
        int index=source==training.SelectedSource?training.SelectedAction:0;
        RelicTrainingSystem.Request(selected,TrainingOperation.Activate,index,source);
    }
}
