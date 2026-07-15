// <copyright file="AddArcaneNexusNpcsUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// MuLipex: adds town NPCs to the custom map "Arcane Nexus" (97) in an existing database:
/// Potion Girl Amy (253) at 199,43, a second Baz The Vault Keeper (240) at 221,40,
/// Pasi The Mage (254) at 209,31 facing East (screen right) and Eo the Craftsman (243)
/// at 204,49 facing South (screen down). The client already renders all of them, so no
/// client change is needed. Idempotent per spawn: skips a spawn if the same NPC already
/// stands on the same tile (a plain NPC-number check would not do here — the map already
/// has another Vault Keeper).
/// </summary>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("A1C4E9F2-7B36-4D58-9A0C-5E6F7D8B9C0A")]
public class AddArcaneNexusNpcsUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add town NPCs to Arcane Nexus";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Adds Potion Girl Amy (253) at 199,43, a second Vault Keeper (240) at 221,40, Pasi The Mage (254) at 209,31 facing East and Eo the Craftsman (243) at 204,49 facing South to the Arcane Nexus map (97).";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override UpdateVersion Version => UpdateVersion.AddArcaneNexusNpcs;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 07, 15, 19, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        var map = gameConfiguration.Maps.FirstOrDefault(m => m.Number == ArcaneNexus.Number);
        if (map is null)
        {
            // The Arcane Nexus map isn't in the database yet; the map update will create the spawns.
            return ValueTask.CompletedTask;
        }

        this.AddNpcSpawn(context, gameConfiguration, map, npcNumber: 253, x: 199, y: 43, Direction.South);
        this.AddNpcSpawn(context, gameConfiguration, map, npcNumber: 240, x: 221, y: 40, Direction.South);
        this.AddNpcSpawn(context, gameConfiguration, map, npcNumber: 254, x: 209, y: 31, Direction.East);
        this.AddNpcSpawn(context, gameConfiguration, map, npcNumber: 243, x: 204, y: 49, Direction.South);
        return ValueTask.CompletedTask;
    }

    private void AddNpcSpawn(IContext context, GameConfiguration gameConfiguration, GameMapDefinition map, short npcNumber, byte x, byte y, Direction direction)
    {
        var npc = gameConfiguration.Monsters.FirstOrDefault(m => m.Number == npcNumber);
        if (npc is null)
        {
            return;
        }

        if (map.MonsterSpawns.Any(s => s.MonsterDefinition?.Number == npcNumber && s.X1 == x && s.Y1 == y))
        {
            return;
        }

        var spawn = context.CreateNew<MonsterSpawnArea>();
        map.MonsterSpawns.Add(spawn);
        spawn.GameMap = map;
        spawn.MonsterDefinition = npc;
        spawn.SpawnTrigger = SpawnTrigger.Automatic;
        spawn.Quantity = 1;
        spawn.Direction = direction;
        spawn.X1 = x;
        spawn.X2 = x;
        spawn.Y1 = y;
        spawn.Y2 = y;
    }
}
