// <copyright file="LogoutAction.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions;

using MUnique.OpenMU.GameLogic.Views.Login;

/// <summary>
/// Action to log the player out of the game.
/// </summary>
public class LogoutAction
{
    /// <summary>
    /// The delay in seconds before the logout is executed when the player is outside of a safezone.
    /// </summary>
    private const int LogoutCountdownSeconds = 5;

    /// <summary>
    /// Logs out the specified player.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="logoutType">Type of the logout.</param>
    public async ValueTask LogoutAsync(Player player, LogoutType logoutType)
    {
        // Classic MU behavior: outside of a safezone the logout is delayed by a countdown,
        // so players can't escape combat by instantly leaving the game.
        if (!player.IsAtSafezone() && player.PlayerState.CurrentState == PlayerState.EnteredWorld)
        {
            for (var seconds = LogoutCountdownSeconds; seconds > 0; seconds--)
            {
                var message = seconds == 1
                    ? "Leaving the game in 1 second..."
                    : $"Leaving the game in {seconds} seconds...";
                await player.ShowBlueMessageAsync(message).ConfigureAwait(false);
                await Task.Delay(1000).ConfigureAwait(false);
            }
        }

        await player.RemoveFromGameAsync().ConfigureAwait(false);

        if (logoutType == LogoutType.CloseGame)
        {
            await player.InvokeViewPlugInAsync<ILogoutPlugIn>(p => p.LogoutAsync(logoutType)).ConfigureAwait(false);
            await player.DisconnectAsync().ConfigureAwait(false);
        }
        else
        {
            if (logoutType == LogoutType.BackToCharacterSelection)
            {
                await player.PlayerState.TryAdvanceToAsync(PlayerState.Authenticated).ConfigureAwait(false);
            }

            await player.InvokeViewPlugInAsync<ILogoutPlugIn>(p => p.LogoutAsync(logoutType)).ConfigureAwait(false);
        }
    }
}