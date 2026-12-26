using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
namespace MythicRelicsTerraria.Content;
public sealed class BaldurShield : RelicAccessory {
 public override string Texture => "Terraria/Images/Item_" + ItemID.PaladinsShield;
 public override void SetDefaults() { Item.width=24; Item.height=24; Item.accessory=true; Item.rare=ItemRarityID.LightRed; Item.value=Item.buyPrice(gold:5); }
 public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RelicPlayer>().Equip(RelicId.BaldurShield);
 public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.PaladinsShield).AddIngredient(ItemID.ChlorophyteBar, 12).AddTile(TileID.Anvils).Register(); }
}
