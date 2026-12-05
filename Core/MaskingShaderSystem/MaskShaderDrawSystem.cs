using Terraria.Graphics.Shaders;

namespace Stellamod.Core.MaskingShaderSystem;

public interface IPreDrawMaskShader
{
    void PreDrawMask(SpriteBatch spriteBatch);
}

public interface IDrawMaskShader
{
    MiscShaderData GetMaskDrawShader();
    void DrawMask(SpriteBatch spriteBatch);
}
