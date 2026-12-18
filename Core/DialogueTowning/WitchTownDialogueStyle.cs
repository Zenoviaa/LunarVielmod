using Stellamod.Core.Rendering.RTs;
using Terraria;

namespace Stellamod.Core.DialogueTowning;

public record struct WitchTownDialogueStyle : 
    IBoxStyle, 
    IButtonStyle
{
    public void Update()
    {

    }
    private void DrawV1(RenderTargetHandle output, SpriteBatch spriteBatch, Rectangle boxRect)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.Dialogue.WitchTownBackground.Asset);
        drawer.sourceRect = boxRect;
      
        drawer.worldPosition = Main.screenPosition;

        var topLeft = boxRect.TopLeft();
        var topRight = boxRect.TopRight();
        var bottomRight = boxRect.BottomRight();

        drawer.worldPosition += topLeft;
        drawer.drawOrigin = Vector2.Zero;
        drawer.color = Color.DarkGray;
        var pass = AssetReferences.Assets.Effects.Dialogue.WitchTownPanel.CreatePixelPass();
        pass.Parameters.time = -Main.GlobalTimeWrappedHourly * 0.015f;
        pass.Apply();
        using(RT.Clear(output, Color.Transparent))
        {
            using (new SpritebatchContext(spriteBatch, SpritebatchParams.InWorldAndZoomed() with
            {
                matrix = Matrix.identity,
                effect = pass.Shader,
                samplerState = SamplerState.PointWrap
            }))
            {
                spriteBatch.Draw(drawer);


            }


        }

    }

    public void Render(RenderTargetHandle output, SpriteBatch spriteBatch, Rectangle rectangle)
    {
        DrawV1(output, spriteBatch, rectangle);
    }

    public void RenderMini(RenderTargetHandle output, SpriteBatch spriteBatch, Quad<VertexPositionColorTexture> quad)
    {
        var topLeft = quad.vertices[0].Position.XY();
        var bottomRight = quad.vertices[3].Position.XY();

        var size = bottomRight - topLeft;
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.Dialogue.WitchTownBackground.Asset);
        drawer.dstRect = new Rectangle((int)topLeft.X, (int)topLeft.Y, (int)size.X, (int)size.Y);
        var pass = AssetReferences.Assets.Effects.Dialogue.WitchTownPanel.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using (new SpritebatchContext(spriteBatch, SpritebatchParams.InWorldAndZoomed() with
        {
            matrix = Matrix.identity,
            effect = pass.Shader
        }))
        {
            spriteBatch.Draw(drawer);

        }
    }

    public void RenderButton(DialogueButtonDrawParameters buttonDrawParameters)
    {
        var drawer = buttonDrawParameters.NameTagDrawer;
        var a = drawer.color.A;

        var alpha = (float)a / 255F;
        var size = AssetReferences.Assets.Textures.UI.Dialogue.WitchTownButtonBackground.Asset.Value.Size();
        var diff = drawer.Size / size;

        drawer.texture = AssetReferences.Assets.Textures.UI.Dialogue.WitchTownButtonBackground.Asset.Value;
        drawer.CenterOrigin();
        drawer.color = Color.White * alpha;
        drawer.scale *= diff;
        buttonDrawParameters.SpriteBatch.Draw(drawer);
        //throw new System.NotImplementedException();
    }
}
