using Microsoft.Xna.Framework.Graphics.PackedVector;
using Stellamod.Assets;
using Stellamod.Common.Shaders;
using Stellamod.Common.Pixelation;
using Stellamod.Common.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static tModPorter.ProgressUpdate;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;

public class HarpisBowlingBall : ModProjectile
{
    Vector2 _startPoint;
    bool _playedSound = false;
    float _t;
    float _timer;
    float RotationSpeed => 0.24F;
    ref float ArcHeight => ref Projectile.ai[0];
    ref float Timer => ref Projectile.ai[1];
    ref float Speed => ref Projectile.ai[2];
    float NumSwarm => 32;
    float FeatherCount => 9;
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEgg.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.Write(_t);
        writer.Write(_timer);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _t = reader.ReadSingle();
        _timer = reader.ReadSingle();
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 2;
        Projectile.SetTrailCacheLength(16);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.timeLeft = 120;
        Projectile.light = 1f;
        Projectile.ignoreWater = true;
    }
    public override bool ShouldUpdatePosition()
    {
        if(Timer >= 1)
        {
            return true;
        }
        return false;
    }

    public override void AI()
    {
        base.AI();
        if(Timer <= 0)
        {
            var t = ModContent.ProjectileType<HarpisBowlingAlley>();
            foreach (var proj in Main.ActiveProjectiles)
            {
                if (proj.type == t)
                {
                    proj.ai[2] = _t;
                }
            }
            if (_t == 0)
            {
                _startPoint = Projectile.Center;
                _startPoint.Y -= 40;
            }
            _timer++;

            _t += MathHelper.Lerp(Speed * 0.5f, Speed, EasingFunction.InSine(_timer / 30f));
            var pos = HarpisCommon.GetArcPoint(_startPoint, Projectile.velocity, ArcHeight, _t);
            pos.Y -= MathHelper.Lerp(0, 128, EasingFunction.QuickOutSlowIn(_t / 0.2f));
            pos.Y -= 24;
            Projectile.Center = pos;

            if (!_playedSound && _t >= 0.2f)
            {
                HarpisCommon.PlayBowlingLandSound(Projectile.Center);
                _playedSound = true;
            }
            var dir = (Projectile.velocity.X < Projectile.Center.X) ? -1 : 1;
            Projectile.rotation += dir * RotationSpeed;
            Projectile.frame = 1;
            if (_t >= 1)
            {
                var pos1 = HarpisCommon.GetArcPoint(_startPoint, Projectile.velocity, ArcHeight, 1f);
                var pos2 = HarpisCommon.GetArcPoint(_startPoint, Projectile.velocity, ArcHeight, 0.95F);
                var vel = (pos1 - pos2).Resize(16);
                Projectile.velocity = vel;
                Timer = 1;
                //Projectile.Kill();
            }
        }
        else
        {

            Timer++;
            if(Timer >= 30)
            {
                Projectile.Kill();
            }
            Projectile.velocity.Y += 0.75F;
            var dir = (Projectile.velocity.X < Projectile.Center.X) ? -1 : 1;
            Projectile.rotation += dir * RotationSpeed;
            Projectile.frame = 1;
        }

    }
    public override bool PreDraw(ref Color lightColor)
    {
        DrawUtilities.DrawBasicGlow(Main.spriteBatch, Projectile.Center, 0.25f, Color.DarkOrange * ExtraMath.Osc(0.5f, 1f, speed: 6));
        PixelationManager.QueuePrimitivesDrawAction(DrawTrail, DrawLayer.OverNPCs);
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelTrail, DrawLayer.OverNPCsAdditive);
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.DarkOrange with { A = 0 }, Color.Transparent, 0.14f);
        var drawer = Projectile.Drawer;
        Main.spriteBatch.Draw(drawer);
        return false;
    }
    void BurstIntoBird()
    {
        SoundEngine.PlaySound(SoundID.DD2_WyvernHurt, Projectile.Center);
        for (var i = 0; i < 16; i++)
        {
            var pos = Projectile.Center + MRand.NextVector2Circular(64, 64);
            var vel = (pos - Projectile.Center) * 0.04f;
            HarpisCommon.MakeFeatherParticle(pos, vel);
        }

        HarpisCommon.PlayBirdSummonSound(Projectile.Center);

        if (this.OwnedByLocalClient())
        {
            var firer = ProjFirer.From<HarpisEggBird>(Projectile);
            firer.velocity = -Vector2.UnitY * 12;
            firer.velocity = firer.velocity.RotatedByRandom(1.5F);
            firer.New();
        }
    }
    void NineWayFeathers()
    {
        if (MultiplayerHelper.IsHost)
        {
            var speed = 8;
            var firer = ProjFirer.From<HarpisDeadlyFeather>(Projectile);
            firer.position.Y -= 24;
            for (var i = 0F; i < FeatherCount; i++)
            {
                var ratio = i / FeatherCount;
                firer.velocity = Vector2.UnitY.RotatedBy(MathHelper.TwoPi * ratio) * speed;

                firer.New();
            }

            firer = ProjFirer.From<HarpisEggBoom>(Projectile);
            firer.New();
        }
    }

    void MakeSwarm()
    {
        if (MultiplayerHelper.IsHost)
        {
            var p1 = HarpisCommon.GetArcPoint(_startPoint, Projectile.velocity, ArcHeight, 0.95F);
            var p2 = HarpisCommon.GetArcPoint(_startPoint, Projectile.velocity, ArcHeight, 1f);
            var dir = (p2 - p1);
            dir = dir.Resize(15);
            var firer = ProjFirer.From<HarpisEgg>(Projectile);
            firer.ai1 = 2;
            for (var n = 0F; n < NumSwarm; n++)
            {
                var vel = dir;
                vel.X *= MRand.NextFloat(-1.6f, 1.6f);
                firer.velocity = vel;
                firer.velocity.Y -= MRand.NextFloat(0f, 6F);
                //firer.velocity.Y -= 6;
                firer.New();
            }
        }
    }

    void KillBall()
    {
        var t = ModContent.ProjectileType<HarpisBowlingAlley>();
        foreach(var proj in Main.ActiveProjectiles)
        {
            if(proj.type == t)
            {
                proj.ai[2] = 1;
            }
        }
    }
    public float WidthFunction(float completionRatio)
    {
        float baseWidth = 36;
        return MathHelper.SmoothStep(baseWidth, 16, completionRatio);
    }

    public Color ColorFunction(float completionRatio)
    {
        var c = Color.Lerp(Color.White, Color.Transparent, completionRatio)  * 0.7f;

        return c;
    }

    private void DrawPixelTrail(GraphicsDevice graphicsDevice)
    {
        var shader = BasicLaserAlphaShader.Instance;
        float alpha = MathHelper.Lerp(0.15F, 0f, EasingFunction.InOutSine((float)Projectile.timeLeft / 60f));
        shader.InnerColor = Color.Lerp(Color.LightGray, Color.Black, alpha);
        shader.OuterColor = Color.Lerp(Color.DarkGray, Color.Black, alpha);
        shader.LaserTexture = AssetReferences.Assets.LaserTextures.Aura.Asset;
        TrailDrawer.Draw(Main.spriteBatch, Projectile.oldPos, ColorFunction, WidthFunction, shader, Projectile.Size * 0.5f);
    }

    private Color DashTrailColorFunction(float completionRatio)
    {
        return Color.Lerp(Color.White, Color.Transparent, completionRatio) ;
    }

    private float DashTrailWidthFunction(float completionRatio)
    {
        return MathHelper.SmoothStep(32, 16, completionRatio);
    }

    void DrawTrail(GraphicsDevice gDevice)
    {
        BasicLaserShader laserShader = BasicLaserShader.Instance;
        laserShader.LaserTexture = AssetManager.LaserTextures.SplittingTrail;
        laserShader.InnerColor = Color.White;
        laserShader.OuterColor = Color.DarkGray;
        TrailDrawer.Draw(Projectile.oldPos, DashTrailColorFunction, DashTrailWidthFunction, laserShader, Projectile.Size * 0.5f);
    }

    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        BurstIntoBird();
        NineWayFeathers();
        KillBall();
        MakeSwarm();
        HarpisCommon.PlayBowlingHitSound(Projectile.Center);
        FXUtil.ShakeCamera(Projectile.Center, 1024, 24);
    }

}

public class HarpisBowlingAlley : ModProjectile
{
    float[] Rails
    {
        get
        {
            if(field == null)
            {
                field = new float[(int)NumFeathers];
            }
            return field;
        }
    }
    float[] DeathTimers
    {
        get
        {
            if(field == null)
            {
                field = new float[(int)NumFeathers];
            }
            return field;
        }
    }
    float NumFeathers => 24;
    public override string Texture => AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisDeadlyFeather.KEY;
    ref float ArcHeight => ref Projectile.ai[0];
    ref float Timer => ref Projectile.ai[1];
    ref float NoBall => ref Projectile.ai[2];
    float EaseTime => 54;
    float EaseOutTime => 44F;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 2;
        ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4000;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.timeLeft = 240;
        Projectile.light = 0.2f;
        Projectile.ignoreWater = true;    
    }

    public override void AI()
    {
        base.AI();

        Timer++;
        if(Timer == 1)
        {
            for (var i = 0; i < DeathTimers.Length; i++)
            {
                ref var dt = ref DeathTimers[i];
                dt = -30;
            }
            for (var n = NumFeathers - 1; n >= 0; n--)
            {
                var progress = n / NumFeathers;
                var pos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress);
                var bottom = TileUtilities.FallToSolidTile(pos);
                Rails[(int)n] = Vector2.Distance(pos, bottom) / 16f;
            }
        }

        if(Timer % 8 == 0 && Timer < EaseTime)
        {
            var sound = AssetReferences.Assets.Sounds.Harpis.BuildABridge.Asset;
            SoundEngine.PlaySound(sound);
        }

        var upIndex = NoBall * DeathTimers.Length;
        for(var i = 0; i < DeathTimers.Length && i < upIndex; i++)
        {
            ref var dt = ref DeathTimers[i];
            dt++;
        }
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    Color ColorFunction(float ratio)
    {
        return Color.White;
    }

    float WidthFunction(float ratio) => 7;
    void DrawRailing(GraphicsDevice gDevice)
    {
        List<Vector2> points = new();
        for (var n = NumFeathers - 1; n >= 0; n--)
        {
            var progress = n / NumFeathers;
            var pos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress);
            pos.Y += ExtraMath.Osc(-4f, 4f, 3, n);
            points.Add(pos);
        }
        var pointArr = points.ToArray();
        var shader = BasicLaserAlphaShader.Instance;
        float alpha = MathHelper.Lerp(0.15F, 0f, EasingFunction.InOutSine((float)Projectile.timeLeft / 60f));
        shader.InnerColor = Color.Lerp(Color.LightGray, Color.Black, alpha);
        shader.OuterColor = Color.Lerp(Color.DarkGray, Color.Black, alpha);
        shader.LaserTexture = AssetReferences.Assets.NoiseTextures.GlowTrailNoBlack.Asset;
        shader.Time = 0;
        TrailDrawer.Draw(pointArr, ColorFunction, WidthFunction, shader);
    }

    float GetDeathProgress(int index)
    {
        return MathHelper.Lerp(1f, 0f, EasingFunction.InOutSine(DeathTimers[index] / 30f));
    }

    float GetFeatherRotation(int index)
    {
        int nextIndex = index + 1;
        var progress = (float)index / NumFeathers;
        var pInFront = (float)nextIndex / NumFeathers;
        var pos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress);
        var nextPosFR = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, pInFront + 0.001F);
        return (nextPosFR - pos).ToRotation();
    }

    void DrawRailing(SpriteBatch sb, Vector2 sp)
    {
        var railDrawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
        var railDrawer2 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);

        railDrawer2.LeftCenterOrigin();
        railDrawer2.rotation = MathHelper.PiOver2;


        var railDrawer3 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
        railDrawer3.LeftCenterOrigin();
        railDrawer3.rotation = -MathHelper.PiOver2;



        var fadeOutEasing = EasingFunction.InOutSine((float)Projectile.timeLeft / 30F);
        for (var n = NumFeathers - 1; n >= 0; n--)
        {
            var progress = n / NumFeathers;
            var pInFront = ((float)n + 1F) / NumFeathers; ;
            var t = Timer - n * 2;
            var tEasing = EasingFunction.InOutSine(t / EaseTime);
            tEasing *= fadeOutEasing;
            tEasing *= GetDeathProgress((int)n);

            var pos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress);
            pos.Y += ExtraMath.Osc(-4f, 4f, 3, n);

            var nextPos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress + 0.001F);
            nextPos.Y += ExtraMath.Osc(-4f, 4f, 3, n);

            var nextPosFR = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, pInFront + 0.001F);

            var d = Rails[(int)n];
            var bottom = pos + new Vector2(0, d * 16);
            var rot = GetFeatherRotation((int)n);
            railDrawer.worldPosition = Vector2.Lerp(bottom, pos, tEasing);
            railDrawer.rotation = rot;
            railDrawer.scale.X = Vector2.Distance(pos, nextPosFR) / 15F;
            railDrawer.scale.Y = 0.3f;
            railDrawer.scale *= tEasing;
            sb.Draw(railDrawer);


            railDrawer3.worldPosition = bottom;
            railDrawer3.scale.Y = 0.25f;
            railDrawer3.scale.X = d * tEasing;
            railDrawer3.color = Color.White;
            sb.Draw(railDrawer3);

        }
    }

    void DrawFeathers(SpriteBatch sb)
    {
        var drawer = Projectile.Drawer;

        var fadeOutEasing = EasingFunction.InOutSine((float)Projectile.timeLeft / 30F);

        for (var n = NumFeathers - 1; n >= 0; n--)
        {
            var progress = n / NumFeathers;
            var t = Timer - n * 2;
            var tEasing = EasingFunction.InOutSine(t / EaseTime);
            tEasing *= fadeOutEasing;
            tEasing *= GetDeathProgress((int)n);


            var pos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress);

            var d = Rails[(int)n];
            var bottom = pos + new Vector2(0, d * 16);

            pos = Vector2.Lerp(bottom, pos, tEasing);
            pos.Y += ExtraMath.Osc(-4f, 4f, 3, n);

            var nextPos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, progress + 0.001F);
            nextPos.Y += ExtraMath.Osc(-4f, 4f, 3, n);


            var rot = GetFeatherRotation((int)n) + MathHelper.PiOver4;
            drawer.color = Lighting.GetColor(pos.ToTileCoordinates());
            drawer.worldPosition = pos;
            drawer.rotation = rot;
            drawer.scale = Vector2.Lerp(Vector2.Zero, Vector2.One, tEasing);
           sb.Draw(drawer);
        }
    }
    public override bool PreDraw(ref Color lightColor)
    {
        PixelationManager.QueueSpritebatchDrawAction(DrawRailing, DrawLayer.OverWater);
        DrawLayerHooks.OverWaterDrawActions.Enqueue(DrawFeathers);

      //  DrawEggAtEnd();
        return false;
        //return base.PreDraw(ref lightColor);
    }

    void DrawEggAtEnd()
    {
        if (NoBall == 1)
            return;
        var pos = HarpisCommon.GetArcPoint(Projectile.Center, Projectile.velocity, ArcHeight, 1f);
        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEgg.Asset, pos);
        drawer.VerticalFrame(1, 2);
        drawer.CenterOrigin();
        drawer.rotation = ExtraMath.Osc(-0.1f, 0.1f, speed: 3);
        Main.spriteBatch.Draw(drawer);
    }
}
