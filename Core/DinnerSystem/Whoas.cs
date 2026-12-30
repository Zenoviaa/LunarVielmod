using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Stellamod.Core.DinnerSystem;

public class Whoas : ModSystem
{
 
    /// <summary>
    /// useless variable
    /// </summary>
    public static bool butWhyBro;


    public override void PostUpdateEverything()
    {
        base.PostUpdateEverything();
        if(butWhyBro && !Main.gameMenu)
        {
            Main.LocalPlayer.Center = new Vector2(2500);
            if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Enter))
            {
                EreshkigalSaidNuhUh();
            }
        }
  
    }

    /// <summary>
    /// Makes ereshkigal say no
    /// </summary>
    void EreshkigalSaidNuhUh()
    {
        Main.menuMode = 0;
        Main.gameMenu = true;
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            Netplay.Disconnect = true;
            Main.netMode = NetmodeID.SinglePlayer;
        }

    }

    /// <summary>
    /// adds your mom to lunar veil
    /// </summary>
    public override void PostAddRecipes()
    {
        base.PostAddRecipes();
        if (!IAmReal())
        {
            butWhyBro = true;
        }
    }

    /// <summary>
    /// verifies how real apples taste when you eat them
    /// </summary>
    /// <returns></returns>
    public static bool IAmReal()
    {
        var Mod = Stellamod.Instance;
        string savePath = Main.SavePath + $"/ModSources/ZemmieReallyLikesGreenOrSomething.txt";
        return File.Exists(savePath);
    }

    /// <summary>
    /// add a text telling you how cool you are
    /// </summary>
    /// <param name="layers"></param>
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        base.ModifyInterfaceLayers(layers);
        int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
        if (mouseTextIndex != -1)
        {
            layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
                "Scarlet Sun: But Why",
                delegate
                {
                    if (butWhyBro && !Main.gameMenu)
                    {
                        var sb = Main.spriteBatch;
                        var pos = new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
                        var text = $"Hi there! It seems you're wanting to play Lunar Veil 2.0 before it's even done?!\nThe GitHub is public just so people can see the mod is progressing, please do not create and upload videos of our content we're working on, it's not ready yet :(.\nYou're going to ruin the surprise! Thank you :3\nThe mod will close after you press ENTER.";
                        var origin = FontAssets.DeathText.Value.MeasureString(text) * 0.5f;
                        pos.X -= 512;
                        pos.Y -= 256;
                        ChatManager.DrawColorCodedStringWithShadow(sb, FontAssets.DeathText.Value, text, pos, Color.White, 0, Vector2.Zero, new Vector2(0.66f), 1240);
                        //sb.DrawString(FontAssets.DeathText.Value, text, pos, Color.White, 0, origin, 1f, SpriteEffects.None, 0);
                    }
                    return true;
                },
                InterfaceScaleType.UI));
        }
    }
}
