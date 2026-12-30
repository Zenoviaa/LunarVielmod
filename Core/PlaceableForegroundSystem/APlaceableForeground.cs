using ReLogic.Content;
using Stellamod.Content.Areas.Collosseum.TilesCL;
using Stellamod.Content.Areas.SpringHills.TilesSH;
using Stellamod.Core.StampSystem;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Core.PlaceableForegroundSystem;

public class ForegroundPlacer : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.UI.DevTools.ForegroundPlacer.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.width = 16;
        Item.height = 16;
        Item.rare = ItemRarityID.Green;
        Item.useTime = 30;
        Item.useAnimation = 30;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.autoReuse = false;
        Item.noUseGraphic = true;
        Item.noMelee = true;
        Item.UseSound = SoundID.Item42;
    }


    public override bool AltFunctionUse(Player player)
    {
        return true;
    }

    public override bool? UseItem(Player player)
    {
        if (Main.myPlayer == player.whoAmI)
        {
            float mouseX = Main.MouseWorld.X;
            float mouseY = Main.MouseWorld.Y;//(int)(Main.MouseWorld.Y / 16);

            Vector2 proposedPosition = new Vector2(mouseX, mouseY);
            if (player.altFunctionUse == 2)
            {
                PlaceableForegrounds.Instance.KillStamp(proposedPosition.ToTileCoordinates());

            }
            else
            {
                PlaceableForegrounds.Instance.PlaceStamp(
                    proposedPosition.ToTileCoordinates(),
                    new(proposedPosition.ToTileCoordinates(), ForegroundLoader.ForegroundType<PlaceableDesertForeground1>()));
            }
        }


        return true;
    }
}

public class ForegroundLoader : ModSystem
{
    public static APlaceableForeground[] Foregrounds;
    public override void PostAddRecipes()
    {
        base.PostAddRecipes();
        Foregrounds = ModContent.GetContent<APlaceableForeground>().ToArray();
        for (var i = 0; i < Foregrounds.Length; i++)
        {
            Foregrounds[i].Type = i;
        }
    }
    public static int GetForegroundType(string name) => Find(name).Type;
    public static string GetForegroundName(int type) => Foregrounds[type].Name;
    public static int ForegroundType<T>() where T : APlaceableForeground
    {
        return ModContent.GetInstance<T>().Type;
    }

    public static APlaceableForeground Find(string name)
    {
        foreach (var foreground in Foregrounds)
        {
            if (foreground.Name == name)
                return foreground;
        }
        return null;
    }
}

[Autoload(Side = ModSide.Client)]
public class PlaceableForegroundRenderer : ModSystem
{
    public static readonly List<PlaceableForegroundData> ActiveForegrounds = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += PrepareForegrounds;
        On_Main.DrawInfernoRings += RenderOverWater;
    }

    private void RenderOverWater(On_Main.orig_DrawInfernoRings orig, Main self)
    {
        orig(self);
        DrawForeground();
    }

    private void DrawForeground()
    {
        if (ActiveForegrounds.Count <= 0)
            return;
        var sb = Main.spriteBatch;
        using (sb.Ctx(sb.Parameters))
        {
            for (var i = 0; i < ActiveForegrounds.Count; i++)
            {
                var data = ActiveForegrounds[i];
                var drawData = ForegroundLoader.Foregrounds[data.Type].GetDrawData();
                var drawer = SpritebatchDrawer.FromTextureWhite(drawData.TextureAsset);
                drawer.worldPosition = data.Start.ToWorldCoordinates();

                var diff = drawer.worldPosition - Main.LocalPlayer.Center;
                drawer.worldPosition += diff * 0.2f;
                drawer.BottomCenterOrigin();
                sb.Draw(drawer);
            }
        }
    }

    private void PrepareForegrounds(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;

        if (Main.GameUpdateCount % 15 == 0)
        {
            Rebuild();
        }
    }

    public void Rebuild()
    {
        ActiveForegrounds.Clear();
        var rect = TileUtilities.CameraTileRectangle(666);
        for (var y = rect.Top; y < rect.Bottom; y++)
        {
            for (var x = rect.Left; x < rect.Right; x++)
            {
                QueueRender(x, y);
            }
        }
    }


    public void QueueRender(int i, int j)
    {
        Point tile = new(i, j);
        if (!PlaceableForegrounds.Instance.Data.ContainsKey(tile))
            return;

        ActiveForegrounds.Add(PlaceableForegrounds.Instance.Data[tile]);
    }
}
public record struct PlaceableForegroundDrawData(Asset<Texture2D> TextureAsset);
public abstract class APlaceableForeground : ModType
{
    public int Type { get; set; }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }
    public sealed override void SetupContent()
    {
        base.SetupContent();
        SetStaticDefaults();
    }
    protected sealed override void Register()
    {
        ModTypeLookup<APlaceableForeground>.Register(this);
    }

    public abstract PlaceableForegroundDrawData GetDrawData();
}

public readonly record struct PlaceableForegroundData(Point Start, int Type);
public class PlaceableForegroundSerializer : TagSerializer<PlaceableForegroundData, TagCompound>
{
    public override PlaceableForegroundData Deserialize(TagCompound tag)
    {
        var start = tag.Get<Point>("Start");
        var type = tag.Get<string>("Type");
        return new(start, NameToType(type));
    }
    public override TagCompound Serialize(PlaceableForegroundData value)
    {
        return new TagCompound
        {
            ["Start"] = value.Start,
            ["Type"] = TypeToName(value.Type),
        };
    }
    public int NameToType(string name)
    {
        return ForegroundLoader.GetForegroundType(name);
    }
    public string TypeToName(int type)
    {
        return ForegroundLoader.GetForegroundName(type);
        // return ForegroundLoader.Foregrounds[type].Name;
    }
}

public class PlaceableForegrounds : AStampSystem<PlaceableForegroundData>
{
    public override PlaceableForegroundData NetReceive(BinaryReader reader, Point tilePoint)
    {
        ushort startX = reader.ReadUInt16();
        ushort startY = reader.ReadUInt16();
        int type = reader.ReadInt32();
        return new(new Point(startX, startY), type);
    }

    public override void NetSend(ModPacket writer, PlaceableForegroundData data)
    {
        writer.Write((ushort)data.Start.X);
        writer.Write((ushort)data.Start.Y);
        writer.Write(data.Type);
    }
}