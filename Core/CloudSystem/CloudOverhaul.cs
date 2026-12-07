using MonoMod.Cil;
using Stellamod.Core.LunarLightingSystem;
using Stellamod.Core.Shaders;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core;
[Autoload(Side = ModSide.Client)]
public class CloudOverhaul : ModSystem
{
    CoolerCloudsSmall _coolerCloudsSmall = new();
    CoolerClouds _coolerClouds = new();
    CoolerStars _coolerStars = new();
    static short[] _gradientIndices = DrawUtilities.PrepareIndicesForDrawing(1);
    static VertexPositionColor[] _gradientVertices = new VertexPositionColor[4];

    public static Color ColorOfTheClouds { get; private set; }
    public override void Load()
    {
        base.Load();
        On_Cloud.UpdateClouds += RemoveClouds;
        On_Main.DrawSurfaceBG += DrawNewClouds;
        On_Main.DrawStarsInBackground += RemoveStars;
     
        IL_Main.DoDraw += DrawSkyGradient;
        _coolerCloudsSmall.Load(Mod);
        _coolerClouds.Load(Mod);
        _coolerStars.Load(Mod);
    }

    private void RemoveStars(On_Main.orig_DrawStarsInBackground orig, Main self, Main.SceneArea sceneArea, bool artificial)
    {
        if (LunarVeilClientConfig.Instance.SkiesToggle)
        {
            //New Draw();

        }
        else
        {
            orig(self, sceneArea, artificial);
        }
     
    }

    private void DrawSkyGradient(ILContext il)
    {
        var cursor = new ILCursor(il);
        if(cursor.TryGotoNext(x => x.MatchLdstr("Sepia")))
        {
            if(cursor.TryGotoNext(x => x.MatchCall<Main>($"{nameof(Main.DrawStarsInBackground)}")))
            {
                if(cursor.TryGotoPrev(x => x.MatchCallvirt<SpriteBatch>($"{nameof(SpriteBatch.End)}") ))
                {
                    cursor.Index -= 2;
                    cursor.EmitDelegate(DrawNewSky);
                }
            }
        }
        //throw new NotImplementedException();
    }
    static void DrawNewSky()
    {
        if (!LunarVeilClientConfig.Instance.SkiesToggle)
            return;
        var gradient = LunarLightingRenderer.GetDayGradient();
        float dayGradienStrength = LunarLightingRenderer.GetDayGradientStrength();
        var betterYGradient = AssetReferences.Assets.Effects.CrystalShaders.YGradient.CreatePixelPass();
        betterYGradient.Parameters.startColor = gradient.TopColor.ToVector3();
        betterYGradient.Parameters.endColor = gradient.BottomColor.ToVector3();
        betterYGradient.Apply();
        var sb = Main.spriteBatch;
        using (sb.Ctx(sb.Parameters with { effect = betterYGradient.Shader}))
        {
            var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
            drawer.dstRect = new Rectangle(0 , 0 , Main.screenWidth, Main.screenHeight);
            drawer.drawOrigin = Vector2.Zero;
            drawer.color = Color.White * dayGradienStrength;
            sb.Draw(drawer);
        }
    }

    public override void Unload()
    {
        base.Unload();
        _coolerCloudsSmall.Unload();
        _coolerClouds.Unload();
        _coolerStars.Unload();
    }
    static void PrepareGradientNoScreenPosition(Color top, Color bottom)
    {
        var start = Vector2.Zero;
        _gradientVertices[0] = new(new Vector3(start, 0), top);
        _gradientVertices[1] = new(new Vector3(start.X + Main.screenWidth, start.Y, 0), top);
        _gradientVertices[2] = new(new Vector3(start.X, start.Y + Main.screenHeight, 0), bottom);
        _gradientVertices[3] = new(new Vector3(start.X + Main.screenWidth, start.Y + Main.screenHeight, 0), bottom);
    }
    static void PrepareGradient(Color top, Color bottom)
    {
        var start = Main.screenPosition;
        _gradientVertices[0] = new(new Vector3(start, 0), top);
        _gradientVertices[1] = new(new Vector3(start.X + Main.screenWidth, start.Y, 0), top);
        _gradientVertices[2] = new(new Vector3(start.X, start.Y + Main.screenHeight, 0), bottom);
        _gradientVertices[3] = new(new Vector3(start.X + Main.screenWidth, start.Y + Main.screenHeight, 0), bottom);
    }

    Vector2 NextCloudSpawnPosition()
    {
        var pos = Vector2.Zero;
        pos.X = MRand.NextFloat(0f, Main.screenWidth);
        pos.Y = MRand.NextFloat(0f, Main.screenHeight);
        return pos;
    }

    public override void PostUpdateDusts()
    {
        base.PostUpdateDusts();
        DisableClouds();
        if (!LunarVeilClientConfig.Instance.SkiesToggle)
            return;

        if (Main.GameUpdateCount % 24 == 0)
        {
            _coolerClouds.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 1200,
                depth = MRand.NextFloat(0.1f, 1f)
            });
        }
        if (Main.GameUpdateCount % 8 == 0)
        {
            _coolerCloudsSmall.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 1200,
                depth = MRand.NextFloat(0.05f, 0.1f)
            });
        }
        if(!Main.dayTime && Main.GameUpdateCount % 8 == 0)
        {
            _coolerStars.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 200,
            });
        }
        _coolerClouds.Update();
        _coolerCloudsSmall.Update();
        _coolerStars.Update();
        var targetCloudColor = Main.ColorOfTheSkies;
        if (!Main.dayTime)
            targetCloudColor = Color.Lerp(targetCloudColor, Color.White, 0.1f);
        ColorOfTheClouds = Color.Lerp(ColorOfTheClouds, targetCloudColor, 0.1f);
    }

    void DisableClouds()
    {
        if (!LunarVeilClientConfig.Instance.SkiesToggle)
            return;

        Main.cloudBGActive = 0;
        Main.cloudBGAlpha = 0;
        for (var i = 0; i < Main.maxClouds; i++)
        {
            Main.cloud[i].active = false;
        }
    }

    private void DrawNewClouds(On_Main.orig_DrawSurfaceBG orig, Main self)
    {
        //All clouds should draw behind here
        //Keep in mind the sprite batch has started tho we can just use sb context to get a new one if we need

        if (!Main.gameMenu && LunarVeilClientConfig.Instance.SkiesToggle)
        {
            _coolerCloudsSmall.Draw(Main.spriteBatch, Main.screenPosition);
            _coolerClouds.Draw(Main.spriteBatch, Main.screenPosition);
            if (_coolerStars.Length > 0)
                _coolerStars.Draw(Main.spriteBatch, Main.screenPosition);
            PrepareGradient(Main.ColorOfTheSkies * 0f, Color.White * 0.25f * LunarLightingRenderer.GetDayGradientStrength());
            var gDevice = Main.spriteBatch.GraphicsDevice;
            gDevice.RasterizerState = RasterizerState.CullNone;
            var pass = AssetReferences.Assets.Effects.Generic.VertexGradient.CreatePrimitivesPass();
            pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
            pass.Apply();
            gDevice.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, _gradientVertices, 0, 4, _gradientIndices, 0, 2);
        }

        orig(self);
    }

    private void RemoveClouds(On_Cloud.orig_UpdateClouds orig)
    {
        if (LunarVeilClientConfig.Instance.SkiesToggle)
            return;

        orig();
        //throw new NotImplementedException();
    }
}
