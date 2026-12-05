using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Content.Items.MoonlightMagic.Elements;
using Stellamod.Common.Particles;
using Stellamod.Helpers;
using Stellamod.Visual.Particles;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Items.MoonlightMagic.Enchantments.Nature
{
    public class SlothEnchantment : BaseEnchantment
    {

        private Vector2 _spawnPos;
        public override void SetDefaults()
        {
            base.SetDefaults();
            time = 30;

        }

        public override void SetMagicDefaults()
        {
            base.SetMagicDefaults();
            _spawnPos = Projectile.Center;
        }

        public override void AI()
        {
            base.AI();

            //Count up
            Countertimer++;

            //If greater than time then start homing, we'll just swap the movement type of the projectile
            if (Countertimer < time)
            {


                Projectile.Center = _spawnPos;
            }

            if (Countertimer == time)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector2 spawnPoint = Projectile.Center + Main.rand.NextVector2Circular(8, 8);
                    Vector2 velocity = Main.rand.NextVector2Circular(8, 8);
                    LegacyParticle.NewParticle<WhiteFlowerParticle>(spawnPoint, velocity, Color.White);
                    LegacyParticle.NewParticle<MusicParticle>(spawnPoint, velocity, Color.White);
                }
            }

        }

        public override int GetElementType()
        {
            return ModContent.ItemType<NaturalElement>();
        }
    }
}
