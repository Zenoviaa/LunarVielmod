global using Microsoft.Xna.Framework;
global using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Content.Sources;
using Stellamod.Assets.ContentReader.Pal;
using Stellamod.Assets.Videos;
using Stellamod.Core.Shaders;
using Stellamod.Content.Areas.Fable;
using Stellamod.Content.Areas.Terror;
using Stellamod.Content.Areas.TheFalling;
using Stellamod.Content.Areas.WorldsEnd;
using Stellamod.Content.CommonMaterials;
using Stellamod.Content.Currencies;
using Stellamod.Core.UI;
using System;
using System.IO;
using System.Reflection;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod;

public class Stellamod : Mod
{
    public Stellamod()
    {
     //   MusicAutoloadingEnabled = false;
    }

    // this is alright, and i'll expand it so it can still be used, but really this shouldn't be used
    public static ModPacket WriteToPacket(ModPacket packet, byte msg, params object[] param)
    {
        packet.Write(msg);
     
        for (int m = 0; m < param.Length; m++)
        {
            object obj = param[m];
            if (obj is bool) packet.Write((bool)obj);
            else if (obj is byte) packet.Write((byte)obj);
            else if (obj is int) packet.Write((int)obj);
            else if (obj is float) packet.Write((float)obj);
            else if (obj is double) packet.Write((double)obj);
            else if (obj is short) packet.Write((short)obj);
            else if (obj is ushort) packet.Write((ushort)obj);
            else if (obj is sbyte) packet.Write((sbyte)obj);
            else if (obj is uint) packet.Write((uint)obj);
            else if (obj is decimal) packet.Write((decimal)obj);
            else if (obj is long) packet.Write((long)obj);
            else if (obj is string) packet.Write((string)obj);
        }
        return packet;
    }

    public override void HandlePacket(BinaryReader reader, int whoAmI) => MultiplayerHelper.HandlePacket(reader, whoAmI);
    public static Stellamod Instance
    {
        get
        {
            if (field == null)
                field = ModContent.GetInstance<Stellamod>();
            return field;
        }
        set
        {
            field = value;
        }
    }
    public static int MedalCurrencyID;
    public static int EreshstylCurrencyID;
    public static int NoHitCrystalCurrencyID;
    public static int DragonShardCurrencyID;

    public override void Load()
    {
        if (Main.netMode != NetmodeID.Server)
        {
            ShaderLoader.LoadShaders(this);
            ShaderRegistry.LoadShaders();
            CrystalShaderRegistry.LoadShaders();

            MedalCurrencyID = CustomCurrencyManager.RegisterCurrency(new Medals(ModContent.ItemType<RuinMedal>(), 999L, "Ruin Medals"));
            EreshstylCurrencyID = CustomCurrencyManager.RegisterCurrency(new Medals(ModContent.ItemType<Ereshstyl>(), 999L, "Ereshstyl"));
            NoHitCrystalCurrencyID = CustomCurrencyManager.RegisterCurrency(new Medals(ModContent.ItemType<NoHitCrystal>(), 999L, "No Hit Crystal"));
            DragonShardCurrencyID = CustomCurrencyManager.RegisterCurrency(new Medals(ModContent.ItemType<DragonShard>(), 999L, "Dragon Shard"));

            Filters.Scene["Stellamod:Illuria"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.4f, -0.3f, 1.3f).UseOpacity(0.275f), EffectPriority.Medium);
            Filters.Scene["Stellamod:Marsh"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.4f, 0f, 0f).UseOpacity(0.275f), EffectPriority.Medium);
            Filters.Scene["Stellamod:Aegislav"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.6f, 0f, 0f).UseOpacity(0.35f), EffectPriority.Medium);
            Filters.Scene["Stellamod:HeatedDepths"] = new Filter(new ScreenShaderData("FilterMiniTower").UseColor(0.3f, 0f, 0f).UseOpacity(0.35f), EffectPriority.Medium);

            Asset<Effect> screenRef = ModContent.Request<Effect>("Stellamod/Assets/Effects/Shockwave"); // The path to the compiled shader file.
            Filters.Scene["Shockwave"] = new Filter(new ScreenShaderData(screenRef, "Shockwave"), EffectPriority.VeryHigh);
            Filters.Scene["Shockwave"].Load();

            SkyManager.Instance["Stellamod:WorldsEndSky"] = new WorldsEndSky();
            SkyManager.Instance["Stellamod:WorldsEndSky"].Load();

            SkyManager.Instance["LunarVeil:FableSky"] = new FableSky();
            SkyManager.Instance["LunarVeil:FableSky"].Load();

            SkyManager.Instance["Stellamod:AegislavSky"] = new AegislavSky();
            SkyManager.Instance["Stellamod:AegislavSky"].Load();

            SkyManager.Instance["Stellamod:EdgeofTheMoonSky"] = new EdgeofTheMoonSky();
            SkyManager.Instance["Stellamod:EdgeofTheMoonSky"].Load();

            Asset<Effect> GenericLaserShader = Assets.Request<Effect>("Assets/Effects/LaserShader");
            GameShaders.Misc["Stellamod:LaserShader"] = new MiscShaderData(GenericLaserShader, "TrailPass");
        }


        On_UICharacterSelect.OnInitialize += ChangeColor;
        On_UIPanel.DrawPanel += SetPanelColors;
    }


    private void ChangeColor(On_UICharacterSelect.orig_OnInitialize orig, UICharacterSelect self)
    {
        orig(self);
        self._containerPanel.BackgroundColor = Color.Black * 0.8f;
    }

    private void SetPanelColors(On_UIPanel.orig_DrawPanel orig, UIPanel self, SpriteBatch spriteBatch, Texture2D texture, Color color)
    {
        var borderTexture = self._borderTexture;//(Asset<Texture2D>)typeof(UIPanel).GetField("_borderTexture", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(self);
        if (ModContent.GetInstance<MainMenuOverhaul>().IsMenuActive && Main.gameMenu)
        {
            if (texture == borderTexture.Value)
                color = Color.White;
            else
            {
                float brightness = MathF.Max(color.R, color.B);
                brightness = MathF.Max(brightness, color.G);
                //   Console.WriteLine(color);
                float alpha = brightness / 255f;
                Color baseColor = Color.Black * 0.95f;
                Color litColor = Color.White;
                color = Color.Lerp(baseColor, litColor, alpha / 6f);
            }

        }

        orig(self, spriteBatch, texture, color);
    }



    public override void Unload()
    {
        Instance = null;
        //Instance = null;

    }

    private void CreateDefaultPaletteValue()
    {
        Texture3D tex3d = new Texture3D(Main.graphics.GraphicsDevice, 1, 1, 1, false, SurfaceFormat.Color);
        Asset<Palette>.DefaultValue = new Palette(new Vector3[1], tex3d);
    }

    public override IContentSource CreateDefaultContentSource()
    {
        if (!Main.dedServ)
        {
            AddContent(new VideoReader());
            AddContent(new AseFileReader());
            AddContent(new PalFileReader());
            Main.QueueMainThreadAction(CreateDefaultPaletteValue);

        }

        return base.CreateDefaultContentSource();
    }
    //   override co
}

