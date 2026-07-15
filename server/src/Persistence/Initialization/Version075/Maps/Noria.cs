// <copyright file="Noria.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Version075.Maps;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;

/// <summary>
/// The initialization for the Noria map.
/// </summary>
internal class Noria : BaseMapInitializer
{
    /// <summary>
    /// The default number of the map.
    /// </summary>
    internal const byte Number = 3;

    /// <summary>
    /// The default name of the map.
    /// </summary>
    internal const string Name = "Noria";

    /// <summary>
    /// Initializes a new instance of the <see cref="Noria"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public Noria(IContext context, GameConfiguration gameConfiguration)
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
        yield return this.CreateMonsterSpawn(1, this.NpcDictionary[253], 169, 109, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(2, this.NpcDictionary[253], 193, 110, Direction.South);
        yield return this.CreateMonsterSpawn(3, this.NpcDictionary[242], 173, 125, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(4, this.NpcDictionary[243], 195, 124, Direction.South);
        yield return this.CreateMonsterSpawn(5, this.NpcDictionary[240], 172, 96, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(6, this.NpcDictionary[238], 180, 103, Direction.SouthWest);
    }

    /// <inheritdoc/>
    protected override IEnumerable<MonsterSpawnArea> CreateMonsterSpawns()
    {
        // MuLipex: os spawns originais de area grande (antigos numeros 21-28) foram
        // removidos — em Noria so nascem os 10 grupos das bolinhas do mini-mapa,
        // cada um com 6 monstros num raio de 5 tiles; centros validados contra o
        // Terrain4.att. Bolinhas em client-src/mulipex-data/MonsterSpots_World4.txt.
        yield return this.CreateMonsterSpawn(30, this.NpcDictionary[26], 145, 155, 035, 045, 6); // Goblin
        yield return this.CreateMonsterSpawn(31, this.NpcDictionary[26], 205, 215, 045, 055, 6); // Goblin
        yield return this.CreateMonsterSpawn(32, this.NpcDictionary[27], 222, 232, 098, 108, 6); // Chain Scorpion
        yield return this.CreateMonsterSpawn(33, this.NpcDictionary[28], 055, 065, 055, 065, 6); // Beetle Monster
        yield return this.CreateMonsterSpawn(34, this.NpcDictionary[29], 095, 105, 085, 095, 6); // Hunter
        yield return this.CreateMonsterSpawn(35, this.NpcDictionary[30], 145, 155, 195, 205, 6); // Forest Monster
        yield return this.CreateMonsterSpawn(36, this.NpcDictionary[31], 195, 205, 155, 165, 6); // Agon
        yield return this.CreateMonsterSpawn(37, this.NpcDictionary[32], 215, 225, 215, 225, 6); // Stone Golem
        yield return this.CreateMonsterSpawn(38, this.NpcDictionary[33], 055, 065, 155, 165, 6); // Elite Goblin
        yield return this.CreateMonsterSpawn(39, this.NpcDictionary[33], 085, 095, 205, 215, 6); // Elite Goblin
    }

    /// <inheritdoc/>
    protected override void CreateMonsters()
    {
        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 26;
            monster.Designation = "Goblin";
            monster.MoveRange = 2;
            monster.AttackRange = 1;
            monster.ViewRange = 4;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1800 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 3 },
                { Stats.MaximumHealth, 45 },
                { Stats.MinimumPhysBaseDmg, 7 },
                { Stats.MaximumPhysBaseDmg, 10 },
                { Stats.DefenseBase, 2 },
                { Stats.AttackRatePvm, 13 },
                { Stats.DefenseRatePvm, 2 },
                { Stats.WindResistance, 0f / 255 },
                { Stats.PoisonResistance, 0f / 255 },
                { Stats.IceResistance, 0f / 255 },
                { Stats.WaterResistance, 0f / 255 },
                { Stats.FireResistance, 0f / 255 },
            };
            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 27;
            monster.Designation = "Chain Scorpion";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 4;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1800 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 5 },
                { Stats.MaximumHealth, 80 },
                { Stats.MinimumPhysBaseDmg, 13 },
                { Stats.MaximumPhysBaseDmg, 17 },
                { Stats.DefenseBase, 4 },
                { Stats.AttackRatePvm, 23 },
                { Stats.DefenseRatePvm, 4 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 28;
            monster.Designation = "Beetle Monster";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 5;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1600 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 10 },
                { Stats.MaximumHealth, 165 },
                { Stats.MinimumPhysBaseDmg, 26 },
                { Stats.MaximumPhysBaseDmg, 31 },
                { Stats.DefenseBase, 10 },
                { Stats.AttackRatePvm, 44 },
                { Stats.DefenseRatePvm, 10 },
            };
            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 29;
            monster.Designation = "Hunter";
            monster.MoveRange = 3;
            monster.AttackRange = 4;
            monster.ViewRange = 4;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1600 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 13 },
                { Stats.MaximumHealth, 220 },
                { Stats.MinimumPhysBaseDmg, 36 },
                { Stats.MaximumPhysBaseDmg, 41 },
                { Stats.DefenseBase, 13 },
                { Stats.AttackRatePvm, 56 },
                { Stats.DefenseRatePvm, 13 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 30;
            monster.Designation = "Forest Monster";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 4;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1600 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 15 },
                { Stats.MaximumHealth, 295 },
                { Stats.MinimumPhysBaseDmg, 46 },
                { Stats.MaximumPhysBaseDmg, 51 },
                { Stats.DefenseBase, 15 },
                { Stats.AttackRatePvm, 68 },
                { Stats.DefenseRatePvm, 15 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 31;
            monster.Designation = "Agon";
            monster.MoveRange = 2;
            monster.AttackRange = 1;
            monster.ViewRange = 4;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1400 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 16 },
                { Stats.MaximumHealth, 340 },
                { Stats.MinimumPhysBaseDmg, 51 },
                { Stats.MaximumPhysBaseDmg, 57 },
                { Stats.DefenseBase, 16 },
                { Stats.AttackRatePvm, 74 },
                { Stats.DefenseRatePvm, 16 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 32;
            monster.Designation = "Stone Golem";
            monster.MoveRange = 2;
            monster.AttackRange = 2;
            monster.ViewRange = 3;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(2200 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 18 },
                { Stats.MaximumHealth, 465 },
                { Stats.MinimumPhysBaseDmg, 62 },
                { Stats.MaximumPhysBaseDmg, 68 },
                { Stats.DefenseBase, 20 },
                { Stats.AttackRatePvm, 86 },
                { Stats.DefenseRatePvm, 20 },
            };
            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 33;
            monster.Designation = "Elite Goblin";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 5;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1600 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 8 },
                { Stats.MaximumHealth, 120 },
                { Stats.MinimumPhysBaseDmg, 19 },
                { Stats.MaximumPhysBaseDmg, 23 },
                { Stats.DefenseBase, 8 },
                { Stats.AttackRatePvm, 33 },
                { Stats.DefenseRatePvm, 8 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }
    }
}