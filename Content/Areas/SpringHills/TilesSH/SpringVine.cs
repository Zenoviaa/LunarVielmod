using Stellamod.Content.Areas.Tundra.Abyss;
using Stellamod.Content.Areas.WondrousDarkspace.TilesWD;
using Stellamod.Core.Pixelation;
using Stellamod.Core.RibbonSystem;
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




public readonly record struct SpringVineData(Point Start, Point End);

//For this system it's simply going to use a global tile to check if there are spring vines in the area/get the spring vines that should
//be rendered
//that data will be submitted published to the SpringVineRenderer, which clears itself every render tiles
//Then it will batch them all together and draw the curving lines


//So we'll need a function for
//HasSpringVine(int i, int j)

public class SpringVineGlobalTile : GlobalTile
{
    public override void DrawEffects(int i, int j, int type, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        base.DrawEffects(i, j, type, spriteBatch, ref drawData);
        SpringVineRenderer.QueueRender(i, j);
        //SpringVineRenderer.SpringVinesToRender.Add(new());
    }
}

public class SpringViner : ModItem
{
    public override string Texture => AssetReferences.Content.Areas.SpringHills.TilesSH.SpringViner.KEY;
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
                SpringVineRenderer.KillVine(proposedPosition.ToTileCoordinates());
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


                    SpringVineRenderer.PlaceVine(start.ToTileCoordinates(), end.ToTileCoordinates());
                    startPosition = null;
                    endPosition = null;

    
                }
            }

        }


        return true;
    }
}
public class SpringVinePlayer : ModPlayer
{
    public override void OnEnterWorld()
    {
        base.OnEnterWorld();
        if (Main.netMode == NetmodeID.SinglePlayer)
            return;
        if (Main.netMode == NetmodeID.Server)
            return;

        SpringVineRenderer.RequestSpringVineData();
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

    public static readonly Dictionary<Point, Point> SpringVinePoints = new();
    public static readonly List<SpringVineData> SpringVinesToRender = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += RenderVines;
    }

    private void RenderVines(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;
        if(Main.GameUpdateCount % 4 == 0)
        {
            SpringVinesToRender.Clear();
            var rect = TileUtilities.CameraTileRectangle(384);
            for(var y = rect.Top; y < rect.Bottom; y++)
            {
                for(var x = rect.Left; x < rect.Right; x++)
                {
                    QueueRender(x, y);
                }
            }
        }
        if (SpringVinesToRender.Count > 0)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawVines, DrawLayer.BehindTiles);
        }
    }
    public static void RequestSpringVineData()
    {
        ModPacket packet = Stellamod.Instance.GetPacket(capacity: 16);
        packet.Write((byte)MessageType.RequestSpringVineData);
        packet.Send();
    }
    public static void SendSpringVineSync(int requester, int ignore, int x, int y, int width, int height)
    {
        Rectangle rect = new Rectangle(x, y, width, height);
        List<SpringVineData> points = new List<SpringVineData>();
        foreach (var kvp in SpringVinePoints)
        {
            if (rect.Contains(kvp.Key))
                points.Add(new(kvp.Key, kvp.Value));
        }

        SendSpringVineSync(requester, ignore, rect, points);
    }


    public static void SendSpringVineSync(int requester, int ignore, Rectangle areaToSend, List<SpringVineData> points)
    {
        var packet = Stellamod.Instance.GetPacket();
        packet.Write((byte)MessageType.SpringVineSync);
        packet.Write(areaToSend.X);
        packet.Write(areaToSend.Y);
        packet.Write(areaToSend.Width);
        packet.Write(areaToSend.Height);
        packet.Write(points.Count);
        foreach (var p in points)
        {
            packet.Write((ushort)p.Start.X);
            packet.Write((ushort)p.Start.Y);
            packet.Write((ushort)p.End.X);
            packet.Write((ushort)p.End.Y);
        }
        packet.Send(-1);
    }

    public static void HandleRequestPacket(BinaryReader reader, int whoAmI)
    {
        //This should loop over the world, appending points and when it gets to big it cuts it off and goes next
        List<SpringVineData> points = new();
        foreach (var wf in SpringVinePoints)
        {
            points.Add(new(wf.Key, wf.Value));
            if (points.Count >= 1500)
            {
                SendSpringVineSync(whoAmI, -1, Rectangle.Empty, points);
                points.Clear();
            }
        }

        if (points.Count > 0)
        {
            SendSpringVineSync(whoAmI, -1, Rectangle.Empty, points);
        }
    }

    public static void ReceiveSpringVineSync(BinaryReader reader, int whoAmI)
    {
        int x = reader.ReadInt32();
        int y = reader.ReadInt32();
        int width = reader.ReadInt32();
        int height = reader.ReadInt32();

        Rectangle rect = new Rectangle(x, y, width, height);
        var pointsToRemove = SpringVinePoints.Keys.Where(x => rect.Contains(x));
        foreach(var ptr in pointsToRemove)
        {
            SpringVinePoints.Remove(ptr);
        }
        
        int count = reader.ReadInt32();
        List<SpringVineData> points = new();
        for (int i = 0; i < count; i++)
        {
            ushort xPos = reader.ReadUInt16();
            ushort yPos = reader.ReadUInt16();
            ushort xPos2 = reader.ReadUInt16();
            ushort yPos2 = reader.ReadUInt16();
            SpringVinePoints.Add(new Point(xPos, yPos), new Point(xPos2, yPos2));
            points.Add(new(new Point(xPos, yPos), new(xPos2, yPos2)));
        }

        if (Main.netMode == NetmodeID.Server)
        {
            // Forward the changes to the other clients
            SendSpringVineSync(-1, -1, rect, points);
        }
    }

    public override void SaveWorldData(TagCompound tag)
    {
        base.SaveWorldData(tag);
        tag["SpringVinePointKeys"] = SpringVinePoints.Keys.ToList();
        tag["SpringVinePointValues"] = SpringVinePoints.Values.ToList();
    }
    
    public override void LoadWorldData(TagCompound tag)
    {
        base.LoadWorldData(tag);

        var keys = tag.Get<List<Point>>("SpringVinePointKeys");
        var values = tag.Get<List<Point>>("SpringVinePointValues");
        SpringVinePoints.Clear();
        for(var i = 0; i < keys.Count; i++)
        {
            SpringVinePoints.Add(keys[i], values[i]);
        }
    }

    Vector2 VineInterpolationFunction(Vector2 start, Vector2 end, float interpolant)
    {
        var perp = (end - start).RotatedBy(MathHelper.PiOver2).SafeNormalize(Vector2.Zero);
        var pos = Vector2.Lerp(start, end, interpolant);
        pos += Vector2.Lerp(Vector2.Zero, perp * 16, EasingFunction.QuadraticBump(interpolant));
        pos += Vector2.Lerp(Vector2.Zero, perp * 5, ExtraMath.Osc(0f, 1f, speed: 0.4f, offset: interpolant * 2));
        return pos;
    }

    void DrawVines(SpriteBatch sb, Vector2 sp)
    {
        var root = AssetReferences.Content.Areas.SpringHills.TilesSH.SpringVineRoot.Asset;
        var vine = AssetReferences.Content.Areas.SpringHills.TilesSH.SpringVine.Asset;
        var height = 14F;
        foreach(var sv in SpringVinesToRender)
        {

            var worldStart = sv.Start.ToWorldCoordinates();
            var worldEnd = sv.End.ToWorldCoordinates();
            var dist = Vector2.Distance(worldStart, worldEnd);
            var steps = dist / height;
            //  steps += 8;

            Random.SetSeed((int)worldEnd.X);
            for(var s = 0F; s < steps; s++)
            {
                var ratio = s / steps;
                var pos = VineInterpolationFunction(worldStart, worldEnd, ratio);
                var nextPos = VineInterpolationFunction(worldStart, worldEnd, ratio + 0.01f);
                var rot = (nextPos - pos).ToRotation();
                var drawer = SpritebatchDrawer.FromTextureGetLightingColor(vine, pos);
                drawer.VerticalFrame(Random.Next(0, 10), 10);
                drawer.BottomCenterOrigin();
                drawer.rotation = rot + MathHelper.PiOver2;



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

    public static void QueueRender(int i,  int j)
    {
        Point tile = new(i, j);
        if (!SpringVinePoints.ContainsKey(tile))
            return;

        SpringVinesToRender.Add(new(tile, SpringVinePoints[tile]));
    }

    public static void KillVine(Point start)
    {
        if (!SpringVinePoints.ContainsKey(start))
            return;
        SpringVinePoints.Remove(start);
        if (Main.netMode != NetmodeID.SinglePlayer)
            SendSpringVineSync(-1, -1, start.X, start.Y, 1, 1);
    }

    public static void PlaceVine(Point start, Point end)
    {
        if (SpringVinePoints.ContainsKey(start))
        {
            SpringVinePoints[start] = end;
        }
        else
        {
            SpringVinePoints.Add(start, end);
        }

        if (Main.netMode != NetmodeID.SinglePlayer)
           SendSpringVineSync(-1, -1, start.X, start.Y, 1, 1);
    }
}



