using System.Collections.Generic;
using MythicRelicsTerraria.Core;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Common;

public abstract class RelicAccessory : ModItem
{
    public override string Texture => RelicArtCatalog.ByKey[Name].TexturePath;
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
}
