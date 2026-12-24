using Stellamod.Content.Biomes;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Fable;

public class FableBiomePlayer : ModPlayer
{
    int RandomX => Main.rand.Next(-512, Main.screenWidth + 512);
    public override void PostUpdateMiscEffects()
    {
        base.PostUpdateMiscEffects();
        if (!Player.ZoneWitchesFable)
            return;
        if (!Main.hasFocus)
            return;

        if (!Main.dayTime)
        {
            if (Main.rand.NextBool(32))
            {
                var pos = Vector2.Zero;
                pos.Y += Main.screenHeight;
                pos.X += RandomX;
                var vel = new Vector2(2, 0);
                vel *= Main.rand.NextFloat(0.5f, 2f);
                if (Main.rand.NextBool(2))
                {
                    pos.X += Main.screenWidth;
                    vel.X *= -1;
                }

                FableParticles.Lantern.Spawn(new()
                {
                    timeLeft = 1600,
                    color = Color.White,
                    position = pos,
                    velocity = vel,
                    scale = Main.rand.NextFloat(0.4f, 1f)
                });
            }

            if (Main.rand.NextBool(32))
            {
                var pos = Vector2.Zero;
                pos.Y += Main.screenHeight;
                pos.X += RandomX;
                var vel = new Vector2(2, 0);
                vel *= Main.rand.NextFloat(0.5f, 2f);
                if (Main.rand.NextBool(2))
                {
                    pos.X += Main.screenWidth;
                    vel.X *= -1;
                }

                FableParticles.MiniLantern.Spawn(new()
                {
                    timeLeft = 1600,
                    color = Color.White,
                    position = pos,
                    velocity = vel,
                    scale = Main.rand.NextFloat(0.4f, 1f) * 0.5F
                });
            }

            if (Main.rand.NextBool(100))
            {
                var pos = Vector2.Zero;
                pos.Y += Main.screenHeight;
                pos.X += RandomX;
                var vel = new Vector2(2, 0);
                vel *= Main.rand.NextFloat(0.5f, 2f);
                if (Main.rand.NextBool(2))
                {
                    pos.X += Main.screenWidth;
                    vel.X *= -1;
                }

                FableParticles.BigLantern.Spawn(new()
                {
                    timeLeft = 1600,
                    color = Color.White,
                    position = pos,
                    velocity = vel,
                    scale = Main.rand.NextFloat(0.6f, 1f)
                });
            }
        }

        var divMain = 128;
        var divSmall = 64;
        if (!Main.dayTime)
        {
            divMain *= 3;
            divSmall *= 3;
        }
        //Spawn particles
        if (Main.rand.NextBool(divMain))
        {
            var pos = Vector2.Zero;
            pos.Y += Main.rand.Next(0, Main.screenHeight);
            var vel = new Vector2(4, 0);
            vel *= Main.rand.NextFloat(0.5f, 2f);
            if(Main.rand.NextBool(2))
            {
                pos.X += Main.screenWidth;
                vel.X *= -1;
            }

            FableParticles.Witch.Spawn(new()
            {
                timeLeft = 400,
                color = Color.DarkGray,
                position = pos,
                velocity = vel,
                scale = Main.rand.NextFloat(0.4f, 1f)
            });
        }

        if (Main.rand.NextBool(divSmall))
        {
            var pos = Vector2.Zero;
            pos.Y += Main.rand.Next(0, Main.screenHeight / 2);
            var vel = new Vector2(2, 0);
            vel *= Main.rand.NextFloat(0.5f, 2f);
            if (Main.rand.NextBool(2))
            {
                pos.X += Main.screenWidth;
                vel.X *= -1;
            }

            FableParticles.MiniWitch.Spawn(new()
            {
                timeLeft = 400,
                color = Color.DarkGray,
                position = pos,
                velocity = vel,
                scale = Main.rand.NextFloat(0.4f, 1f)
            });
        }
    }
}
