using Stellamod.Assets;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using static Terraria.Main;

namespace Stellamod.Core.LunarLightingSystem;

public static class LightingHelper
{
    public static Vector2 GetSunPosition()
    {
        int num13 = screenWidth;
        int num14 = screenHeight;
        Vector2 zero = Vector2.Zero;
        if (num13 < 800)
        {
            int num15 = 800 - num13;
            zero.X -= (float)num15 * 0.5f;
            num13 = 800;
        }

        if (num14 < 600)
        {
            int num16 = 600 - num14;
            zero.Y -= (float)num16 * 0.5f;
            num14 = 600;
        }

        SceneArea sceneArea2 = default(SceneArea);
        sceneArea2.bgTopY = 0;
        sceneArea2.totalWidth = num13;
        sceneArea2.totalHeight = num14;
        sceneArea2.SceneLocalScreenPositionOffset = zero;
        SceneArea sceneArea3 = sceneArea2;
        var sceneArea = sceneArea3;

        Color sunColor = Color.Lerp(Color.White, Color.Yellow, 0.5f);
        Texture2D value = TextureAssets.Sun.Value;
        int num = moonType;
        if (!TextureAssets.Moon.IndexInRange(num))
            num = Utils.Clamp(num, 0, 8);

        Texture2D value2 = TextureAssets.Moon[num].Value;
        if (gameMenu)
        {
            ModMenu menu = MenuLoader.CurrentMenu;
            value = menu.SunTexture?.Value ?? value;
            value2 = menu.MoonTexture?.Value ?? value2;
        }

        int num2 = sceneArea.bgTopY;
        int num3 = (int)(time / 54000.0 * (double)(sceneArea.totalWidth + (float)(value.Width * 2))) - value.Width;
        int num4 = 0;
        float num5 = 1f;
        float rotation = (float)(time / 54000.0) * 2f - 7.3f;
        int num6 = (int)(time / 32400.0 * (double)(sceneArea.totalWidth + (float)(value2.Width * 2))) - value2.Width;
        int num7 = 0;
        float num8 = 1f;
        float num9 = (float)(time / 32400.0) * 2f - 7.3f;
        if (dayTime)
        {
            double num10;
            if (time < 27000.0)
            {
                num10 = Math.Pow(1.0 - time / 54000.0 * 2.0, 2.0);
                num4 = (int)((double)num2 + num10 * 250.0 + 180.0);
            }
            else
            {
                num10 = Math.Pow((time / 54000.0 - 0.5) * 2.0, 2.0);
                num4 = (int)((double)num2 + num10 * 250.0 + 180.0);
            }

            num5 = (float)(1.2 - num10 * 0.4);
        }
        else
        {
            double num11;
            if (time < 16200.0)
            {
                num11 = Math.Pow(1.0 - time / 32400.0 * 2.0, 2.0);
                num7 = (int)((double)num2 + num11 * 250.0 + 180.0);
            }
            else
            {
                num11 = Math.Pow((time / 32400.0 - 0.5) * 2.0, 2.0);
                num7 = (int)((double)num2 + num11 * 250.0 + 180.0);
            }

            num8 = (float)(1.2 - num11 * 0.4);
        }

        if (dayTime)
        {
            Vector2 position = new Vector2(num3, num4 + sunModY) + sceneArea.SceneLocalScreenPositionOffset;
            position.Y -= Main.offScreenRange;
            return position;
        }
        else
        {
            Vector2 position2 = new Vector2(num6, num7 + moonModY) + sceneArea.SceneLocalScreenPositionOffset;
            position2.Y -= Main.offScreenRange;
            return position2;
        }
    }
    public static bool CanRenderPostProcessingEffects
    {
        get
        {
            return Lighting.UsingNewLighting;
        }
    }

    /// <summary>
    /// Interpolates between 0-1 near the end of a day/night cycle, to make the transition a bit sooner
    /// </summary>
    public static float DayLightEase
    {
        get
        {
            float easingTime = 2400;
            float dayLength = (float)Main.dayLength;
            if (!Main.dayTime)
            {
                dayLength = (float)Main.nightLength;
            }

            float inTime = (float)Main.time;
            float inEasing = EasingFunction.InOutSine(inTime / easingTime);
            float outTime = (float)Main.time;
            float outDown = outTime - (dayLength - easingTime);
            float outEasing = EasingFunction.InOutSine(outDown / easingTime);
            float a = inEasing * MathHelper.Lerp(1f, 0f, outEasing);
            return a;
        }
    }
}
