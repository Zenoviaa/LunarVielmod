using Microsoft.Xna.Framework;
using Stellamod.Common.Particles;
using Stellamod.Common.XixianFlaskSystem;
using Stellamod.Content.CommonMaterials;

using Stellamod.Common.Particles;
using Stellamod.Items.Materials;
using Stellamod.Items.Ores;
using Stellamod.Visual.Particles;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Items.Insources
{
    public class ManaRegeneratingInsourceBuff : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            base.Update(player, ref buffIndex);
            if (player.statMana < player.statManaMax2)
            {
                player.statMana += 1;
            }

            if (MoonUtils.Rand.NextBool(10))
            {
                Vector2 position = player.Center + MoonUtils.Rand.NextVector2CircularEdge(64, 64);
                Vector2 velocity = player.Center - position;
                velocity *= 0.05f;
                PS.FallingDarkspaceStar.Spawn(new()
                {
                    position = position,
                    velocity = velocity,
                    color = Color.LightBlue,
                    timeLeft=180
                });
            }
        }
    }
    public class ManaRegeneratingInsource : InsourceItem
    {
        public override int GetAddedTime()
        {
            return 60 * 45;
        }
        public override void UseInsource(FlaskPlayer flaskPlayer)
        {
            base.UseInsource(flaskPlayer);
            flaskPlayer.Player.AddBuff(ModContent.BuffType<ManaRegeneratingInsourceBuff>(), 60 * 3);
        }

        public override void AddRecipes()
        {
            base.AddRecipes();
            this.RegisterBrew<GintzlMetal, BlankBrooch>();
        }
    }
}
