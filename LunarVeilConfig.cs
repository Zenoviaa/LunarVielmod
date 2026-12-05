using Stellamod.Common.LunarLightingSystem;
using Stellamod.Common.UI;
using System;
using System.ComponentModel;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Stellamod;


public class LunarVeilServerConfig : ModConfig
{
    // ConfigScope.ClientSide should be used for client side, usually visual or audio tweaks.
    // ConfigScope.ServerSide should be used for basically everything else, including disabling items or changing NPC behaviors
    public override ConfigScope Mode => ConfigScope.ServerSide;
}

public class DisableBossNameHover : GlobalNPC
{

    public override void AI(NPC npc)
    {
        base.AI(npc);
        var config = ModContent.GetInstance<LunarVeilClientConfig>();
        if (npc.boss && config.DisableBossNameHover)
        {
            npc.ShowNameOnHover = false;
        }
    }

}


public class LunarVeilClientConfig : ModConfig
{

    public override ConfigScope Mode => ConfigScope.ClientSide;
    public static LunarVeilClientConfig Instance { get; private set; }

    [Header("Lighting")]
    [DefaultValue(1)]
    public ShadowQuality ShadowQuality;

    [DefaultValue(true)]
    public bool BeamingLights;

    [DefaultValue(true)]
    public bool Godrays;

    [DefaultValue(true)]
    public bool SunShadows2;

    [Header("Visual")] // Headers are like titles in a config. You only need to declare a header on the item it should appear over, not every item in the category.                                       // [Tooltip("$Some.Key")] // A tooltip is a description showed when you hover your mouse over the option. It can be used as a more in-depth explanation of the option. Like with Label, a specific key can be provided.
    [Range(0f, 100f)]
    [DefaultValue(50f)]
    public float Foreground = 100;

    [DefaultValue(false)]
    public bool FocusMode;

    [DefaultValue(0)]
    [Range(0, 100)]
    [Slider]
    public int blurSamples;


    [DefaultValue(true)]
    public bool DramaticEffects;

    [DefaultValue(false)]
    public bool DisableSummonHealthbar;

    [DefaultValue(true)]
    public bool DisableBossNameHover;

    [DefaultValue(true)] // This sets the configs default value.
    [ReloadRequired] // Marking it with [ReloadRequired] makes tModLoader force a mod reload if the option is changed. It should be used for things like item toggles, which only take effect during mod loading
    public bool VanillaTexturesToggle;

    [DefaultValue(true)] // This sets the configs default value.// Marking it with [ReloadRequired] makes tModLoader force a mod reload if the option is changed. It should be used for things like item toggles, which only take effect during mod loading
    [ReloadRequired]
    public bool VanillaUIRespritesToggle;

    [DefaultValue(true)]
    public bool VanillaBiomesPaletteShadersToggle;

    [DefaultValue(true)]
    public bool PaletteShadersToggle;

    [DefaultValue(true)]
    public bool RedDamageNumbersToggle;

    [DefaultValue(true)]
    public bool LiquidsToggle;

    [DefaultValue(true)] // This sets the configs default value. // Marking it with [ReloadRequired] makes tModLoader force a mod reload if the option is changed. It should be used for things like item toggles, which only take effect during mod loading
    public bool SkiesToggle;

    [DefaultValue(true)] // This sets the configs default value.// Marking it with [ReloadRequired] makes tModLoader force a mod reload if the option is changed. It should be used for things like item toggles, which only take effect during mod loading
    public bool ParticlesToggle;

    [DefaultValue(true)] // This sets the configs default value.// Marking it with [ReloadRequired] makes tModLoader force a mod reload if the option is changed. It should be used for things like item toggles, which only take effect during mod loading
    public bool OutlinePlayer;

    [DefaultValue(true)] // This sets the configs default value.// Marking it with [ReloadRequired] makes tModLoader force a mod reload if the option is changed. It should be used for things like item toggles, which only take effect during mod loading
    public bool OutlineOtherPlayers;

    [Header("Effects")]
    [DefaultValue(true)]
    public bool Overhaul;

    [DefaultValue(true)]
    public bool ShakeToggle;

    [DefaultValue(90)]
    [Range(0f, 100f)]
    public float CameraSmoothness = 100;

    [Header("UI")]
    [DefaultValue(true)]
    public bool fontReplace;


    [DefaultValue(75)]
    [Range(0f, 100f)]
    public float DashMeterX = 50;

    [DefaultValue(15)]
    [Range(0f, 100f)]
    public float DashMeterY = 50;

    [DefaultValue(50)]
    [Range(0f, 100f)]
    public float EnchantmentMenuX = 50;

    [DefaultValue(50)]
    [Range(0f, 100f)]
    public float EnchantmentMenuY = 50;

    [DefaultValue(75)]
    [Range(0f, 100f)]
    public float AmmoBarX = 50;

    [DefaultValue(25)]
    [Range(0f, 100f)]
    public float AmmoBarY = 50;


    public override void OnChanged()
    {
        base.OnChanged();
        Instance = this;
        FontLoader.HandleFontActionBasedOnConfig();
    }
 
    public override void OnLoaded()
    {
        base.OnLoaded();
        Instance = this;
    }
}