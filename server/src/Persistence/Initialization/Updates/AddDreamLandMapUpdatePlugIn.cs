// <copyright file="AddDreamLandMapUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// MuLipex: adds the custom map "Dream Land" (number 96) to an existing database. Snow/christmas
/// themed map ported from the Mudream client (their World107); all files were already in the
/// classic open format, so the real collision and tile-map are used. Spawn in the west safezone
/// pocket, reachable through the in-game Move (warp) list. Requires the client to have
/// <c>Data\World97\</c> and <c>Data\Object97\</c>. The server terrain comes from the embedded
/// resource <c>Terrain97.att</c>.
/// </summary>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("7E3C9B14-52D8-4F6A-9C27-B81A05E4D3F9")]
public class AddDreamLandMapUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add Dream Land custom map";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Adds the custom map Dream Land (96): snow map with real collision/tiles from the Mudream client, west safezone spawn, reachable via the Move (warp) list. Client needs Data\\World97 and Data\\Object97.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override UpdateVersion Version => UpdateVersion.AddDreamLandMap;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 07, 15, 6, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override async ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        if (gameConfiguration.Maps.Any(map => map.Number == DreamLand.Number))
        {
            return;
        }

        var initializer = new DreamLand(context, gameConfiguration);
        initializer.Initialize();
        initializer.SetSafezoneMap();

        // A new map is not hosted by any game server unless it is added to the
        // GameServerConfiguration.Maps collection. Without this, /move and warps do nothing.
        var newMap = gameConfiguration.Maps.First(map => map.Number == DreamLand.Number);
        var serverConfigurations = await context.GetAsync<GameServerConfiguration>().ConfigureAwait(false);
        foreach (var serverConfiguration in serverConfigurations)
        {
            if (!serverConfiguration.Maps.Contains(newMap))
            {
                serverConfiguration.Maps.Add(newMap);
            }
        }
    }
}
