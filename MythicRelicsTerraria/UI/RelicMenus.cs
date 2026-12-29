using Terraria;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.UI;

public static class RelicMenus
{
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
