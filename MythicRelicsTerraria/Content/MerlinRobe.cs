using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
namespace MythicRelicsTerraria.Content;
public sealed class MerlinRobe : RelicAccessory {
 public override string Texture => "Terraria/Images/Item_" + ItemID.ManaCrystal;
 public override void SetDefaults() { Item.width=24; Item.height=24; Item.accessory=true; Item.rare=ItemRarityID.Orange; Item.value=Item.buyPrice(gold:3); }
 public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RelicPlayer>().Equip(RelicId.MerlinRobe);
 public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.ManaCrystal).AddIngredient(ItemID.GoldBar, 8).AddTile(TileID.Anvils).Register(); }
}
