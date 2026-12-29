using System;
using System.Collections.Generic;

namespace MythicRelicsTerraria.Core;

public enum RelicWorkbench : byte { Hermes, Arsenal, Forge, Seshat, Armor, Weapon, Legion, Mining, Salvage }
public enum WorkbenchOperation : byte { Open, Deposit, Withdraw, Reforge, Upgrade, Assimilate, ToggleTrait, SelectCreature, ConfigureMining, ConfigureArsenal, ToggleWeapon, DepositOne, WithdrawOne, SortStorage, AssignBlade, ConfigureBlades, SalvageRelic, CursorLeft, CursorRight, CursorBladeLeft, CursorBladeRight, CursorAck }
public readonly record struct WorkbenchCommand(RelicWorkbench Workbench, WorkbenchOperation Operation,
    int Revision, int InventorySlot, int Slot, int Option, int ExpectedType, int ExpectedPrefix, int ExpectedStack, ulong Stamp = 0, Guid LivingIdentity=default);

public static class WorkbenchRules
{
    public static bool Valid(WorkbenchCommand command) => Enum.IsDefined(command.Workbench) && Enum.IsDefined(command.Operation) &&
        command.Revision >= 0 && command.InventorySlot >= -1 && command.InventorySlot < 59 &&
        (command.InventorySlot!=58||command.Operation is WorkbenchOperation.CursorLeft or WorkbenchOperation.CursorRight or WorkbenchOperation.CursorBladeLeft or WorkbenchOperation.CursorBladeRight) && command.Slot >= 0 && command.Slot < 128 &&
        command.Option >= 0 && command.Option <= 65535 && command.ExpectedType >= 0 && command.ExpectedPrefix >= 0 &&
        command.ExpectedStack >= 0 && command.ExpectedStack <= 999999;
    public static bool CanCommit(int current, int expected) => current == expected && current < int.MaxValue;
    public static long CoinValue(int denomination) => denomination switch { 0 => 1, 1 => 100, 2 => 10000, 3 => 1000000, _ => 0 };
    public static long[] Change(long total, long price)
    {
        if (price < 0 || total < price) return null;
        long remaining = total - price;
        var result = new long[4];
        for (int denomination = 3; denomination >= 0; denomination--)
        { result[denomination] = remaining / CoinValue(denomination); remaining %= CoinValue(denomination); }
        return result;
    }
}
