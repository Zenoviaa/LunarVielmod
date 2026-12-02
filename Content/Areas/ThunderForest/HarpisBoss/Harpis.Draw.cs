using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{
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
                afDrawInfo.color = Color.Lerp(Color.SkyBlue, Color.Transparent, ratio) * 0.15f;
                afDrawInfo.color.A = 0;

                var offset = afDrawInfo.drawOrigin - this.AseAnimator.centerDrawOrigin;
                afDrawInfo.worldPosition += offset;
                Main.spriteBatch.Draw(afDrawInfo);
            }
        }

        NPC.DrawAnimator(spriteBatch, drawColor );
        OutlineRenderer.Queue(DrawOutline);
        return false;
    }

    void DrawOutline(SpriteBatch spriteBatch)
    {
        NPC.DrawAnimator(spriteBatch, _outliner.outlineColor );
    }

}
