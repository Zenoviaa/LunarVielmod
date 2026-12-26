using Stellamod.Core.Palettes;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.Shaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.ElementalEnchantmentSystem;

[Autoload(Side = ModSide.Client)]
public class PhantasmalFaintSwordRenderer : ModSystem
{
    public static readonly List<PixelTarget.PrimitivesDrawAction> PrimitiveDraws = new();
    public static readonly List<PixelTarget.SpritebatchDrawAction> SpriteDraws = new();

    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += RenderFaintSmoke;
        On_Main.DrawProjectiles += ResetDraws;
    }

    private void ResetDraws(On_Main.orig_DrawProjectiles orig, Main self)
    {
        SpriteDraws.Clear();
        PrimitiveDraws.Clear();
        orig(self);

    }

    private void RenderFaintSmoke(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;
        if (Main.mapFullscreen)
            return;

        if(SpriteDraws.Count > 0 || PrimitiveDraws.Count > 0)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawPhantasmalFaintness, DrawLayer.OverNPCsAdditive);
        }
        
    }
   

    void DrawPhantasmalFaintness(SpriteBatch sb, Vector2 sp)
    {
        sb.EndOut(out var oldParameters);
        
        using var rt = RT.Context(RenderTargets.ScreenTarget);
        using(RT.Clear(rt, Color.Transparent))
        {
            sb.GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            for (var i = 0; i < PrimitiveDraws.Count; i++)
            {
                PrimitiveDraws[i](sb.GraphicsDevice);
            }
            sb.Begin(oldParameters);
            for (var i = 0; i < SpriteDraws.Count; i++)
            {
                SpriteDraws[i](sb, sp);
            }
            sb.End();
        }


        PalettizerShader palettizerShader = PalettizerShader.Instance;
        palettizerShader.PaletteTexture = PaletteAssets.FromPaletteFile(PaletteAssets.SPRINGWATER).Value.ColorAtlas;//PaletteHelper.GetColorSpectrum("MoonspiralTower.pal");
        palettizerShader.Progress = 1f;
        palettizerShader.ImageSize = new Vector2(131, 312) * 4f;
        palettizerShader.DitherAlpha = 0.125f;

        sb.Begin(oldParameters with {  matrix = Matrix.Identity, effect = palettizerShader });
        sb.Draw(rt, Vector2.Zero, Color.White * 1f);
        sb.End();
        sb.Begin(oldParameters);
    }
}
