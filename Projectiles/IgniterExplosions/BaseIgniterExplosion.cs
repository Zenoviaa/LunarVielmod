using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Common.IgnitersNPowders;
using Stellamod.Common.Pixelation;
using Stellamod.Helpers;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Projectiles.IgniterExplosions
{
    public abstract class BaseIgniterExplosion : ModProjectile
    {
        private int _frame;
        private float _frameCounter;
        private bool _start;
        private ref float Timer => ref Projectile.ai[0];
        public virtual int FrameCount { get; }

        public float FrameSpeed { get; set; }
        public float DrawScale { get; set; }

        public virtual bool BlackIsTransparency => true;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Type] = FrameCount;
        }


        public override void SetDefaults()
        {
            base.SetDefaults();
            DrawScale = 2f;
          //  FrameSpeed = 1f;
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            SetExplosionDefaults();
            float f = FrameCount;
            if (FrameSpeed == 0)
            {
                FrameSpeed = 1f;
            }

            float length = f * (1f / (float)FrameSpeed);
            Projectile.timeLeft = (int)length;
        }

        public virtual void SetExplosionDefaults()
        {

        }
        public virtual void Start() { }
        public override void AI()
        {
            base.AI();
            Timer++;
            if (!_start)
            {
                Start();
                _start = true;

                Player owner = Main.player[Projectile.owner];
                IgniterPlayer igniterPlayer = owner.GetModPlayer<IgniterPlayer>();
                if (igniterPlayer.hasLifesteal)
                {
                    owner.Heal(1);
                    if (this.OwnedByLocalClient())
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileID.VampireHeal, 16, 0, Projectile.owner);
                    }
                }
            }

            Projectile.frame = _frame;
            AI_Animate();
        }

        private void AI_Animate()
        {
            _frameCounter += FrameSpeed;
            if (_frameCounter >= 1f)
            {
                _frameCounter = 0;
                _frame++;
            }
        }

        protected virtual void DrawPixelExplosion(SpriteBatch spriteBatch, Vector2 screenPos)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawPos = Projectile.Center - screenPos;
            Color drawColor = Color.White;
            if (BlackIsTransparency)
                drawColor.A = 0;

            Rectangle animationFrame = texture.GetFrame(_frame, FrameCount);
            spriteBatch.Draw(texture, drawPos, animationFrame, drawColor, Projectile.rotation, animationFrame.Size() / 2, DrawScale, SpriteEffects.None, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawPixelExplosion);
            return false;
        }
    }
}
