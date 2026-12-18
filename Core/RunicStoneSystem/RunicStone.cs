using Stellamod.Core.DialogueTowning;
using Stellamod.Core.Shaders;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Stellamod.Core.RunicStoneSystem;

public readonly record struct RunicStoneText(string localizedText, float timeBetweenText);

[Autoload(Side = ModSide.Client)]
public class RunicStoneSystem : ModSystem
{
    static float _alpha;
    static float _timer;
    static float _nextCharInScale;
    static int _textIndex;
    static bool _isShowing;
    static bool _isTyping;
    static int _parametersIndex;
    static RunicStoneText _parameters;
    static RunicStoneText[] _textToType;
    public override void PostUpdateDusts()
    {
        base.PostUpdateDusts();
        _timer++;
        _nextCharInScale = _timer / _parameters.timeBetweenText;
        //For testing purposes remove later
        /*
        if (Main.mouseRight && Main.mouseRightRelease)
        {
            StartText(
                new(LocalizationReferences.Mods.Stellamod.TownDialogue.Test.GetText().Value, 2),
                new(LocalizationReferences.Mods.Stellamod.TownDialogue.TestDialogue.GetText().Value, 2),
                new(LocalizationReferences.Mods.Stellamod.LoadingScreen.Tips.T0.GetText().Value, 2));
        }
        */
        if (string.IsNullOrEmpty(_parameters.localizedText))
            return;

        var parameters = _parameters;
        var snippets = TextHelper.ParseMessage(
        FontAssets.DeathText.Value, parameters.localizedText, Vector2.Zero, Vector2.One * 0.5f, lineSpacing: 65, maxWidth: 600);


        while (_timer >= _parameters.timeBetweenText && _textIndex < snippets.Length)
        {
            _textIndex++;
            _timer -= _parameters.timeBetweenText;
            if(_textIndex >= snippets.Length)
            {
                _isTyping = false;
                _timer = 0;
            }
        }
 
        if (Main.mouseLeft && Main.mouseLeftRelease && _textIndex >= 6)
        {
            NextText();
        }
        _alpha = MathHelper.Lerp(_alpha, _isShowing ? 1f : 0f, 0.1f);


    }

    static bool IsShowingText()
    {
        return _alpha > 0.03f;
    }

    static void DrawRunicText(SpriteBatch spriteBatch, RunicStoneText parameters)
    {
        var pos = new Vector2(Main.screenWidth, Main.screenHeight) *  new Vector2(0.5F, 0.75F);
       // pos.Y -= 128;
        pos.Y += MathHelper.Lerp(96, 0, _alpha);
        pos.Y += ExtraMath.Osc(-4f, 4f, speed: 0.5f);
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.RunicTablet.RunicTabletBackground.Asset);
        drawer.worldPosition = pos + Main.screenPosition + new Vector2(0, 8);
        drawer.color = Color.White * _alpha * 0.6f;
       // spriteBatch.Draw(drawer);

        var size = FontAssets.DeathText.Value.MeasureString(parameters.localizedText);
        size *= 0.5f;
        var mw2 = 800;
        var x = size.X;
       // x = MathF.Min();
        pos.X -= mw2 * 0.5f;

        var textPos = pos;
        textPos.X += 32;
        var snippets = TextHelper.ParseMessage(
            FontAssets.DeathText.Value, parameters.localizedText, textPos, Vector2.One * 0.5f, lineSpacing: 65, maxWidth: 600);

        var topLeft = pos - new Vector2(64);
        topLeft.X -= 128;

        var bottomRight = topLeft;
        bottomRight += new Vector2(1102, 261);

        for (int i = 0; i < snippets.Length; i++)
        {
            if (i > _textIndex)
            {
                snippets[i].characterColor = Color.Transparent;
            }
            else
            {
                snippets[i].characterColor = Color.White * _alpha;
            }
            ref var pos2 =  ref snippets[i].position;
          //  topLeft.X = MathF.Min(topLeft.X, pos2.X);
           // topLeft.Y = MathF.Min(topLeft.Y, pos2.Y);

            bottomRight.X = MathF.Max(bottomRight.X, pos2.X);
            bottomRight.Y = MathF.Max(bottomRight.Y, pos2.Y);

            snippets[i].position += new Vector2(0, ExtraMath.Osc(0f, 4f, speed: 1, i * 0.14f));
        }
     //   topLeft -= new Vector2(64);
     //   topLeft.X -= 128;
    //    bottomRight += new Vector2(64, 100);
   //     bottomRight.X += 128;


        var size2 = bottomRight - topLeft;

        //topLeft += Main.screenPosition;
        var rect = new Rectangle((int)topLeft.X, (int)topLeft.Y, (int)size2.X, (int)size2.Y);
   //     Main.NewText(rect);

        SpritebatchDrawer backBoxDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.UI.RunicTablet.GradientPanel.Asset, Vector2.Zero);
        backBoxDrawer.drawOrigin = Vector2.Zero;
        backBoxDrawer.dstRect = rect;
        backBoxDrawer.color = Color.Black * _alpha * 0.8f;
        spriteBatch.Draw(backBoxDrawer);


        if (_textIndex < snippets.Length)
        {
            ref var snipper = ref snippets[_textIndex];
            snipper.characterColor = Color.Lerp(Color.Purple, Color.White, EasingFunction.OutExpo(_nextCharInScale)) * _nextCharInScale;
            snipper.scale *= MathHelper.Lerp(1.8f, 1f, _nextCharInScale);
        }
        TextHelper.DrawStringIndividually(FontAssets.DeathText.Value, spriteBatch, snippets);

        var drawer2 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.RunicTablet.RunicTabletTop.Asset);
        drawer2.worldPosition = drawer.worldPosition;
        drawer2.worldPosition.Y -= 76;
        drawer2.color = Color.White * _alpha * ExtraMath.Osc(0.7f, 1f, speed: 2);
        spriteBatch.Draw(drawer2);


        drawer2 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.RunicTablet.RunicTabletBottom.Asset);
        drawer2.worldPosition = drawer.worldPosition;
        drawer2.worldPosition.Y = bottomRight.Y + Main.screenPosition.Y + 2;
        drawer2.color = Color.White * _alpha * ExtraMath.Osc(0.7f, 1f, speed: 2);
       spriteBatch.Draw(drawer2);

        if (HasNextText())
        {
            var drawer3 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.RunicTablet.NextArrow.Asset);
            drawer3.worldPosition = drawer.worldPosition;
            drawer3.worldPosition.Y = bottomRight.Y + Main.screenPosition.Y - 42;
            drawer3.worldPosition.Y += ExtraMath.Osc(0, -9F, speed: 3);
            drawer3.color = Color.White * _alpha * ExtraMath.Osc(0.2f, 1f, speed: 8);
            spriteBatch.Draw(drawer3);
        }

    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
        if (mouseTextIndex != -1)
        {
            layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
                "Scarlet Sun: Runic Text",
                delegate
                {
                    if (IsShowingText())
                        DrawRunicText(Main.spriteBatch, _parameters);
                    return true;
                },
                InterfaceScaleType.UI));
        }
    }

    public static void Hide()
    {
        _isShowing = false;
        _isTyping = false;
    }
    public static void NextText()
    {
        if (_isTyping)
        {
            _isTyping = false;
            _timer += 9999;
            return;
        }
        _parametersIndex++;
        if (_parametersIndex >= _textToType.Length)
            Hide();
        else
            StartText(_textToType[_parametersIndex]);
    }
    public static bool HasNextText()
    {
        return _parametersIndex + 1 < _textToType.Length && !_isTyping;
    }
    public static void StartText(RunicStoneText stoneText)
    {

        _textIndex = 0;
        _nextCharInScale = 0;
        _timer = 0;

        _parameters = stoneText;
        _isShowing = true;
        _isTyping = true;
    }

    public static void StartText(params RunicStoneText[] texts)
    {

        _textToType = texts;
        _parametersIndex = -1;
        NextText();

        _textIndex = 0;
        _nextCharInScale = 0;
        _timer = 0;


        _isShowing = true;
        _isTyping = true;
    }
}
