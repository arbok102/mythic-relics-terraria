using System.IO;
using MythicRelicsTerraria.Systems;
using MythicRelicsTerraria.Core;
using MythicRelicsTerraria.Content;
using Terraria.ModLoader;
namespace MythicRelicsTerraria;
public sealed class MythicRelicsTerraria : Mod
{
    public override void Load()
    {
        foreach (var definition in RelicRuntimeCatalog.All)
            if (!definition.Legacy) AddContent(new CatalogRelic(definition.Id));
    }
    public override void HandlePacket(BinaryReader reader, int whoAmI) => RelicNetwork.Receive(reader, whoAmI);
}
