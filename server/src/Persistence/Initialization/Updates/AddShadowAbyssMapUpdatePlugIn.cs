// <copyright file="AddShadowAbyssMapUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// MuLipex: adds the custom map "Shadow Abyss" (number 95) to an existing database. The terrain
/// geometry was ported from the Mudream client; the encrypted collision/tile-map were regenerated
/// in the classic format. The map is fully walkable with a central safezone spawn and is reachable
/// through the in-game Move (warp) list. Requires the client to have <c>Data\World96\</c> and
/// <c>Data\Object96\</c>. The server terrain comes from the embedded resource <c>Terrain96.att</c>.
/// </summary>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("1B7F5A2E-8C64-4D9A-B3F1-2E9D4C7A6B08")]
public class AddShadowAbyssMapUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add Shadow Abyss custom map";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Adds the custom map Shadow Abyss (95): walkable terrain with a central safezone spawn, reachable via the Move (warp) list. Client needs Data\\World96 and Data\\Object96.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override UpdateVersion Version => UpdateVersion.AddShadowAbyssMap;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 07, 14, 6, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override async ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        if (gameConfiguration.Maps.Any(map => map.Number == ShadowAbyss.Number))
        {
            return;
        }

        var initializer = new ShadowAbyss(context, gameConfiguration);
        initializer.Initialize();
        initializer.SetSafezoneMap();

        // A new map is not hosted by any game server unless it is added to the
        // GameServerConfiguration.Maps collection. Without this, /move and warps do nothing.
        var newMap = gameConfiguration.Maps.First(map => map.Number == ShadowAbyss.Number);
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
