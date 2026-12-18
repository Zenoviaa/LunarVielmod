using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Helpers;
using Stellamod.Visual.Particles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.Bases
{
    public class BaseHitEffect : ModProjectile
    {
        private int _frameCounter;
        private int _frameTick;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
        }

        public override void SetDefaults()
        {
            Projectile.width = 192;
            Projectile.height = 192;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = 110;
            Projectile.timeLeft = 900;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            Projectile.scale = 1f;
        }

        public override bool PreAI()
        {
            Projectile.ai[0]++;
            Projectile.alpha -= 40;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;

            if (Projectile.ai[0] <= 1)
            {
                //  FXUtil.GlowFragmentParticle(Projectile.Center, Main.rand.NextVector2Circular(4, 4), Color.White, Color.LightGray, Color.Black, true);
                var pos2 = Projectile.Center;
                for (var i = 0; i < 3; i++)
                {
                    var vel = Projectile.velocity * 1.5f;
                    vel = vel.RotatedByRandom(0.3F);
                    vel *= MRand.NextFloat(0.5f, 1f);
                    if (vel.Length() > 12)
                        vel = vel.Resize(12);
                    var pos = pos2;
                    pos += MRand.NextVector2Circular(12, 12);
                    PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
                    {
                        position = pos,
                        velocity = vel,
                        timeLeft = 60,
                        scale = new Vector2(MRand.NextFloat(1f, 2f)),
                        color = Color.White.ToVector4(),
                        innerColor = Color.White.ToVector4(),
                        outerColor = Color.DarkBlue.ToVector4(),
                        velocityPerTickMult = 0.9f
                    });
                }

                Vector2 spawnPoint = pos2 + MRand.NextVector2Circular(8, 8);
                Vector2 velocity = MRand.NextVector2Circular(0, 1);
                LegacyParticle.NewParticle<StrikeParticle>(spawnPoint, velocity, Color.White);
                LegacyParticle.NewParticle<Strike2Particle>(spawnPoint, velocity, Color.White);
                Projectile.rotation = MRand.NextFloat(0, MathHelper.TwoPi);
            }


            Projectile.frameCounter++;


            if (++_frameTick >= 3)
            {
                _frameTick = 0;
                if (++_frameCounter >= 7)
                {
                    Projectile.active = false;
                    _frameCounter = 0;
                }
            }
            return true;
        }
        void DrawPixelated(SpriteBatch sb, Vector2 sp)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Vector2 drawPosition = Projectile.Center - Main.screenPosition;

            float width = 192 * 2;
            float height = 192 * 2;
            Vector2 origin = new Vector2(width / 2, height / 2);
            int frameSpeed = 3;
            int frameCount = 7;
            sb.Draw(texture, drawPosition,
                texture.AnimationFrame(ref _frameCounter, ref _frameTick, frameSpeed, frameCount, false),
                Color.White, Projectile.rotation, origin, 0.15f, SpriteEffects.None, 0f);

        }
        public override bool PreDraw(ref Color lightColor)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawPixelated);
            return false;
        }

        public override void OnKill(int timeLeft)
        {

        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
        public override bool ShouldUpdatePosition()
        {
            return false;
        }
    }
}