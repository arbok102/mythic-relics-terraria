using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

public sealed class RelicEchoOrigin : GlobalProjectile
{
    public override bool InstancePerEntity => true;
    public bool Generated;
    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        Generated = source.Context == "MythicRelicEcho" || source is EntitySource_Parent parent && parent.Entity is Projectile from &&
            (from.GetGlobalProjectile<RelicEchoOrigin>().Generated || from.ModProjectile is Content.Projectiles.RelicBolt or Content.Projectiles.RelicCompanion);
    }
}
