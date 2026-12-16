using Stellamod.Core.Particles;
using System;

using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Audio;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi;

public partial class Niivi
{
    static Color LightGoldenColor => Color.Lerp(Color.Gold, Color.Black, 0.5f);
    static Color DarkGoldenColor => Color.Lerp(Color.DarkGoldenrod, Color.Black, 0.5f);
    Vector2 RandomPositionOnBody => SegmentPositions[Main.rand.Next(SegmentPositions.Length)];
    float _crystalRotationRadians;
    void PlayGrowSound(int index)
    {
        SoundStyle sound;
        switch (index)
        {
            default:
            case 0:
                sound = AssetReferences.Assets.Sounds.PrimGrow1.Asset;
                break;
            case 1:
                sound = AssetReferences.Assets.Sounds.PrimGrow1.Asset;
                break;
            case 2:
                sound = AssetReferences.Assets.Sounds.PrimGrow2.Asset;
                break;
        }

        sound.Volume = 0.5f;

        SoundEngine.PlaySound(sound);

    }
    void RotateCrystals(Vector2 point, float distanceOffset)
    {
        var offset = -Vector2.UnitY.RotatedBy(_crystalRotationRadians) * distanceOffset;
        _lightningCrystalPosition = point + offset;

        offset = offset.RotatedBy(MathHelper.TwoPi / 3f);
        _iceCrystalPosition = point + offset;

        offset = offset.RotatedBy(MathHelper.TwoPi / 3f);
        _starCrystalPosition = point + offset;
    }

    void SuckChargeCircle(Vector2 centerPos, float scale = 1f)
    {
        for (var i = 0; i < 30; i++)
        {
            PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = centerPos,
                velocity = MRand.NextVector2Circular(65, 65),
                innerColor = DrawUtilities.Prismatic.ToVector4(),
                outerColor = DrawUtilities.Prismatic.ToVector4(),
                timeLeft = MRand.Next(60, 180),
                scale = new Vector2(Main.rand.NextFloat(0.3f, 2f))
            });
        }

        PixelPrimitiveCircleFactory.CreateGenericInBoom(centerPos, DrawUtilities.Prismatic, Color.White, 24, 777 * scale);
        PixelPrimitiveCircleFactory.CreateGenericInBoom(centerPos, DrawUtilities.Prismatic, Color.White, 36, 666 * scale);
    }

    void SuckRainbow(Vector2 centerPos)
    {
        //The thing zemmie likes is when there's just a otn of these
        //Let's mix the bit dust and with the stretch particles and a few swirly particles, that should make it look very dynamic.

        //First stretch particles
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        Vector2 GetStretchSpawnPoint()
        {
            var edge = Main.rand.NextFloat(444, 666);
            return centerPos + Main.rand.NextVector2CircularEdge(edge, edge);
        }

        if (Timer % 2 == 0)
        {
            var pos = GetStretchSpawnPoint();
            var vel = centerPos - pos;
            vel *= 0.13f;
            var fx = FXUtil.GlowStretch(pos, vel);
            fx.OuterGlowColor = DrawUtilities.Prismatic;
            fx.InnerColor = DrawUtilities.Prismatic;
            fx.GlowColor = DrawUtilities.Prismatic;
            fx.Scale *= 3 * Main.rand.NextFloat(1f, 2f);
        }
        {
            for (var i = 0; i < 4; i++)
            {
                var upOffset = Vector2.UnitY * MathHelper.Lerp(1024, 0, Timer / SPR_ChargeTime);
                upOffset = upOffset.RotatedBy((float)i / 4f * 6.28F);
                upOffset = upOffset.RotatedBy(Timer / SPR_ChargeTime * 6.28F);
                var pos = centerPos + upOffset;
                var vel = Vector2.Zero;

                var color = Color.Red;
                color.ScrollHue((float)i / 4f * 360F + Main.GlobalTimeWrappedHourly);

                BitDustFactory fac = new();
                fac.color = Color.White.ToVector4();
                fac.position = pos;
                fac.velocity = vel;
                fac.innerColor = color.ToVector4();
                fac.outerColor = color.ToVector4();
                fac.timeLeft = 120;
                fac.scale = new Vector2(Main.rand.NextFloat(0.3f, 0.8f)) * 3;
                fac.timeLeft = 120;
                fac.velocityPerTickMult = 1;
                PS.BitDust.Spawn(fac);

                if (Main.rand.NextBool(4))
                {
                    PS.DiamondSparkle.Spawn(new()
                    {
                        position = pos,
                        velocity = vel,
                        color = color,
                        timeLeft = 30
                    });
                }
            }
        }

        {
            var pos = GetStretchSpawnPoint();
            var vel = centerPos - pos;
            vel *= 0.05f;
            PS.PrismDust.Spawn(new()
            {
                position = pos,
                velocity = vel,
                color = Color.White,
                scale = MRand.NextFloat(0.4f, 1f),
                timeLeft = 90
            });
        }

        {
            var pos = centerPos;
            var vel = Main.rand.NextVector2CircularEdge(25, 25);
            PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                innerColor = DrawUtilities.Prismatic.ToVector4(),
                outerColor = DrawUtilities.Prismatic.ToVector4(),
                scale = new Vector2(Main.rand.NextFloat(0.3f, 0.8f)),
                timeLeft = Main.rand.Next(30, 60)
            });
        }
    }
    void SuckInIceDust()
    {
        var pos2 = NPC.Center + MRand.NextVector2CircularEdge(256, 256);
        var vel2 = (NPC.Center - pos2) * 0.14f;
        if (MRand.NextBool(4))
        {
            PS.SwirlingFlameDust.Spawn(BitDustFactory.Default with
            {
                position = pos2,
                velocity = vel2,
                innerColor = Color.White.ToVector4(),
                outerColor = Color.Cyan.ToVector4(),
                timeLeft = 45,
                scale = new Vector2(0.3f)
            });
        }

        if (MRand.NextBool(2))
        {
            pos2 = NPC.Center + MRand.NextVector2CircularEdge(256, 256);
            vel2 = (NPC.Center - pos2) * 0.1f;
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos2,
                timeLeft = 40,
                velocity = vel2,
                innerColor = Color.Cyan.ToVector4(),
                outerColor = Color.DarkBlue.ToVector4(),
                scale = new Vector2(0.5F)

            });
        }

        pos2 = NPC.Center + MRand.NextVector2CircularEdge(164, 164);
        vel2 = (NPC.Center - pos2) * 0.1f;
        PS.FaintSmokeDust.Spawn(new()
        {
            position = pos2,
            velocity = vel2,
            timeleft = 45,
            color = Color.SkyBlue * 0.14f
        });
    }
    void CreateLightningTeleportEffect(Vector2 pos)
    {
        PixelPrimitiveCircleFactory.CreateElectricBoom(pos);
        PlayLightningSound(pos);
        for (var i = 0; i < 16; i++)
        {
            PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = -Vector2.UnitY.RotatedByRandom(3.4f) * Main.rand.NextFloat(20, 35),
                timeLeft = 60,
                innerColor = Vector4.Lerp(Color.Gold.ToVector4(), Vector4.One, 0.65f),
                outerColor = Color.DarkGoldenrod.ToVector4(),
                scale = new Vector2(Main.rand.NextFloat(0.3f, 0.8f))
            });
        }
    }
    void AmbientSuckingParticles()
    {
        //The thing zemmie likes is when there's just a otn of these
        //Let's mix the bit dust and with the stretch particles and a few swirly particles, that should make it look very dynamic.
        var suckPosition = NPC.Center + NPC.rotation.ToRotationVector2() * 48;

        //First stretch particles
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        Vector2 GetStretchSpawnPoint()
        {
            var edge = Main.rand.NextFloat(444, 666);
            return suckPosition + Main.rand.NextVector2CircularEdge(edge, edge);
        }


        if (Timer % 15 == 0)
        {
            var fx = FXUtil.GlowCircleBoom(suckPosition, DrawUtilities.Prismatic, DrawUtilities.Prismatic, Color.Black, 30, 0.2F);
            fx.Scale *= 1.5F;
        }
        if (Timer % 2 == 0)
        {
            var pos = GetStretchSpawnPoint();
            var vel = suckPosition - pos;
            vel *= 0.1f;
            var fx = FXUtil.GlowStretch(pos, vel);
            fx.OuterGlowColor = DrawUtilities.Prismatic;
            fx.InnerColor = DrawUtilities.Prismatic;
            fx.GlowColor = DrawUtilities.Prismatic;
            fx.Scale *= 3 * Main.rand.NextFloat(1f, 2f);
        }

        {
            var pos = GetStretchSpawnPoint();
            var vel = suckPosition - pos;
            vel *= 0.1f;
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                innerColor = DrawUtilities.Prismatic.ToVector4(),
                outerColor = DrawUtilities.Prismatic.ToVector4(),
                scale = new Vector2(Main.rand.NextFloat(0.3f, 0.8f)),
                timeLeft = Main.rand.Next(30, 60)
            });
        }

        {
            var pos = suckPosition;
            var vel = Main.rand.NextVector2CircularEdge(25, 25);
            PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                innerColor = DrawUtilities.Prismatic.ToVector4(),
                outerColor = DrawUtilities.Prismatic.ToVector4(),
                scale = new Vector2(Main.rand.NextFloat(0.3f, 0.8f)),
                timeLeft = Main.rand.Next(30, 60)
            });
        }
    }
    void Teleport(Vector2 teleportToPos)
    {
        if (MultiplayerHelper.IsHost)
        {
            _teleportPosition = teleportToPos;
            NPC.netUpdate = true;
        }
    }

    /// <summary>
    /// Makes the ik target just follow the head until it's within range
    /// </summary>
    void LimpIKTarget()
    {
        var dist = Vector2.Distance(_ikTarget, NPC.Center);
        var rigDist = FabrikSolver.RigLength(Segments);
        var iterations = 0;
        while (dist > rigDist)
        {

            //JUST IN CASE
            //Not sure how this would happen tho
            iterations++;
            if (iterations >= 128)
                break;
            var dir = (NPC.Center - _ikTarget).SafeNormalize(Vector2.Zero);
            _ikTarget += dir;
            dist = Vector2.Distance(_ikTarget, NPC.Center);
        }
    }
    Vector2 ArcSwoopDLoop(float t, Vector2 origin, float rightD, float downD)
    {
        var left = origin;
        var right = origin + new Vector2(rightD, 0);
        right.Y += MathHelper.Lerp(0, downD, t * t);
        //right.RotateAround(origin, t * MathHelper.TwoPi * 2);
        var ltr = Vector2.Lerp(left, right, t);
        return ltr;

    }
    Vector2 ArcSwoop(float t, Vector2 origin, float down = 2000, float radius = 1500)
    {
        var left = origin + new Vector2(-radius, 0);
        var right = origin + new Vector2(radius, 0);
        var leftToRight = Vector2.Lerp(left, right, t);
        var topToBottom = MathHelper.Lerp(0, down, MathF.Sin(t * 6.28F * 0.5f) * 0.5f + 0.5f);
        topToBottom += MathHelper.Lerp(0, 64, MathF.Sin(t * 5 * 4f) * 0.5f + 0.5f);
        var lerp = leftToRight + new Vector2(0, topToBottom);
        return lerp;
    }
    Vector2 ArcSwoopUp(float t, Vector2 origin, float rightD, float upD)
    {
        var left = origin;
        var right = origin + new Vector2(rightD, 0);
        var leftToRight = Vector2.Lerp(left, right, t);
        leftToRight.Y += MathHelper.Lerp(0, upD, t * t);
        return leftToRight;
    }
    Vector2 ArcSwoopDown(float t, Vector2 origin, float rightD, float upD)
    {
        var left = origin;
        var right = origin + new Vector2(rightD, 0);
        var leftToRight = Vector2.Lerp(left, right, t);
        leftToRight.Y += MathHelper.Lerp(0, upD, (t * t));
        return leftToRight;

    }
    //Ok
    //so the way we're gonna do this boss is by making TONS OF HECKING CURVES
    //Every motion will be preset just with calcualted points
    //all the ik points will be calculated too except for a few
    //guh
    Vector2 ArcRightFallDownLeft(float t, Vector2 origin)
    {
        var width = 474;
        var height = 1222;
        var leftToRight = Vector2.Lerp(origin, origin + new Vector2(width, 0), t / 0.4f);
        var bottomToTop = Vector2.Lerp(origin + new Vector2(width, 0), origin + new Vector2(0, -height), t / 0.4f);
        var topToBottomLeft = Vector2.Lerp(origin + new Vector2(0, -height), origin + new Vector2(-512, 2000), t / 1f);

        var lerp1 = Vector2.Lerp(leftToRight, bottomToTop, t / 0.4f);
        var lerp2 = Vector2.Lerp(bottomToTop, topToBottomLeft, t);
        var lerp3 = Vector2.Lerp(lerp1, lerp2, t);
        return lerp3;
    }
    
    public static void PlayLightningSound(Vector2 position)
    {

        var zapSound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain1.Asset with { PitchVariance = 1 };
        if (Main.rand.NextBool(2))
            zapSound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain2.Asset with { PitchVariance = 1 };
        if (Main.rand.NextBool(2))
            zapSound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain3.Asset with { PitchVariance = 1 };
        zapSound.Volume = 0.5f;
        SoundEngine.PlaySound(zapSound, position);
    }

    public static void MakeRainbowLightningSpark(Vector2 centerPos)
    {
        var pos = centerPos + Main.rand.NextVector2Circular(32, 32);
        var vel = -Vector2.UnitY;
        vel *= 6;
        vel = vel.RotatedBy(Main.rand.NextFloat(0, 6.28f));

        var lightPrismaticColor = DrawUtilities.Prismatic.Lighten(0.3f);
        var darkPrismaticColor = lightPrismaticColor.Darken(0.5F);
        var color = Color.Lerp(lightPrismaticColor, darkPrismaticColor, Main.rand.NextFloat(0f, 1f));
        color = Color.Lerp(color, Color.White, 0.6f);
        PS.LightningBolt.Spawn(new()
        {
            position = pos - vel.SafeNormalize(Vector2.Zero) * 24,
            velocity = vel,
            color = color,
            timeLeft = 60
        });

        PlayLightningSound(centerPos);
        var darkColor = Color.Lerp(color, Color.Black, 0.25f);
        FXUtil.GlowCircleBoom(pos, lightPrismaticColor, darkPrismaticColor, Color.Black, 25, baseSize: 0.16f);
        for (var f = 0; f < 16; f++)
        {
            PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos + Main.rand.NextVector2Circular(32, 32),
                velocity = Main.rand.NextVector2Circular(16, 16),
                innerColor = color.ToVector4(),
                outerColor = darkColor.ToVector4(),
                scale = new Vector2(Main.rand.NextFloat(0.6f, 1.2f)),
                timeLeft = 60
            });
        }
    }

    public static void CreateLightningSparks(Vector2 centerPos)
    {
        var pos = centerPos + Main.rand.NextVector2Circular(32, 32);
        var vel = -Vector2.UnitY;
        vel *= 6;
        vel = vel.RotatedBy(Main.rand.NextFloat(0, 6.28f));

        var color = Color.Lerp(LightGoldenColor, DarkGoldenColor, Main.rand.NextFloat(0f, 1f));
        color = Color.Lerp(color, Color.White, 0.6f);
        PS.LightningSpark.Spawn(new()
        {
            position = pos,
            velocity = vel,
            color = color,
            scale = Main.rand.NextFloat(0.7f, 1.5f) * 0.3f,
            timeLeft = 60
        });
    }
}
