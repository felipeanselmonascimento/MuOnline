// <copyright file="AddArcaneNexusMapUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// MuLipex: adds the custom map "Arcane Nexus" (number 97) to an existing database. The circular
/// temple map ported from the Mudream client (their World139), whose custom "DTE" cipher we
/// cracked (see tools/dteconv.cpp) to recover the real collision, tile-map and 3D structures.
/// Spawn in the safezone ring around the temple center, reachable through the in-game Move (warp)
/// list. Requires the client to have <c>Data\World98\</c> and <c>Data\Object98\</c>. The server
/// terrain comes from the embedded resource <c>Terrain98.att</c>.
/// </summary>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("A2F1C93D-6B47-4E58-9D0A-3C1E8B5F4720")]
public class AddArcaneNexusMapUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add Arcane Nexus custom map";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Adds the custom map Arcane Nexus (97): circular temple with real collision/tiles/structures decrypted from the Mudream client, central safezone spawn, reachable via the Move (warp) list. Client needs Data\\World98 and Data\\Object98.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override UpdateVersion Version => UpdateVersion.AddArcaneNexusMap;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 07, 15, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override async ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        if (gameConfiguration.Maps.Any(map => map.Number == ArcaneNexus.Number))
        {
            return;
        }

        var initializer = new ArcaneNexus(context, gameConfiguration);
        initializer.Initialize();
        initializer.SetSafezoneMap();

        // A new map is not hosted by any game server unless it is added to the
        // GameServerConfiguration.Maps collection. Without this, /move and warps do nothing.
        var newMap = gameConfiguration.Maps.First(map => map.Number == ArcaneNexus.Number);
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
