using Terraria;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.UI;

public static class RelicMenus
{
    public static bool AnyOpen=>!Main.dedServ&&(ModContent.GetInstance<RelicJournalSystem>().IsOpen||ModContent.GetInstance<EffectMenuSystem>().IsOpen||ModContent.GetInstance<RelicWorkbenchUI>().IsOpen||ModContent.GetInstance<RelicSelectionSystem>().IsOpen||ModContent.GetInstance<FusionInterfaceMenu>().IsOpen);
    public static void CloseAll()
    {
        if (Main.dedServ) return;
        ModContent.GetInstance<RelicJournalSystem>().Close();
        ModContent.GetInstance<EffectMenuSystem>().Close();
        ModContent.GetInstance<RelicWorkbenchUI>().Close();
        ModContent.GetInstance<RelicSelectionSystem>().Close();
        ModContent.GetInstance<FusionInterfaceMenu>().Close();
    }
}
