using Stellamod.Common.Particles;
using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using System;
using Terraria;
using Terraria.Audio;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public static class HarpisCommon
{

    public static Vector2 GetArcPoint(Vector2 start, Vector2 end, float arcHeight, float progress)
    {
        var p = Vector2.Lerp(start, end, progress);
        var arc = EasingFunction.OutExpo(progress) * MathHelper.Lerp(1f, 0f, EasingFunction.InQuad(progress));
        p.Y += MathHelper.Lerp(0, arcHeight, arc);
        return p;
    }
    
    public static void MakeBirds(Vector2 pos, int num)
    {

    }
    public static void PlayFlappingSound2(Vector2 pos)
    {
        var harpisAirStart = AssetReferences.Assets.Sounds.Harpis.HarpWingFlap2.Asset;
        SoundEngine.PlaySound(harpisAirStart, pos);
    }

    public static void PlayFlappingSound(Vector2 pos)
    {
        var harpisAirStart = AssetReferences.Assets.Sounds.Harpis.HarpWingFlap1.Asset;
        SoundEngine.PlaySound(harpisAirStart, pos);
    }

    public static void PlayAirDashInitial(Vector2 pos)
    {
        var harpisAirStart = AssetReferences.Assets.Sounds.Harpis.Airdashinitial.Asset;
        SoundEngine.PlaySound(harpisAirStart, pos);
    }

    public static void PlayHarpisStartupSound(Vector2 pos)
    {
        var harpisAirStart = AssetReferences.Assets.Sounds.Harpis.HarpisAirStart.Asset;
        SoundEngine.PlaySound(harpisAirStart, pos);
    }

    public static void PlayHarpisBounce(Vector2 pos)
    {
        var harpisBounce = AssetReferences.Assets.Sounds.Harpis.HarpisBounce.Asset;
        var rand = MRand.Next(0, 3);
        switch (rand)
        {
            case 0:
                {
                    harpisBounce = AssetReferences.Assets.Sounds.Harpis.HarpisBounce.Asset;
                }
                break;
            case 1:
                {
                    harpisBounce = AssetReferences.Assets.Sounds.Harpis.HarpisBounce2.Asset;
                }
                break;
            case 2:
                {
                    harpisBounce = AssetReferences.Assets.Sounds.Harpis.HarpisBounce3.Asset;
                }
                break;
        }
        harpisBounce.PitchVariance = 0.5f;
        SoundEngine.PlaySound(harpisBounce, pos);
    }
    public static void PlayGruntReadySound(Vector2 pos)
    {
        var harpisGrunt = AssetReferences.Assets.Sounds.Harpis.HarpisGrunt.Asset;
        SoundEngine.PlaySound(harpisGrunt, pos);
    }
    public static void PlayFeatherLodgeSound(Vector2 pos)
    {

    }

    public static void PlayFeatherThrowSound(Vector2 pos)
    {
        SoundStyle soundStyle = AssetRegistry.Sounds.Jiitas.JiitasKnifeThrow;
        soundStyle.PitchVariance = 0.4f;
        SoundEngine.PlaySound(soundStyle, pos);
    }
    public static void PlayFeatherBoomSound(Vector2 pos)
    {

    }
    public static void PlayLoseSound(Vector2 pos)
    {

    }

    public static void PlayBirdSummonSound(Vector2 pos)
    {

    }

    public static void PlayEggBreakSound(Vector2 pos)
    {
        var sound = AssetReferences.Assets.Sounds.Harpis.EggCrack.Asset with { PitchVariance = 0.6f, Volume = 0.6f, MaxInstances = 2 };
        SoundEngine.PlaySound(sound, pos);
    }
    public static void PlayBowlingHitSound(Vector2 center)
    {
        var sound = AssetReferences.Assets.Sounds.Harpis.BowlingBallHit.Asset with { PitchVariance = 0.3f };
        SoundEngine.PlaySound(sound, center);
    }

    public static void PlayBowlingLandSound(Vector2 center)
    {
        var sound = AssetReferences.Assets.Sounds.Harpis.BowlingBallLand.Asset with { PitchVariance = 0.3f };
        SoundEngine.PlaySound(sound, center);
    }

    public static void MakeWindSliceParticle(Vector2 pos, Vector2 velocity)
    {

    }

    public static void MakeFeatherBurstEffect(Vector2 pos, Vector2 velocity)
    {
        var burst = ParticleUtils.ParticleFactory.FromSmallBurst(pos, pos + velocity, TriColorPalette.Silver, new Vector2(4, 15));
        ParticleUtils.CreateSwirlingDustBurst2(burst);
        for(var n = 0; n < 8; n++)
        {
            var v = velocity.RotatedBy(MRand.NextFloat(-0.3f, 0.3F)) * MRand.NextFloat(0.6f, 1f);
            var p = pos + MRand.NextVector2Circular(32, 32);
            PS.HarpisFeather.Spawn(new()
            {
                position = p,
                velocity = v,
                timeLeft = 120 + MRand.Next(-30, 0),
            });
        }
    }

    public static void MakeFeatherDeathEffect(Vector2 pos, Vector2 velocity)
    {

    }


    public static void MakeFeatherLodgeEffect(Vector2 pos, Vector2 velocity)
    {

    }

    public static void PlaySmallFlapSound(Vector2 pos)
    {
        
        var sound = AssetReferences.Assets.Sounds.Harpis.SmallBirdFlapClose.Asset;
        if(MRand.NextBool(2))
            sound = AssetReferences.Assets.Sounds.Harpis.SmallBirdFlapClose2.Asset;
        SoundEngine.PlaySound(sound, pos);
    }

    public static void CreateMusicNoteOverHead(Vector2 pos)
    {
        var pos2 = pos;
        var vel = -Vector2.UnitY;
        PS.MusicNote.Spawn(new()
        {
            position = pos2,
            velocity = vel,
            color = Color.Yellow ,
            timeLeft = 30
        });
    }
    static Color LightGoldenColor => Color.Lerp(Color.Gold, Color.Black, 0.5f);
    static Color DarkGoldenColor => Color.Lerp(Color.DarkGoldenrod, Color.Black, 0.5f);
    public static void MakeLightningBolt(Vector2 pos)
    {
        var vel = -Vector2.UnitY;
        vel *= 6;

        var color = Color.Lerp(LightGoldenColor, DarkGoldenColor, Main.rand.NextFloat(0f, 1f));
        color = Color.Lerp(color, Color.White, 0.6f);


        var zapSound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain1.Asset with { PitchVariance = 1 };
        if (Main.rand.NextBool(2))
            zapSound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain2.Asset with { PitchVariance = 1 };
        if (Main.rand.NextBool(2))
            zapSound = AssetReferences.Assets.Sounds.Dreadmire_LightingRain3.Asset with { PitchVariance = 1 };
        zapSound.Volume = 0.5f;
        SoundEngine.PlaySound(zapSound, pos);

    }


    public static void CreateMusicCircleStep(Vector2 pos)
    {
        for(var n = 0; n < 16; n ++)
        {
            var pos2 = pos + MRand.NextVector2CircularEdge(16, 4);
            var vel = (pos2 - pos) * 0.2f;
            PS.MusicNote.Spawn(new()
            {
                position = pos2,
                velocity = vel,
                color = Color.Goldenrod * 0.4F,
                timeLeft = 30
            });
        }
    }
    public static void MakeEggShellParticle(Vector2 pos, Vector2 velocity, bool isBig)
    {
        if (isBig)
        {
            PS.HarpisEggShell.Spawn(new()
            {
                position = pos,
                velocity = velocity,
                frame = MRand.Next(8, 12),
                timeLeft = 120,
            });
        }
        else
        {
            PS.HarpisEggShell.Spawn(new()
            {
                position = pos,
                velocity = velocity,
                frame = MRand.Next(4, 8),
                timeLeft = 120,
            });
        }
    }

    public static void MakeEggParticle(Vector2 pos, Vector2 velocity)
    {

  
    }

    public static void MakeFeatherParticle(Vector2 pos, Vector2 velocity)
    {
        PS.HarpisFeather.Spawn(new()
        {
            position = pos,
            velocity = velocity,
            timeLeft = 120 + MRand.Next(-30, 0),
        });
    }


}
