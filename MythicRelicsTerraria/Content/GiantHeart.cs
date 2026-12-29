using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
namespace MythicRelicsTerraria.Content;
public sealed class GiantHeart : RelicAccessory {

 public override void SetDefaults() { Item.width=24; Item.height=24; Item.accessory=true; Item.rare=ItemRarityID.Blue; Item.value=Item.buyPrice(gold:2); }
 public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RelicPlayer>().Equip(RelicId.GiantHeart);
 public override void AddRecipes() => global::MythicRelicsTerraria.Systems.RelicDiscoverySystem.AddRecipe(this,RelicId.GiantHeart);
}
