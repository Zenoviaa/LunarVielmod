using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;

[Autoload(Side = ModSide.Client)]
public class PrismButterflyRenderer : ModSystem
{

    public static readonly List<Action<SpriteBatch, Vector2>> Draws = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += Draw;
    }

    private void Draw(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;
        if (Draws.Count <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(RenderButterflies);
    }

    void RenderButterflies(SpriteBatch sb, Vector2 sp)
    {
        var pass = AssetReferences.Assets.Effects.Niivi.PrismDust.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using (sb.Ctx(sb.Parameters with {  effect = pass.Shader }))
        {
            foreach (var draw in Draws)
            {
                draw(sb, sp);
            }
        }
    }
    public override void PreUpdateProjectiles()
    {
        base.PreUpdateProjectiles();
        Draws.Clear();
    }

    public static void PrepareForRendering(Action<SpriteBatch, Vector2> screenPosition)
    {
        Draws.Add(screenPosition);
    }
}


public class NiiviButterfly : ModProjectile,
    IDrawToRenderTarget
{
    enum AIState
    {
        Sining,
        Zap,
        SlowDown,
    }
    float _telegraphAlpha;

    float _inTimer;
    public override string Texture => AssetReferences.Assets.Textures.Illuria.NPCs.PrismButterfly.KEY;
    ref float Timer => ref Projectile.ai[0];
    AIState State
    {
        get => (AIState)Projectile.ai[1];
        set => Projectile.ai[1] = (float)value;
    }
    float InScale => EasingFunction.InOutSine(_inTimer / 45F);
    ref float ZapCount => ref Projectile.ai[2];
    float SlowDownTime => 70;
    float ZapTime => 140;
    float SiningSpeed => 0.1f;
    float SiningAmp => 5f;
    float Accel => 0.1f;
    float RisingSpeed => 6;
    float ZapSpeed => 14;
    float SiningOffset => Projectile.identity * 4;
    float SiningWaitTime => 48;

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(8);
        Main.projFrames[Type] = 9;
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = Projectile.height = 16;
        Projectile.hostile = true;
        Projectile.timeLeft = 600;
        Projectile.light = 0.8f;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
    }

    public override void AI()
    {
        base.AI();
        _inTimer++;
        if(Timer % 4 == 0)
        {
            MakePrismaticParticle(Projectile.Center, MRand.NextVector2Circular(1, 1));
        }
        _telegraphAlpha *= 0.96f;
        switch (State)
        {
            case AIState.Sining:
                AI_Sining();
                break;
            case AIState.Zap:
                AI_Zap();
                break;
            case AIState.SlowDown:
                AI_SlowDown();
                break;
        }
        DrawHelper.AnimateTopToBottom(Projectile, 4);
    }

    void MakePrismaticParticle(Vector2 pos, Vector2 velocity)
    {
        PS.PrismDust.Spawn(new()
        {
            position = pos,
            velocity = velocity,
            color = Color.White,
            scale = MRand.NextFloat(0.4f, 0.6f),
            timeLeft = 60,
        });
    }

    void SwitchState(AIState state)
    {
        State = state;
        Timer = 0;
        Projectile.netUpdate = true;
    }

    void AI_Sining()
    {
        Timer++;
        Projectile.extraUpdates = 0;

        var t = Timer * SiningSpeed + SiningOffset;
        Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, 
            MathF.Sin(t) * SiningAmp, Accel);
        Projectile.velocity.Y = MathHelper.Lerp(Projectile.velocity.Y, 
            -RisingSpeed + MathF.Cos(t) * 0.2f, Accel);

        var targetPlayer = PlayerHelper.FindClosestPlayer(Projectile.Center, 2048);
        if(targetPlayer != null)
        {
            //Slightly move towards the palyer
            var velToPalyer = (targetPlayer.Center - Projectile.Center);
            Projectile.velocity.X += velToPalyer.SafeNormalize(Vector2.Zero).X * 0.2f;
        }

        Projectile.rotation = Utils.AngleLerp(Projectile.rotation, Projectile.velocity.X * 0.05f, 0.1f);
        if(Timer >= SiningWaitTime && 
            targetPlayer != null && 
            targetPlayer.Top.Y < Projectile.Top.Y && Vector2.Distance(targetPlayer.Center, Projectile.Center) < 384)
        {
            SwitchState(AIState.Zap);
        }
    }

    void BurstEffect()
    {
        SoundStyle soundStyle = AssetReferences.Assets.Sounds.StormDragon_Wave.Asset;//new SoundStyle("Stellamod/Assets/Sounds/StormDragon_Wave");
        soundStyle.PitchVariance = 0.15f;
        soundStyle.Volume = 0.4f;
        SoundEngine.PlaySound(soundStyle, Projectile.position);

        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, Projectile.Center + Projectile.velocity, TriColorPalette.Moonly, new Vector2(5, 20));
        fac.particleCount *= 2;
        ParticleUtils.CreateSwirlingDustBurst(fac);

        fac.particleCount /= 3;
        fac.speedRange *= 0.5f;
        ParticleUtils.CreateSwirlingDustCircle(fac);
    }

    void AI_Zap()
    {
        Timer++;
        int zapTime = 90;
        if(Timer == 1)
        {
          //  PixelPrimitiveCircleFactory.CreateGenericInBoom(Projectile.Center, Color.White, Color.White, 24, 32);
        }
        if(Timer < zapTime)
        {
            _telegraphAlpha = EasingFunction.InOutSine(Timer / zapTime);
            Projectile.velocity *= 0.96f;
            var targetPlayer = PlayerHelper.FindClosestPlayer(Projectile.Center, 2048);
            if (targetPlayer != null)
            {
                //Slightly move towards the palyer
                var velToPalyer = (targetPlayer.Center - Projectile.Center);
                Projectile.velocity += velToPalyer.SafeNormalize(Vector2.Zero) * 0.08f;
            }
        }

        if (Timer == zapTime)
        {
            BurstEffect();
            var targetPlayer = PlayerHelper.FindClosestPlayer(Projectile.Center, 2048);
            if (targetPlayer != null)
            {
                //Slightly move towards the palyer
                var velToPalyer = (targetPlayer.Center - Projectile.Center);
                Projectile.velocity = velToPalyer.SafeNormalize(Vector2.Zero) * ZapSpeed;
            }
            ZapCount++;
        }

        Projectile.rotation = Utils.AngleLerp(Projectile.rotation, Projectile.velocity.X * 0.05f, 0.1f);
        Projectile.extraUpdates = 1;
        if (Timer >= ZapTime)
        {
            SwitchState(AIState.SlowDown);
        }
    }

    void AI_SlowDown()
    {
        Timer++;
        Projectile.velocity *= 0.96F;
        Projectile.rotation = Projectile.velocity.X * 0.05f;
        if (Timer >= SlowDownTime)
        {
            SwitchState(AIState.Sining);
        }
    }
    
    void DrawFairy(SpriteBatch sb, Vector2 sp)
    {
        DrawUtilities.DrawSpriteAfterImage(sb, Projectile, Color.White * 0.5F, Color.Transparent, 0.02f);

        var drawer = Projectile.Drawer;
        drawer.scale *= InScale;
        drawer.scale += new Vector2(_telegraphAlpha * 0.4f);
        if(_telegraphAlpha > 0.01f)
        {
            drawer.color = Color.Lerp(drawer.color, Color.White, ExtraMath.Osc(0f, 1f, speed: 16));
        }
        //The shader is handled outside of this function
        //we can assume the spritebatch is alr properly prepared
        sb.Draw(drawer);


    }

    void DrawStarTelegraph(SpriteBatch sb, Vector2 sp)
    {
        var texDrawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.FivePointedStar.Asset);
        texDrawer.worldPosition = Projectile.Center;
        texDrawer.rotation = Main.GlobalTimeWrappedHourly * 3;
        texDrawer.color = Color.Lerp(Color.White, Color.Red, ExtraMath.Osc(0f, 1f, speed: 32, Projectile.identity)) * 0.3f;
        // texDrawer.color.A = 0;
        texDrawer.scale = new Vector2(_telegraphAlpha * 0.5f);
        sb.Draw(texDrawer);
    }

    public override bool PreDraw(ref Color lightColor)
    {

        if (_telegraphAlpha > 0.03f)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawStarTelegraph);
 
        }
        return false;
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo info)
    {
        base.OnHitPlayer(target, info);
    }
    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        var fx = FXUtil.GlowCircleBoom(Projectile.Center, Color.White, DrawUtilities.Prismatic, DrawUtilities.Prismatic, 20, 0.12F);
        for(var i = 0; i < 16; i++)
        {
            PS.PrismDust.Spawn(new()
            {
                position = Projectile.Center,
                velocity = MRand.NextVector2Circular(15, 15),
                scale = MRand.NextFloat(0.2f, 0.5f),
                timeLeft = 54,
                color = Color.White
            });
        }
    }
    public void DrawToRenderTargets()
    {
        PrismButterflyRenderer.PrepareForRendering(DrawFairy);
    }
}
