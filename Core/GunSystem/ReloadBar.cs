using Stellamod.Core.Shaders;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ModLoader;


namespace Stellamod.Core.GunSystem
{
    public class ReloadBar : ModProjectile
    {
        public override string Texture => AssetReferences.Assets.Textures.UI.ReloadSystem.ReloadBar.KEY;
        private ref float Timer => ref Projectile.ai[0];
        private ref float FailTimer => ref Projectile.ai[1];
        private Player Owner => Main.player[Projectile.owner];
        private GunHoldPlayer GunHoldPlayer => Owner.GetModPlayer<GunHoldPlayer>();
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 1;
            Projectile.height = 1;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            base.AI();
            Timer++;
            if (Timer == 1)
            {
                SoundStyle gunTossSound = AssetRegistry.Sounds.Gun.GunToss;
                gunTossSound.PitchVariance = 0.2f;
                SoundEngine.PlaySound(gunTossSound);
            }
            if (GunHoldPlayer.isReloading)
            {
                Projectile.timeLeft = 2;
            }
            if (GunHoldPlayer.doFailAnimation)
            {
                FailTimer = 30;
                GunHoldPlayer.doFailAnimation = false;
            }

            Vector2 offset = Vector2.Zero;
            if (FailTimer > 0)
            {
                offset = Main.rand.NextVector2Circular(16, 16);
                FailTimer--;
            }
            Projectile.Center = Owner.Center + new Vector2(0, 64) + offset;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D reloadBar = TextureAssets.Projectile[Type].Value;//ModContent.Request<Texture2D>(Texture).Value;


            Texture2D reloadHandle = ModContent.Request<Texture2D>(Texture + "_Handle").Value;

            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 drawOrigin = reloadBar.Size() / 2f;


            float width = reloadBar.Width;
            float offset = MathHelper.Lerp(-width / 2f, width / 2f, GunHoldPlayer.reloadRatio);

            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.Restart(effect: SpriteWhiteShader.Instance.Effect);
            spriteBatch.Draw(reloadBar, drawPos - Vector2.UnitX * 2, null, Color.White, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            spriteBatch.Draw(reloadBar, drawPos + Vector2.UnitX * 2, null, Color.White, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            spriteBatch.Draw(reloadBar, drawPos - Vector2.UnitY * 2, null, Color.White, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            spriteBatch.Draw(reloadBar, drawPos + Vector2.UnitY * 2, null, Color.White, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);



            spriteBatch.Draw(reloadHandle, drawPos + new Vector2(offset, 0) - Vector2.UnitX * 2, null, Color.White, Projectile.rotation, reloadHandle.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);

            spriteBatch.Draw(reloadHandle, drawPos + new Vector2(offset, 0) + Vector2.UnitX * 2, null, Color.White, Projectile.rotation, reloadHandle.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            spriteBatch.Draw(reloadHandle, drawPos + new Vector2(offset, 0) - Vector2.UnitY * 2, null, Color.White, Projectile.rotation, reloadHandle.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            spriteBatch.Draw(reloadHandle, drawPos + new Vector2(offset, 0) + Vector2.UnitY * 2, null, Color.White, Projectile.rotation, reloadHandle.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            spriteBatch.RestartDefaults();
            spriteBatch.Draw(reloadBar, drawPos, null, Color.White, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);

            Vector2 drawScale = Vector2.One;
            drawScale.X = GunHoldPlayer.marginOfError / GunHoldPlayer.reloadTime;
            spriteBatch.Draw(reloadBar, drawPos, null, Color.Green, Projectile.rotation, drawOrigin, drawScale, SpriteEffects.None, 0);


            spriteBatch.Draw(reloadHandle, drawPos + new Vector2(offset, 0), null, Color.White, Projectile.rotation, reloadHandle.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
