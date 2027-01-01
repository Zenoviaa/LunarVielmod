using Stellamod.Core.Rendering.RTs;
using Stellamod.WorldG;
using System.Collections.Generic;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Stellamod.Core.MessageRocket;

[Autoload(Side = ModSide.Client)]
public class MessageRocketUtils : ModSystem
{
    public static Vector2[] Parse(
        SpriteBatch spriteBatch,
        string text, 
        Vector2 position)
    {
        var textAsset = FontAssets.DeathText.Value;
        using var drawToTarget = RT.Context(RenderTargets.ScreenTarget);
        var messageRocketCharacters = new List<Vector2>();
        using(RT.Clear(drawToTarget, Color.Transparent))
        {
            var size = textAsset.MeasureString(text);
            position.X -= size.X * 0.5f;
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);
            ChatManager.DrawColorCodedString(spriteBatch, textAsset, text, position, Color.White, 0, Vector2.Zero, Vector2.One, -1);
            spriteBatch.End();
        }
        //hmm
        //let's see if this works first
        var pixels = new Color[drawToTarget.Width * drawToTarget.Height];
        drawToTarget.Target.GetData(pixels);
        var points = new List<Vector2>();
        var i = 0;
        for (var x = 0; x < drawToTarget.Width; x++)
        {
            for (var y = 0; y < drawToTarget.Height; y++)
            {
                var pixelIndex = TextureUtilities.GetPixelIndex(drawToTarget.Width, x, y);
                var pixelColor = pixels[pixelIndex];
                if (pixelColor.A > 0 && i % 4 == 0)
                {
                    points.Add(new Vector2(x, y));
                }
                i++;
            }
        }

        return points.ToArray();
    }
}