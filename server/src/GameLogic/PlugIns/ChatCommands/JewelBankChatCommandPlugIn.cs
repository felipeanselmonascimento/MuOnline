// <copyright file="JewelBankChatCommandPlugIn.cs" company="MuLipex">
// MuLipex custom feature: test/debug command for the Jewel Bank (Fase 1).
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;

using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text;
using MUnique.OpenMU.GameLogic.PlayerActions.JewelBank;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Chat command that backs the client's Jewels Bank window: list contents,
/// deposit all jewels (or a single inventory slot) from inventory, or withdraw
/// one or more jewels of a given type.
/// Usage: /jbank | /jbank deposit | /jbank depositslot &lt;slot&gt; | /jbank take &lt;index&gt; [amount].
/// Every action answers with a machine-readable sync line
/// ("[JBANK] c1 c2 ... c10", counts in <see cref="JewelBankService.JewelTypes"/> order)
/// which the MuLipex client intercepts to fill the window instead of showing it in chat.
/// </summary>
[Guid("7A3B1C9D-4E5F-4061-9182-A3B4C5D6E7F8")]
[PlugIn]
[Display(Name = "Jewel Bank Command", Description = "Jewel Bank: /jbank | /jbank deposit | /jbank depositslot <slot> | /jbank take <index> [amount]")]
[ChatCommandHelp(Command, CharacterStatus.Normal)]
public class JewelBankChatCommandPlugIn : ChatCommandPlugInBase<JewelBankChatCommandPlugIn.Arguments>
{
    private const string Command = "/jbank";

    private readonly JewelBankService _service = new();

    /// <inheritdoc />
    public override string Key => Command;

    /// <inheritdoc />
    public override CharacterStatus MinCharacterStatusRequirement => CharacterStatus.Normal;

    /// <inheritdoc />
    protected override async ValueTask DoHandleCommandAsync(Player player, Arguments arguments)
    {
        var action = arguments.Action?.ToLowerInvariant();

        if (action == "deposit")
        {
            var jewels = player.Inventory?.Items.Where(JewelBankService.IsAcceptedJewel).ToList() ?? [];
            var deposited = 0;
            foreach (var jewel in jewels)
            {
                if (await this._service.DepositAsync(player, jewel).ConfigureAwait(false) >= 0)
                {
                    deposited++;
                }
            }

            if (deposited == 0)
            {
                await player.ShowBlueMessageAsync("Jewel Bank: no jewels in your inventory.").ConfigureAwait(false);
            }

            await this.SendSyncAsync(player).ConfigureAwait(false);
            return;
        }

        if (action == "depositslot")
        {
            // MuLipex: quick-deposit a single inventory item, used by Ctrl+Right-Click on a jewel.
            var slot = arguments.Index;
            var item = player.Inventory?.Items.FirstOrDefault(i => i.ItemSlot == slot);
            if (item is null || await this._service.DepositAsync(player, item).ConfigureAwait(false) < 0)
            {
                await player.ShowBlueMessageAsync("Jewel Bank: that item is not a jewel.").ConfigureAwait(false);
            }

            await this.SendSyncAsync(player).ConfigureAwait(false);
            return;
        }

        if (action == "take")
        {
            var index = arguments.Index;
            var types = JewelBankService.JewelTypes;
            if (index < 1 || index > types.Count)
            {
                await player.ShowBlueMessageAsync($"Jewel Bank: index must be 1-{types.Count}.").ConfigureAwait(false);
                return;
            }

            var (group, number, name) = types[index - 1];
            var requested = Math.Clamp(arguments.Amount <= 0 ? 1 : arguments.Amount, 1, 999);
            var taken = await this._service.WithdrawAsync(player, group, number, requested).ConfigureAwait(false);

            if (taken < requested)
            {
                await player.ShowBlueMessageAsync($"Jewel Bank: took {taken}/{requested} {name} (empty or no inventory space).").ConfigureAwait(false);
            }

            await this.SendSyncAsync(player).ConfigureAwait(false);
            return;
        }

        // Default: sync the client's Jewels Bank window.
        await this.SendSyncAsync(player).ConfigureAwait(false);
    }

    private async ValueTask SendSyncAsync(Player player)
    {
        var sb = new StringBuilder("[JBANK]");
        foreach (var (_, _, _, count) in this._service.GetCounts(player))
        {
            sb.Append(' ').Append(count);
        }

        await player.ShowBlueMessageAsync(sb.ToString()).ConfigureAwait(false);
    }

    /// <summary>
    /// Arguments for the Jewel Bank chat command.
    /// </summary>
    public class Arguments : ArgumentsBase
    {
        /// <summary>
        /// Gets or sets the action: empty (list), "deposit" or "take".
        /// </summary>
        public string? Action { get; set; }

        /// <summary>
        /// Gets or sets the jewel index for "take" (1-based).
        /// The chat argument parser doesn't support nullable types, so 0 = not given.
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// Gets or sets how many jewels to take at once (0 = 1, capped at 999).
        /// </summary>
        public int Amount { get; set; }
    }
}
