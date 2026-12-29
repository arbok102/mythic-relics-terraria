using System.Collections.Generic;
using MythicRelicsTerraria.Core;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

public abstract class RelicAccessory : ModItem
{
    public override string Texture => RelicArtCatalog.ByKey[Name].TexturePath;
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        tooltips.Add(new TooltipLine(Mod, "CatalogNumber", Language.GetTextValue("Mods.MythicRelicsTerraria.UI.CatalogNumber", RelicArtCatalog.ByKey[Name].Number.ToString("000"))));
        tooltips.Add(new TooltipLine(Mod, "PassiveMenuHint", Language.GetTextValue("Mods.MythicRelicsTerraria.UI.MenuHint")));
    }
}
