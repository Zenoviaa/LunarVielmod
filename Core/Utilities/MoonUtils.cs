using Stellamod.Core;
using Stellamod.Core.MeteorHammerSystem;
using Stellamod.Core.Astar;
using Stellamod.Core.SwingSystem;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Utilities;
using Terraria.WorldBuilding;
using Stellamod.WorldG;


namespace Stellamod.Core.Utilities;

public struct SteinUppercutParameters
{
    public Vector2 start;
    public Vector2 end;
    public Vector2 direction;
    public float ratio;
    public float swingRadians;
    public float rotation;
    public float ySize;
}

public struct Targeter
{
    public Vector2 targetOldPos;
    public int targetNpc;
    public NPC Target
    {
        get
        {
            if (targetNpc == -1)
                return Main.npc[0];
            return Main.npc[targetNpc];
        }
    }
    public bool HasValidTarget => targetNpc != -1 && Target.active;
    public void NetSend(BinaryWriter writer)
    {
        writer.Write(targetNpc);
    }
    public void NetReceive(BinaryReader reader)
    {
        targetNpc = reader.ReadInt32();
    }
}


public static class Rnd
{
    static Random _random => MoonUtils.Rand;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool NextBool(int denom) => _random.NextBool(denom);


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float NextFloat()
    {
        return _random.NextSingle();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float NextFloat(float min, float max)
    {
        return (_random.NextSingle() * (max - min)) + min;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Next(int max)
    {
        return _random.Next(0, max);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Next(int min, int max)
    {
        return _random.Next(min, max);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 NextVector2CircularEdge(float halfWidth, float halfHeight)
    {
        var rot = _random.NextSingle() * MathHelper.TwoPi;
        return rot.ToRotationVector2() * new Vector2(halfWidth, halfHeight);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 NextVector2Circular(float halfWidth, float halfHeight)
    {
        var rot = _random.NextSingle() * MathHelper.TwoPi;
        return rot.ToRotationVector2() * new Vector2(halfWidth * _random.NextSingle(), halfHeight * _random.NextSingle());
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 NextVector2Circular(float radius)
    {
        var rot = _random.NextSingle() * MathHelper.TwoPi;
        return rot.ToRotationVector2() * radius * _random.NextSingle();
    }
}

public readonly record struct WeightedTile(Point TIle, Vector2 World, float Weight)
{

}

/// <summary>
///  A collection of common functions for implementing projectiles and npcs
/// </summary>
public static class MoonUtils
{
    const float SUMMON_SEARCH_DISTANCE = 512;
    const float REPATH_DISTANCE = 32 * 32;

    public static readonly Random Rand = new Random(1337);
    extension(Vector2)
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TileToWorldOffscreenFix(int x, int y)
        {
            return (new Vector2(x, y) + VeilGen.TileAdj) * 16;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TileToWorldCenter(int x, int y)
        {
            return new Vector2(x * 16 + 8, y * 16 + 8);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TileToWorldTopLeft(int x, int y)
        {
            return new Vector2(x * 16 , y * 16 );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TileToWorldCenter(float x, float y)
        {
            return new Vector2(x * 16 + 8, y * 16 + 8);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 TileToWorldTopLeft(float x, float y)
        {
            return new Vector2(x * 16, y * 16);
        }
    }

    extension(Random rand)
    {
        public Point NextPointInRectangle(Rectangle rectangle)
        {
            return new Point(rand.Next(rectangle.Left, rectangle.Right), rand.Next(rectangle.Top, rectangle.Bottom));
        }

        public Vector2 NextVector2CircularEdge(float halfWidth, float halfHeight)
        {
            var rot = rand.NextSingle() * MathHelper.TwoPi;
            return rot.ToRotationVector2() * new Vector2(halfWidth, halfHeight);
        }

        public bool NextBool(int consequent)
        {
            return rand.Next(consequent) == 0;
        }
        public float NextFloat(float max)
        {
            float r = rand.NextSingle();
            return (r * max);
        }

        public float NextFloat(float min, float max)
        {
            float r = rand.NextSingle();
            return (r * (max - min) + min);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 GetSpawnVelocity(float inteprolant, Vector2[] swingTrailCache)
    {
        int index = (int)(inteprolant * swingTrailCache.Length) % swingTrailCache.Length;
        index = (int)(inteprolant * swingTrailCache.Length) % swingTrailCache.Length;
        int nextIndex = index + 4;
        nextIndex %= swingTrailCache.Length;

        Vector2 spawnPos = swingTrailCache[index];
        Vector2 spawnPos2 = swingTrailCache[nextIndex];
        Vector2 spawnVelocity = spawnPos2 - spawnPos;
        spawnVelocity = spawnVelocity.SafeNormalize(Vector2.Zero);

        return spawnVelocity;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 GetDownVector(Vector2 position, float maxDistance)
    {
        Vector2 down = Vector2.Zero;
        foreach (var direction in Vector2.OctagonalOffsets)
        {
            var dist = maxDistance;
            var hitPoint = CollisionHelper.SolidTileRayCast(position, direction, dist);
            var dq = Vector2.DistanceSquared(position, hitPoint);
            down += direction * MathHelper.Lerp(1f, 0f, dq / (dist * dist));
        }
        down /= 8F;
        return down;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 GetDownVectorCardinal(Vector2 position, float maxDistance)
    {
        Vector2 down = Vector2.Zero;
        foreach (var direction in Vector2.CardinalOffsets)
        {
            var dist = maxDistance;
            var hitPoint = CollisionHelper.SolidTileRayCast(position, direction, dist);
            var dq = Vector2.DistanceSquared(position, hitPoint);
            down += direction * MathHelper.Lerp(1f, 0f, dq / (dist * dist));
        }
        down /= 4F;
        return down;
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool QuickSolid(int x, int y)
    {
        return Main.tile[x,y].HasTile && Main.tileSolid[Main.tile[x, y].TileType];
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool QuickSolidNoSlope(int x, int y)
    {
        var t = Main.tile[x, y];
        return t.HasTile && Main.tileSolid[t.TileType] && t.Slope == Terraria.ID.SlopeType.Solid;
    }
    public static WeightedTile NextAirTile(List<WeightedTile> tiles, FastRandom random)
    {
        //default value
        if (tiles.Count <= 0)
        {
            return new(new Point(1, 1), new Vector2(1, 1), 1);
        }

        var totalWeight = 0;
        foreach (var tile in tiles)
        {
            totalWeight += (int)tile.Weight;
        }
        var currentWeight = 0;
        var rand = random.Next(0, totalWeight);
        for (var i = 0; i < tiles.Count; i++)
        {
            var tile = tiles[i];
            currentWeight += (int)tile.Weight;
            if (rand < currentWeight)
            {
                return tile;
            }

        }
        return tiles[0];
    }
    public static WeightedTile NextAirTile(List<WeightedTile> tiles)
    {
        //default value
        if(tiles.Count <= 0)
        {
            return new(new Point(1, 1), new Vector2(1, 1), 1);
        }

        var totalWeight = 0;
        foreach(var tile in tiles)
        {
            totalWeight += (int)tile.Weight;
        }
        var currentWeight = 0;
        var rand = MoonUtils.Rand.Next(0, totalWeight);
        for(var i = 0; i < tiles.Count; i++)
        {
            var tile =  tiles[i];
            currentWeight += (int)tile.Weight;
            if (rand < currentWeight)
            {
                return tile;
            }
      
        }
        return tiles[0];
    }
    public static List<WeightedTile> GetAirTilesAroundTouchingAir(Point centerTile, Vector2 currentVelocity)
    {
        var centerWorld = centerTile.ToWorldCoordinates();
        currentVelocity = currentVelocity.SafeNormalize(Vector2.Zero);
        List<WeightedTile> tiles = new();
        for(var i = -1; i <= 1; i++)
        {
            for(var j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0)
                    continue;
                var offset = new Point(i, j);
                var tilePoint = centerTile + offset;
                if (tilePoint.X <= 1 || tilePoint.X >= Main.maxTilesX - 1 || tilePoint.Y <= 1 || tilePoint.Y >= Main.maxTilesY - 1)
                    continue;

                var tile = Main.tile[tilePoint];
                if (MoonUtils.QuickSolid(tilePoint.X, tilePoint.Y))
                    continue;

                bool IsTouchingGround(Point c)
                {
                    for (var x = -1; x <= 1; x++)
                    {
                        for (var y = -1; y <= 1; y++)
                        {
                            if (x == 0 && y == 0)
                                continue;
                            var adjTilePoint = c + new Point(x, y);
                            if (MoonUtils.QuickSolid(adjTilePoint.X, adjTilePoint.Y))
                                return true;
                        }
                    }
                    return false;
                }
         
                if ( IsTouchingGround(tilePoint))
                {
                    var otherTileWorld = tilePoint.ToWorldCoordinates();
                    var diff = (otherTileWorld - centerWorld).SafeNormalize(Vector2.Zero);
                    var weight = Vector2.Dot(diff, currentVelocity);
                    weight = MathHelper.Clamp(weight, 0.01f, 1f) * 100000;
                    tiles.Add(new(tilePoint, otherTileWorld, weight));
                }
            }
        }
        return tiles;
    }
    public static (float angle1, float angle2) SolveTwoLimbIK(Vector2 position, float arm1, float arm2, bool elbowUp)
    {
        float x = position.X;
        float y = position.Y;
        float r2 = x * x + y * y;
        float c2 = (r2 - arm1 * arm1 - arm2 * arm2) / (2.0f * arm1 * arm2);
        float s2 = MathF.Sqrt(1.0f - c2 * c2);
        var theta2 = elbowUp ? MathF.Atan2(s2, c2) : MathF.Atan2(-s2, c2);
        var theta1 = MathF.Atan2(y, x) - MathF.Atan2(arm2 * MathF.Sin(theta2), arm1 + arm2 * MathF.Cos(theta2));
        return (theta1, theta2);
    }

       
    public static float ProximityTo(float point, float pointImGettingCloseTo, float size)
    {
        //get the distance bbetween the two points
        float t = MathF.Abs(point - pointImGettingCloseTo);

        //Divide by what we're checking against
        float lerp = t / size;

        //invert it cause we wan
        return 1f - MathHelper.Clamp(lerp, 0f, 1f);
    }

    /// <summary>
    /// Creates a randomized set of points from a start to end point, meant to similate like a lightning bolt in a mesh
    /// </summary>
    /// <param name="points"></param>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="steps"></param>
    /// <param name="degreesOfRotation"></param>
    public static void CreateLightningBoltBranch(
        ref Vector2[] points, 
        in Vector2 start, 
        in Vector2 end, 
        in float steps, 
        in float degreesOfRotation,
        UnifiedRandom rand)
    {
        Vector2 pos = start;
        Vector2 direction = (end - start).SafeNormalize(Vector2.Zero);
        Vector2 initialDirection = direction;
    
        var minStepSize = Vector2.Distance(start, end) / steps;
        var maxStepSize = minStepSize * 2;
        var halfDegrees = degreesOfRotation * 0.5F;
        for (var i = 0; i < steps; i++)
        {
            var stepSize = minStepSize;
            var rot = rand.NextFloat(-halfDegrees, halfDegrees);
            direction = initialDirection.RotatedBy(rot);
            points[i] = pos;
            pos += direction * stepSize;
        }
        points[0] = start;
        points[points.Length - 2] = end;
        points[points.Length - 1] = end;
    }

    public static Vector2 MeteorHammer_SimulateChainn( Chain chain, Player owner)
    {
        Vector2 root = owner.Center;
        Vector2 effector = chain.points[chain.points.Length - 1];
        chain.pinned[0] = true;
        chain.points[0] = root;

        int subdivisions = 16;
        for (int j = 0; j < subdivisions; j++)
        {
            for (int i = 1; i < chain.points.Length; i++)
            {
                Vector2 gravity = Vector2.UnitY * 0.5f;
                Point point = chain.points[i].ToTileCoordinates();
                Tile tile = Main.tile[point];
                if (Main.tileSolid[tile.TileType] && tile.HasTile)
                {
                    chain.points[i] -= gravity;
                }
                else
                {
                    chain.points[i] += gravity;
                }
            }
            chain.ResolveRootToBack();
        }

        return effector;
    }
    public static Vector2 MeteorHammer_SimulateChainnLockToBall(Chain chain, Player owner)
    {
        Vector2 root = owner.Center;
        Vector2 effector = chain.points[chain.points.Length - 1];
        chain.pinned[0] = true;
        chain.points[0] = root;


        int subdivisions = 16;
        for (int j = 0; j < subdivisions; j++)
        {
            for (int i = 1; i < chain.points.Length; i++)
            {
                Vector2 gravity = Vector2.UnitY * 0.5f;
                Point point = chain.points[i].ToTileCoordinates();
                Tile tile = Main.tile[point];
                if (Main.tileSolid[tile.TileType] && tile.HasTile)
                {
                    chain.points[i] -= gravity;
                }
                else
                {
                    chain.points[i] += gravity;
                }
            }
            chain.ResolveRootToBack();
        }

        return effector;
    }
    public static Vector2 MeteorHammer_SimulateChain(ref Chain chain, Player owner)
    {
        Vector2 root = owner.Center;
        Vector2 effector = chain.points[chain.points.Length - 1];
        chain.pinned[0] = true;
        chain.points[0] = root;

        int subdivisions = 16;
        for (int j = 0; j < subdivisions; j++)
        {
            for (int i = 1; i < chain.points.Length; i++)
            {
                Vector2 gravity = Vector2.UnitY * 0.5f;
                Point point = chain.points[i].ToTileCoordinates();
                Tile tile = Main.tile[point];
                if (Main.tileSolid[tile.TileType] && tile.HasTile)
                {
                    chain.points[i] -= gravity;
                }
                else
                {
                    chain.points[i] += gravity;
                }
            }
            chain.ResolveRootToBack();
        }

        return effector;
    }

    public static void MeteorHammer_ChainDragging(Projectile projectile, Chain chain)
    {
        Vector2 effector = MeteorHammer_SimulateChain(ref chain, projectile.PlayerOwner);
        Vector2 targetVelocity = effector - projectile.Center;
        projectile.velocity = projectile.velocity.MoveTowards(targetVelocity, 1);
        projectile.rotation += projectile.velocity.X * 0.02f;
    }
    public static void MeteorHammer_KillIfNotHoldingBall(Projectile projectile)
    {
        var owner = projectile.PlayerOwner;
        if (owner.HeldItem.type != projectile.HammerHeldItemType)
        {

        }
        else
            projectile.timeLeft = 120;
    }

    public static bool MeteorHammer_TipperDamageMechanic(Projectile Projectile, NPC target, ref NPC.HitModifiers modifiers, float damageMultiplier)
    {
        if (Vector2.Distance(Projectile.Center, target.Center) <= 64)
        {
            //Double damage modifier
            modifiers.FinalDamage *= damageMultiplier;
            return true;
        }
        else
        {
            //Weak ahh hit
            modifiers.FinalDamage *= 0.5f;
            return false;
        }
    }

    public static void MeteorHammer_PrepareSwing(Projectile projectile, float maxXSwingRadius, ref float xRadius)
    {
        xRadius = MathHelper.Min(Vector2.Distance(Main.MouseWorld, Main.player[projectile.owner].Center), maxXSwingRadius);
        if (projectile.owner == Main.myPlayer)
        {
            projectile.velocity = (Main.MouseWorld - Main.player[projectile.owner].Center).SafeNormalize(Vector2.Zero);
            projectile.netUpdate = true;
        }
        projectile.ResetLocalNPCHitImmunity();
    }

    /// <summary>
    /// Drags the meteor hammer along the ground behind you
    /// </summary>
    /// <param name="projectile"></param>
    /// <param name="owner"></param>
    /// <param name="dragDistance"></param>
    public static void MeteorHammer_Drag(Projectile projectile, Player owner, float dragDistance)
    {
        Vector2 posToCheckFrom = projectile.Center;
        projectile.tileCollide = Collision.CanHitLine(posToCheckFrom, 1, 1, owner.position, 1, 1);
        float distanceToOwner = Vector2.Distance(projectile.Center, owner.Center);
        if (distanceToOwner > dragDistance)
        {
            //Get yanked to the player
            Vector2 targetWorld = owner.Center;
            Vector2 diffToPosition = targetWorld - projectile.Center;
            projectile.velocity = Vector2.Lerp(projectile.velocity, diffToPosition, 0.002f);

            //This should create very smooth movement of the tome
            float targetRotation = diffToPosition.ToRotation();
            float velocityRotationOffset = projectile.velocity.Length() * 0.004f;
            projectile.rotation += velocityRotationOffset;
        }
        else
        {
            //Slow down when you're close enough
            projectile.velocity.X *= 0.99f;
            projectile.velocity.Y += 2.5f;
        }
  
        projectile.rotation += projectile.velocity.X * 0.02f;
    }
    public static void OrientHandForLikeMeteorHammer(Projectile projectile, Player owner)
    {
        float rotation = (projectile.Center - owner.Center).ToRotation();
        projectile.direction = projectile.velocity.X > 0 ? 1 : -1;
        owner.ChangeDir(projectile.direction);
        projectile.spriteDirection = owner.direction;

        owner.itemRotation = rotation * owner.direction;
        owner.itemTime = 2;
        owner.itemAnimation = 2;
        // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
        owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rotation - MathHelper.ToRadians(135));// set arm position (90 degree offset since arm starts lowered)
    }

    /// <summary>
    /// Orients the hand for a projectile that is being held like a sword.
    /// </summary>
    /// <param name="projectile"></param>
    /// <param name="owner"></param>
    public static void OrientHandForLikeSword(Projectile projectile, Player owner)
    {
        float rotation = projectile.rotation;
        projectile.direction = projectile.velocity.X > 0 ? 1 : -1;
        owner.ChangeDir(projectile.direction);
        projectile.spriteDirection = owner.direction;

        owner.itemRotation = rotation * owner.direction;
        owner.itemTime = 2;
        owner.itemAnimation = 2;
        // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
        owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, projectile.rotation - MathHelper.ToRadians(135));// set arm position (90 degree offset since arm starts lowered)
    }

    public static Player TargetPlayerBySight(Vector2 currentPosition, Vector2 sightDirection, float sightRadians)
    {
        var radiansPct = MathF.Abs(sightRadians) / MathHelper.TwoPi;
        var currentDP = -5F;
        Player result = null;
        foreach(var player in Main.ActivePlayers)
        {
            if (player.immune)
                continue;

            var directionToPlayer = (player.Center - currentPosition).SafeNormalize(Vector2.Zero);
            var dp = Vector2.Dot(sightDirection, directionToPlayer);
            if(dp > currentDP)
            {
                result = player;
                currentDP = dp;
            }
        }

        if (result == null)
            return null;
        var directionToClosestPlayerInSight = (result.Center - currentPosition).SafeNormalize(Vector2.Zero);
        var closestDP = Vector2.Dot(sightDirection, directionToClosestPlayerInSight);
        if(closestDP > (1f - radiansPct))
        {
            return result;
        }
        return null;
    }
    /// <summary>
    /// Returns whether a target is in sight
    /// </summary>
    /// <param name="sightDirection">The direction you're currently facing</param>
    /// <param name="targetDirection">The direction you wish to be facing</param>
    /// <param name="sightRadians">How many radians you're able to see</param>
    /// <returns></returns>
    public static bool IsInSight(Vector2 sightDirection, Vector2 targetDirection, float sightRadians)
    {
        var dp = Vector2.Dot(sightDirection, targetDirection);
        var radiansPct = MathF.Abs(sightRadians) / MathHelper.TwoPi;
        return dp < radiansPct;
    }


    public static Vector2 RayCast(Vector2 startPosition, Vector2 velocity, float maxBeamLength, int numSamplePoints = 3)
    {
        // By default, the hitscan interpolation starts at the Projectile's center.
        // If the host Prism is fully charged, the interpolation starts at the Prism's center instead.
        Vector2 samplingPoint = startPosition;

        // Perform a laser scan to calculate the correct length of the beam.
        // Alternatively, if you want the beam to ignore tiles, just set it to be the max beam length with the following line.
        // return MaxBeamLength;
        float[] laserScanResults = new float[numSamplePoints];


        Vector2 direction = velocity.SafeNormalize(Vector2.Zero);
        Collision.LaserScan(samplingPoint, direction, 0 * 1f, maxBeamLength, laserScanResults);
        float averageLengthSample = 0f;
        for (int i = 0; i < laserScanResults.Length; ++i)
        {
            averageLengthSample += laserScanResults[i];
        }
        averageLengthSample /= numSamplePoints;
        return startPosition + direction * averageLengthSample;
    }

    #region PathfindingAI

    /// <summary>
    /// Lerps velocity to the target point
    /// </summary>
    /// <param name="center"></param>
    /// <param name="velocity"></param>
    /// <param name="target"></param>
    public static void AI_FloatAbove( Vector2 center, ref Vector2 velocity, Vector2 target)
    {
        var targetVelocity = (target - center) * 0.05f;
        velocity = Vector2.Lerp(velocity, targetVelocity, 0.1f);
    }


    /// <summary>
    /// Searches for a new target based on what is close to the origin position and what can be seen from the current position
    /// </summary>
    /// <param name="centerSearchPos"></param>
    /// <param name="myPosition"></param>
    /// <param name="targetNpc"></param>
    public static void SearchForNewTargetByLineOfSight(Vector2 centerSearchPos, Vector2 myPosition, ref int targetNpc)
    {
        targetNpc = -1;
        var closestEnemy = MoonUtils.TargetClosestEnemy(centerSearchPos, SUMMON_SEARCH_DISTANCE);
        if (closestEnemy == null)
            return;
        if (!Collision.CanHitLine(myPosition, 1, 1, closestEnemy.position, 1, 1))
            return;

        targetNpc = closestEnemy.whoAmI;
    }

    /// <summary>
    /// Searches for a new target purely based on what's around the origin point
    /// </summary>
    /// <param name="centerSearchPos"></param>
    /// <param name="targetNpc"></param>
    public static void SearchForNewTargetByDistance(Vector2 centerSearchPos, ref int targetNpc)
    {
        targetNpc = -1;
        var closestEnemy = MoonUtils.TargetClosestEnemy(centerSearchPos, SUMMON_SEARCH_DISTANCE);
        if (closestEnemy == null)
            return;

        targetNpc = closestEnemy.whoAmI;
    }
    public static void SearchForNewTargetByDistance(Vector2 centerSearchPos, ref int targetNpc, float distance)
    {
        targetNpc = -1;
        var closestEnemy = MoonUtils.TargetClosestEnemy(centerSearchPos, distance);
        if (closestEnemy == null)
            return;

        targetNpc = closestEnemy.whoAmI;
    }
    public static void SetMouseFacingDirection(Vector2 center, float range, ref float direction)
    {
        var diffX = Main.MouseWorld.X - center.X;
        var distX = MathF.Abs(diffX);
        if(distX >= range)
        {
            direction = (Main.MouseWorld.X < center.X) ? -1 : 1;
        }
    }
    public static Vector2 CalculateHoverAbovePoint(Vector2 center, float timer, float minionPos, float hoverRange = 32)
    {

        var xOfffset = MathHelper.Lerp(-64, 64, ExtraMath.Osc(0f, 1f, speed: 0, minionPos * 2));
        xOfffset += MathHelper.Lerp(-hoverRange, hoverRange, MathF.Sin(timer * 0.025f) * 0.5f + 0.5f);
        var targetPos = center + new Vector2(0, -48) + new Vector2(xOfffset, 0);
        return targetPos;
    }
    public static void AIJump_IvythornSlime(NPC NPC, Vector2 _startJumpPos, Vector2 _endJumpPos, float jumpHeight, float ratio)
    {
        var linear = Vector2.Lerp(_startJumpPos, _endJumpPos, ratio);
        var upQuick = MathHelper.Lerp(0, -jumpHeight, EasingFunction.OutExpo(ratio));
        var downSlow = MathHelper.Lerp(-jumpHeight, 0, EasingFunction.InQuad(ratio));
        var up = MathHelper.Lerp(upQuick, downSlow, ratio);
        linear.Y += up;
        NPC.Center = linear;
        NPC.velocity = Vector2.Zero;
        NPC.VectorScale = Vector2.Lerp(new Vector2(0.8f, 1.2f), Vector2.One, EasingFunction.InSine(ratio));

        var range = 0.15f * MathHelper.Lerp(1f, 0f, EasingFunction.InSine(ratio));
        var dir = (_endJumpPos.X < _startJumpPos.X) ? 1 : -1;
        range *= dir;
        NPC.rotation = ExtraMath.Osc(-range, range, speed: 0, offset: ratio * 3);
    }
    public static void AI_SpiderPathfinding(Pathfinder pathfinder, NPC entity, float runSpeed)
    {
        var target = pathfinder.currentNode;

        //We can make the assumption that whatever node we're moving too is VERY close to our actor
        //So here's how it works, we create a 16x16 rectangle around the the point we're moving to
        //If that rectangle intersects our hitbox rectangle, then the destination has been reached.
        var targetRectangle = DrawUtilities.CenterRectangle(pathfinder.currentNode, 16, 16);
        var nextRectangle = DrawUtilities.CenterRectangle(pathfinder.nextNode, 16, 16);
        var myRectangle = DrawUtilities.CenterRectangle(entity.Center, 32, 32);

        //The rectangle is padded slightly prevent the entity getting stuck if it's hitbox is slightly smaller than the rectangles

        float distanceToCurrentNode = Vector2.Distance(entity.Center, pathfinder.currentNode);
        float distanceToNextNode = Vector2.Distance(entity.Center, pathfinder.nextNode);

        if (myRectangle.Intersects(targetRectangle) || distanceToNextNode < distanceToCurrentNode ||
            myRectangle.Intersects(nextRectangle) || myRectangle.Contains(targetRectangle))
        {

            pathfinder.Pop();
        }

        var diff = target - entity.Center;
        diff = diff.SafeNormalize(Vector2.Zero);
        //var dirX = MathF.Sign(diffX);
        var targetVelocity = diff * runSpeed;
        var accel = ExtraMath.Osc(0.05f, 0.1f, speed: 0, offset: entity.whoAmI);
        entity.velocity = Vector2.Lerp(entity.velocity, targetVelocity, accel);
        Collision.StepUp(ref entity.position, ref entity.velocity, entity.width, entity.height, ref entity.stepSpeed, ref entity.gfxOffY);
    }
    public static void AIWalk_SusBush(Pathfinder pathfinder, NPC entity, Vector2 destination, bool isGrounded, float runSpeed, float maxJumpSpeed)
    {
        var target = pathfinder.currentNode;
        if (Collision.CanHitLine(entity.position, 1, 1, destination, 1, 1))
        {
            target = destination;
        }
        //We can make the assumption that whatever node we're moving too is VERY close to our actor
        //So here's how it works, we create a 16x16 rectangle around the the point we're moving to
        //If that rectangle intersects our hitbox rectangle, then the destination has been reached.
        var targetRectangle = DrawUtilities.CenterRectangle(pathfinder.currentNode, 16, 16);
        var nextRectangle = DrawUtilities.CenterRectangle(pathfinder.nextNode, 16, 16);
        var myRectangle = DrawUtilities.CenterRectangle(entity.Center, 32, 32);

        //The rectangle is padded slightly prevent the entity getting stuck if it's hitbox is slightly smaller than the rectangles

        float distanceToCurrentNode = Vector2.Distance(entity.Center, pathfinder.currentNode);
        float distanceToNextNode = Vector2.Distance(entity.Center, pathfinder.nextNode);

        if (myRectangle.Intersects(targetRectangle) || distanceToNextNode < distanceToCurrentNode ||
            myRectangle.Intersects(nextRectangle) || myRectangle.Contains(targetRectangle))
        {

            pathfinder.Pop();
        }

        //Since this is a grounded entity, we can't just directly move towards the point we wish to reach
        //First we'll try to reach the target destination on the X axis, and once the X axis has been satisfied, we'll try to reach it on the y Axis
        //If the y axis is above, then we'll jump
        var diffX = (target.X - entity.Center.X);
        var distX = MathF.Abs(diffX);
        if (distX <= myRectangle.Width)
        {

            var diffY = (target.Y - entity.Center.Y);

            var distY = MathF.Abs(diffY);

            if (diffY < 0 && distY > myRectangle.Height && isGrounded)
            {

                var maxSpeed = MathF.Min(maxJumpSpeed, distY / 8);
                entity.velocity.Y = -maxSpeed;
            }
        }

        var dirX = MathF.Sign(diffX);
        var targetXVelocity = dirX * runSpeed;
        var accel = ExtraMath.Osc(0.05f, 0.1f, speed: 0, offset: entity.whoAmI);
        entity.velocity.X = MathHelper.Lerp(entity.velocity.X, targetXVelocity, accel);
        Collision.StepUp(ref entity.position, ref entity.velocity, entity.width, entity.height, ref entity.stepSpeed, ref entity.gfxOffY);
    }
    public static void AIWalk_FlyChase(Pathfinder pathfinder, NPC entity, Vector2 destination, float runSpeed)
    {
        var target = pathfinder.currentNode;
        if (Collision.CanHitLine(entity.position, 1, 1, destination, 1, 1))
        {
            target = destination;
        }

        //We can make the assumption that whatever node we're moving too is VERY close to our actor
        //So here's how it works, we create a 16x16 rectangle around the the point we're moving to
        //If that rectangle intersects our hitbox rectangle, then the destination has been reached.
        var targetRectangle = DrawUtilities.CenterRectangle(pathfinder.currentNode, 16, 16);
        var nextRectangle = DrawUtilities.CenterRectangle(pathfinder.nextNode, 16, 16);
        var myRectangle = DrawUtilities.CenterRectangle(entity.Center, 32, 32);

        //The rectangle is padded slightly prevent the entity getting stuck if it's hitbox is slightly smaller than the rectangles

        float distanceToCurrentNode = Vector2.Distance(entity.Center, pathfinder.currentNode);
        float distanceToNextNode = Vector2.Distance(entity.Center, pathfinder.nextNode);

        if (myRectangle.Intersects(targetRectangle) || distanceToNextNode < distanceToCurrentNode ||
            myRectangle.Intersects(nextRectangle) || myRectangle.Contains(targetRectangle))
        {

            pathfinder.Pop();
        }

        var diff = (target - entity.Center);
        var targetVelocity = diff.Resize(runSpeed);
        var accel = ExtraMath.Osc(0.05f, 0.1f, speed: 0, offset: entity.whoAmI);
        entity.velocity = Vector2.Lerp(entity.velocity, targetVelocity, accel);
    }
    public static void CreateNewPathIfTooFar(Pathfinder pathfinder, Vector2 currentPosition, Vector2 destination)
    {
        ref var targetOldPos = ref pathfinder.targetOldPos;
        if (Vector2.DistanceSquared(targetOldPos, destination) > REPATH_DISTANCE || Main.GameUpdateCount % 30 == 0)
        {
            targetOldPos = destination;
            pathfinder.NewPath(destination, currentPosition, 75);
        }

        if (pathfinder.currentNode == Vector2.Zero && pathfinder.path != null && pathfinder.path.Count > 0)
        {
            pathfinder.Pop();
        }
    }
    public static void CreateNewPathIfTooFar(Pathfinder pathfinder, Vector2 currentPosition, Vector2 destination, ref Vector2 targetOldPos)
    {
        if (Vector2.DistanceSquared(targetOldPos, destination) > REPATH_DISTANCE || Main.GameUpdateCount % 30 == 0)
        {
            targetOldPos = destination;
            pathfinder.NewPath(destination, currentPosition, 75);
        }

        if (pathfinder.currentNode == Vector2.Zero && pathfinder.path != null && pathfinder.path.Count > 0)
        {
            pathfinder.Pop();
        }
    }

    public static void AIWalk_FloatingChaseRhapsody(Pathfinder pathfinder, Projectile entity, Vector2 destination, float runSpeed,ref Vector2 targetOldPos)
    {
        if (Vector2.DistanceSquared(targetOldPos, destination) > REPATH_DISTANCE || Main.GameUpdateCount % 30 == 0)
        {
            targetOldPos = destination;
            //    var startPost = TileUtilities.FallToSolidTileOrPlatform(entity.Center);
            pathfinder.NewPath(destination, entity.Center, 75);
        }

        if (pathfinder.currentNode != Vector2.Zero)
        {
            MoonUtils.AIWalk_FloatingChaseRhapsody(pathfinder, entity, destination, runSpeed);
        }
        else if (pathfinder.path != null && pathfinder.path.Count > 0)
        {
            pathfinder.Pop();
        }
    }

    public static void AIWalk_FloatingChaseRhapsody(Pathfinder pathfinder, Projectile entity, Vector2 destination, float runSpeed)
    {
        var target = pathfinder.currentNode;
        if (Collision.CanHitLine(entity.position, 1, 1, destination, 1, 1))
        {
            target = destination;
        }

        //We can make the assumption that whatever node we're moving too is VERY close to our actor
        //So here's how it works, we create a 16x16 rectangle around the the point we're moving to
        //If that rectangle intersects our hitbox rectangle, then the destination has been reached.
        var targetRectangle = DrawUtilities.CenterRectangle(pathfinder.currentNode, 16, 16);
        var nextRectangle = DrawUtilities.CenterRectangle(pathfinder.nextNode, 16, 16);
        var myRectangle = DrawUtilities.CenterRectangle(entity.Center, 32, 32);

        //The rectangle is padded slightly prevent the entity getting stuck if it's hitbox is slightly smaller than the rectangles

        float distanceToCurrentNode = Vector2.Distance(entity.Center, pathfinder.currentNode);
        float distanceToNextNode = Vector2.Distance(entity.Center, pathfinder.nextNode);

        if (myRectangle.Intersects(targetRectangle) || distanceToNextNode < distanceToCurrentNode ||
            myRectangle.Intersects(nextRectangle) || myRectangle.Contains(targetRectangle))
        {

            pathfinder.Pop();
        }

        var diff = (target - entity.Center);
        var targetVelocity = diff.Resize(runSpeed);
        var accel = ExtraMath.Osc(0.05f, 0.1f, speed: 0, offset: entity.identity);
        entity.velocity = Vector2.Lerp(entity.velocity, targetVelocity, accel);
    }


    public static void AIWalk_IvynStabber(Pathfinder pathfinder, Projectile entity, Vector2 destination, bool isGrounded, float runSpeed, float maxJumpSpeed, ref Vector2 targetOldPos)
    {
        if (Vector2.DistanceSquared( targetOldPos, destination) > REPATH_DISTANCE || Main.GameUpdateCount % 30 ==0)
        {
            targetOldPos = destination;
        //    var startPost = TileUtilities.FallToSolidTileOrPlatform(entity.Center);
            pathfinder.NewPath(destination, entity.Center, 75);
        }

        if (pathfinder.currentNode != Vector2.Zero)
        {
            MoonUtils.AIWalk_IvynStabber(pathfinder, entity, destination, isGrounded, runSpeed, maxJumpSpeed);
        }
        else if (pathfinder.path != null && pathfinder.path.Count > 0)
        {
            pathfinder.Pop();
        }
    }

    public static void AIWalk_IvynStabber(Pathfinder pathfinder, Projectile entity, Vector2 destination, bool isGrounded, float runSpeed, float maxJumpSpeed)
    {
        var target = pathfinder.currentNode;
        if (Collision.CanHitLine(entity.position, 1, 1, destination, 1, 1))
        {
            target = destination;
        }
        //We can make the assumption that whatever node we're moving too is VERY close to our actor
        //So here's how it works, we create a 16x16 rectangle around the the point we're moving to
        //If that rectangle intersects our hitbox rectangle, then the destination has been reached.
        var targetRectangle = DrawUtilities.CenterRectangle(pathfinder.currentNode, 16, 16);
        var nextRectangle = DrawUtilities.CenterRectangle(pathfinder.nextNode, 16, 16);
        var myRectangle = DrawUtilities.CenterRectangle(entity.Center, 32, 32);

        //The rectangle is padded slightly prevent the entity getting stuck if it's hitbox is slightly smaller than the rectangles
        
        float distanceToCurrentNode = Vector2.Distance(entity.Center, pathfinder.currentNode);
        float distanceToNextNode = Vector2.Distance(entity.Center, pathfinder.nextNode);

        if (myRectangle.Intersects(targetRectangle) || distanceToNextNode < distanceToCurrentNode ||
            myRectangle.Intersects(nextRectangle) || myRectangle.Contains(targetRectangle))
        {

            pathfinder.Pop();
        }

        //Since this is a grounded entity, we can't just directly move towards the point we wish to reach
        //First we'll try to reach the target destination on the X axis, and once the X axis has been satisfied, we'll try to reach it on the y Axis
        //If the y axis is above, then we'll jump
        var diffX = (target.X - entity.Center.X);
        var distX = MathF.Abs(diffX);
        if (distX <= myRectangle.Width)
        {
     
            var diffY = (target.Y - entity.Center.Y);
            
            var distY = MathF.Abs(diffY);

            if (diffY < 0 && distY > myRectangle.Height && isGrounded)
            {
     
                var maxSpeed = MathF.Min(maxJumpSpeed, distY / 8);
                entity.velocity.Y = -maxSpeed;
            }
        }

        var dirX = MathF.Sign(diffX);
        var targetXVelocity = dirX * runSpeed;
        var accel = ExtraMath.Osc(0.05f, 0.1f, speed: 0, offset: entity.identity);
        entity.velocity.X = MathHelper.Lerp(entity.velocity.X, targetXVelocity, accel);
        Collision.StepUp(ref entity.position, ref entity.velocity, entity.width, entity.height, ref entity.stepSpeed, ref entity.gfxOffY);
    }
    #endregion

    /// <summary>
    /// Checks if an entity is grounded by checking for a tile collision 1 tile underneath of it
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsGrounded(Entity entity)
    {
        var tilePointBelow = entity.Bottom.ToTileCoordinates();
        var tileBelow = Main.tile[tilePointBelow];
        tilePointBelow.Y++;
        var tileBelow2 = Main.tile[tilePointBelow];
        return WorldGen.SolidOrSlopedTile(tileBelow) || WorldGen.SolidOrSlopedTile(tileBelow2) || Main.tileSolidTop[tileBelow.type] || Main.tileSolidTop[tileBelow2.type];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 VelocityTo(Entity start, Entity end, float speed) => VelocityTo(start.Center, end.Center, speed);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 VelocityTo(Vector2 start, Vector2 end, float speed)
    {
        var dir = (end - start);
        dir = dir.SafeNormalize(Vector2.Zero);
        dir *= speed;
        return dir;
    }

    /// <summary>
    /// Returns the nearest enemy to the current position
    /// </summary>
    /// <param name="currentPosition"></param>
    /// <param name="searchRange"></param>
    /// <returns></returns>
    public static NPC TargetClosestEnemy(Vector2 currentPosition, float searchRange)
    {
        NPC closest = null;
        var closestDistance = 9999999F;
        var sqrSearchDist = searchRange * searchRange;
        foreach(var npc in Main.ActiveNPCs)
        {
            if (npc.friendly)
                continue;
            if (!npc.CanBeChasedBy())
            {
                continue;
            }

            var sqrDist = Vector2.DistanceSquared(currentPosition, npc.Center);
            if (sqrDist > sqrSearchDist)
                continue;

            if(sqrDist < closestDistance)
            {
                closest = npc;
                closestDistance = sqrDist;
            }
        }
        return closest;
    }
    public static NPC TargetClosestEnemyLeveled(Vector2 currentPosition, float searchRange)
    {
        NPC closest = null;
        var closestDistance = 9999999F;
        var sqrSearchDist = searchRange * searchRange;
        foreach (var npc in Main.ActiveNPCs)
        {
            if (npc.friendly)
                continue;
            if (!npc.CanBeChasedBy())
            {
                continue;
            }

            var sqrDist = Vector2.DistanceSquared(currentPosition, npc.Center);
            if (sqrDist > sqrSearchDist)
                continue;

            var verticalSqrDist = MathF.Abs(npc.Center.Y - currentPosition.Y);
            if (verticalSqrDist > 64)
                continue;


            if (sqrDist < closestDistance)
            {
                closest = npc;
                closestDistance = sqrDist;
            }
        }
        return closest;
    }
    public static void JumpTowards(ref Vector2 velocity, Vector2 currentPosition, Vector2 targetPosition, Vector2 jumpSpeed)
    {
        var dirToTarget = (targetPosition - currentPosition).SafeNormalize(Vector2.Zero);
        if(dirToTarget.Y < 0)
        {
            var yDiff = (targetPosition.Y - currentPosition.Y); 
            var ySpeed = MathF.Min(-jumpSpeed.Y, yDiff);
            velocity.Y = ySpeed;

            var xDiff = (targetPosition.X - currentPosition.X);
            var xDir = MathF.Sign(xDiff);
            velocity.X = xDir * jumpSpeed.X;
        }
        else
        {
            //goober is below, what are we gonna jump towards
            //just do a tiny hop aybe?
            //unsure, doing nothing might be the best bet here
        }
    }


    public static void FaceMovementVelocity(NPC npc)
    {
        npc.spriteDirection = npc.velocity.X < 0 ? -1 : 1;
    }

    public static void AIMoveTowardsTarget(Vector2 currentPosition, Vector2 targetPosition,
        ref Vector2 velocity, float speed, float lerp)
    {
        Vector2 directionTo = targetPosition - currentPosition;
        directionTo = directionTo.SafeNormalize(Vector2.Zero);
        Vector2 targetVelocity = directionTo * speed;
        velocity = Vector2.Lerp(velocity, targetVelocity, lerp);
    }

    /// <summary>
    /// A
    /// </summary>
    /// <param name="worldPosition"></param>
    /// <returns></returns>
    public static Vector2 FindCeiling(in Vector2 worldPosition, int maxTileSteps = 100)
    {
        Point tilePoint = worldPosition.ToTileCoordinates();
        int x = tilePoint.X;
        int y = tilePoint.Y;
        for(int i = 0; i < maxTileSteps && y > 0; i++)
        {
            y--;
            Tile tile = Main.tile[x, y];
            if(tile.HasTile && Main.tileSolid[tile.TileType])
            {
                return new Point(x, y).ToWorldCoordinates();
            }
        }
        return worldPosition;
    }
    public static Vector2 FindFloor(in Vector2 worldPosition, int maxTileSteps = 100)
    {
        Point tilePoint = worldPosition.ToTileCoordinates();
        int x = tilePoint.X;
        int y = tilePoint.Y;
        for (int i = 0; i < maxTileSteps && y > 0; i++)
        {
            y++;
            Tile tile = Main.tile[x, y];
            if (tile.HasTile && Main.tileSolid[tile.TileType])
            {
                return new Point(x, y).ToWorldCoordinates();
            }
        }
        return worldPosition;
    }
    public static Vector2 FindFloorWet(in Vector2 worldPosition, int maxTileSteps = 100)
    {
        Point tilePoint = worldPosition.ToTileCoordinates();
        int x = tilePoint.X;
        int y = tilePoint.Y;
        for (int i = 0; i < maxTileSteps && y > 0; i++)
        {
            y++;
            Tile tile = Main.tile[x, y];
            if ((tile.HasTile && Main.tileSolid[tile.TileType]) || tile.LiquidAmount > 0)
            {
                return new Point(x, y).ToWorldCoordinates();
            }
        }
        return worldPosition;
    }
    public static Vector2 SteinGetEndPoint(Player player, in Vector2 startPosition, in Vector2 targetPosition, in float maxDistance)
    {
        float adjustedMaxDistance = player.GetModPlayer<MeleeEffectsPlayer>().steinDistanceBonus * maxDistance + maxDistance;
        float distSquared = adjustedMaxDistance * adjustedMaxDistance;
        Vector2 endPoint = targetPosition;
        if(Vector2.DistanceSquared(startPosition, targetPosition) > distSquared)
        {

            endPoint = startPosition + (targetPosition - startPosition).SafeNormalize(Vector2.Zero) * adjustedMaxDistance;
        }

        return endPoint;
    }

    /// <summary>
    /// Calculates the point for the given progress value for a stein's punching attack
    /// </summary>
    /// <param name="player"></param>
    /// <param name="progress"></param>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <returns></returns>
    public static Vector2 SteinCalculateSwingPoint(in float progress, in Vector2 start, in Vector2 end)
    {
        float ease = EasingFunction.QuadraticBump(progress);
        Vector2 pos = Vector2.Lerp(start, end, ease);
        return pos;
    }

    /// <summary>
    /// Calculates the point for the given parameters for a stein's uppercut attack, see Gothinstein for an example implementation
    /// </summary>
    /// <param name="player"></param>
    /// <param name="parameters"></param>
    /// <returns></returns>
    public static Vector2 SteinCalculateUppercutSwingPoint(in SteinUppercutParameters parameters)
    {
        float radians = parameters.swingRadians;
        float xSize = Vector2.Distance(parameters.start, parameters.end);
        Vector2 ovalPoint = MoonUtils.OvalProgressPoint(parameters.ratio, radians, xSize, parameters.ySize);
        Vector2 ovalOffset = MoonUtils.LocalOvalRotate(ovalPoint, parameters.direction, parameters.rotation);
        return parameters.start + ovalOffset;
    }
    public static Vector2[] SwingPoints(Vector2 offset, in float maxProgress, in float numPoints, in float radians, in float xSize, in float ySize, in float rotation)
    {
        var points = new Vector2[(int)numPoints];
        for(var i = 0; i < points.Length; i++)
        {
            var progress = (float)i / (float)points.Length;
            var ovalOffset = OvalProgressPoint(progress * maxProgress, radians, xSize, ySize);
            ovalOffset = ovalOffset.RotatedBy(rotation);
            ref var point = ref points[i];
            point = offset + ovalOffset;
        }
        return points;
    }
    public static Vector2 OvalProgressPoint(in float progress, in float radians, in float xSize, in float ySize)
    {
        float x = MathF.Sin(progress * radians) * xSize;
        float y = MathF.Cos(progress * radians) * ySize;
        return new Vector2(x, y);

    }

    public static Vector2 LocalOvalRotate(in Vector2 ovalPoint, in Vector2 direction, in float rotation)
    {
        Vector2 offset = ovalPoint;
        offset *= direction;
        offset = offset.RotatedBy(rotation);
        return offset;
    }

    public static Vector2 OrbitAround(Vector2 center, Vector2 startDirection, float distance, float radians)
    {
        Vector2 offsetPos = center + (startDirection * distance);
        Vector2 rotatedPos = offsetPos.RotatedBy(radians, center);
        return rotatedPos;
    }

    public static Vector2 HomingVelocity(Vector2 currentVelocity, Vector2 targetPosition, float homingFactor)
    {
        homingFactor = MathHelper.Clamp(homingFactor, 0, 1);
        Vector2 directionToTargetPosition = (targetPosition - currentVelocity).SafeNormalize(Vector2.Zero);
        float targetRot = directionToTargetPosition.ToRotation();
        currentVelocity = currentVelocity.RotatedBy(targetRot * homingFactor);
        return currentVelocity;
    }

    public static bool? CircularHitbox(Rectangle projHitbox, Rectangle targetHitbox, float hitboxRadius)
    {
        //Easiest way to check if a square collides with a circle is to check the distance to the corners
        var topLeft = targetHitbox.TopLeft();
        var topRight = targetHitbox.TopRight();
        var bottomLeft = targetHitbox.BottomLeft();
        var bottomRight = targetHitbox.BottomRight();

        var circleCenter = projHitbox.Center.ToVector2();
        var topLeftSqrDist = Vector2.DistanceSquared(circleCenter, topLeft);
        var topRightSqrDist = Vector2.DistanceSquared(circleCenter, topRight);
        var bottomLeftSqrDist = Vector2.DistanceSquared(circleCenter, bottomLeft);
        var bottomRightSqrDist = Vector2.DistanceSquared(circleCenter, bottomRight);

        var sqrHitboxRadius = hitboxRadius * hitboxRadius;
        return 
            topLeftSqrDist <= sqrHitboxRadius || 
            topRightSqrDist <= sqrHitboxRadius || 
            bottomLeftSqrDist <= sqrHitboxRadius || 
            bottomRightSqrDist <= sqrHitboxRadius;

        //throw new NotImplementedException();
    }
}
