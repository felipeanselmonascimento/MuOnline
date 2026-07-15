// <copyright file="ArcaneNexus.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;

using MUnique.OpenMU.DataModel.Configuration;

/// <summary>
/// MuLipex: custom map "Arcane Nexus" (number 97). The circular-temple map ported from the
/// Mudream client (their World139). Their whole World139 was encrypted with a custom "DTE"
/// cipher (ModulusCrypto: 6-byte XOR key + a per-algo Crypto++ block cipher, algo = verbyte&amp;7,
/// with a 32-byte key extracted from their MU.exe x64). We cracked it (see tools/dteconv.cpp),
/// so this map uses the REAL collision, tile-map and 3D structures (the grand circular central
/// temple with radiating corridors), not regenerated data. Spawn is the safezone ring that
/// surrounds the temple center. Reachable through the in-game Move (warp) list. Client loads it
/// from <c>Data\World98\</c>.
/// </summary>
internal class ArcaneNexus : Initialization.BaseMapInitializer
{
    /// <summary>
    /// The default number of the map.
    /// </summary>
    internal const byte Number = 97;

    /// <summary>
    /// The default name of the map.
    /// </summary>
    internal const string Name = "Arcane Nexus";

    /// <summary>
    /// The warp list index used to reach this map (49 = Shadow Abyss, 50 = Dream Land, 51 free).
    /// </summary>
    internal const ushort WarpIndex = 51;

    /// <summary>
    /// Initializes a new instance of the <see cref="ArcaneNexus"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public ArcaneNexus(IContext context, GameConfiguration gameConfiguration)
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
        // Baz The Vault Keeper (NPC 240) — o baú de guardar itens, na safezone central do templo.
        yield return this.CreateMonsterSpawn(1, this.NpcDictionary[240], 122, 133, Direction.South);

        // Chaos Goblin (NPC 238) — a Chaos Machine (combinações/chaos mix), na safezone.
        yield return this.CreateMonsterSpawn(2, this.NpcDictionary[238], 126, 169, Direction.South);
    }

    /// <inheritdoc/>
    protected override void AdditionalInitialization(GameMapDefinition mapDefinition)
    {
        // Spawn gate in the safezone ring around the temple center (a 3x3 all-safezone
        // block in the real Terrain98.att sits at ~122,135).
        var spawnGate = this.Context.CreateNew<ExitGate>();
        spawnGate.SetGuid(Number, 1);
        spawnGate.Map = mapDefinition;
        spawnGate.X1 = 120;
        spawnGate.Y1 = 134;
        spawnGate.X2 = 124;
        spawnGate.Y2 = 136;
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
