
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Common.Shaders;
using Stellamod.Common.Particles;
using Stellamod.Common.Pixelation;
using Stellamod.Helpers;
using Stellamod.Trails;
using Stellamod.Visual.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Fable.BossesFB.JackTheScholar.Projectiles
{
    public class LaughingBomb : ModProjectile
    {
        private ref float Timer => ref Projectile.ai[0];
        private float _scale;
        private Player _target;
        private Color _outlineColor;
        private Vector2 InitialVelocity;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Type] = 12;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            base.AI();
            Timer++;
            if (Timer == 1)
            {
                InitialVelocity = Projectile.velocity;
            }

            Projectile.rotation = Projectile.velocity.X * 0.05f;
            if (Timer % 12 == 0)
            {
                Vector2 vel = Vector2.Zero;
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Torch, vel, Scale: 1);
                d.noGravity = true;
            }
            if (Timer % 6 == 0)
            {
                Vector2 vel = Vector2.Zero;
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8, 8), DustID.Torch, vel, Scale: 1);
                d.noGravity = true;
            }
            if (Timer < 30)
            {
                _scale = MathHelper.Lerp(0f, 1f, Easing.InCubic(Timer / 30f));
                Projectile.velocity *= 0.94f;
            }

            if (Timer < 30 && _target == null)
            {
                _target = PlayerHelper.FindClosestPlayer(Projectile.Center, maxDetectDistance: 1024);
            }
            if (Timer > 30 && Timer < 60)
            {
                Projectile.velocity *= 1.03f;
            }

            if (_target != null && Timer < 130)
            {
                float degreesRotate = 5;
                float length = Projectile.velocity.Length();
                float targetAngle = Projectile.Center.AngleTo(_target.Center - new Vector2(0, 128));
                Vector2 newVelocity = Projectile.velocity.ToRotation().AngleTowards(targetAngle, MathHelper.ToRadians(degreesRotate)).ToRotationVector2() * length;
                Projectile.velocity = newVelocity;
            }
            _outlineColor = Color.Lerp(Color.Transparent, Color.Yellow, ExtraMath.Osc(0f, 1f, speed: 32));
            if (Timer > 130)
            {
                Projectile.velocity *= 0.93f;
            }

            if (Timer >= 60)
            {
                //Starting heating up
                _scale += 0.001f;
            }
            AI_Visuals();
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            for (int i = 0; i < 14; i++)
            {
                Dust.NewDustPerfect(Projectile.position, DustID.GoldCoin, (Vector2.One * Main.rand.Next(1, 12)).RotatedByRandom(19.0), 0, default, 4f).noGravity = true;
            }
            for (int i = 0; i < 12; i++)
            {
                Dust.NewDustPerfect(Projectile.position, DustID.Torch, (Vector2.One * Main.rand.Next(1, 12)).RotatedByRandom(25.0), 0, default, 6f).noGravity = true;
            }

            float num = 8;
            for (int i = 0; i < num; i++)
            {
                float f = i;
                float progress = f / num;
                float rot = progress * MathHelper.TwoPi;
                Vector2 velocity = rot.ToRotationVector2() * 8;
                int laughingBlastType = ModContent.ProjectileType<LaughingBlast>();
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, laughingBlastType, Projectile.damage, Projectile.knockBack, Projectile.owner);
                for(int j = 0; j < 4; j++)
                    LegacyParticle.NewParticle<EmberParticle>(Projectile.Center, velocity.RotatedByRandom(0.5f));
            }


            FXUtil.GlowCircleBoom(Projectile.Center, Color.White, Color.Yellow, Color.Red);
            FXUtil.ShakeCamera(Projectile.Center, 1024, 16);
            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.position);
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundMiss, Projectile.position);
        }

        private void AI_Visuals()
        {
            DrawHelper.AnimateTopToBottom(Projectile, 4);
        }
        public float WidthFunction(float completionRatio)
        {

            return MathHelper.SmoothStep(32, 0, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.Yellow, Color.Red, completionRatio) * MathHelper.Lerp(0.6f, 0f, completionRatio);
        }


        private void DrawFlameTrail(GraphicsDevice gDevice)
        {
            var laserShader = ShaderContent.GetInstance<FixedRichLaserShader>();
            laserShader.OuterColor = Color.Red;
            laserShader.InnerColor = Color.Yellow;
            laserShader.LaserColor = Color.LightGoldenrodYellow;
            TrailDrawer.Draw(Projectile.oldPos, ColorFunction, WidthFunction, laserShader, Projectile.Size * 0.5f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            PixelationManager.QueuePrimitivesDrawAction(DrawFlameTrail);
            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Vector2 drawOrigin = texture.Size() / 2f;
            Color drawColor = Color.White.MultiplyRGB(lightColor);
            float drawRotation = Projectile.rotation;
            float drawScale = _scale;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            if (Timer > 60f)
            {
                float progress = (Timer - 60) / 120f;
                float range = 4 * progress;
                drawPos += Main.rand.NextVector2Circular(range, range);
            }

            this.Outline(_outlineColor, ref lightColor);
            spriteBatch.Draw(texture, drawPos, Projectile.Frame(), drawColor, drawRotation, Projectile.Frame().Size() / 2f, drawScale, SpriteEffects.None, 0);
            return false;
        }

        public override void PostDraw(Color lightColor)
        {
            base.PostDraw(lightColor);
            float drawScaleMult = MathHelper.Lerp(0.4f, 1.4f, (Timer - 60f) / 120f);
            Texture2D dimLightTexture = ModContent.Request<Texture2D>("Stellamod/Assets/NoiseTextures/DimLight").Value;
            float drawScale = 1f * drawScaleMult;
            SpriteBatch spriteBatch = Main.spriteBatch;
            int chance = (int)MathHelper.Lerp(16, 1, (Timer - 60f) / 120f);
            for (int i = 0; i < 7; i++)
            {
                Color glowColor = Main.rand.NextBool(chance) ? Color.LightGoldenrodYellow : new Color(85, 45, 15);
                glowColor *= 0.5f;
                glowColor.A = 0;
                Vector2 drawPos = Projectile.Center - Main.screenPosition;
                drawPos += Main.rand.NextVector2Circular(4, 4);
                spriteBatch.Draw(dimLightTexture, drawPos, null, glowColor,
                    Projectile.rotation, dimLightTexture.Size() / 2f, drawScale * VectorHelper.Osc(0.75f, 1f, speed: 32, offset: Projectile.whoAmI), SpriteEffects.None, 0f);
            }
            if (chance == 1)
            {
                Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
                Vector2 drawOrigin = texture.Size() / 2f;
                Color drawColor = Color.Black;
                float drawRotation = Projectile.rotation;
                float s = _scale * 0.9f;
                Vector2 drawPos = Projectile.Center - Main.screenPosition;
                spriteBatch.Draw(texture, drawPos, Projectile.Frame(), drawColor, drawRotation, Projectile.Frame().Size() / 2f, s, SpriteEffects.None, 0);
            }
        }
    }
}
