// <copyright file="ShadowAbyss.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;

using MUnique.OpenMU.DataModel.Configuration;

/// <summary>
/// MuLipex: custom map "Shadow Abyss" (number 95). The terrain geometry (objects, heightmap,
/// tiles, models) was ported from the Mudream client; only the encrypted collision (.att) and
/// tile-map (.map) were regenerated from scratch in the classic format. Server-side this map is
/// fully walkable with a safezone block in the center where players spawn. It is reachable through
/// the in-game Move (warp) list. Client loads it from <c>Data\World96\</c>.
/// </summary>
internal class ShadowAbyss : Initialization.BaseMapInitializer
{
    /// <summary>
    /// The default number of the map.
    /// </summary>
    internal const byte Number = 95;

    /// <summary>
    /// The default name of the map.
    /// </summary>
    internal const string Name = "Shadow Abyss";

    /// <summary>
    /// The warp list index used to reach this map (free index, existing list ends at 48).
    /// </summary>
    internal const ushort WarpIndex = 49;

    /// <summary>
    /// Initializes a new instance of the <see cref="ShadowAbyss"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public ShadowAbyss(IContext context, GameConfiguration gameConfiguration)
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
        // Baz The Vault Keeper (NPC 240) — o baú de guardar itens (Vault), na safezone central.
        yield return this.CreateMonsterSpawn(1, this.NpcDictionary[240], 123, 122, Direction.South);
    }

    /// <inheritdoc/>
    protected override void AdditionalInitialization(GameMapDefinition mapDefinition)
    {
        // Spawn gate inside the central safezone (Terrain96.att marks 120..135 as safezone).
        var spawnGate = this.Context.CreateNew<ExitGate>();
        spawnGate.SetGuid(Number, 1);
        spawnGate.Map = mapDefinition;
        spawnGate.X1 = 125;
        spawnGate.Y1 = 125;
        spawnGate.X2 = 131;
        spawnGate.Y2 = 131;
        spawnGate.Direction = Direction.SouthWest;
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
