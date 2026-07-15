// <copyright file="AddArcaneNexusChaosMachineUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// MuLipex: adds the Chaos Machine (Chaos Goblin, NPC 238) to the custom map "Arcane Nexus" (97)
/// in an existing database, on the central-temple safezone at 126,169. The client already renders
/// NPC 238, so no client change is needed. Idempotent: skips if the spawn already exists.
/// </summary>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("764D7128-065A-4F39-9C41-B4D87B8FDC83")]
public class AddArcaneNexusChaosMachineUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add Chaos Machine to Arcane Nexus";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Adds the Chaos Machine (Chaos Goblin, NPC 238) to the Arcane Nexus map (97) at 126,169 in the central safezone.";

    /// <summary>
    /// The NPC number of the Chaos Goblin (Chaos Machine).
    /// </summary>
    private const short ChaosGoblinNumber = 238;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override UpdateVersion Version => UpdateVersion.AddArcaneNexusChaosMachine;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 07, 15, 16, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        var map = gameConfiguration.Maps.FirstOrDefault(m => m.Number == ArcaneNexus.Number);
        if (map is null)
        {
            // The Arcane Nexus map isn't in the database yet; the map update will create the spawn.
            return ValueTask.CompletedTask;
        }

        var chaosGoblin = gameConfiguration.Monsters.FirstOrDefault(m => m.Number == ChaosGoblinNumber);
        if (chaosGoblin is null)
        {
            return ValueTask.CompletedTask;
        }

        if (map.MonsterSpawns.Any(s => s.MonsterDefinition?.Number == ChaosGoblinNumber))
        {
            return ValueTask.CompletedTask;
        }

        var spawn = context.CreateNew<MonsterSpawnArea>();
        map.MonsterSpawns.Add(spawn);
        spawn.GameMap = map;
        spawn.MonsterDefinition = chaosGoblin;
        spawn.SpawnTrigger = SpawnTrigger.Automatic;
        spawn.Quantity = 1;
        spawn.Direction = Direction.South;
        spawn.X1 = 126;
        spawn.X2 = 126;
        spawn.Y1 = 169;
        spawn.Y2 = 169;

        return ValueTask.CompletedTask;
    }
}
