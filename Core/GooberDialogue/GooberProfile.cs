using ReLogic.Content;
using Stellamod.Core.DialogueTowning;
using Terraria.Audio;

namespace Stellamod.Core.GooberDialogue;

public struct SpeakerParameters
{
    public GooberProfile profile;
    public string text;
    public Vector2 bubblePosition;
    public int textIndex;
    public int speakerNpcWhoAmI;

}

/// <summary>
/// Parameters for a speech bubble that's going to be drawn in the world
/// </summary>
public struct GooberProfile
{
    public Asset<Texture2D> bigPortraitTextureAsset;
    public Asset<Texture2D> portraitTextureAsset;
    public IBoxStyle boxStyle;
    public SoundStyle? talkingSound;
    public Color startGradientColor;
    public Color endGradientColor;
    public Color outlineColor;
    public Color innerOutlineColor;

    public float timeBetweenTexts;
    public string name;
}

