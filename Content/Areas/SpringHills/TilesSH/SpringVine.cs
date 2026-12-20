using Stellamod.Content.Areas.Tundra.Abyss;
using Stellamod.Content.Areas.WondrousDarkspace.TilesWD;
using Stellamod.Core.Pixelation;
using Stellamod.Core.RibbonSystem;
using Stellamod.Core.StampSystem;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

//Here's how the API for the new stamp system is going to work
//The stamp system is going to abstract away all of the data and netsyncing for objects arbitrarily placed in the world
//Remember to still keep the structs as small as possible!




//For this system it's simply going to use a global tile to check if there are spring vines in the area/get the spring vines that should
//be rendered
//that data will be submitted published to the SpringVineRenderer, which clears itself every render tiles
//Then it will batch them all together and draw the curving lines


//So we'll need a function for
//HasSpringVine(int i, int j)

[Autoload(Side = ModSide.Client)]
public class SpringVineHelper : ModSystem
{
    public static int SpringVinerType;
    public override void PostSetupRecipes()
    {
        base.PostSetupRecipes();
        SpringVinerType = ModContent.ItemType<SpringViner>();
    }

    public override void PostDrawTiles()
    {
        base.PostDrawTiles();
        if(Main.LocalPlayer.HeldItem.type == SpringVinerType)
        {
            
            Main.spriteBatch.Begin();
            
            var rect = TileUtilities.CameraTileRectangle(384);
            for (var y = rect.Top; y < rect.Bottom; y++)
            {
                for (var x = rect.Left; x < rect.Right; x++)
                {
                    var tilePoint = new Point(x, y);
                    if (SpringVines.Instance.Data.ContainsKey(tilePoint))
                    {
                        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
                        drawer.worldPosition = tilePoint.ToWorldCoordinates();
                        drawer.color = Color.Red * ExtraMath.Osc(0.5f, 1f);
                        Main.spriteBatch.Draw(drawer);
                    }
                }
            }

            var drawer2 = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
            drawer2.worldPosition = Main.MouseWorld.ToTileCoordinates().ToWorldCoordinates();
            drawer2.color = Color.White * ExtraMath.Osc(0.5f, 1f);
            Main.spriteBatch.Draw(drawer2);



            Main.spriteBatch.End();
        }
    }
}
public class SpringViner : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringViner.KEY;
    public static Vector2? startPosition;
    public static Vector2? endPosition;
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
                SpringVines.Instance.KillStamp(proposedPosition.ToTileCoordinates());
                
            }
            else
            {
                if (startPosition == null)
                {
                    startPosition = proposedPosition;

                }
                else if (endPosition == null)
                {
                    endPosition = proposedPosition;
                }

                if (startPosition != null && endPosition != null)
                {
                    Vector2 start = startPosition.Value;
                    Vector2 end = endPosition.Value;
                    Vector2 temp = start;


                    SpringVines.Instance.PlaceStamp(
                        start.ToTileCoordinates(),
                        new(start.ToTileCoordinates(), end.ToTileCoordinates()));
                    startPosition = null;
                    endPosition = null;
                }
            }
        }


        return true;
    }
}



public readonly record struct SpringVineData(Point Start, Point End);
public class SpringVineSerializer : TagSerializer<SpringVineData, TagCompound>
{
    public override SpringVineData Deserialize(TagCompound tag)
    {
        var start = tag.Get<Point>("Start");
        var end = tag.Get<Point>("End");
        return new(start, end);
    }

    public override TagCompound Serialize(SpringVineData value)
    {
        return new TagCompound
        {
            ["Start"] = value.Start,
            ["End"] = value.End,
        };
    }
}

public class SpringVines : AStampSystem<SpringVineData>
{

    public override SpringVineData NetReceive(BinaryReader reader, Point tilePoint)
    {
        ushort startX = reader.ReadUInt16();
        ushort startY = reader.ReadUInt16();
        ushort endX = reader.ReadUInt16();
        ushort endY = reader.ReadUInt16();
        Point start = new Point(startX, startY);
        Point end = new Point(endX, endY);
        return new(start, end);
    }

    public override void NetSend(ModPacket writer, SpringVineData data)
    {
        writer.Write((ushort)data.Start.X);
        writer.Write((ushort)data.Start.Y);
        writer.Write((ushort)data.End.X);
        writer.Write((ushort)data.End.Y);
    }
}

[Autoload(Side = ModSide.Client)]
public class SpringVineRenderer : ModSystem
{
    UnifiedRandom Random
    {
        get
        {
            field ??= new UnifiedRandom();
            return field;
        }
    }

    public static readonly List<SpringVineData> SpringVinesToRender = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += RenderVines;
        On_Main.DrawBackground += NoBG;
    }

    private void NoBG(On_Main.orig_DrawBackground orig, Main self)
    {
        orig(self);
    }

    private void RenderVines(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;
     //   Main.worldSurface = 1000;
       // Main.ugBackTransition = -10;
      //  Main.ugBackTransition = 0;
     //   Main.shimmerAlpha = 1F;
        if(Main.GameUpdateCount % 4 == 0)
        {
            SpringVinesToRender.Clear();
            var rect = TileUtilities.CameraTileRectangle(666);
            for(var y = rect.Top; y < rect.Bottom; y++)
            {
                for(var x = rect.Left; x < rect.Right; x++)
                {
                    QueueRender(x, y);
                }
            }
        }
      //  Main.NewText(SpringVinesToRender.Count);
        if (SpringVinesToRender.Count > 0)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawVines, DrawLayer.BehindTiles);
        }
    }

    Vector2 VineInterpolationFunction(Vector2 start, Vector2 end, float interpolant)
    {
        var perp = (end - start).RotatedBy(MathHelper.PiOver2).SafeNormalize(Vector2.Zero);
        var pos = Vector2.Lerp(start, end, interpolant);
        pos += Vector2.Lerp(Vector2.Zero, perp * 16, EasingFunction.QuadraticBump(interpolant));
        pos += Vector2.Lerp(Vector2.Zero, perp * 8, ExtraMath.Osc(0f, 1f, speed: 0.4f, offset: interpolant * 2));
        pos += Vector2.Lerp(-perp * 24, perp * 24, ExtraMath.Osc(0f, 1f, 0, offset: interpolant * 16));
        return pos;
    }

    void DrawVines(SpriteBatch sb, Vector2 sp)
    {
        var root = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringVineRoot.Asset;
        var vine = AssetReferences.Assets.Textures.SpringHills.Tiles.SpringVine.Asset;
        var height = 9F;
        foreach(var sv in SpringVinesToRender)
        {

            var worldStart = sv.Start.ToWorldCoordinates();
            var worldEnd = sv.End.ToWorldCoordinates();
            var dist = Vector2.Distance(worldStart, worldEnd);
            var steps = dist / height;
            Random.SetSeed((int)worldEnd.X);
            for(var s = steps; s > 0; s--)
            {
                var ratio = s / steps;
                var nextRatio = (s + 1) / steps;
                var pos = VineInterpolationFunction(worldStart, worldEnd, ratio);
                var nextPos = VineInterpolationFunction(worldStart, worldEnd, nextRatio);
                var rot = (nextPos - pos).ToRotation();
                var drawer = SpritebatchDrawer.FromTextureGetLightingColor(vine, pos);
                drawer.VerticalFrame(Random.Next(0, 10), 10);
                drawer.BottomCenterOrigin();
                drawer.rotation = rot + MathHelper.PiOver2;


                var distToNextPoint = Vector2.Distance(pos, nextPos);
                var scaleX = distToNextPoint / height;
                drawer.scale.X = scaleX;
                sb.Draw(drawer);
            }
        }

        foreach (var sv in SpringVinesToRender)
        {
            var worldStart = sv.Start.ToWorldCoordinates();
            var worldEnd = sv.End.ToWorldCoordinates();


            Vector2 InterpolationFunction(float interpolant)
            {
                return Vector2.Lerp(worldStart, worldEnd, interpolant);
            }

            Random.SetSeed((int)worldEnd.X);
            void Draw(float start, float end)
            {
                var startPos = InterpolationFunction(start);
                var startNextPos = InterpolationFunction(end);

                var startRot = (startNextPos - startPos).ToRotation();
                var drawer = SpritebatchDrawer.FromTextureGetLightingColor(root, startPos);
                drawer.VerticalFrame(Random.Next(3), 3);
                drawer.BottomCenterOrigin();
                drawer.rotation = startRot + MathHelper.PiOver2;
                sb.Draw(drawer);
            }

            Draw(0f, 0.01f);
            Draw(1f, 0.98f);
        }
    }

    public void QueueRender(int i,  int j)
    {
        Point tile = new(i, j);
        if (!SpringVines.Instance.Data.ContainsKey(tile))
            return;

        SpringVinesToRender.Add(SpringVines.Instance.Data[tile]);
    }
}



