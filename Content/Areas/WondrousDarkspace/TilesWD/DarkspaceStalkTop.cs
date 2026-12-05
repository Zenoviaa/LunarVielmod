using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Stellamod.Content.Areas.WondrousDarkspace.TilesWD;

public class DarkspaceShroomBouncePlayer : ModPlayer
{
    private readonly record struct BounceResult(bool Success, int TileX, int TileY);
    float _shroomBounceTimer;
    float _bounceDelay;
    float BounceSpeed => 19;
    float BounceDelay => _bounceDelay;
    BounceResult ShouldBounceOffShroom()
    {
        if (_shroomBounceTimer > 0)
            return new(false, 0, 0);
        var myRect = Player.getRect();
        var center = Player.Center.ToTileCoordinates();
        int yOffset = -8;
        for (var i = -3; i <= 3; i++)
        {
            for (var j = -3; j <= 3; j++)
            {
                var point = center + new Point(i, j);
                var tile = Framing.GetTileSafely(point);
                if (!tile.HasTile)
                    continue;
                if (tile.TileType == DarkspaceStalkGlobalTile.DarkspaceStalkTopType1)
                {
                    var rect = DrawUtilities.CenterRectangle(point.ToWorldCoordinates(), 32, 16);
                    rect.Y += yOffset;
                    if (rect.Intersects(myRect))
                        return new(true, point.X, point.Y);
                }

                if (tile.TileType == DarkspaceStalkGlobalTile.DarkspaceStalkTopType2)
                {
                    var rect = DrawUtilities.CenterRectangle(point.ToWorldCoordinates(), 54, 24);
                    rect.Y += yOffset;
                    if (rect.Intersects(myRect))
                        return new(true, point.X, point.Y);
                }

                if (tile.TileType == DarkspaceStalkGlobalTile.DarkspaceStalkTopType3)
                {
                    var rect = DrawUtilities.CenterRectangle(point.ToWorldCoordinates(), 80, 24);
                    rect.Y += yOffset;
                    if (rect.Intersects(myRect))
                        return new(true, point.X, point.Y);
                }
            }
        }
        return new(false, 0, 0);
    }

    void BounceOffShroom(int tileX, int tileY)
    {
    
        var bounceHeight = BounceSpeed;
        var tile = Main.tile[tileX, tileY];
        if(tile.TileType == DarkspaceStalkGlobalTile.DarkspaceStalkTopType1)
        {
            bounceHeight *= 0.6f;
        }

        if (tile.TileType == DarkspaceStalkGlobalTile.DarkspaceStalkTopType2)
        {
            bounceHeight *= 0.8f;
        }
        _bounceDelay = MathHelper.Lerp(64, 37, bounceHeight / BounceSpeed);
        _shroomBounceTimer = _bounceDelay;
        Player.velocity.Y = -bounceHeight;
        var rand = MRand.NextBool(2) ? 0 : 1;
        SoundStyle s;
        if (rand == 0)
        {
            s = AssetReferences.Assets.Sounds.ShroomBounce1.Asset;
        }
        else
        {
            s = AssetReferences.Assets.Sounds.ShroomBounce2.Asset;
        }
        s = s with { PitchVariance = 0.5F };
        SoundEngine.PlaySound(s, Player.position);

        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(
            Player.Center,
            Player.Center + new Vector2(0, -15),
            TriColorPalette.Moonly,
            new Vector2(3, 10));
        ParticleUtils.CreateSwirlingDustBurst2(fac);
        if (Main.myPlayer == Player.whoAmI)
        {
            DarkspaceStalkRenderer.BounceSquishEffect(tileX, tileY);
        }
    }


    public override void PreUpdateMovement()
    {
        base.PreUpdateMovement();
        var result = ShouldBounceOffShroom();
        if (result.Success)
        {
            BounceOffShroom(result.TileX, result.TileY);
        }
        if (_shroomBounceTimer > 0)
        {
            _shroomBounceTimer--;
            Player.fullRotation = MathHelper.Lerp(0, MathHelper.TwoPi, EasingFunction.OutSine(_shroomBounceTimer / _bounceDelay));
            Player.fullRotationOrigin = Player.Size * 0.5f;
        }
    }
}

public class DarkspaceStalkGlobalTile : GlobalTile
{
    public static int DarkspaceStalkTopType1;
    public static int DarkspaceStalkTopType2;
    public static int DarkspaceStalkTopType3;
    public static int DarkspaceStalkType;
    public static readonly List<int> DarkspaceStalks = new();
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        DarkspaceStalks.Clear();
        DarkspaceStalkTopType1 = ModContent.TileType<DarkspaceStalkTop>();
        DarkspaceStalkTopType2 = ModContent.TileType<DarkspaceStalkTop2>();
        DarkspaceStalkTopType3 = ModContent.TileType<DarkspaceStalkTop3>();
        DarkspaceStalkType = ModContent.TileType<DarkspaceStalk>();
        DarkspaceStalks.Add(DarkspaceStalkTopType1);
        DarkspaceStalks.Add(DarkspaceStalkTopType2);
        DarkspaceStalks.Add(DarkspaceStalkTopType3);
        DarkspaceStalks.Add(DarkspaceStalkType);
    }

    public static bool IsStalk(int type)
    {
        return DarkspaceStalks.Contains(type);
    }

    public override void DrawEffects(int i, int j, int type, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        base.DrawEffects(i, j, type, spriteBatch, ref drawData);
        if (type == DarkspaceStalkTopType1 ||
            type == DarkspaceStalkTopType2 ||
            type == DarkspaceStalkTopType3)
        {
            DarkspaceStalkRenderer.DrawData.Add(new(i, j, type));
        }
    }
}

public readonly record struct ShroomDrawData(int X, int Y, int Type);
public readonly record struct StalkData(int StemX, int StemY, StalkStyle StalkStyle);
public readonly record struct TileStalkDataPair(int X, int Y, StalkData StalkData);

public class StalkDataSerializer : TagSerializer<StalkData, TagCompound>
{
    public override StalkData Deserialize(TagCompound tag)
    {
        var stemX = tag.Get<int>("StemX");
        var stemY = tag.Get<int>("StemY");
        var style = (StalkStyle)tag.Get<int>("StalkStyle");
        return new(stemX, stemY, style);
    }

    public override TagCompound Serialize(StalkData value)
    {
        return new TagCompound
        {
            ["StemX"] = value.StemX,
            ["StemY"] = value.StemY,
            ["StalkStyle"] = (int)value.StalkStyle
        };
    }
}

public enum StalkStyle : byte
{
    HumpBack,
    CCurve,
    Straight
}
public class DarkspaceStalksPlayer : ModPlayer
{
    public override void OnEnterWorld()
    {
        base.OnEnterWorld();
        if (Main.netMode == NetmodeID.SinglePlayer)
            return;
        if (Main.netMode == NetmodeID.Server)
            return;

        DarkspaceStalks.RequestMushroomData();
    }
}

public class DarkspaceStalks : ModSystem
{
    public static HashSet<Point> StalkRoots = new();
    public static Dictionary<Point, StalkData> StalkLookup = new();
    public override void ClearWorld()
    {
        base.ClearWorld();
        StalkRoots.Clear();
        StalkLookup.Clear();
    }

    public override void SaveWorldData(TagCompound tag)
    {
        base.SaveWorldData(tag);
        tag["stalkTiles"] = StalkLookup.Keys.ToList();
        tag["stalkData"] = StalkLookup.Values.ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        base.LoadWorldData(tag);
        var names = tag.Get<List<Point>>("stalkTiles");
        var values = tag.Get<List<StalkData>>("stalkData");
        StalkLookup = names.Zip(values, (k, v) => new { Key = k, Value = v }).ToDictionary(x => x.Key, x => x.Value);
        StalkRoots.Clear();
        foreach (var v in values)
        {
            StalkRoots.Add(new Point(v.StemX, v.StemY));
        }
    }

    public static void PlaceStalk(int x, int y, StalkData stalkData)
    {
        var shroomPoint = new Point(x, y);
        if (StalkLookup.ContainsKey(shroomPoint))
        {
            StalkLookup[shroomPoint] = stalkData;
        }
        else
        {
            StalkLookup.Add(shroomPoint, stalkData);
        }
        StalkRoots.Add(new Point(stalkData.StemX, stalkData.StemY));
    }

    public static void KillStalk(int x, int y)
    {
        var shroomPoint = new Point(x, y);
        if (!StalkLookup.ContainsKey(shroomPoint))
            return;


        var data = StalkLookup[shroomPoint];
        StalkRoots.Remove(new Point(data.StemX, data.StemY));
        StalkLookup.Remove(shroomPoint);
    }
    public static void RequestMushroomData()
    {
        ModPacket packet = Stellamod.Instance.GetPacket(capacity: 16);
        packet.Write((byte)MessageType.RequestMushroomData);
        packet.Send();
    }
    public static void SendMushroomSync(int requester, int ignore, int x, int y, int width, int height)
    {
        Rectangle rect = new Rectangle(x, y, width, height);
        List<TileStalkDataPair> points = new();
        foreach (var stalk in StalkLookup)
        {
            if (rect.Contains(new Point(stalk.Key.X, stalk.Key.Y)))
                points.Add(new(stalk.Key.X, stalk.Key.Y, stalk.Value));
        }

        SendMushroomSync(requester, ignore, rect, points);
    }


    public static void SendMushroomSync(int requester, int ignore, Rectangle areaToSend, List<TileStalkDataPair> points)
    {
        var packet = Stellamod.Instance.GetPacket();
        packet.Write((byte)MessageType.MushroomSync);
        packet.Write(areaToSend.X);
        packet.Write(areaToSend.Y);
        packet.Write(areaToSend.Width);
        packet.Write(areaToSend.Height);
        packet.Write(points.Count);
        foreach (var p in points)
        {
            packet.Write((ushort)p.X);
            packet.Write((ushort)p.Y);
            packet.Write((ushort)p.StalkData.StemX);
            packet.Write((ushort)p.StalkData.StemY);
            packet.Write((byte)p.StalkData.StalkStyle);
        }
        packet.Send(-1);
    }

    public static void HandleRequestPacket(BinaryReader reader, int whoAmI)
    {
        //This should loop over the world, appending points and when it gets to big it cuts it off and goes next
        List<TileStalkDataPair> points = new();
        foreach (var stalk in StalkLookup)
        {
            points.Add(new(stalk.Key.X, stalk.Key.Y, stalk.Value));
            if (points.Count >= 1500)
            {
                SendMushroomSync(whoAmI, -1, Rectangle.Empty, points);
                points.Clear();
            }
        }

        if (points.Count > 0)
        {
            SendMushroomSync(whoAmI, -1, Rectangle.Empty, points);
        }
    }

    public static void ReceiveMushroomSync(BinaryReader reader, int whoAmI)
    {
        int x = reader.ReadInt32();
        int y = reader.ReadInt32();
        int width = reader.ReadInt32();
        int height = reader.ReadInt32();

        Rectangle rect = new Rectangle(x, y, width, height);
        StalkLookup = StalkLookup.Where(x => !rect.Contains(x.Key)).ToDictionary();
        StalkRoots = StalkRoots.Where(x => !rect.Contains(x)).ToHashSet();

        int count = reader.ReadInt32();
        List<TileStalkDataPair> points = new();
        for (int i = 0; i < count; i++)
        {

            // var waterfall = new WaterfallPoint(new Point(xPos, yPos));

            /*
             * 
             *             packet.Write((ushort)p.X);
            packet.Write((ushort)p.Y);
            packet.Write((ushort)p.StalkData.StemX);
            packet.Write((ushort)p.StalkData.StemY);
            packet.Write((byte)p.StalkData.StalkStyle);
             */
            Point p = new();
            p.X = reader.ReadUInt16();
            p.Y = reader.ReadUInt16();

            int stemX = reader.ReadUInt16();
            int stemY = reader.ReadUInt16();
            StalkStyle stalkStyle = (StalkStyle)reader.ReadByte();
            var stalkData = new StalkData(stemX, stemY, stalkStyle);
            StalkLookup.Add(p, stalkData);
            points.Add(new(p.X, p.Y, stalkData));
        }

        if (Main.netMode == NetmodeID.Server)
        {
            // Forward the changes to the other clients
            SendMushroomSync(-1, -1, rect, points);
        }
    }
}


public class ShroomBounceData(int X, int Y, float Timer)
{
    public int x = X;
    public int y = Y;
    public float timer = Timer;
}

[Autoload(Side = ModSide.Client)]
public class DarkspaceStalkRenderer : ModSystem
{
    public const int STALK_POINTS = 16;
    static Vector2[] _pointBuffer = new Vector2[STALK_POINTS];
    static VertexPositionColorTexture[] _buffer;
    public static readonly List<ShroomDrawData> DrawData = new();
    public static List<ShroomBounceData> BounceAnimationData = new();
    public override void Load()
    {
        base.Load();
        On_Main.DrawTiles += ResetDrawData;
        On_Main.DoDraw_DrawNPCsOverTiles += DrawOverNPCs;
    }


    public override void PostUpdateEverything()
    {
        base.PostUpdateEverything();
        if (BounceAnimationData.Count <= 0)
            return;
        foreach (var data in BounceAnimationData)
        {
            data.timer--;
        }
        BounceAnimationData.RemoveAll(x => x.timer <= 0);
    }

    private void ResetDrawData(On_Main.orig_DrawTiles orig, Main self, bool solidLayer, bool forRenderTargets, bool intoRenderTargets, int waterStyleOverride)
    {
        DrawData.Clear();
        orig(self, solidLayer, forRenderTargets, intoRenderTargets, waterStyleOverride);
        PrepareBatch();
    }
    public static void BounceSquishEffect(int x, int y)
    {
        BounceAnimationData.Add(new(x, y, 90));
    }
    void PrepareBatch()
    {
        if (DrawData.Count <= 0)
            return;
        var batch = new List<VertexPositionColorTexture>();
        var points = _pointBuffer;
        foreach (var data in DrawData)
        {
            var shroomPoint = new Point(data.X, data.Y);
            var stalkData = DarkspaceStalks.StalkLookup[shroomPoint];
            var shroomStart = shroomPoint.ToWorldCoordinates();
            var stemStart = Vector2.TileToWorldCenter(stalkData.StemX, stalkData.StemY);
            Color GetTrailColor(float ratio)
            {
                var pos = Vector2.Lerp(stemStart, shroomStart, ratio);
                return Lighting.GetColor(pos.ToTileCoordinates());
            }
            float GetTrailWidth(float ratio)
            {
                if (data.Type == DarkspaceStalkGlobalTile.DarkspaceStalkTopType2)
                    return 7;
                if (data.Type == DarkspaceStalkGlobalTile.DarkspaceStalkTopType3)
                    return 10;

                return 5;
            }

            Vector2 Curve(float ratio)
            {
                switch (stalkData.StalkStyle)
                {
                    default:
                    case StalkStyle.Straight:
                        {
                            var pos = Vector2.Lerp(stemStart + new Vector2(0, 0), shroomStart, ratio);
                            pos.X += MathHelper.Lerp(-32, 0, EasingFunction.InSine(ratio));
                            //   pos = Vector2.Lerp(pos, mid, EasingFunction.QuadraticBump(ratio));
                            return pos;
                        }
                    case StalkStyle.HumpBack:
                        {
                            var pos = Vector2.Lerp(stemStart + new Vector2(0, 0), shroomStart, ratio);
                            pos.X += MathHelper.Lerp(32, 0, EasingFunction.InSine(ratio));
                            //   pos = Vector2.Lerp(pos, mid, EasingFunction.QuadraticBump(ratio));
                            return pos;
                        }


                }
            }
            //we substract 2 here so it goes slightly into the shroom
            var div = (float)(STALK_POINTS - 1);
            for (var i = 0F; i < STALK_POINTS; i++)
            {
                var ratio = i / div;
                //We start from -0.1f here so it goes slightly into the tile
                points[(int)i] = Curve(MathHelper.Lerp(-0.1f, 1f, ratio));
            }
            batch.AddRange(DrawUtilities.PrepareSimpleTrailingNoSmoothing(points, GetTrailColor, GetTrailWidth, skipPrune: true));
        }
        _buffer = batch.ToArray();
    }

    private void DrawOverNPCs(On_Main.orig_DoDraw_DrawNPCsOverTiles orig, Main self)
    {
        orig(self);

        DrawShroomTops();
    }

    void DrawStems()
    {
        var stemTex = AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStem.Asset;

        DrawUtilities.DrawWithBasicEffect(_buffer, stemTex);
    }

    void DrawPixelatedStems(GraphicsDevice gDevice)
    {

        DrawStems();
    }
    void DrawShroomTops()
    {
        if (Main.gameMenu)
            return;
        if (_buffer == null)
            return;
        if (DrawData.Count <= 0)
            return;

        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedStems, DrawLayer.BehindTiles);
        var spriteBatch = Main.spriteBatch;
        var tex = AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStalkTop.Asset;
        var beginner = SpritebatchParams.InWorldAndZoomed();


        using (spriteBatch.Ctx(beginner))
        {
            foreach (var data in DrawData)
            {
                var pos = Vector2.TileToWorldCenter(data.X, data.Y); // new Point(data.X, data.Y).ToWorldCoordinates();
                int frame = 0;
                if (data.Type == DarkspaceStalkGlobalTile.DarkspaceStalkTopType1)
                {
                    frame = 0;
                }
                else if (data.Type == DarkspaceStalkGlobalTile.DarkspaceStalkTopType2)
                {
                    frame = 1;
                }
                else if (data.Type == DarkspaceStalkGlobalTile.DarkspaceStalkTopType3)
                {
                    frame = 2;
                }
                var drawer = SpritebatchDrawer.FromTextureGetLightingColor(tex, pos);
                drawer.VerticalFrame(frame, 3);
                drawer.BottomCenterOrigin();
                drawer.rotation = ExtraMath.Osc(-0.1f, 0.1f, speed: 1, offset: data.X);
                drawer.worldPosition.Y += 10;
                Lighting.AddLight(drawer.worldPosition, new Vector3(0.5f));


                foreach (var bData in BounceAnimationData)
                {
                 //   Main.NewText($"{data.X}, {data.Y}");
                    if (bData.x == data.X &&
                        bData.y == data.Y)
                    {
                   
                        drawer.scale = Vector2.Lerp(Vector2.One, new Vector2(1.4f, 0.8f), EasingFunction.OutQuad(bData.timer / 90F));
                    }
                }

                spriteBatch.Draw(drawer);

                drawer.color = Color.White * ExtraMath.Osc(0.25f, 0.5f, speed: 1, offset: data.X);
                drawer.color.A = 0;
                spriteBatch.Draw(drawer);

                drawer.color *= 0.1f;
                var offset = ExtraMath.Osc(4, 16);
                foreach (var pos2 in Vector2.CardinalOffsets)
                {
                    drawer.worldPosition = pos + pos2 * offset + new Vector2(0, 10);
                    spriteBatch.Draw(drawer);

                }
            }
        }
    }
}
public class DarkspaceStalkItem : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStalkItem.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToPlaceableTile(ModContent.TileType<DarkspaceStalk>());
    }
}
#region Tops
public class DarkspaceStalkTopItem1 : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStalkTopItem1.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToPlaceableTile(ModContent.TileType<DarkspaceStalkTop>());
    }
}
public class DarkspaceStalkTopItem2 : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStalkTopItem2.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToPlaceableTile(ModContent.TileType<DarkspaceStalkTop2>());
    }
}
public class DarkspaceStalkTopItem3 : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStalkTopItem3.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToPlaceableTile(ModContent.TileType<DarkspaceStalkTop3>());
    }
}

public abstract class ADarkspaceStalkTop<TItem> : DarkspaceStalkTop<TItem> where TItem : ModItem
{
    public abstract int ShroomFrame { get; }
}

public class DarkspaceStalkTop : ADarkspaceStalkTop<DarkspaceStalkTopItem1>
{
    public override int ShroomFrame => 0;
}

public class DarkspaceStalkTop2 : ADarkspaceStalkTop<DarkspaceStalkTopItem2>
{
    public override int ShroomFrame => 1;
}

public class DarkspaceStalkTop3 : ADarkspaceStalkTop<DarkspaceStalkTopItem3>
{
    public override int ShroomFrame => 2;
}


#endregion
public class DarkspaceStalk : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStalk.KEY;
    public override void SetStaticDefaults()
    {

        //Main.tileFrameImportant[Type] = true;
        Main.tileLargeFrames[Type] = 2;
        TileID.Sets.ChecksForMerge[Type] = true;
        TileID.Sets.IsATreeTrunk[Type] = true;
        Main.tileAxe[Type] = true;
        RegisterItemDrop(ModContent.ItemType<DarkspaceStalkItem>());
        AddMapEntry(new Color(114, 163, 173));
    }

    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        if (fail || effectOnly)
            return;

        Framing.GetTileSafely(i, j).HasTile = false;

        var upTile = Framing.GetTileSafely(i, j - 1);
        var leftTile = Framing.GetTileSafely(i - 1, j);
        var rightTile = Framing.GetTileSafely(i + 1, j);

        if (upTile.HasTile && DarkspaceStalkGlobalTile.IsStalk(upTile.TileType))
            WorldGen.KillTile(i, j - 1);
        if (leftTile.HasTile && DarkspaceStalkGlobalTile.IsStalk(leftTile.TileType))
            WorldGen.KillTile(i - 1, j);
        if (rightTile.HasTile && DarkspaceStalkGlobalTile.IsStalk(rightTile.TileType))
            WorldGen.KillTile(i + 1, j);
    }
}

public class DarkspaceStalkTop<TItem> : ModTile where TItem : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStalk.KEY;
    public override void SetStaticDefaults()
    {
        //Main.tileFrameImportant[Type] = true;
        Main.tileLargeFrames[Type] = 2;
        TileID.Sets.ChecksForMerge[Type] = true;
        TileID.Sets.IsATreeTrunk[Type] = true;
        Main.tileAxe[Type] = true;
        RegisterItemDrop(ModContent.ItemType<TItem>());
        AddMapEntry(new Color(114, 163, 173));
    }
}
