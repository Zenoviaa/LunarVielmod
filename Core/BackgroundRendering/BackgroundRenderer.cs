using System;
using System.Linq;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.BackgroundRendering;

public class BackgroundPlayerHelper : ModPlayer
{
    public override void OnEnterWorld()
    {
        base.OnEnterWorld();
        if (Main.netMode == NetmodeID.Server)
            return;
        ModContent.GetInstance<BackgroundRenderer>().OnEnterWorld();
    }
}


[Autoload(Side = ModSide.Client)]
public class BackgroundRenderer : ModSystem
{
    private ABackground[] _backgrounds;
    private BackgroundDrawing[] _backgroundDrawData;
    public static event Action OnPostDrawBackground;
    public override void OnModLoad()
    {
        base.OnModLoad();
        On_OverlayManager.Draw += DrawBackgrounds;
    }

    private void DrawBackgrounds(On_OverlayManager.orig_Draw orig, OverlayManager self, SpriteBatch spriteBatch, RenderLayers layer, bool beginSpriteBatch)
    {
        if (layer == RenderLayers.Background)
        {
            for (var i = 0; i < _backgrounds.Length; i++)
            {
                ref var data = ref _backgroundDrawData[i];
                if (data.opacity <= 0)
                    continue;
                var background = _backgrounds[i];
                if (background.IsCaveLayer())
                    continue;
                data.areaRectangle = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
                data.cameraMovement += (Main.screenPosition - Main.screenLastPosition);
                data.lightColor = Main.ColorOfTheSkies;
                background.Draw(spriteBatch, data);
            }

            //Draw Cave Layer Backgrounds
            for (var i = 0; i < _backgrounds.Length; i++)
            {
                ref var data = ref _backgroundDrawData[i];
                if (data.opacity <= 0)
                    continue;
                var background = _backgrounds[i];
                if (!background.IsCaveLayer())
                    continue;
                data.areaRectangle = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
                data.cameraMovement += (Main.screenPosition - Main.screenLastPosition);
                data.lightColor = Main.ColorOfTheSkies;
                background.Draw(spriteBatch, data);
            }
        }
        orig(self, spriteBatch, layer, beginSpriteBatch);

    }

    public override void OnModUnload()
    {
        base.OnModUnload();
    }

    public override void PostAddRecipes()
    {
        base.PostAddRecipes();
        _backgrounds = ModContent.GetContent<ABackground>().ToArray();
        _backgroundDrawData = new BackgroundDrawing[_backgrounds.Length];
    }

    public void OnEnterWorld()
    {
        for (var i = 0; i < _backgrounds.Length; i++)
        {
            _backgrounds[i].OnEnterWorld();
        }
    }

    public override void PostUpdateEverything()
    {
        base.PostUpdateEverything();
        for (var i = 0; i < _backgrounds.Length; i++)
        {
            var background = _backgrounds[i];
            ref var data = ref _backgroundDrawData[i];
            var active = background.IsActive();
            if (active)
            {
                data.opacity += 0.05f;
            }
            else
            {
                data.opacity -= 0.05f;
                if (data.opacity <= 0)
                    data.cameraMovement = Vector2.Zero;
            }
            data.opacity = MathHelper.Clamp(data.opacity, 0f, 1f);
            if (active)
            {
                background.Update();
            }
        }
    }
}
