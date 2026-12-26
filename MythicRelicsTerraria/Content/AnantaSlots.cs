using MythicRelicsTerraria.Common;
using MythicRelicsTerraria.Core;
using Terraria;
using Terraria.ModLoader;
using Terraria.Localization;

namespace MythicRelicsTerraria.Content;

public abstract class AnantaAccessorySlot : ModAccessorySlot
{
    protected abstract int Position { get; }
    public override bool IsEnabled() => EnabledCount(Player) > Position;
    public static int EnabledCount(Player player)
    {
        bool equipped = false;
        for (int i = 3; i < 10; i++)
            if (player.IsItemSlotUnlockedAndUsable(i) && player.armor[i].ModItem is CatalogRelic relic && relic.Definition.Id == RelicId.Ananta) equipped = true;
        if (!equipped || !player.GetModPlayer<RelicPlayer>().Preferences.IsEnabled(EffectId.Ananta_NativeSlots) ||
            !ModContent.GetInstance<RelicConfig>().Allows(EffectCatalog.Get(EffectId.Ananta_NativeSlots))) return 0;
        return 1 + (Main.hardMode ? 1 : 0) + (NPC.downedPlantBoss ? 1 : 0) + (NPC.downedGolemBoss ? 1 : 0) + (NPC.downedMoonlord ? 1 : 0);
    }
    public override bool CanAcceptItem(Item checkItem, AccessorySlotType context) =>
        !(checkItem.ModItem is CatalogRelic relic && relic.Definition.Id == RelicId.Ananta) && base.CanAcceptItem(checkItem, context);
    public override bool IsVisibleWhenNotEnabled() => !FunctionalItem.IsAir || !VanityItem.IsAir || !DyeItem.IsAir;
    public override void OnMouseHover(AccessorySlotType context)
    {
        if (IsEmpty) Main.hoverItemName = Language.GetTextValue("Mods.MythicRelicsTerraria.UI.AnantaSlot", Position + 1);
    }
}
public sealed class AnantaSlotOne : AnantaAccessorySlot { protected override int Position => 0; }
public sealed class AnantaSlotTwo : AnantaAccessorySlot { protected override int Position => 1; }
public sealed class AnantaSlotThree : AnantaAccessorySlot { protected override int Position => 2; }
public sealed class AnantaSlotFour : AnantaAccessorySlot { protected override int Position => 3; }
public sealed class AnantaSlotFive : AnantaAccessorySlot { protected override int Position => 4; }
