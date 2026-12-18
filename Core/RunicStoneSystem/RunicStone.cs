using Stellamod.Core.DialogueTowning;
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
    static float _goAwayDelay;
    static float _nextCharInScale;
    static int _textIndex;
    static bool _isShowing;
    static bool _isTyping;
    static RunicStoneText _parameters;
    public override void PostUpdateDusts()
    {
        base.PostUpdateDusts();
        _timer++;
        _nextCharInScale = _timer / _parameters.timeBetweenText;
        //For testing purposes remove later
        if (InputHelper.KeyDown(Microsoft.Xna.Framework.Input.Keys.Left))
        {
            StartText(new(LocalizationReferences.Mods.Stellamod.TownDialogue.Test.GetText().Value, 2));
        }
        if (string.IsNullOrEmpty(_parameters.localizedText))
            return;
        if (_timer >= _parameters.timeBetweenText && _textIndex < _parameters.localizedText.Length)
        {
            _textIndex++;
            _timer = 0;
            if(_textIndex >= _parameters.localizedText.Length)
                _isTyping = false;
        }
        if (!_isTyping)
        {
            _goAwayDelay--;
            if(_goAwayDelay <= 0)
            {
                _isShowing = false;
            }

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
        pos.Y -= 128;
        pos.X += MathHelper.Lerp(-96, 0, _alpha);
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.RunicTablet.RunicTabletBackground.Asset);
        drawer.worldPosition = pos + Main.screenPosition + new Vector2(0, 8);
        drawer.color = Color.White * _alpha * 0.6f;
        spriteBatch.Draw(drawer);

        var size = FontAssets.DeathText.Value.MeasureString(parameters.localizedText);
        size *= 0.5f;
        pos.X -= size.X * 0.5f;

        var snippets = TextHelper.ParseMessage(
            FontAssets.DeathText.Value, parameters.localizedText, pos, Vector2.One * 0.5f, lineSpacing: 65, maxWidth: -1);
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
            snippets[i].position += new Vector2(0, ExtraMath.Osc(0f, 4f, speed: 1, i * 0.14f));
        }

        if (_textIndex < snippets.Length)
        {
            ref var snipper = ref snippets[_textIndex];
            snipper.characterColor = Color.Lerp(Color.Purple, Color.White, EasingFunction.OutExpo(_nextCharInScale)) * _nextCharInScale;
            snipper.scale *= MathHelper.Lerp(1.8f, 1f, _nextCharInScale);
        }
        TextHelper.DrawStringIndividually(FontAssets.DeathText.Value, spriteBatch, snippets);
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

    public static void StartText(RunicStoneText stoneText)
    {
        _textIndex = 0;
        _nextCharInScale = 0;
        _timer = 0;
        _goAwayDelay = 240;
        _parameters = stoneText;
        _isShowing = true;
        _isTyping = true;
    }
}
