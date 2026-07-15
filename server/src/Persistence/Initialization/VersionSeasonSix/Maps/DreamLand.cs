// <copyright file="DreamLand.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;

using MUnique.OpenMU.DataModel.Configuration;

/// <summary>
/// MuLipex: custom map "Dream Land" (number 96). Snow/christmas themed map ported from the
/// Mudream client (their World107) — every file was already in the classic open format
/// (v12 objects, classic terrain), so the real collision and tile-map are used.
/// The spawn is the small walkable safezone pocket at the west edge (tiles 9-13, 75-79).
/// Reachable through the in-game Move (warp) list. Client loads it from <c>Data\World97\</c>.
/// </summary>
internal class DreamLand : Initialization.BaseMapInitializer
{
    /// <summary>
    /// The default number of the map.
    /// </summary>
    internal const byte Number = 96;

    /// <summary>
    /// The default name of the map.
    /// </summary>
    internal const string Name = "Dream Land";

    /// <summary>
    /// The warp list index used to reach this map (49 = Shadow Abyss, 50 is free).
    /// </summary>
    internal const ushort WarpIndex = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="DreamLand"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public DreamLand(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc/>
    protected override byte MapNumber => Number;

    /// <inheritdoc/>
    protected override string MapName => Name;

    /// <inheritdoc/>
    protected override IEnumerable<MonsterSpawnArea> CreateNpcSpawns()
    {
        // Baz The Vault Keeper (NPC 240) — o baú de guardar itens, na safezone oeste.
        yield return this.CreateMonsterSpawn(1, this.NpcDictionary[240], 11, 76, Direction.South);
    }

    /// <inheritdoc/>
    protected override void AdditionalInitialization(GameMapDefinition mapDefinition)
    {
        // Spawn gate inside the west safezone pocket (walkable safezone tiles 9-13 x 78-79
        // in the real Terrain97.att).
        var spawnGate = this.Context.CreateNew<ExitGate>();
        spawnGate.SetGuid(Number, 1);
        spawnGate.Map = mapDefinition;
        spawnGate.X1 = 9;
        spawnGate.Y1 = 78;
        spawnGate.X2 = 13;
        spawnGate.Y2 = 79;
        spawnGate.Direction = Direction.SouthEast;
        spawnGate.IsSpawnGate = true;
        mapDefinition.ExitGates.Add(spawnGate);

        // Make the map reachable through the in-game Move (warp) list.
        if (!this.GameConfiguration.WarpList.Any(w => w.Index == WarpIndex))
        {
            var warp = this.Context.CreateNew<WarpInfo>();
            warp.Index = WarpIndex;
            warp.Name = Name;
            warp.Costs = 5000;
            warp.LevelRequirement = 1;
            warp.Gate = spawnGate;
            this.GameConfiguration.WarpList.Add(warp);
        }
    }
}
