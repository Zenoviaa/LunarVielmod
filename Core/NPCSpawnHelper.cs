using Stellamod.Content.Areas.Fable;
using Stellamod.Content.Areas.PunkerTown;
using Stellamod.Content.Areas.SpringHills;
using Stellamod.Content.Areas.Terror;
using Stellamod.Content.Areas.Tundra.Abyss;
using Stellamod.Content.Areas.Tundra.Abyss.EnemiesAB;
using Stellamod.Content.Areas.Underground;
using Stellamod.Content.Areas.WaterSide;
using Stellamod.Content.Areas.WondrousDarkspace;
using Stellamod.Core.BossTracking;
using Stellamod.WorldG;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core;

public enum SpawnStyle : byte
{
    None,
    PreferLand,
    OnlyInWater
}
/// <summary>
/// Classifies all of our NPCs, keep track of where they spawn and weights
/// </summary>
public class SpawnSets : ModSystem
{
    public override void SetupContent()
    {

        base.SetupContent();

    }

    public override void ResizeArrays()
    {
        base.ResizeArrays();
        ModifiedWeights = NPCID.Sets.Factory.CreateFloatSet(1f);
        NPCSpawnStyle = NPCID.Sets.Factory.CreateCustomSet<SpawnStyle>(SpawnStyle.None);
        SpringEnemy = new List<int>();
        HarmonicEnemy = new List<int>();
        MarshEnemy = new List<int>();
        AegislavSurfaceEnemy = new List<int>();
        HeatedDepthsEnemy = new List<int>();
        FableEnemy = new List<int>();
        AbyssEnemy = new List<int>();
        AbyssWaterEnemy = new List<int>();
        AbyssCritter = new List<int>();
        AbyssTempleEnemy = new List<int>();
        UndergroundEnemy = new();
        VilePipesEnemy = new();
        StarrTempleEnemy = new();
        HiveKingdomEnemy = new();
        DarkspaceEnemy = new();
        SpringFish = new();
    }
    public static List<int> DarkspaceEnemy;
    public static List<int> VilePipesEnemy;
    public static List<int> UndergroundEnemy;
    public static List<int> SpringEnemy;
    public static List<int> SpringFish;
    public static List<int> HarmonicEnemy;
    public static List<int> MarshEnemy;
    public static List<int> AegislavSurfaceEnemy;
    public static List<int> HeatedDepthsEnemy;
    public static List<int> FableEnemy;
    public static List<int> AbyssEnemy;
    public static List<int> AbyssCritter;
    public static List<int> AbyssWaterEnemy;
    public static List<int> AbyssTempleEnemy;
    public static List<int> StarrTempleEnemy;
    public static List<int> HiveKingdomEnemy;
    public static float[] ModifiedWeights;
    public static SpawnStyle[] NPCSpawnStyle;

}

public static class NPCSpawnExtensions
{
    extension(NPC npc)
    {

        public SpawnStyle StaticDefaults_SpawnStyle
        {
            get => NPCID.Sets.SpawnStyle[npc.type];
            set => NPCID.Sets.SpawnStyle[npc.type] = value;
        }
    }
    extension(NPCID.Sets)
    {
        public static SpawnStyle[] SpawnStyle => SpawnSets.NPCSpawnStyle;
    }

    public static void PreferLand(this ModNPC npc)
    {
        NPCID.Sets.SpawnStyle[npc.Type] = SpawnStyle.PreferLand;
    }
    public static void AddToUnderground(this ModNPC npc)
    {
        SpawnSets.UndergroundEnemy.Add(npc.Type);
    }

    public static void AddToVilePipes(this ModNPC npc)
    {
        SpawnSets.VilePipesEnemy.Add(npc.Type);
    }

    public static void AddToStarrTemple(this ModNPC npc)
    {
        SpawnSets.StarrTempleEnemy.Add(npc.Type);
    }
    //Wrapper functions for this functionality just incase we want to change how this works
    public static void AddToSpringHills(this ModNPC npc)
    {
        SpawnSets.SpringEnemy.Add(npc.Type);
    }
    public static void AddToSpringCavesFish(this ModNPC npc)
    {
        SpawnSets.SpringFish.Add(npc.Type);
    }
    public static void AddToDarkspace(this ModNPC npc)
    {
        SpawnSets.DarkspaceEnemy.Add(npc.Type);
    }
    public static void AddToHiveKingdom(this ModNPC npc)
    {
        SpawnSets.HiveKingdomEnemy.Add(npc.Type);
    }

    public static void AddToMarsh(this ModNPC npc)
    {
        SpawnSets.MarshEnemy.Add(npc.Type);
    }

    public static void AddToHarmonicCoralways(this ModNPC npc)
    {
        SpawnSets.HarmonicEnemy.Add(npc.Type);
    }

    public static void AddToHeatedDepths(this ModNPC npc)
    {
        SpawnSets.HeatedDepthsEnemy.Add(npc.Type);
    }

    public static void AddToFable(this ModNPC npc)
    {
        SpawnSets.FableEnemy.Add(npc.Type);
    }
    public static void AddToAbyss(this ModNPC npc)
    {
        SpawnSets.AbyssEnemy.Add(npc.Type);
    }
    public static void AddToAbyssCritter(this ModNPC npc)
    {
        SpawnSets.AbyssCritter.Add(npc.Type);
    }
    public static void AddToDarkspaceCritter(this ModNPC npc)
    {
        SpawnSets.DarkspaceEnemy.Add(npc.Type);
    }
    public static void AddToAbyssTemple(this ModNPC npc)
    {
        SpawnSets.AbyssTempleEnemy.Add(npc.Type);
    }


    public static void ModifySpawnWeight(this ModNPC npc, float multiplier)
    {
        SpawnSets.ModifiedWeights[npc.Type] = multiplier;
    }
}

public class NPCSpawnHelper : GlobalNPC
{
    bool AllowSpawnHere(int enemyType, NPCSpawnInfo spawnInfo)
    {
        switch (NPCID.Sets.SpawnStyle[enemyType])
        {
            case SpawnStyle.PreferLand:
                if (spawnInfo.Water)
                    return false;

                break;

            case SpawnStyle.OnlyInWater:
                if (!spawnInfo.Water)
                    return false;

                break;
        }
        return true;
    }
    private void AddEnemiesFromSpawnSet(List<int> set, IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
    {
        for (int i = 0; i < set.Count; i++)
        {
            int enemyType = set[i];
            if (!AllowSpawnHere(enemyType, spawnInfo))
                continue;

            float totalWeight = 3f;
            float weight = totalWeight / set.Count;

            //If we want to make an enemy rarer we'd do it here
            weight *= SpawnSets.ModifiedWeights[enemyType];
            pool.TryAdd(enemyType, weight);
        }
    }
    private void AddEnemiesFromSpawnSet(List<int> set, IDictionary<int, float> pool, NPCSpawnInfo spawnInfo, int[] tileTypesToIgnore)
    {
        for (int i = 0; i < tileTypesToIgnore.Length; i++)
        {
            int tileType = tileTypesToIgnore[i];
            if (spawnInfo.SpawnTileType == tileType)
                return;
        }

        for (int i = 0; i < set.Count; i++)
        {
            int enemyType = set[i];
            if (spawnInfo.Water && NPCID.Sets.SpawnStyle[enemyType] == SpawnStyle.PreferLand)
                continue;

            float totalWeight = 1f;
            float weight = totalWeight / set.Count;

            //If we want to make an enemy rarer we'd do it here
            weight *= SpawnSets.ModifiedWeights[enemyType];
            pool.TryAdd(enemyType, weight);
        }
    }


    private void AddEnemiesFromSpawnSet(List<int> set, IDictionary<int, float> pool, NPCSpawnInfo spawnInfo, Rectangle ignoreTileRectangle)
    {
        if (ignoreTileRectangle.Contains(new Point(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY)))
            return;

        for (int i = 0; i < set.Count; i++)
        {
            int enemyType = set[i];
            if (!AllowSpawnHere(enemyType, spawnInfo))
                continue;


            float totalWeight = 1f;
            float weight = totalWeight / set.Count;

            //If we want to make an enemy rarer we'd do it here
            weight *= SpawnSets.ModifiedWeights[enemyType];
            pool.TryAdd(enemyType, weight);
        }
    }
    public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
    {
        base.EditSpawnRate(player, ref spawnRate, ref maxSpawns);
        if (player.InModBiome<AbyssBiome>())
        {
            float sp = spawnRate;
            sp *= 0.6f;
            //     spawnRate = (int)sp;


            float ms = maxSpawns;
            ms *= 1.4f;
            //maxSpawns = (int)ms;
        }
        if (player.InModBiome<WonderousDarkspaceBiome>())
        {
            float sp = spawnRate;
            sp *= 0.6f;
            //     spawnRate = (int)sp;


            float ms = maxSpawns;
            ms *= 1.4f;
            //maxSpawns = (int)ms;
        }
    }

    public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
    {
        base.EditSpawnPool(pool, spawnInfo);
        if (spawnInfo.Player.ZoneNormalUnderground)
        {
            pool[0] = 0.01f;
        }
        if (spawnInfo.Player.ZoneNormalUnderground)
        {
            pool.TryAdd(NPCID.Butterfly, 0.1f);
            pool.TryAdd(NPCID.Bird, 0.1f);
            AddEnemiesFromSpawnSet(SpawnSets.SpringFish, pool, spawnInfo);
        }
     
        if (spawnInfo.Player.ZoneForest || spawnInfo.Player.ZonePurity || spawnInfo.Player.InModBiome<SpringHillsBiome>())
        {
    
            AddEnemiesFromSpawnSet(SpawnSets.SpringEnemy, pool, spawnInfo);
        }

        if (spawnInfo.Player.InModBiome<BiomeMarsh>())
        {
            AddEnemiesFromSpawnSet(SpawnSets.MarshEnemy, pool, spawnInfo);
        }
        if (spawnInfo.Player.InModBiome<HarmonicCoralwaysBiome>())
        {
            pool.Clear();
            AddEnemiesFromSpawnSet(SpawnSets.HarmonicEnemy, pool, spawnInfo);
            pool.TryAdd(NPCID.Piranha, 0.1f);
            pool.TryAdd(NPCID.Shark, 0.1f);
            pool.TryAdd(NPCID.BlueJellyfish, 0.1f);
            pool.TryAdd(NPCID.PinkJellyfish, 0.1f);
            pool.TryAdd(NPCID.Squid, 0.1f);
            pool.TryAdd(NPCID.Crab, 0.1f);
        }
        if (spawnInfo.Player.InModBiome<AegislavBiome>())
        {
            pool.Clear();
            AddEnemiesFromSpawnSet(SpawnSets.AegislavSurfaceEnemy, pool, spawnInfo);
            pool.TryAdd(NPCID.BloodCrawler, 0.1f);
            pool.TryAdd(NPCID.FaceMonster, 0.1f);
            pool.TryAdd(NPCID.Crimera, 0.1f);
        }
        if (spawnInfo.Player.InModBiome<HeatedDepthsBiome>())
        {
            AddEnemiesFromSpawnSet(SpawnSets.HeatedDepthsEnemy, pool, spawnInfo);
        }
        if (spawnInfo.Player.InModBiome<FableBiome>())
        {
            AddEnemiesFromSpawnSet(SpawnSets.FableEnemy, pool, spawnInfo);
        }
        if (spawnInfo.Player.InModBiome<AbyssBiome>())
        {
            pool.Clear();

            if (!BellFlowerSystem.Whispering)
                AddEnemiesFromSpawnSet(SpawnSets.AbyssEnemy, pool, spawnInfo, SavedGenerationParameters.AbyssTempleRectangle);
            AddEnemiesFromSpawnSet(SpawnSets.AbyssCritter, pool, spawnInfo, SavedGenerationParameters.AbyssTempleRectangle);
        }
        if (spawnInfo.Player.InModBiome<AurelusBiome>())
        {
            pool.Clear();
            if (SavedGenerationParameters.AbyssTempleRectangle.Contains(new Point(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY)))
            {
                AddEnemiesFromSpawnSet(SpawnSets.AbyssTempleEnemy, pool, spawnInfo);

            }

        }
        if (spawnInfo.Player.InModBiome<WonderousDarkspaceBiome>())
        {
            AddEnemiesFromSpawnSet(SpawnSets.DarkspaceEnemy, pool, spawnInfo);
        }

        //No enemies can spawn on this tile
        if (TileID.Sets.CantSpawnEnemies[spawnInfo.SpawnTileType])
            pool.Clear();
        if(!DownedBossTracker.IsDowned(DownedBossFlag.StoneGolem))
            pool.Clear();
    }
}
