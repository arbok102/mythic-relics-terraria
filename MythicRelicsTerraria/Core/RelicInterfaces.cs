using System;
using System.Collections.Generic;
using System.Linq;

namespace MythicRelicsTerraria.Core;

public static class RelicInterfaces
{
    public static readonly IReadOnlyList<RelicId> All = Array.AsReadOnly(new[] { RelicId.HermesBoots, RelicId.BrokkBracelet,
        RelicId.FlamingGoldenEyes, RelicId.SeshatSeal, RelicId.TartarusSeed, RelicId.GilgameshBelt, RelicId.LokiCrown,
        RelicId.DioscuriBond, RelicId.TsukumogamiArmor, RelicId.TsukumogamiSword });
    public static RelicId[] For(RelicId source) => All.Where(capability => FusionCatalog.Grants(source, capability)).ToArray();
}
