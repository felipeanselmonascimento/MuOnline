// <copyright file="DarkWizardStartInArcaneNexusPlugIn.cs" company="MuLipex">
// MuLipex custom feature: Dark Wizards start their journey in Arcane Nexus.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Overrides the start location of newly created Dark Wizard characters:
/// instead of the class home map (Lorencia), they spawn in Arcane Nexus
/// (map 97) at 248, 24. Runs after <c>CreateCharacterAction</c> assigned the
/// default map/position and before the character is saved. If the Arcane
/// Nexus map update was not applied to the database yet, the default start
/// position is kept.
/// </summary>
[Guid("3F8D2A6B-9C41-4E7D-8B5A-1D2E3F4A5B6C")]
[PlugIn]
[Display(Name = "Dark Wizard starts in Arcane Nexus", Description = "Newly created Dark Wizards spawn in Arcane Nexus (map 97) at 248, 24.")]
public class DarkWizardStartInArcaneNexusPlugIn : ICharacterCreatedPlugIn
{
    private const byte DarkWizardClassNumber = 0;
    private const short ArcaneNexusMapNumber = 97;
    private const byte SpawnX = 248;
    private const byte SpawnY = 24;

    /// <inheritdoc/>
    public void CharacterCreated(Player player, Character createdCharacter)
    {
        if (createdCharacter.CharacterClass?.Number != DarkWizardClassNumber)
        {
            return;
        }

        if (player.GameContext.Configuration.Maps.FirstOrDefault(m => m.Number == ArcaneNexusMapNumber) is not { } arcaneNexus)
        {
            player.Logger.LogWarning("Arcane Nexus (map {MapNumber}) not found in the game configuration; keeping the default start position.", ArcaneNexusMapNumber);
            return;
        }

        createdCharacter.CurrentMap = arcaneNexus;
        createdCharacter.PositionX = SpawnX;
        createdCharacter.PositionY = SpawnY;
    }
}
