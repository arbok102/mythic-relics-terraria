using System;
using Terraria;
using Terraria.ModLoader;

namespace MythicRelicsTerraria.Systems;

// Cursor semantics: pick up, put down, merge, swap, and move one item with right-click.
internal static class RelicStorageMoves
{
    public static bool Move(ref Item cursor,ref Item slot,bool one,Func<Item,bool> accepts)
    {
        if(cursor.IsAir)
        {
            if(slot.IsAir)return false;
            cursor=ItemLoader.TransferWithLimit(slot,one?1:slot.stack);Clear(slot);return true;
        }
        if(slot.IsAir)
        {
            if(!accepts(cursor))return false;
            slot=ItemLoader.TransferWithLimit(cursor,one?1:cursor.stack);Clear(cursor);return true;
        }
        if(cursor.type==slot.type&&ItemLoader.CanStack(slot,cursor))
        {
            if(!accepts(cursor)||slot.stack>=slot.maxStack)return false;
            int count=Math.Min(one?1:cursor.stack,slot.maxStack-slot.stack);
            ItemLoader.StackItems(slot,cursor,out int moved,false,count);Clear(cursor);return moved>0;
        }
        if(one||!accepts(cursor))return false;
        (cursor,slot)=(slot,cursor);return true;
    }
    private static void Clear(Item item){if(item.stack<=0)item.TurnToAir();}
}
