using System.Collections.Generic;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

public abstract class RelicAccessory : ModItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        tooltips.Add(new TooltipLine(Mod, "PassiveMenuHint", Language.GetTextValue("Mods.MythicRelicsTerraria.UI.MenuHint")));
    }
}
