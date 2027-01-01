using Stellamod.Core.CameraHelpers;
using Stellamod.Core.Particles;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.MessageRocket;

public class MessageRocket : ModProjectile
{
    public override string Texture => AssetReferences.Assets.Textures.Fun.NewYearsRocket.KEY;
    enum AIState
    {
        GetReady,
        LiftOff
    }

    float _shakeOffset;
    Vector2 _shakePositionOffset;
    AIState State
    {
        get => (AIState)Projectile.ai[1];
        set => Projectile.ai[1] = (float)value;
    }
    ref float Timer => ref Projectile.ai[0];
    float GetReadyTime => 80;
    float BlastOffTime => 120;
    float LiftOffSpeed => -15;
    float Acceleration => 0.5f;
    Vector2[] _characterPositionData;
    public string ThisIsMyMessageToMyMaster
    {
        get
        {
            if (string.IsNullOrEmpty(field))
                field = "Happy New Years!";
            return field;
        }
        set
        {
            field = value;
        }
    }
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.Write(ThisIsMyMessageToMyMaster);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        ThisIsMyMessageToMyMaster = reader.ReadString();
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(32);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.tileCollide = false;
        Projectile.light = 0.6f;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 240;
        Projectile.ignoreWater = true;
    }

    public override void AI()
    {
        base.AI();
        if(Main.netMode != NetmodeID.Server)
        {
            if(_characterPositionData == null)
            {
                Main.QueueCheckMonolithsAction(() =>
                {
                    var pos = new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
                    _characterPositionData = MessageRocketUtils.Parse(Main.spriteBatch, ThisIsMyMessageToMyMaster, pos);
                });
            }
        //    MessageRocketUtils.RequireData();
        }


        if(Main.myPlayer == Projectile.owner)
        {
            CameraTargetSystem.SetLingerTime(180);
            CameraTargetSystem.AddTarget(Projectile.Center);
        }

        switch (State)
        {
            case AIState.GetReady:
                AI_GetReady();
                break;
            case AIState.LiftOff:
                AI_LiftOff();
                break;
        }
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        Projectile.rotation += _shakeOffset;
        Lighting.AddLight(Projectile.Bottom, new Vector3(0.5f));
    }


    public override bool ShouldUpdatePosition()
    {
        if (State == AIState.GetReady)
            return false;
        return true;
    }

    void Switch(AIState state)
    {
        Timer = 0;
        State = state;
        Projectile.netUpdate = true;
    }

    void AI_GetReady()
    {
        Timer++;
        if (Timer == 1)
        {
            var litSound = AssetReferences.Assets.Sounds.RefreshNAmbience.FireworkLit.Asset with { PitchVariance = 0.5f };
            SoundEngine.PlaySound(litSound, Projectile.position);
        }
        if (Timer % 4 == 0)
        {
            _shakeOffset = Rnd.NextFloat(-0.2f, 0.2f);
            _shakePositionOffset = Rnd.NextVector2Circular(4, 4);
            MakeFireParticle();
        }

        Projectile.velocity.X = 0;
        if (Timer >= GetReadyTime)
        {
            Switch(AIState.LiftOff);
        }
    }

    void MakeFireParticle()
    {
        var pos = Projectile.Bottom;
        pos.X += Rnd.NextFloat(-8, 8);
        var vel = new Vector2(0, 3);
        ParticleUtils.ElementalMagic.CreateFlameParticle(pos, vel, 0, 
            Rnd.NextFloat(0.15f, 0.3f),
            Rnd.NextFloat(60, 90));

        if (Rnd.NextBool(3))
        {
            pos = Projectile.Bottom;
            pos.X += Rnd.NextFloat(-24, 24);
            vel = new Vector2(0, 3);
            ParticleUtils.ElementalMagic.CreateFireSmoke(pos, vel, 0,
                Rnd.NextFloat(0.05f, 0.15F),
                Rnd.NextFloat(60, 90));
        }
    }

    void AI_LiftOff()
    {
        Timer++;
        _shakeOffset = 0;
        _shakePositionOffset = Vector2.Zero;
        if (Projectile.velocity.Y > LiftOffSpeed && Timer < BlastOffTime - 30)
        {
            Projectile.velocity.Y -= Acceleration;
        }
        else
        {
            Projectile.velocity.Y *= 0.96F;
        }
        Projectile.velocity.X = 0;
        if (Timer % 2 == 0)
        {
            MakeFireParticle();
        }

        if (Timer >= BlastOffTime)
        {
            Explode();
        }
    }

    void Explode()
    {
        var explodeSound = AssetReferences.Assets.Sounds.RefreshNAmbience.Firework1.Asset with { PitchVariance = 0.5f };
        SoundEngine.PlaySound(explodeSound, Projectile.position);
        FXUtil.ShakeCamera(Projectile.Center, 1024, 16);
        var fx = FXUtil.GlowCircleBoom(Projectile.Center, Color.Red, Color.DarkRed, Color.Black, 25, baseSize: 0.22F);
        fx.VectorScale *= 3;

        for (var i = 0; i < 64; i++)
        {
            PS.RoughSmoke.Spawn(new()
            {
                position = Projectile.Center,
                timeLeft = 120,
                scale = 0.3f,
                color = Color.DarkGray * 0.1f,
            });
        }

        for (var i = 0; i < 512; i++)
        {
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = Projectile.Center,
                velocity = Rnd.NextVector2Circular(25, 25),
                innerColor = DrawUtilities.Prismatic.ToVector4(),
                outerColor = DrawUtilities.Prismatic.ToVector4(),
                timeLeft = Main.rand.Next(60, 260),
                scale = new Vector2(Main.rand.NextFloat(0.5f, 2f)),
                velocityPerTickMult = Rnd.NextFloat(0.78f, 0.96f),
            });
        }

        foreach (var p in _characterPositionData)
        {
            var p2 = p - new Vector2(Main.screenWidth * 0.5f, Main.screenHeight * 0.5f);
            p2 *= 3f;
            var startPosition = Projectile.Center;
            var endPosition = startPosition + p2;
            ParticleUtils.Generic.CreateFireworkStar(startPosition, endPosition, 120, 70 + Rnd.Next(0, 36));
        }

        Projectile.Kill();
    }

    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.Red with {  A = 0 }, Color.Transparent, 0.2f);
        var drawer = Projectile.Drawer;

        drawer.worldPosition += _shakePositionOffset;
        Main.spriteBatch.Draw(drawer);
        return false;
    }
}
