using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Content;

public sealed class DivineFragment : ModItem
{
    public override string Texture=>"MythicRelicsTerraria/Assets/UI/Original/gem";
    public override void SetStaticDefaults()=>Item.ResearchUnlockCount=25;
    public override void SetDefaults()
    {Item.width=18;Item.height=22;Item.maxStack=9999;Item.rare=ItemRarityID.LightPurple;Item.value=0;}
}
