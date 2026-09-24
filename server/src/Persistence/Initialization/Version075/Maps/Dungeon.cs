// <copyright file="Dungeon.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Version075.Maps;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// The initialization for the Dungeon map.
/// </summary>
internal class Dungeon : BaseMapInitializer
{
    /// <summary>
    /// The number of the map.
    /// </summary>
    internal const byte Number = 1;

    /// <summary>
    /// The name of the map.
    /// </summary>
    internal const string Name = "Dungeon";

    /// <summary>
    /// Initializes a new instance of the <see cref="Dungeon"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public Dungeon(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc/>
    protected override byte MapNumber => Number;

    /// <inheritdoc/>
    protected override string MapName => Name;

    /// <inheritdoc/>
    protected override IEnumerable<MonsterSpawnArea> CreateMonsterSpawns()
    {
        // MuLipex: os ~470 pontos individuais de monstro foram removidos — na
        // Dungeon so nascem os 58 grupos das bolinhas do mini-mapa (D1=25 no sul,
        // D2=25 no leste/norte, D3=8 na camara oeste), 6 monstros num raio de 5
        // tiles, centros escolhidos entre os pontos originais e validados no
        // Terrain2.att. Traps preservadas. Bolinhas em
        // client-src/mulipex-data/MonsterSpots_World2.txt.
        yield return this.CreateMonsterSpawn(700, this.NpcDictionary[11], 039, 049, 157, 167, 6); // Ghost (D1)
        yield return this.CreateMonsterSpawn(701, this.NpcDictionary[11], 241, 251, 215, 225, 6); // Ghost (D1)
        yield return this.CreateMonsterSpawn(702, this.NpcDictionary[11], 143, 153, 144, 154, 6); // Ghost (D1)
        yield return this.CreateMonsterSpawn(703, this.NpcDictionary[11], 163, 173, 215, 225, 6); // Ghost (D1)
        yield return this.CreateMonsterSpawn(704, this.NpcDictionary[11], 204, 214, 170, 180, 6); // Ghost (D1)
        yield return this.CreateMonsterSpawn(705, this.NpcDictionary[11], 106, 116, 183, 193, 6); // Ghost (D1)
        yield return this.CreateMonsterSpawn(706, this.NpcDictionary[11], 093, 103, 140, 150, 6); // Ghost (D1)
        yield return this.CreateMonsterSpawn(707, this.NpcDictionary[12], 041, 051, 200, 210, 6); // Larva (D1)
        yield return this.CreateMonsterSpawn(708, this.NpcDictionary[12], 068, 078, 236, 246, 6); // Larva (D1)
        yield return this.CreateMonsterSpawn(709, this.NpcDictionary[12], 125, 135, 239, 249, 6); // Larva (D1)
        yield return this.CreateMonsterSpawn(710, this.NpcDictionary[12], 073, 083, 184, 194, 6); // Larva (D1)
        yield return this.CreateMonsterSpawn(711, this.NpcDictionary[12], 189, 199, 217, 227, 6); // Larva (D1)
        yield return this.CreateMonsterSpawn(712, this.NpcDictionary[12], 044, 054, 241, 251, 6); // Larva (D1)
        yield return this.CreateMonsterSpawn(713, this.NpcDictionary[14], 002, 012, 214, 224, 6); // Skeleton Warrior (D1)
        yield return this.CreateMonsterSpawn(714, this.NpcDictionary[14], 095, 105, 215, 225, 6); // Skeleton Warrior (D1)
        yield return this.CreateMonsterSpawn(715, this.NpcDictionary[14], 151, 161, 242, 252, 6); // Skeleton Warrior (D1)
        yield return this.CreateMonsterSpawn(716, this.NpcDictionary[14], 089, 099, 237, 247, 6); // Skeleton Warrior (D1)
        yield return this.CreateMonsterSpawn(717, this.NpcDictionary[14], 024, 034, 241, 251, 6); // Skeleton Warrior (D1)
        yield return this.CreateMonsterSpawn(718, this.NpcDictionary[14], 080, 090, 203, 213, 6); // Skeleton Warrior (D1)
        yield return this.CreateMonsterSpawn(719, this.NpcDictionary[17], 008, 018, 230, 240, 6); // Cyclops (D1)
        yield return this.CreateMonsterSpawn(720, this.NpcDictionary[17], 242, 252, 163, 173, 6); // Cyclops (D1)
        yield return this.CreateMonsterSpawn(721, this.NpcDictionary[17], 171, 181, 183, 193, 6); // Cyclops (D1)
        yield return this.CreateMonsterSpawn(722, this.NpcDictionary[17], 180, 190, 156, 166, 6); // Cyclops (D1)
        yield return this.CreateMonsterSpawn(723, this.NpcDictionary[17], 151, 161, 166, 176, 6); // Cyclops (D1)
        yield return this.CreateMonsterSpawn(724, this.NpcDictionary[17], 163, 173, 145, 155, 6); // Cyclops (D1)
        yield return this.CreateMonsterSpawn(725, this.NpcDictionary[5], 064, 074, 083, 093, 6); // Hell Hound (D2)
        yield return this.CreateMonsterSpawn(726, this.NpcDictionary[5], 133, 143, 081, 091, 6); // Hell Hound (D2)
        yield return this.CreateMonsterSpawn(727, this.NpcDictionary[5], 158, 168, 109, 119, 6); // Hell Hound (D2)
        yield return this.CreateMonsterSpawn(728, this.NpcDictionary[5], 118, 128, 115, 125, 6); // Hell Hound (D2)
        yield return this.CreateMonsterSpawn(729, this.NpcDictionary[5], 066, 076, 048, 058, 6); // Hell Hound (D2)
        yield return this.CreateMonsterSpawn(730, this.NpcDictionary[8], 111, 121, 042, 052, 6); // Poison Bull (D2)
        yield return this.CreateMonsterSpawn(731, this.NpcDictionary[8], 200, 210, 019, 029, 6); // Poison Bull (D2)
        yield return this.CreateMonsterSpawn(732, this.NpcDictionary[8], 153, 163, 012, 022, 6); // Poison Bull (D2)
        yield return this.CreateMonsterSpawn(733, this.NpcDictionary[8], 182, 192, 010, 020, 6); // Poison Bull (D2)
        yield return this.CreateMonsterSpawn(734, this.NpcDictionary[9], 113, 123, 006, 016, 6); // Thunder Lich (D2)
        yield return this.CreateMonsterSpawn(735, this.NpcDictionary[9], 228, 238, 061, 071, 6); // Thunder Lich (D2)
        yield return this.CreateMonsterSpawn(736, this.NpcDictionary[9], 238, 248, 011, 021, 6); // Thunder Lich (D2)
        yield return this.CreateMonsterSpawn(737, this.NpcDictionary[9], 216, 226, 009, 019, 6); // Thunder Lich (D2)
        yield return this.CreateMonsterSpawn(738, this.NpcDictionary[13], 099, 109, 060, 070, 6); // Hell Spider (D2)
        yield return this.CreateMonsterSpawn(739, this.NpcDictionary[13], 191, 201, 095, 105, 6); // Hell Spider (D2)
        yield return this.CreateMonsterSpawn(740, this.NpcDictionary[13], 107, 117, 088, 098, 6); // Hell Spider (D2)
        yield return this.CreateMonsterSpawn(741, this.NpcDictionary[13], 242, 252, 082, 092, 6); // Hell Spider (D2)
        yield return this.CreateMonsterSpawn(742, this.NpcDictionary[15], 063, 073, 105, 115, 6); // Skeleton Archer (D2)
        yield return this.CreateMonsterSpawn(743, this.NpcDictionary[15], 178, 188, 118, 128, 6); // Skeleton Archer (D2)
        yield return this.CreateMonsterSpawn(744, this.NpcDictionary[15], 063, 073, 120, 130, 6); // Skeleton Archer (D2)
        yield return this.CreateMonsterSpawn(745, this.NpcDictionary[15], 075, 085, 092, 102, 6); // Skeleton Archer (D2)
        yield return this.CreateMonsterSpawn(746, this.NpcDictionary[16], 081, 091, 100, 110, 6); // Elite Skeleton (D2)
        yield return this.CreateMonsterSpawn(747, this.NpcDictionary[16], 085, 095, 001, 011, 6); // Elite Skeleton (D2)
        yield return this.CreateMonsterSpawn(748, this.NpcDictionary[16], 132, 142, 028, 038, 6); // Elite Skeleton (D2)
        yield return this.CreateMonsterSpawn(749, this.NpcDictionary[16], 154, 164, 036, 046, 6); // Elite Skeleton (D2)
        yield return this.CreateMonsterSpawn(750, this.NpcDictionary[10], 009, 019, 102, 112, 6); // Dark Knight (D3)
        yield return this.CreateMonsterSpawn(751, this.NpcDictionary[10], 024, 034, 061, 071, 6); // Dark Knight (D3)
        yield return this.CreateMonsterSpawn(752, this.NpcDictionary[10], 036, 046, 083, 093, 6); // Dark Knight (D3)
        yield return this.CreateMonsterSpawn(753, this.NpcDictionary[10], 014, 024, 115, 125, 6); // Dark Knight (D3)
        yield return this.CreateMonsterSpawn(754, this.NpcDictionary[10], 034, 044, 072, 082, 6); // Dark Knight (D3)
        yield return this.CreateMonsterSpawn(755, this.NpcDictionary[18], 002, 012, 051, 061, 6); // Gorgon (D3)
        yield return this.CreateMonsterSpawn(756, this.NpcDictionary[18], 038, 048, 106, 116, 6); // Gorgon (D3)
        yield return this.CreateMonsterSpawn(757, this.NpcDictionary[18], 003, 013, 118, 128, 6); // Gorgon (D3)


        // Traps (numeros 1700+: os grupos acima usam 700-757 e o numero vira o GUID do spawn):
        yield return this.CreateMonsterSpawn(1701, this.NpcDictionary[101], 10, 26, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1702, this.NpcDictionary[101], 11, 26, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1703, this.NpcDictionary[101], 27, 12, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1704, this.NpcDictionary[101], 24, 5, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1705, this.NpcDictionary[101], 24, 4, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1706, this.NpcDictionary[101], 27, 11, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1707, this.NpcDictionary[101], 23, 24, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1708, this.NpcDictionary[101], 27, 21, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1709, this.NpcDictionary[101], 19, 19, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1720, this.NpcDictionary[101], 22, 24, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1721, this.NpcDictionary[101], 23, 29, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1722, this.NpcDictionary[101], 23, 28, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1723, this.NpcDictionary[101], 33, 9, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1724, this.NpcDictionary[101], 35, 9, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1725, this.NpcDictionary[101], 39, 18, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1726, this.NpcDictionary[101], 39, 17, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1727, this.NpcDictionary[101], 39, 16, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1728, this.NpcDictionary[102], 45, 224, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(1729, this.NpcDictionary[101], 48, 193, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1730, this.NpcDictionary[101], 49, 193, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1731, this.NpcDictionary[102], 66, 71, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(1732, this.NpcDictionary[102], 80, 61, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1733, this.NpcDictionary[101], 90, 164, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1734, this.NpcDictionary[101], 92, 164, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1735, this.NpcDictionary[101], 91, 164, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1736, this.NpcDictionary[100], 126, 99, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1737, this.NpcDictionary[100], 123, 99, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1738, this.NpcDictionary[100], 120, 99, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1739, this.NpcDictionary[100], 117, 99, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1740, this.NpcDictionary[100], 136, 95, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1741, this.NpcDictionary[100], 139, 95, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1742, this.NpcDictionary[101], 128, 212, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1743, this.NpcDictionary[101], 130, 213, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1744, this.NpcDictionary[101], 143, 214, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1745, this.NpcDictionary[101], 155, 230, Direction.NorthEast);
        yield return this.CreateMonsterSpawn(1746, this.NpcDictionary[100], 172, 12, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1747, this.NpcDictionary[100], 166, 12, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1748, this.NpcDictionary[102], 169, 12, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1749, this.NpcDictionary[102], 175, 12, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1750, this.NpcDictionary[100], 178, 12, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1751, this.NpcDictionary[100], 177, 103, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1752, this.NpcDictionary[100], 180, 103, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1753, this.NpcDictionary[100], 183, 103, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1754, this.NpcDictionary[100], 186, 103, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1755, this.NpcDictionary[100], 189, 103, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1756, this.NpcDictionary[100], 186, 151, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(1757, this.NpcDictionary[100], 196, 33, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1758, this.NpcDictionary[100], 193, 33, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1759, this.NpcDictionary[100], 202, 93, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1760, this.NpcDictionary[100], 205, 93, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1761, this.NpcDictionary[100], 198, 130, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1762, this.NpcDictionary[100], 202, 150, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1763, this.NpcDictionary[100], 232, 46, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(1764, this.NpcDictionary[100], 232, 40, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(1765, this.NpcDictionary[100], 232, 37, Direction.SouthEast);
        yield return this.CreateMonsterSpawn(1766, this.NpcDictionary[100], 227, 61, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1767, this.NpcDictionary[100], 229, 93, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(1768, this.NpcDictionary[100], 232, 93, Direction.SouthWest);
    }

    /// <inheritdoc/>
    protected override void CreateMonsters()
    {
        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 5;
            monster.Designation = "Hell Hound";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 4;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1200 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 38 },
                { Stats.MaximumHealth, 1400 },
                { Stats.MinimumPhysBaseDmg, 125 },
                { Stats.MaximumPhysBaseDmg, 130 },
                { Stats.DefenseBase, 55 },
                { Stats.AttackRatePvm, 190 },
                { Stats.DefenseRatePvm, 45 },
                { Stats.FireResistance, 3f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 8;
            monster.Designation = "Poison Bull";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 5;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1400 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            monster.AttackSkill = this.GameConfiguration.Skills.FirstOrDefault(s => s.Number == (short)SkillNumber.Poison);
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 46 },
                { Stats.MaximumHealth, 2500 },
                { Stats.MinimumPhysBaseDmg, 145 },
                { Stats.MaximumPhysBaseDmg, 150 },
                { Stats.DefenseBase, 75 },
                { Stats.AttackRatePvm, 230 },
                { Stats.DefenseRatePvm, 61 },
                { Stats.PoisonResistance, 6f / 255 },
                { Stats.PoisonDamageMultiplier, 0.03f },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 9;
            monster.Designation = "Thunder Lich";
            monster.MoveRange = 3;
            monster.AttackRange = 4;
            monster.ViewRange = 7;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(2200 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            monster.AttackSkill = this.GameConfiguration.Skills.FirstOrDefault(s => s.Number == (short)SkillNumber.Lightning);
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 44 },
                { Stats.MaximumHealth, 2000 },
                { Stats.MinimumPhysBaseDmg, 140 },
                { Stats.MaximumPhysBaseDmg, 145 },
                { Stats.DefenseBase, 70 },
                { Stats.AttackRatePvm, 220 },
                { Stats.DefenseRatePvm, 55 },
                { Stats.WaterResistance, 3f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 10;
            monster.Designation = "Dark Knight";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 5;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1400 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 48 },
                { Stats.MaximumHealth, 3000 },
                { Stats.MinimumPhysBaseDmg, 150 },
                { Stats.MaximumPhysBaseDmg, 155 },
                { Stats.DefenseBase, 80 },
                { Stats.AttackRatePvm, 240 },
                { Stats.DefenseRatePvm, 70 },
                { Stats.PoisonResistance, 3f / 255 },
                { Stats.IceResistance, 3f / 255 },
                { Stats.WaterResistance, 3f / 255 },
                { Stats.FireResistance, 3f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 11;
            monster.Designation = "Ghost";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 5;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1400 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 32 },
                { Stats.MaximumHealth, 1000 },
                { Stats.MinimumPhysBaseDmg, 110 },
                { Stats.MaximumPhysBaseDmg, 115 },
                { Stats.DefenseBase, 40 },
                { Stats.AttackRatePvm, 160 },
                { Stats.DefenseRatePvm, 39 },
                { Stats.PoisonResistance, 2f / 255 },
                { Stats.IceResistance, 2f / 255 },
                { Stats.WaterResistance, 2f / 255 },
                { Stats.FireResistance, 2f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 12;
            monster.Designation = "Larva";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 4;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1800 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            monster.AttackSkill = this.GameConfiguration.Skills.FirstOrDefault(s => s.Number == (short)SkillNumber.Poison);
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 25 },
                { Stats.MaximumHealth, 750 },
                { Stats.MinimumPhysBaseDmg, 90 },
                { Stats.MaximumPhysBaseDmg, 95 },
                { Stats.DefenseBase, 31 },
                { Stats.AttackRatePvm, 125 },
                { Stats.DefenseRatePvm, 31 },
                { Stats.PoisonDamageMultiplier, 0.03f },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 13;
            monster.Designation = "Hell Spider";
            monster.MoveRange = 3;
            monster.AttackRange = 4;
            monster.ViewRange = 7;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1600 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            monster.AttackSkill = this.GameConfiguration.Skills.FirstOrDefault(s => s.Number == (short)SkillNumber.PowerWave);
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 40 },
                { Stats.MaximumHealth, 1600 },
                { Stats.MinimumPhysBaseDmg, 130 },
                { Stats.MaximumPhysBaseDmg, 135 },
                { Stats.DefenseBase, 60 },
                { Stats.AttackRatePvm, 200 },
                { Stats.DefenseRatePvm, 47 },
                { Stats.PoisonResistance, 3f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 15;
            monster.Designation = "Skeleton Archer";
            monster.MoveRange = 2;
            monster.AttackRange = 5;
            monster.ViewRange = 7;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(2000 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 34 },
                { Stats.MaximumHealth, 1100 },
                { Stats.MinimumPhysBaseDmg, 115 },
                { Stats.MaximumPhysBaseDmg, 120 },
                { Stats.DefenseBase, 45 },
                { Stats.AttackRatePvm, 170 },
                { Stats.DefenseRatePvm, 41 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 16;
            monster.Designation = "Elite Skeleton";
            monster.MoveRange = 2;
            monster.AttackRange = 1;
            monster.ViewRange = 4;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1600 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 42 },
                { Stats.MaximumHealth, 1800 },
                { Stats.MinimumPhysBaseDmg, 135 },
                { Stats.MaximumPhysBaseDmg, 140 },
                { Stats.DefenseBase, 65 },
                { Stats.AttackRatePvm, 210 },
                { Stats.DefenseRatePvm, 49 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 17;
            monster.Designation = "Cyclops";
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
                { Stats.Level, 28 },
                { Stats.MaximumHealth, 850 },
                { Stats.MinimumPhysBaseDmg, 100 },
                { Stats.MaximumPhysBaseDmg, 105 },
                { Stats.DefenseBase, 35 },
                { Stats.AttackRatePvm, 140 },
                { Stats.DefenseRatePvm, 35 },
                { Stats.PoisonResistance, 2f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var monster = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(monster);
            monster.Number = 18;
            monster.Designation = "Gorgon";
            monster.MoveRange = 3;
            monster.AttackRange = 1;
            monster.ViewRange = 7;
            monster.MoveDelay = new TimeSpan(400 * TimeSpan.TicksPerMillisecond);
            monster.AttackDelay = new TimeSpan(1600 * TimeSpan.TicksPerMillisecond);
            monster.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            monster.Attribute = 2;
            monster.NumberOfMaximumItemDrops = 1;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 55 },
                { Stats.MaximumHealth, 6000 },
                { Stats.MinimumPhysBaseDmg, 165 },
                { Stats.MaximumPhysBaseDmg, 175 },
                { Stats.DefenseBase, 100 },
                { Stats.AttackRatePvm, 275 },
                { Stats.DefenseRatePvm, 82 },
                { Stats.PoisonResistance, 6f / 255 },
                { Stats.IceResistance, 6f / 255 },
                { Stats.WaterResistance, 6f / 255 },
                { Stats.FireResistance, 6f / 255 },
            };

            monster.AddAttributes(attributes, this.Context, this.GameConfiguration);
            monster.SetGuid(monster.Number);
        }

        {
            var trap = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(trap);
            trap.Number = 100;
            trap.Designation = "Lance Trap";
            trap.MoveRange = 0;
            trap.AttackRange = 4;
            trap.ViewRange = 4;
            trap.ObjectKind = NpcObjectKind.Trap;
            trap.IntelligenceTypeName = typeof(AttackSingleWhenPressedTrapIntelligence).FullName;
            trap.AttackDelay = new TimeSpan(1000 * TimeSpan.TicksPerMillisecond);
            trap.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            trap.Attribute = 1;
            trap.NumberOfMaximumItemDrops = 0;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 80 },
                { Stats.MaximumHealth, 1000 },
                { Stats.MinimumPhysBaseDmg, 100 },
                { Stats.MaximumPhysBaseDmg, 110 },
                { Stats.AttackRatePvm, 400 },
                { Stats.DefenseRatePvm, 500 },
            };

            trap.AddAttributes(attributes, this.Context, this.GameConfiguration);
        }

        {
            var trap = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(trap);
            trap.Number = 101;
            trap.Designation = "Iron Stick Trap";
            trap.MoveRange = 0;
            trap.AttackRange = 0;
            trap.ObjectKind = NpcObjectKind.Trap;
            trap.IntelligenceTypeName = typeof(AttackSingleWhenPressedTrapIntelligence).FullName;
            trap.ViewRange = 1;
            trap.AttackDelay = new TimeSpan(1000 * TimeSpan.TicksPerMillisecond);
            trap.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            trap.Attribute = 1;
            trap.NumberOfMaximumItemDrops = 0;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 80 },
                { Stats.MaximumHealth, 1000 },
                { Stats.MinimumPhysBaseDmg, 110 },
                { Stats.MaximumPhysBaseDmg, 130 },
                { Stats.AttackRatePvm, 400 },
                { Stats.DefenseRatePvm, 500 },
            };

            trap.AddAttributes(attributes, this.Context, this.GameConfiguration);
        }

        {
            var trap = this.Context.CreateNew<MonsterDefinition>();
            this.GameConfiguration.Monsters.Add(trap);
            trap.Number = 102;
            trap.Designation = "Fire Trap";
            trap.MoveRange = 0;
            trap.AttackRange = 2;
            trap.ObjectKind = NpcObjectKind.Trap;
            trap.IntelligenceTypeName = typeof(AttackAreaTargetInDirectionTrapIntelligence).FullName;
            trap.ViewRange = 1;
            trap.AttackDelay = new TimeSpan(1000 * TimeSpan.TicksPerMillisecond);
            trap.RespawnDelay = new TimeSpan(5 * TimeSpan.TicksPerSecond);
            trap.Attribute = 1;
            trap.NumberOfMaximumItemDrops = 0;
            var attributes = new Dictionary<AttributeDefinition, float>
            {
                { Stats.Level, 80 },
                { Stats.MaximumHealth, 1000 },
                { Stats.MinimumPhysBaseDmg, 130 },
                { Stats.MaximumPhysBaseDmg, 150 },
                { Stats.AttackRatePvm, 400 },
                { Stats.DefenseRatePvm, 500 },
            };

            trap.AddAttributes(attributes, this.Context, this.GameConfiguration);
        }
    }
}