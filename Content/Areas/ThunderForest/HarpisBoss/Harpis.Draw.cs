using Stellamod.Common.Shaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{
    void DrawGlint(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        var glint = AssetReferences.Assets.GlowMasks.MagicCastSparkle.Asset;
        var drawer = SpritebatchDrawer.FromTextureWhite(glint);
        drawer.worldPosition = NPC.Center;
        drawer.color = Color.Lerp(Color.Orange, Color.SkyBlue, _glintAlpha) * ExtraMath.Osc(0.5f, 1f, speed: 16) * _glintAlpha;
        drawer.color.A = 0;
        drawer.scale = Vector2.Lerp(new Vector2(2.4F), Vector2.Zero, _glintAlpha);
        drawer.rotation = MathHelper.TwoPi * _glintAlpha;
        spriteBatch.Draw(drawer);
    }
    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (_afterImageAlpha > 0.05f)
        {
            var drawInfo = NPC.GetAnimatorDrawInfo(drawColor);
            for (var i = 0; i < NPC.oldPos.Length; i++)
            {

                var ratio = (float)i / (float)NPC.oldPos.Length;
                var afDrawInfo = drawInfo;
                var op = NPC.oldPos[i];
                var posToDraw = op + NPC.Size * 0.5f;
                afDrawInfo.rotation = NPC.oldRot[i];
                afDrawInfo.worldPosition = posToDraw;
                afDrawInfo.color = Color.Lerp(Color.SkyBlue, Color.Transparent, ratio) * 0.06f * _afterImageAlpha;
                afDrawInfo.color.A = 0;

                var offset = afDrawInfo.drawOrigin - this.AseAnimator.centerDrawOrigin;
                afDrawInfo.worldPosition += offset;
                Main.spriteBatch.Draw(afDrawInfo);
            }

            /*
           using(new SpritebatchContext(spriteBatch, spriteBatch.Parameters with {  effect = SpriteWhiteShader.Instance }))
            {
                for (var i = 0; i < NPC.oldPos.Length; i++)
                {

                    var ratio = (float)i / (float)NPC.oldPos.Length;
                    var afDrawInfo = drawInfo;
                    var op = NPC.oldPos[i];
                    var posToDraw = op + NPC.Size * 0.5f;
                    afDrawInfo.rotation = NPC.oldRot[i];
                    afDrawInfo.worldPosition = posToDraw;
                    afDrawInfo.color = Color.Lerp(new Color(74, 152, 213), new Color(24, 68, 171), ratio) * _afterImageAlpha * 0.4f;
                    afDrawInfo.color *= MathHelper.Lerp(1f, 0f, ratio);
                    //afDrawInfo.color.A = 0;
                    var offset = afDrawInfo.drawOrigin - this.AseAnimator.centerDrawOrigin;
                    afDrawInfo.worldPosition += offset;
                    Main.spriteBatch.Draw(afDrawInfo);
                }
            }*/

        }

        NPC.DrawAnimator(spriteBatch, drawColor );
        DrawGlint(spriteBatch, screenPos, drawColor);
        if (_bowlingBallInHand)
        {
            var pos = NPC.Center;
            pos.X += NPC.spriteDirection * -48;
            pos.Y -= 32;

            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.ThunderForest.Harpis.HarpisEgg.Asset, pos);
            drawer.VerticalFrame(1, 2);
            drawer.CenterOrigin();
            drawer.rotation = ExtraMath.Osc(-0.1f, 0.1f, speed: 3);
            Main.spriteBatch.Draw(drawer);
        }

        OutlineRenderer.Queue(DrawOutline);
        return false;
    }

    void DrawOutline(SpriteBatch spriteBatch)
    {
        NPC.DrawAnimator(spriteBatch, _outliner.outlineColor );
    }

}
