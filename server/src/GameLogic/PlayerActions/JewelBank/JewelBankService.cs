// <copyright file="JewelBankService.cs" company="MuLipex">
// MuLipex custom feature: an account-wide storage that holds only jewels,
// counted per jewel type (not per slot).
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.JewelBank;

using MUnique.OpenMU.DataModel.Entities;

/// <summary>
/// Core logic of the Jewel Bank: deposit/withdraw/list jewels for an account.
/// Internally the jewels are stored as one item per jewel type inside the
/// account's <see cref="Account.JewelBank"/> storage, using the item's
/// <see cref="Item.Durability"/> as the counter.
/// </summary>
public class JewelBankService
{
    /// <summary>
    /// The jewel types accepted by the bank, in display order (matches the client window).
    /// </summary>
    public static readonly IReadOnlyList<(byte Group, short Number, string Name)> JewelTypes =
    [
        (14, 13, "Jewel of Bless"),
        (14, 14, "Jewel of Soul"),
        (14, 16, "Jewel of Life"),
        (14, 22, "Jewel of Creation"),
        (14, 31, "Jewel of Guardian"),
        (14, 41, "Gemstone"),
        (14, 42, "Jewel of Harmony"),
        (12, 15, "Jewel of Chaos"),
        (14, 43, "Lower refine stone"),
        (14, 44, "Higher refine stone"),
    ];

    /// <summary>
    /// Determines whether the given item is a jewel that the bank accepts.
    /// </summary>
    public static bool IsAcceptedJewel(Item item)
    {
        var def = item.Definition;
        return def is not null && JewelTypes.Any(j => j.Group == def.Group && j.Number == def.Number);
    }

    /// <summary>
    /// Gets the current counts of every jewel type in the account's bank.
    /// </summary>
    public IReadOnlyList<(byte Group, short Number, string Name, int Count)> GetCounts(Player player)
    {
        var bank = player.Account?.JewelBank;
        var result = new List<(byte, short, string, int)>();
        foreach (var (group, number, name) in JewelTypes)
        {
            var count = 0;
            if (bank is not null)
            {
                foreach (var item in bank.Items)
                {
                    if (item.Definition?.Group == group && item.Definition?.Number == number)
                    {
                        count += item.Durability();
                    }
                }
            }

            result.Add((group, number, name, count));
        }

        return result;
    }

    /// <summary>
    /// Deposits one jewel from the inventory into the bank.
    /// </summary>
    /// <returns>The new count of that jewel type, or -1 when the item is not a valid jewel.</returns>
    public async ValueTask<int> DepositAsync(Player player, Item jewel)
    {
        if (player.Account is not { } account || player.Inventory is null || !IsAcceptedJewel(jewel))
        {
            return -1;
        }

        var group = jewel.Definition!.Group;
        var number = jewel.Definition!.Number;

        account.JewelBank ??= player.PersistenceContext.CreateNew<ItemStorage>();

        var stored = account.JewelBank.Items.FirstOrDefault(i => i.Definition?.Group == group && i.Definition?.Number == number);
        if (stored is null)
        {
            stored = player.PersistenceContext.CreateNew<Item>();
            stored.Definition = jewel.Definition;
            stored.Durability = 0;
            stored.ItemSlot = (byte)account.JewelBank.Items.Count;
            account.JewelBank.Items.Add(stored);
        }

        stored.Durability += jewel.Durability();

        await player.Inventory.RemoveItemAsync(jewel).ConfigureAwait(false);
        await player.InvokeViewPlugInAsync<Views.Inventory.IItemRemovedPlugIn>(p => p.RemoveItemAsync(jewel.ItemSlot)).ConfigureAwait(false);

        return stored.Durability();
    }

    /// <summary>
    /// Withdraws up to <paramref name="amount"/> jewels of the given type from the bank into the
    /// inventory, coming out stacked: it first tops up an existing partial stack in the inventory,
    /// then creates as few new stacks as possible (up to the jewel's max stack size each).
    /// </summary>
    /// <returns>The amount actually withdrawn (0 on failure: empty bank or no inventory space).</returns>
    public async ValueTask<int> WithdrawAsync(Player player, byte group, short number, int amount)
    {
        if (player.Account?.JewelBank is not { } bank || player.Inventory is null || amount <= 0)
        {
            return 0;
        }

        var stored = bank.Items.FirstOrDefault(i => i.Definition?.Group == group && i.Definition?.Number == number);
        if (stored is null || stored.Durability() <= 0)
        {
            return 0;
        }

        var definition = stored.Definition!;
        var maxStack = definition.Durability > 0 ? (int)definition.Durability : 1;
        var remaining = Math.Min(amount, stored.Durability());
        var withdrawn = 0;

        var existingStack = player.Inventory.Items
            .FirstOrDefault(i => i.Definition?.Group == group && i.Definition?.Number == number && i.Durability() < maxStack);
        if (existingStack is not null)
        {
            var addNow = Math.Min(maxStack - existingStack.Durability(), remaining);
            existingStack.Durability += addNow;
            remaining -= addNow;
            withdrawn += addNow;
            await player.InvokeViewPlugInAsync<Views.Inventory.IItemDurabilityChangedPlugIn>(p => p.ItemDurabilityChangedAsync(existingStack, false)).ConfigureAwait(false);
        }

        while (remaining > 0)
        {
            var stackAmount = Math.Min(remaining, maxStack);
            var jewel = player.PersistenceContext.CreateNew<Item>();
            jewel.Definition = definition;
            jewel.Durability = stackAmount;
            jewel.Level = 0;

            var freeSlot = player.Inventory.CheckInvSpace(jewel);
            if (freeSlot is null)
            {
                await player.PersistenceContext.DeleteAsync(jewel).ConfigureAwait(false);
                break;
            }

            if (!await player.Inventory.AddItemAsync(freeSlot.Value, jewel).ConfigureAwait(false))
            {
                await player.PersistenceContext.DeleteAsync(jewel).ConfigureAwait(false);
                break;
            }

            await player.InvokeViewPlugInAsync<Views.Inventory.IItemAppearPlugIn>(p => p.ItemAppearAsync(jewel)).ConfigureAwait(false);
            remaining -= stackAmount;
            withdrawn += stackAmount;
        }

        if (withdrawn > 0)
        {
            stored.Durability -= withdrawn;
            if (stored.Durability() <= 0)
            {
                bank.Items.Remove(stored);
                await player.PersistenceContext.DeleteAsync(stored).ConfigureAwait(false);
            }
        }

        return withdrawn;
    }
}
