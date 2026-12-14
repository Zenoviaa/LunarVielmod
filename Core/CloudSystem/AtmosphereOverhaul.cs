using MonoMod.Cil;
using Stellamod.Content.Areas.SpecialTiles.EffectTiles;
using Stellamod.Core.LunarLightingSystem;
using Stellamod.Core.Shaders;
using System;
using Terraria;

using Terraria.ModLoader;

namespace Stellamod.Core;


[Autoload(Side = ModSide.Client)]
public class AtmosphereOverhaul : ModSystem
{
    bool _hasSpawnedConstellations;
    CoolerCloudsSmall _coolerCloudsSmall = new();
    CoolerClouds _coolerClouds = new();
    CoolerStars _coolerStars = new();
    ConstellationStars _constellationStars = new();
    MistyClouds _mistyClouds = new();
    MistyClouds _mistyCloudsBack = new();
    CloudBit _cloudBit = new();
    static short[] _gradientIndices = DrawUtilities.PrepareIndicesForDrawing(1);
    static VertexPositionColor[] _gradientVertices = new VertexPositionColor[4];

    public static AtmosphereOverhaul Instance { get; private set; }
    public static Color ColorOfBackgroundDepthFade { get; private set; }
    public static Color ColorOfTheClouds { get; private set; }
    public static float BackgroundDarkness { get; private set; }
    public override void Load()
    {
        base.Load();
        On_Cloud.UpdateClouds += RemoveClouds;
        On_Main.DrawSurfaceBG += DrawNewClouds;
        On_Main.DrawStarsInBackground += RemoveStars;
        On_Main.DrawInfernoRings += RenderFogOverPlayers;
        On_Main.DoDraw_Tiles_NonSolid += RenderFogBehindPlayers;
        On_Main.DoDraw_WallsTilesNPCs += RenderFogBehindTiles;
        IL_Main.DoDraw += DrawSkyGradient;
        _coolerCloudsSmall.Load(Mod);
        _coolerClouds.Load(Mod);
        _coolerStars.Load(Mod);
        _constellationStars.Load(Mod);
        _cloudBit.Load(Mod);
        _mistyClouds.Load(Mod);
        _mistyCloudsBack.Load(Mod);
        _mistyCloudsBack.isBack = true;
        Instance = this;
    }

    private void RenderFogBehindTiles(On_Main.orig_DoDraw_WallsTilesNPCs orig, Main self)
    {
        if (!Main.gameMenu)
        {
            if (_mistyCloudsBack.IsActive())
                _mistyCloudsBack.Draw(Main.spriteBatch, Main.screenPosition);
        }
        orig(self);
    }

    public override void Unload()
    {
        base.Unload();
        _coolerCloudsSmall.Unload();
        _coolerClouds.Unload();
        _coolerStars.Unload();
        _constellationStars.Unload();
        _mistyClouds.Unload();
        _cloudBit.Unload();
        _mistyCloudsBack.Unload();
        Instance = null;
    }
    private void RenderFogBehindPlayers(On_Main.orig_DoDraw_Tiles_NonSolid orig, Main self)
    {

        orig(self);

    }

    private void RenderFogOverPlayers(On_Main.orig_DrawInfernoRings orig, Main self)
    {
        orig(self);
        if (Main.gameMenu)
            return;
        if(_cloudBit.Length > 0 || _mistyClouds.IsActive())
            _mistyClouds.DrawWithBits(Main.spriteBatch, Main.screenPosition, _cloudBit);
    }

    public static float GetDarkness()
    {
        return BackgroundDarkness;
    }
    public static int GetStarryTimeLeft()
    {
        int tl;
        if (Main.dayTime)
        {
            tl = (int)MathHelper.Lerp(100, 0, ((float)Main.time / (float)Main.dayLength) / 0.15f);
        }
        else
        {
            tl = 60;
        }
        return tl;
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
        if (cursor.TryGotoNext(x => x.MatchLdstr("Sepia")))
        {
            if (cursor.TryGotoNext(x => x.MatchCall<Main>($"{nameof(Main.DrawStarsInBackground)}")))
            {
                if (cursor.TryGotoPrev(x => x.MatchCallvirt<SpriteBatch>($"{nameof(SpriteBatch.End)}")))
                {
                    cursor.Index -= 2;
                    cursor.EmitDelegate(DrawNewSky);
                }
            }
        }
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
        using (sb.Ctx(sb.Parameters with { effect = betterYGradient.Shader }))
        {
            var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
            drawer.dstRect = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
            drawer.drawOrigin = Vector2.Zero;
            drawer.color = Color.White * dayGradienStrength;
            sb.Draw(drawer);
        }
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
    Vector2 NextConstellationPosition()
    {
        var pos = Vector2.Zero;
        pos.X = MRand.NextFloat(0f, Main.screenWidth);
        pos.Y = MRand.NextFloat(0f, Main.screenHeight * 0.5F);
        return pos;
    }
    public override void PostUpdateDusts()
    {
        base.PostUpdateDusts();
        DisableClouds();
        _mistyClouds.Update();
        _mistyCloudsBack.Update();
        _cloudBit.Update();
        if (!LunarVeilClientConfig.Instance.SkiesToggle)
            return;

        if (Main.GameUpdateCount % 24 == 0)
        {
            _coolerClouds.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 1200,
                depth = MRand.NextFloat(0.1f, 0.3f)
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
        if (!Main.dayTime && Main.GameUpdateCount % 1 == 0)
        {
            _coolerStars.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 200,
            });
        }

        if (!Main.dayTime && !_hasSpawnedConstellations)
        {
            //roll constelaltions
            int numConstellations = 2;
            var constellations = ConstellationSystem.NewConstellations(numConstellations);
            for(var n = 0; n < constellations.Count; n++)
            {
                var constellation = constellations[n];
                var rootPosition = NextConstellationPosition();
                for(var j = 0; j < constellation.Offsets.Length; j++)
                {
                    var nextPosition = Vector2.Zero;
                    bool noLine = false;
                    if(j == constellation.Offsets.Length - 1)
                    {
                        noLine = true;
                    }
                    else
                    {
                        nextPosition = rootPosition + constellation.Offsets[j + 1];
                    }
                    _constellationStars.Spawn(new()
                    {
                        position = rootPosition + constellation.Offsets[j],
                        nextPosition = nextPosition,
                        noLine = noLine,
                        timeLeft = 600,
                    });
                }
            }
            
            _hasSpawnedConstellations = true;
        }
        if (Main.dayTime)
        {
            _hasSpawnedConstellations = false;
        }
        _coolerClouds.Update();
        _coolerCloudsSmall.Update();
        _coolerStars.Update();
        _constellationStars.Update();

        var targetCloudColor = Main.ColorOfTheSkies;
        if (!Main.dayTime)
            targetCloudColor = Color.Lerp(targetCloudColor, Color.White, 0.1f);
        var top = Main.dayLength / 4;
        if(Main.dayTime && Main.time < top)
        {
            var ratio = (float)Main.time / (float)top;
            targetCloudColor = Color.Lerp(targetCloudColor, Color.White, ratio);
        }
        ColorOfTheClouds = Color.Lerp(ColorOfTheClouds, targetCloudColor, 0.1f);

        var gradient = LunarLightingRenderer.GetDayGradient();
        var depthFadeColor = Color.Lerp(Main.ColorOfTheSkies, gradient.TopColor,  LunarLightingRenderer.GetDayGradientStrength());
        ColorOfBackgroundDepthFade = Color.Lerp(ColorOfBackgroundDepthFade, depthFadeColor, 0.1f);

        float targetDarkness;
        if (Main.dayTime)
        {
            float t = (float)Main.time;
            float dayLength = (float)Main.dayLength;
            float inTime = dayLength * 0.1f;

            float outTime = dayLength * 0.6f;
            float inRatio = t / inTime;
            float outRatio = (t - outTime) / inTime;

            if (t < inTime)
            {
                targetDarkness = MathHelper.Lerp(1f, 0f, inRatio);
            } else if(t > outTime)
            {

                targetDarkness = MathHelper.Lerp(0f, 1f, outRatio);
            }
            else
            {
                targetDarkness = 0;
            }

        }
        else
        {
            targetDarkness = 1;
        }

        BackgroundDarkness = MathHelper.Lerp(BackgroundDarkness, targetDarkness, 0.1f);
    }

    public static void NewBit(Vector2 rootWorldPosition, Vector2 velocity)
    {
        Instance._cloudBit.Spawn(new()
        {
            position = rootWorldPosition,
            velocity = velocity,
            scale = new Vector2(MRand.NextFloat(0.5f, 1f)),
            timeLeft = 90,
        });
    }

    public static void NewMist(Vector2 rootWorldPosition)
    {
        Instance._mistyClouds.Spawn(new()
        {
            position = rootWorldPosition,
            scale = new Vector2(MRand.NextFloat(0.6f, 1f), MRand.NextFloat(0.6f, 1f)),
            timeLeft = 480,
            depth = MRand.NextFloat(0f, 1f),
        });
    }
    public static void NewBackMist(Vector2 rootWorldPosition)
    {
        Instance._mistyCloudsBack.Spawn(new()
        {
            position = rootWorldPosition,
            scale = new Vector2(MRand.NextFloat(0.6f, 1f), MRand.NextFloat(0.6f, 1f)),
            timeLeft = 480,
            depth = MRand.NextFloat(0f, 1f),
        });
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
            if (_constellationStars.Length > 0)
                _constellationStars.Draw(Main.spriteBatch, Main.screenPosition);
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
