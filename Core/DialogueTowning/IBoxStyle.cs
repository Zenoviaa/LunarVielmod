using Stellamod.Core.Rendering.RTs;

namespace Stellamod.Core.DialogueTowning;

/// <summary>
/// Used to draw over the dialogue box, any custom styles should be implemented here
/// </summary>
public interface IBoxStyle
{
    void Update();
    void RenderMini(RenderTargetHandle output, SpriteBatch spriteBatch, Quad<VertexPositionColorTexture> quad);
    void Render(RenderTargetHandle output, SpriteBatch spriteBatch, Rectangle rectangle);
}


/// <summary>
/// Draw parameters for a dialogue button
/// </summary>
/// <param name="SpriteBatch"></param>
/// <param name="DrawRectangle"></param>
/// <param name="HoverAlpha"></param>
public readonly record struct DialogueButtonDrawParameters(SpriteBatch SpriteBatch, SpritebatchDrawer NameTagDrawer);

public interface IButtonStyle
{
    /// <summary>
    /// Renders over top of the buttons
    /// </summary>
    /// <param name="buttonDrawParameters"></param>
    void RenderButton(DialogueButtonDrawParameters buttonDrawParameters);
}