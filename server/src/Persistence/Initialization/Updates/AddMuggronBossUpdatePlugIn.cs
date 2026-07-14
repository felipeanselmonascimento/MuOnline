// <copyright file="AddMuggronBossUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// MuLipex: adds the custom boss "Muggron" (number 700) to Lorencia. It spawns at a random
/// walkable, non-safezone spot of the map, respawns 1 hour after being killed (at a new random
/// spot), and always drops one random excellent item. The client maps number 700 to the Balrog
/// model (case in CreateCharacterPointer) and the name comes from NpcName_Eng.txt.
/// </summary>
[PlugIn]
[Display(Name = PlugInName, Description = PlugInDescription)]
[Guid("FE474C98-E9D8-4FA4-9D20-5975D99BB885")]
public class AddMuggronBossUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add Muggron boss in Lorencia";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Adds the custom boss Muggron (700) to Lorencia: random non-safezone spawn, 1h respawn after death, always drops one random excellent item.";

    /// <summary>
    /// The monster number of Muggron.
    /// </summary>
    internal const short MuggronNumber = 700;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override UpdateVersion Version => UpdateVersion.AddMuggronBoss;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 07, 14, 5, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override async ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        if (gameConfiguration.Monsters.Any(m => m.Number == MuggronNumber))
        {
            return;
        }

        var muggron = context.CreateNew<MonsterDefinition>();
        gameConfiguration.Monsters.Add(muggron);
        muggron.Number = MuggronNumber;
        muggron.Designation = "Muggron";
        muggron.MoveRange = 3;
        muggron.AttackRange = 2;
        muggron.ViewRange = 7;
        muggron.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
        muggron.AttackDelay = new TimeSpan(1600 * TimeSpan.TicksPerMillisecond);
        muggron.RespawnDelay = TimeSpan.FromHours(1);
        muggron.Attribute = 2;
        muggron.NumberOfMaximumItemDrops = 1;
        var attributes = new Dictionary<AttributeDefinition, float>
        {
            { Stats.Level, 92 },
            { Stats.MaximumHealth, 25000 },
            { Stats.MinimumPhysBaseDmg, 250 },
            { Stats.MaximumPhysBaseDmg, 300 },
            { Stats.DefenseBase, 180 },
            { Stats.AttackRatePvm, 500 },
            { Stats.DefenseRatePvm, 120 },
        };
        muggron.AddAttributes(attributes, context, gameConfiguration);

        var excellentDrop = context.CreateNew<DropItemGroup>();
        excellentDrop.Chance = 1.0;
        excellentDrop.Description = "Muggron random excellent item";
        excellentDrop.ItemType = SpecialItemType.Excellent;
        excellentDrop.Monster = muggron;
        muggron.DropItemGroups.Add(excellentDrop);
        gameConfiguration.DropItemGroups.Add(excellentDrop);

        var lorencia = gameConfiguration.Maps.First(map => map.Number == 0);
        var spawn = context.CreateNew<MonsterSpawnArea>();
        lorencia.MonsterSpawns.Add(spawn);
        spawn.GameMap = lorencia;
        spawn.MonsterDefinition = muggron;
        spawn.SpawnTrigger = SpawnTrigger.Automatic;
        spawn.Quantity = 10;

        // Área = mapa inteiro; o sorteio do ponto valida walkable e exclui safezone
        // (IsValidSpawnPoint), então o boss nunca nasce dentro da vila.
        spawn.X1 = 0;
        spawn.X2 = 255;
        spawn.Y1 = 0;
        spawn.Y2 = 255;
    }
}
