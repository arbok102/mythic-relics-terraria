using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
namespace MythicRelicsTerraria.Content;
public sealed class GiantHeart : RelicAccessory {
 public override string Texture => "Terraria/Images/Item_" + ItemID.LifeCrystal;
 public override void SetDefaults() { Item.width=24; Item.height=24; Item.accessory=true; Item.rare=ItemRarityID.Blue; Item.value=Item.buyPrice(gold:2); }
 public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RelicPlayer>().Equip(RelicId.GiantHeart);
 public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.LifeCrystal).AddIngredient(ItemID.IronBar, 5).AddTile(TileID.Anvils).Register(); }
}
