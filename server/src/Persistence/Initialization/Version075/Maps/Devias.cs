// <copyright file="Devias.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Version075.Maps;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// The initialization for the Devias map.
/// </summary>
internal class Devias : BaseMapInitializer
{
    /// <summary>
    /// The number of this map.
    /// </summary>
    internal const byte Number = 2;

    /// <summary>
    /// The name of the map.
    /// </summary>
    internal const string Name = "Devias";

    /// <summary>
    /// Initializes a new instance of the <see cref="Devias"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public Devias(IContext context, GameConfiguration gameConfiguration)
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
        yield return this.CreateMonsterSpawn(1, this.NpcDictionary[244], 226, 25, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(2, this.NpcDictionary[245], 225, 41, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(3, this.NpcDictionary[246], 186, 47, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(4, this.NpcDictionary[247], 224, 79, Direction.NorthEast);
        yield return this.CreateMonsterSpawn(5, this.NpcDictionary[247], 219, 79, Direction.NorthEast);
        yield return this.CreateMonsterSpawn(6, this.NpcDictionary[247], 169, 45, Direction.NorthWest);
        yield return this.CreateMonsterSpawn(7, this.NpcDictionary[247], 169, 39, Direction.NorthWest);
        yield return this.CreateMonsterSpawn(8, this.NpcDictionary[241], 215, 45, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(9, this.NpcDictionary[240], 218, 63, Direction.South);
    }

    /// <inheritdoc/>
    protected override IEnumerable<MonsterSpawnArea> CreateMonsterSpawns()
    {
        // MuLipex: os spawns originais de area grande (antigos numeros 100-108) foram
        // removidos — em Devias so nascem os 20 grupos das bolinhas do mini-mapa.
        // Grupos fixos de 6 monstros num raio de 5 tiles em volta de cada ponto
        // marcado no mini-mapa (client-src/mulipex-data/MonsterSpots_World3.txt);
        // centros validados contra o Terrain3.att (tudo andavel, sem safezone).
        yield return this.CreateMonsterSpawn(110, this.NpcDictionary[20], 189, 199, 160, 170, 6); // Elite Yeti
        yield return this.CreateMonsterSpawn(111, this.NpcDictionary[20], 221, 231, 210, 220, 6); // Elite Yeti
        yield return this.CreateMonsterSpawn(112, this.NpcDictionary[20], 145, 155, 185, 195, 6); // Elite Yeti
        yield return this.CreateMonsterSpawn(113, this.NpcDictionary[20], 103, 113, 212, 222, 6); // Elite Yeti
        yield return this.CreateMonsterSpawn(114, this.NpcDictionary[20], 158, 168, 218, 228, 6); // Elite Yeti
        yield return this.CreateMonsterSpawn(115, this.NpcDictionary[25], 036, 046, 148, 158, 6); // Ice Queen
        yield return this.CreateMonsterSpawn(116, this.NpcDictionary[25], 065, 075, 165, 175, 6); // Ice Queen
        yield return this.CreateMonsterSpawn(117, this.NpcDictionary[25], 095, 105, 195, 205, 6); // Ice Queen
        yield return this.CreateMonsterSpawn(118, this.NpcDictionary[25], 035, 045, 215, 225, 6); // Ice Queen
        yield return this.CreateMonsterSpawn(119, this.NpcDictionary[25], 100, 110, 155, 165, 6); // Ice Queen
        yield return this.CreateMonsterSpawn(120, this.NpcDictionary[22], 035, 045, 055, 065, 6); // Ice Monster
        yield return this.CreateMonsterSpawn(121, this.NpcDictionary[22], 066, 076, 097, 107, 6); // Ice Monster
        yield return this.CreateMonsterSpawn(122, this.NpcDictionary[22], 055, 065, 025, 035, 6); // Ice Monster
        yield return this.CreateMonsterSpawn(123, this.NpcDictionary[23], 096, 106, 046, 056, 6); // Hommerd
        yield return this.CreateMonsterSpawn(124, this.NpcDictionary[23], 052, 062, 107, 117, 6); // Hommerd
        yield return this.CreateMonsterSpawn(125, this.NpcDictionary[23], 106, 116, 073, 083, 6); // Hommerd
        yield return this.CreateMonsterSpawn(126, this.NpcDictionary[24], 128, 138, 066, 076, 6); // Worm
        yield return this.CreateMonsterSpawn(127, this.NpcDictionary[24], 145, 155, 095, 105, 6); // Worm
        yield return this.CreateMonsterSpawn(128, this.NpcDictionary[21], 149, 159, 018, 028, 6); // Assassin
        yield return this.CreateMonsterSpawn(129, this.NpcDictionary[21], 130, 140, 105, 115, 6); // Assassin
    }

    /// <inheritdoc/>
    protected override void CreateMonsters()
    {
        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 19;
            monster.Designation = "Yeti";
            monster.MoveRange = 2;
            monster.AttackRange = 4;
            monster.ViewRange = 6;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(2000 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(3 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            monster.AttackSkill = this.GameConfiguration.Skills.FirstOrDefault(s => s.Number == (short)SkillNumber.EnergyBall);
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 30 },
                { Stats.MaximumHealth, 900 },
                { Stats.MinimumPhysBaseDmg, 105 },
                { Stats.MaximumPhysBaseDmg, 110 },
                { Stats.DefenseBase, 37 },
                { Stats.AttackRatePvm, 150 },
                { Stats.DefenseRatePvm, 37 },
                { Stats.IceResistance, 3f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 20;
            monster.Designation = "Elite Yeti";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 6;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1400 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 36 },
                { Stats.MaximumHealth, 1200 },
                { Stats.MinimumPhysBaseDmg, 120 },
                { Stats.MaximumPhysBaseDmg, 125 },
                { Stats.DefenseBase, 50 },
                { Stats.AttackRatePvm, 180 },
                { Stats.DefenseRatePvm, 43 },
                { Stats.PoisonResistance, 1f / 255 },
                { Stats.IceResistance, 4f / 255 },
                { Stats.WaterResistance, 1f / 255 },
                { Stats.FireResistance, 1f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 21;
            monster.Designation = "Assassin";
            monster.MoveRange = 2;
            monster.AttackRange = 1;
            monster.ViewRange = 7;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(2000 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 26 },
                { Stats.MaximumHealth, 800 },
                { Stats.MinimumPhysBaseDmg, 95 },
                { Stats.MaximumPhysBaseDmg, 100 },
                { Stats.DefenseBase, 33 },
                { Stats.AttackRatePvm, 130 },
                { Stats.DefenseRatePvm, 33 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 22;
            monster.Designation = "Ice Monster";
            monster.MoveRange = 2;
            monster.AttackRange = 1;
            monster.ViewRange = 5;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(2000 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            monster.AttackSkill = this.GameConfiguration.Skills.FirstOrDefault(s => s.Number == (short)SkillNumber.Ice);
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 22 },
                { Stats.MaximumHealth, 650 },
                { Stats.MinimumPhysBaseDmg, 80 },
                { Stats.MaximumPhysBaseDmg, 85 },
                { Stats.DefenseBase, 27 },
                { Stats.AttackRatePvm, 110 },
                { Stats.DefenseRatePvm, 27 },
                { Stats.IceResistance, 3f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 23;
            monster.Designation = "Hommerd";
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
                { Stats.Level, 24 },
                { Stats.MaximumHealth, 700 },
                { Stats.MinimumPhysBaseDmg, 85 },
                { Stats.MaximumPhysBaseDmg, 90 },
                { Stats.DefenseBase, 29 },
                { Stats.AttackRatePvm, 120 },
                { Stats.DefenseRatePvm, 29 },
                { Stats.IceResistance, 3f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 24;
            monster.Designation = "Worm";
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
                { Stats.Level, 20 },
                { Stats.MaximumHealth, 600 },
                { Stats.MinimumPhysBaseDmg, 75 },
                { Stats.MaximumPhysBaseDmg, 80 },
                { Stats.DefenseBase, 25 },
                { Stats.AttackRatePvm, 100 },
                { Stats.DefenseRatePvm, 25 },
                { Stats.IceResistance, 2f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 25;
            monster.Designation = "Ice Queen";
            monster.MoveRange = 3;
            monster.AttackRange = 4;
            monster.ViewRange = 7;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1400 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            monster.AttackSkill = this.GameConfiguration.Skills.FirstOrDefault(s => s.Number == (short)SkillNumber.PowerWave);
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 52 },
                { Stats.MaximumHealth, 4000 },
                { Stats.MinimumPhysBaseDmg, 155 },
                { Stats.MaximumPhysBaseDmg, 165 },
                { Stats.DefenseBase, 90 },
                { Stats.AttackRatePvm, 260 },
                { Stats.DefenseRatePvm, 76 },
                { Stats.PoisonResistance, 4f / 255 },
                { Stats.IceResistance, 5f / 255 },
                { Stats.WaterResistance, 4f / 255 },
                { Stats.FireResistance, 4f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }
    }
}