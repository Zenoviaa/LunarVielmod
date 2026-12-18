using Stellamod.Core.DialogueTowning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Stellamod.Core.BossCompletePopupSystem;

public readonly record struct BossCompleteText(string localizedText, float timeBetweenText);

[Autoload(Side = ModSide.Client)]
public class BossCompletePopup : ModSystem
{
    static float _alpha;
    static float _timer;
    static float _goAwayDelay;
    static float _nextCharInScale;
    static int _textIndex;
    static bool _isShowing;
    static bool _isTyping;
    static BossCompleteText _parameters;
    public override void PostUpdateDusts()
    {
        base.PostUpdateDusts();
        _timer++;
        _nextCharInScale = _timer / _parameters.timeBetweenText;
        if (InputHelper.KeyDown(Microsoft.Xna.Framework.Input.Keys.Left))
        {
            StartText(new(LocalizationReferences.Mods.Stellamod.TownDialogue.BossComplete.GetText().Value, 2));
        }
        if (string.IsNullOrEmpty(_parameters.localizedText))
            return;
        if (_timer >= _parameters.timeBetweenText && _textIndex < _parameters.localizedText.Length)
        {
            _textIndex++;
            _timer = 0;
            if (_textIndex >= _parameters.localizedText.Length)
                _isTyping = false;
        }
        if (!_isTyping)
        {
            _goAwayDelay--;
            if (_goAwayDelay <= 0)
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

    static void DrawRunicText(SpriteBatch spriteBatch, BossCompleteText parameters)
    {
        var pos = new Vector2(Main.screenWidth, Main.screenHeight) * 0.95f;
        pos.X += MathHelper.Lerp(-96, 0, _alpha);

        var size = FontAssets.DeathText.Value.MeasureString(parameters.localizedText);
        size *= 0.5f;
        pos.X -= size.X;

        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.RunicTablet.BossCompleteBackground.Asset);
        drawer.worldPosition = pos + Main.screenPosition + new Vector2(0, 12);
        drawer.LeftCenterOrigin();
        drawer.worldPosition.X -= 92;
        drawer.color = Color.White * _alpha * 0.6f;
        spriteBatch.Draw(drawer);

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

        Vector2 penPosition = Vector2.Zero; ;
        if (_textIndex < snippets.Length)
        {
            ref var snipper = ref snippets[_textIndex];
            penPosition = snipper.position;
            snipper.characterColor = Color.Lerp(Color.Purple, Color.White, EasingFunction.OutExpo(_nextCharInScale)) * _nextCharInScale;
            snipper.scale *= MathHelper.Lerp(1.8f, 1f, _nextCharInScale);
        }



        TextHelper.DrawStringIndividually(FontAssets.DeathText.Value, spriteBatch, snippets);

        drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.RunicTablet.BallpointPen.Asset);
        drawer.worldPosition = penPosition + Main.screenPosition + new Vector2(0, 8);
        drawer.worldPosition.Y += MathF.Sin(penPosition.X * 0.08f) * 8;
        drawer.worldPosition.X += 12;
        drawer.BottomLeftOrigin();
        drawer.color = Color.White * _alpha;
        if (!_isTyping)
        {
            drawer.color *= ExtraMath.Osc(0.8f, 1f, speed: 6);
        }
        spriteBatch.Draw(drawer);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
        if (mouseTextIndex != -1)
        {
            layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
                "Scarlet Sun: Boss Complete Text",
                delegate
                {
                    if (IsShowingText())
                        DrawRunicText(Main.spriteBatch, _parameters);
                    return true;
                },
                InterfaceScaleType.UI));
        }
    }

    public static void StartText(BossCompleteText stoneText)
    {
        _textIndex = 0;
        _nextCharInScale = 0;
        _timer = 0;
        _goAwayDelay = 600;
        _parameters = stoneText;
        _isShowing = true;
        _isTyping = true;
    }
}
