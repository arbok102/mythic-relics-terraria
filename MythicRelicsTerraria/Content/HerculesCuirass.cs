using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
namespace MythicRelicsTerraria.Content;
public sealed class HerculesCuirass : RelicAccessory {
 public override string Texture => "Terraria/Images/Item_" + ItemID.CobaltShield;
 public override void SetDefaults() { Item.width=24; Item.height=24; Item.accessory=true; Item.rare=ItemRarityID.Orange; Item.value=Item.buyPrice(gold:3); }
 public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RelicPlayer>().Equip(RelicId.HerculesCuirass);
 public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.CobaltShield).AddIngredient(ItemID.HallowedBar, 10).AddTile(TileID.Anvils).Register(); }
}
