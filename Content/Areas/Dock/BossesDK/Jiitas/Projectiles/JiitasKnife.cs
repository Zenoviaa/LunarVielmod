using Microsoft.Xna.Framework;
using Stellamod.Assets;
using Stellamod.Core;
using Stellamod.Core.Effects.Trails;
using Stellamod.Core.Pixelation;
using Stellamod.Helpers;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Stellamod.Content.Areas.Dock.BossesDK.Jiitas.Projectiles
{
    public class JiitasKnife : ScarletProjectile,
        IDrawToRenderTarget
    {
        public SlashTrailer Trailer { get; set; }
        private ref float Timer => ref Projectile.ai[0];
        float RotOffset
        {
            get
            {
                var ratio = EasingFunction.OutSine(Timer / 50f);
                var radians = MathHelper.Lerp(MathHelper.TwoPi * 3, 0, ratio);
                return radians;
            }
        }
        float Scale
        {
            get
            {
                var ratio = EasingFunction.OutSine(Timer / 16f);
                return MathHelper.Lerp(0f, 1f, ratio);
            }
        }

        private Vector2 ShootVelocity;
        public override void SetDefaults()
        {
            base.SetDefaults();
            TrailCacheLength = 64;
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.hostile = false;
        }

        public override void AI()
        {
            base.AI();

            Timer++;
            if (Timer == 1)
            {
                ShootVelocity = Projectile.velocity;
                SoundStyle soundStyle = AssetRegistry.Sounds.Jiitas.JiitasKnifeThrow;
                soundStyle.PitchVariance = 0.2f;
                SoundEngine.PlaySound(soundStyle, Projectile.position);

                FXUtil.GlowCircleBoom(Projectile.Center,
                  innerColor: Color.White,
                  glowColor: Color.LightGray,
                  outerGlowColor: Color.DarkGray, duration: 12, baseSize: 0.03f);
            }

            if (Timer < 60)
            {
                Projectile.velocity = Vector2.Zero;
            }

            Projectile.rotation = ShootVelocity.ToRotation();

            if (Timer == 10)
            {
                for (float i = 0; i < 4; i++)
                {
                    float progress = i / 4f;
                    float rot = progress * MathHelper.ToRadians(360);
                    rot += Main.rand.NextFloat(-0.5f, 0.5f);
                    Vector2 offset = rot.ToRotationVector2() * 24;
                    var particle = FXUtil.GlowCircleLongBoom(Projectile.Center,
                        innerColor: Color.White,
                        glowColor: Color.LightGray,
                        outerGlowColor: Color.DarkGray,
                        baseSize: Main.rand.NextFloat(0.035f, 0.065f),
                        duration: Main.rand.NextFloat(15, 25));
                    particle.Rotation = rot + MathHelper.ToRadians(45);
                }
            }

            if(Timer >= 60)
            {
                Projectile.hostile = true;
            }
            if (Timer == 60)
            {
                SoundStyle soundStyle = AssetRegistry.Sounds.Jiitas.JiitasKnifeSlash;
                soundStyle.PitchVariance = 0.2f;
                SoundEngine.PlaySound(soundStyle, Projectile.position);
                Projectile.velocity = ShootVelocity;
                Projectile.extraUpdates = 24;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Trailer ??= new SlashTrailer();
            Trailer.DrawTrail(ref lightColor, OldCenterPos);
            var drawer = Projectile.Drawer;
            drawer.rotation += RotOffset;
            drawer.scale = new Vector2(Scale);
            Main.spriteBatch.Draw(drawer);

            if(Timer > 50 && Timer < 60)
            {
                var t = (Timer - 50);
                var r = EasingFunction.QuadraticBump(t / 10F);
                var flashDrawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.Star3.Asset);
                flashDrawer.worldPosition = Projectile.Center;
                flashDrawer.worldPosition += Projectile.rotation.ToRotationVector2().Resize(19);
                flashDrawer.color = Color.White * r;
                flashDrawer.color.A = 0;
                flashDrawer.scale = new Vector2(0.2f);
                Main.spriteBatch.Draw(flashDrawer);
            }
   
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            SoundStyle shotSound = AssetRegistry.Sounds.Jiitas.JiitasGunShot;
            shotSound.PitchVariance = 0.2f;
            SoundEngine.PlaySound(shotSound, Projectile.position);

            //IMPACT EFFECT
            FXUtil.ShakeCamera(Projectile.position, 1024, 2);
            FXUtil.GlowCircleBoom(Projectile.Center,
                innerColor: Color.White,
                glowColor: Color.LightGray,
                outerGlowColor: Color.DarkGray, duration: 25, baseSize: 0.03f);

            for (float f = 0; f < 4; f++)
            {
                Dust.NewDustPerfect(Projectile.Center, DustID.GemDiamond,
                    (Vector2.One * Main.rand.NextFloat(0.2f, 5f)).RotatedByRandom(19.0), 0, Color.White, Main.rand.NextFloat(1f, 3f)).noGravity = true;
            }

            for (float i = 0; i < 8; i++)
            {
                float progress = i / 4f;
                float rot = progress * MathHelper.ToRadians(360);
                rot += Main.rand.NextFloat(-0.5f, 0.5f);
                Vector2 offset = rot.ToRotationVector2() * 24;
                var particle = FXUtil.GlowCircleLongBoom(Projectile.Center,
                    innerColor: Color.White,
                    glowColor: Color.LightGray,
                    outerGlowColor: Color.DarkGray,
                    baseSize: Main.rand.NextFloat(0.025f, 0.05f),
                    duration: Main.rand.NextFloat(15, 25));
                particle.Rotation = rot + MathHelper.ToRadians(45);
            }
        }

        void DrawOutline(SpriteBatch sb)
        {
            var drawer = Projectile.Drawer;
            drawer.color = Projectile.hostile ? Color.Red : Color.Yellow;
            drawer.rotation += RotOffset;
            drawer.scale = new Vector2(Scale);
            sb.Draw(drawer);
        }

        public void DrawToRenderTargets()
        {
            OutlineRenderer.Queue(DrawOutline);
        }
    }
}
