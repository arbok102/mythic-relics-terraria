using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
namespace MythicRelicsTerraria.Content;
public sealed class PhoenixFeather : RelicAccessory {
 public override string Texture => "Terraria/Images/Item_" + ItemID.Feather;
 public override void SetDefaults() { Item.width=24; Item.height=24; Item.accessory=true; Item.rare=ItemRarityID.LightRed; Item.value=Item.buyPrice(gold:5); }
 public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RelicPlayer>().Equip(RelicId.PhoenixFeather);
 public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.Feather).AddIngredient(ItemID.HellstoneBar, 10).AddTile(TileID.Anvils).Register(); }
}
