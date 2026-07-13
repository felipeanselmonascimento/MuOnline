// <copyright file="IncreaseJewelStackSizeUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// MuLipex: this update raises <see cref="ItemDefinition.Durability"/> from 1 to 255 for the jewels
/// shown in the Jewels Bank, so they can be combined into a single inventory stack (drag one onto
/// another) instead of taking one slot each.
/// </summary>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("84331472-C638-47F4-8D5F-BAD1153ED4B6")]
public class IncreaseJewelStackSizeUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Increase jewel stack size";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Raises the max stack size of jewels (Bless, Soul, Life, Creation, Guardian, Gemstone, Harmony, Chaos, Lower/Higher Refine Stone) from 1 to 255, so they can be combined in the inventory.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override UpdateVersion Version => UpdateVersion.IncreaseJewelStackSize;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 07, 13, 17, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override async ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        var jewelGroupAndNumbers = new HashSet<(byte Group, short Number)>
        {
            (14, 13), // Jewel of Bless
            (14, 14), // Jewel of Soul
            (12, 15), // Jewel of Chaos
            (14, 16), // Jewel of Life
            (14, 22), // Jewel of Creation
            (14, 31), // Jewel of Guardian
            (14, 41), // Gemstone
            (14, 42), // Jewel of Harmony
            (14, 43), // Lower refine stone
            (14, 44), // Higher refine stone
        };

        var jewels = gameConfiguration.Items.Where(item => jewelGroupAndNumbers.Contains(((byte)item.Group, item.Number)));
        foreach (var jewel in jewels)
        {
            jewel.Durability = 255;
        }
    }
}
