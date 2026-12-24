using Stellamod.Core.ConsoleMenu;
using Stellamod.Core.DialogueTowning;
using Stellamod.Core;
using System;

namespace Stellamod.Core.GooberDialogue;

public static class GooberDialoguePresets
{
    public static GooberProfile Cariya => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Cariya.Asset,
        portraitTextureAsset = null,
        name = "Cariya"
    };
    public static GooberProfile EreshDark => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.EreshDark.Asset,
        portraitTextureAsset = null,
        name = "???"
    };
    public static GooberProfile E => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.E.Asset,
        portraitTextureAsset = null,
        name = "???"
    };
    public static GooberProfile Minerva => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Minerva.Asset,
        portraitTextureAsset = null,
        name = "Minerva"
    };
    public static GooberProfile Delgrim => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Delgrim.Asset,
        portraitTextureAsset = null,
        name = "Delgrim"
    };
    public static GooberProfile Daedus => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Daedus.Asset,
        portraitTextureAsset = null,
        name = "Daedus"
    };
    public static GooberProfile Bulbtrifier => Default with
    {
        boxStyle = new WitchTownDialogueStyle(),
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Bulbtrifier.Asset,
        portraitTextureAsset = null,
        name = "Bulbtrifier"
    };
    public static GooberProfile Gilatine => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Gilatine.Asset,
        portraitTextureAsset = null,
        name = "Gilatine"
    };
    public static GooberProfile Gothivia => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Gothivia.Asset,
        portraitTextureAsset = null,
        name = "Gothivia"
    };
    public static GooberProfile Jack => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Jack.Asset,
        portraitTextureAsset = null,
        name = "Jack"
    };
    public static GooberProfile Jiitas => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Jiitas.Asset,
        portraitTextureAsset = null,
        name = "Jiitas"
    };
    public static GooberProfile List => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.List.Asset,
        portraitTextureAsset = null,
        name = "List"
    };
    public static GooberProfile ManMan => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.ManMan.Asset,
        portraitTextureAsset = null,
        name = "ManMan"
    };
    public static GooberProfile Mordred => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Mordred.Asset,
        boxStyle = new WitchTownDialogueStyle(),
        innerOutlineColor = new Color(117, 91, 71),
        outlineColor = new Color(49, 37, 35),
        portraitTextureAsset = null,
        name = "Mordred"
    };
    public static GooberProfile GardenerWilly => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.GardenerWilly.Asset,
        portraitTextureAsset = null,
        name = "GardenerWilly"
    };

    public static GooberProfile Rysa => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Rysa.Asset,
        boxStyle = new WitchTownDialogueStyle(),
        portraitTextureAsset = null,
        name = "Rysa"
    };

    public static GooberProfile Sirestias => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Sirestias.Asset,
        portraitTextureAsset = null,
        name = "Sirestias"
    };

    public static GooberProfile Veizal => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Veizal.Asset,
        portraitTextureAsset = null,
        name = "Veizal"
    };

    public static GooberProfile Veldris => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Veldris.Asset,
        portraitTextureAsset = null,
        name = "Veldris"
    };

    public static GooberProfile Verlia => Default with
    {
        startGradientColor = new Color(18, 21, 59),
        endGradientColor = new Color(38, 52, 105),
        outlineColor = new Color(24, 36, 96),
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Verlia.Asset,
        portraitTextureAsset = AssetReferences.Content.GooberPortraits.VerliaMiniPortrait.Asset,
        boxStyle = new VerliaDialogueStyle(),
        name = "Verlia"
    };

    public static GooberProfile Bishinine => Default with
    {
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Bishinine.Asset,
        portraitTextureAsset = null,
        name = "Bishinine"
    };

    public static GooberProfile Default => new()
    {
        startGradientColor = new Color(50, 50, 50),
        endGradientColor = new Color(0, 0, 0),
        outlineColor = Color.Red,
        innerOutlineColor = Color.White,
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.QuestionMark.Asset,
        portraitTextureAsset = AssetReferences.Content.GooberPortraits.ZuiMiniPortrait.Asset,
        timeBetweenTexts = 2,
        talkingSound = AssetReferences.Assets.Sounds.Voice.SpaeraTalk.Asset with { Volume = 0.07f },
        name = "Verlia"
    };

    public static GooberProfile Zui => new()
    {
        startGradientColor = new Color(240, 122, 35),
        endGradientColor = new Color(202, 68, 43),
        outlineColor = new Color(202, 68, 43),
        innerOutlineColor = Color.White,
        boxStyle = new ZuiDialogueStyle(),
        bigPortraitTextureAsset = AssetReferences.Assets.Textures.UI.Dialogue.Zui.Asset,
        portraitTextureAsset = AssetReferences.Content.GooberPortraits.ZuiMiniPortrait.Asset,
        timeBetweenTexts = 2,
        talkingSound = AssetReferences.Assets.Sounds.Voice.SpaeraTalk.Asset with { Volume = 0.07f },
        name = "Zui"
    };

    public static SpeakerParameters SpeakZui(string text)
    {
        GooberProfile profile = Zui;
        return new SpeakerParameters
        {
            profile = profile,
            text = text,
            textIndex = 0
        };
    }

    public static SpeechBubbleAction SpeechBubbleZui(string text, int zuiSpeaker)
    {
        return new SpeechBubbleAction(SpeakZui(text) with { speakerNpcWhoAmI = zuiSpeaker});
    }
    public static SpeakerParameters Speak(GooberProfile profile, string text)
    {
        return new SpeakerParameters
        {
            profile = profile,
            text = text,
            textIndex = 0
        };
    }

    public static SpeechBubbleAction SpeechBubbleVerlia(string text, int zuiSpeaker)
    {
        return new SpeechBubbleAction(Speak(Verlia, text) with { speakerNpcWhoAmI = zuiSpeaker });
    }

    public static FunctionInvocationAction Invoke(Action function)
    {
        return new FunctionInvocationAction(function);
    }
    public static FunctionInvocationAction ClearFlag(GameFlag flag)
    {
        return new FunctionInvocationAction(() => GameFlags.ClearFlag(flag));
    }
}
