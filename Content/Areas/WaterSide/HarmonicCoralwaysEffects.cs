
using Stellamod.Content.Biomes;
using Stellamod.Core.Particles;
using Stellamod.Visual.Particles;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.WaterSide;

public class HarmonicCoralwaysEffects : ModPlayer
{
    public override void PostUpdateMiscEffects()
    {
        base.PostUpdateMiscEffects();
        if (Main.myPlayer != Player.whoAmI)
            return;

        if (!Player.ZoneHarmonicCoralways)
            return;

        if (Player.ZoneDeepBelowCoralways)
            return;

        if (!MRand.NextBool(100))
            return;

        Rectangle spawnRect = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
        Vector2 pos = new Vector2();
        pos.X = Main.rand.NextFloat(Main.screenPosition.X, Main.screenPosition.X + Main.screenWidth);
        pos.Y = Main.rand.NextFloat(Main.screenPosition.Y, Main.screenPosition.Y + Main.screenHeight);
        PS.HarmonicBubble.Spawn(new()
        {
            position = pos,
            velocity = new Vector2(0, -1.2f),
            color = Color.White,
            scale = MRand.NextFloat(0.2f, 0.9f),
            timeLeft = 360
        });
        /*
        var bp = BubbleParticle.Spawn(pos, -Vector2.UnitY, Scale: Main.rand.NextFloat(0.4f, 0.8f));
        bp.gravity = 0;
        bp.longBubble = true;*/
    }
}
