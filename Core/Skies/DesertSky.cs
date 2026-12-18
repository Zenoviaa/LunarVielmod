using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Helpers;
using System;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace Stellamod.Core.Skies
{
    [Autoload(Side = ModSide.Client)]
    public class DesertFog : ModSystem
    {
        float _windSpeed;
        Vector2 _parallax;
        Vector2 _lastCameraPos;
        public static float fogAlpha;
        public override void Load()
        {
            base.Load();
            On_Main.DrawSurfaceBG += DrawFogInFrontOfBG;
        }
        public override void PostUpdateDusts()
        {
            base.PostUpdateDusts();

            if (Main.myPlayer != Main.LocalPlayer.whoAmI)
                return;

            var targetAlpha = Main.LocalPlayer.ZoneDesert ? 1 : 0f;
            if (!LunarVeilClientConfig.Instance.SkiesToggle)
                targetAlpha *= 0;
            fogAlpha = MathHelper.Lerp(fogAlpha, targetAlpha, 0.1f);
            Parallax();

            Wind();
        }
        private void Wind()
        {
            _windSpeed += 0.0025f;// Main.WindForVisuals * 0.005f;
            _windSpeed = _windSpeed % 10f;
        }

        private void Parallax()
        {
            Vector2 parallaxAmt = new Vector2(1.5f, 0.25f);
            Vector2 refPosition = Main.Camera.UnscaledPosition;
            Vector2 diff = _lastCameraPos - refPosition;
            _parallax += diff * parallaxAmt;
            _lastCameraPos = refPosition;
        }
        private void DrawFogInFrontOfBG(On_Main.orig_DrawSurfaceBG orig, Main self)
        {
            orig(self);
            var alpha = fogAlpha;
            if (alpha < 0.05f)
                return;

            var spriteBatch = Main.spriteBatch;
            var texture = AssetReferences.Assets.NoiseTextures.Clouds5.Asset;
            var colorMapTexture = AssetReferences.Assets.NoiseTextures.ColorMapYellow.Asset;
            MiscShaderData eff = ShaderRegistry.CloudsDesertShader;
            if (!Main.dayTime)
                eff = ShaderRegistry.CloudsDesertNightShader;
            eff.UseImage1(texture);
            eff.UseImage2(colorMapTexture);
            eff.Shader.Parameters["uImageOffset"].SetValue(-_parallax * 0.0011f);


            float opacity = !Main.dayTime ? 0.06f : 1.0f;
            eff.Shader.Parameters["uIntensity"].SetValue(opacity * alpha);
            eff.Shader.Parameters["uProgress"].SetValue(0.15f);
            eff.Shader.Parameters["uTime"].SetValue(_windSpeed / 32f);
            eff.Shader.Parameters["uColorMapSection"].SetValue(0.2f);
            eff.Shader.Parameters["uColorMap"].SetValue(colorMapTexture.Value);
            eff.Apply();
            using(spriteBatch.Ctx(spriteBatch.Parameters with { effect = eff.Shader }))
            {
                spriteBatch.Draw(texture.Value, Vector2.Zero, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.White * 0.3f * alpha, 0, Vector2.Zero, 2, SpriteEffects.None, 0);

            }
         

        }
    }

}