using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
namespace MythicRelicsTerraria.Content;
public sealed class HermesBoots : RelicAccessory {
 public override string Texture => "Terraria/Images/Item_" + ItemID.HermesBoots;
 public override void SetDefaults() { Item.width=24; Item.height=24; Item.accessory=true; Item.rare=ItemRarityID.Orange; Item.value=Item.buyPrice(gold:3); }
 public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RelicPlayer>().Equip(RelicId.HermesBoots);
 public override bool CanRightClick() => true;
 public override bool ConsumeItem(Player player) => false;
 public override void RightClick(Player player) => global::MythicRelicsTerraria.Systems.RelicInteractionSystem.Open(player, RelicId.HermesBoots);
 public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.HermesBoots).AddIngredient(ItemID.GoldBar, 5).AddTile(TileID.Anvils).Register(); }
}
