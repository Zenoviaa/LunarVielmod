using ReLogic.Content;
using Stellamod.Assets;
using Stellamod.Core.Shaders;
using Stellamod.Core.Shaders.MagicTrails;
using Stellamod.Content.Biomes;
using Stellamod.Content.CommonMaterials;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Utilities;
using Stellamod.Effects.Darkspace;
using Stellamod.Helpers;
using Stellamod.Visual.Particles;
using System;
using System.Runtime.CompilerServices;
using System.Xml;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.WondrousDarkspace.TilesWD;

public class SilkGlobalTile : GlobalTile
{
    public override void RandomUpdate(int i, int j, int type)
    {
        base.RandomUpdate(i, j, type);

    }
}

public class SilkTile : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileMergeDirt[Type] = true;
        Main.tileBlockLight[Type] = true;
        RegisterItemDrop(ModContent.ItemType<SilkTileBlock>());
        // DustType = Main.rand.Next(110, 113);

        MineResist = 1f;
        MinPick = 50;

        AddMapEntry(Color.LightGray);

        // TODO: implement
        // SetModTree(new Trees.ExampleTree());
    }
    public override void NumDust(int i, int j, bool fail, ref int num)
    {
        num = fail ? 1 : 3;
    }
    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        base.KillTile(i, j, ref fail, ref effectOnly, ref noItem);
    }
}

[Autoload(Side = ModSide.Client)]
public class MiracleSilkRenderer : ModSystem
{
    MiracleSilkTile _silkTile;
    public static float renderSilk;
    public override void Load()
    {
        base.Load();
        On_Main.DrawDust += DrawSilk;
    }

    private void DrawSilk(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (Main.gameMenu)
            return;

        if(renderSilk > 0)
            renderSilk--;
        if (renderSilk > 0 || Main.LocalPlayer.ZoneWonder) 
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawSilkStrands, DrawLayer.OverNPCsAdditive);
        }
    }
   
    private void DrawSilkStrands(SpriteBatch sb, Vector2 screenPos)
    {
        (Point topLeft, Point bottomRight) = TileUtilities.CameraTileBounds(2048);
        _silkTile ??= ModContent.GetInstance<MiracleSilkTile>();
        Color rgbColor = Color.Lerp(Color.DarkViolet, Color.Pink, MathUtil.Osc(0.5f, 1f, speed: 1));
        var pass = AssetReferences.Assets.Effects.Darkspace.SilkStrand.CreateBlackPass();   
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.bloomColor = rgbColor.ToVector3();
        pass.Parameters.noiseSampler = new()
        {
            Texture = AssetReferences.Assets.NoiseTextures.WhispyTrail.Asset.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Apply();

        var start = SpritebatchParams.InWorldAndZoomed();
        start.effect = pass.Shader;
        start.samplerState = SamplerState.AnisotropicWrap;
        start.blendState = BlendState.Additive;
        sb.End();
        sb.Begin(start);
        for (int x = topLeft.X; x < bottomRight.X; x++)
        {
            for (int y = topLeft.Y; y < bottomRight.Y; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile.TileType != _silkTile.Type)
                    continue;
                _silkTile.DrawString(x, y, sb, AssetReferences.Assets.NoiseTextures.SilkTrail.Asset);
            }
        }
        sb.End();
        sb.Begin(SpritebatchParams.InWorldAndZoomed());
    }
}
public class MiracleSilkTile : ModTile
{
    public override void SetStaticDefaults()
    {    
        Main.tileSolid[Type] = true;
        Main.tileMergeDirt[Type] = true;
        Main.tileBlockLight[Type] = true;
        RegisterItemDrop(ModContent.ItemType<SilkTileBlock>());

        MineResist = 1f;
        MinPick = 50;
        AddMapEntry(Color.LightGray);
    }

    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
    {
        MiracleSilkRenderer.renderSilk = 30;
        return base.PreDraw(i, j, spriteBatch);
    }

    public override void NumDust(int i, int j, bool fail, ref int num)
    {
        num = fail ? 1 : 3;
    }

    public Point GetConnectedTile(int i, int j)
    {
        if (WorldGen.SolidTile(i, j - 1))
        {
            Point fallingPoint = new Point(i, j + 2);
            fallingPoint.X += (int)ExtraMath.Osc(-3f, 3f, 0f, i);
            fallingPoint = TileUtilities.FallToSolidTile(fallingPoint);
            return fallingPoint;
        }
        else
        {
            Point risingPoint = new Point(i, j - 6);
            risingPoint.X += (int)ExtraMath.Osc(-3f, 3f, 0f, i);
            risingPoint = TileUtilities.FallToSolidTile(risingPoint.X, risingPoint.Y, direction: -1);
            return risingPoint;
        }
    }

    public void DrawString(int i, int j, SpriteBatch spriteBatch, Asset<Texture2D> trail)
    {
        Point start = new Point(i, j);
        Point end = GetConnectedTile(i, j);
        Color lightColor = Lighting.GetColor(start.X, end.Y);


        Vector2 startWorld = start.ToWorldCoordinates();
        Vector2 endWorld = end.ToWorldCoordinates();
        Vector2 center = startWorld + endWorld;
        center *= 0.5f;
        float rot = (endWorld - startWorld).ToRotation();

        float w = 128;
        float scaleX = (900 * 900) / (w * w);

        void DrawStringInner(Vector2 pos, float rotOffset, float scale)
        {
            SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(trail, pos);
            drawer.rotation = rot + rotOffset;

            var srcRect = new Rectangle(0, 0, (int)(128 * scaleX), 256);
            drawer.sourceRect = srcRect;

            
            drawer.scale.Y *= 0.4F * scale;
            drawer.color = Color.Gray * 0.5F;
            // drawer.color.A = 0;
            spriteBatch.Draw(drawer);

            drawer.scale.Y *= 2f;
            drawer.color = Color.SkyBlue * 0.5f;

            spriteBatch.Draw(drawer);
        }

        var offset = ExtraMath.Osc(-0.1f, 0.1f, speed: 0, i);
        DrawStringInner(startWorld, 0, 1f);
        DrawStringInner(startWorld, -0.08f + offset, 0.4f);
        DrawStringInner(startWorld, 0.05f + offset, 0.4f);

        DrawStringInner(startWorld, -0.02f + offset, 0.2f );
    }

    public void DrawStringBig(int i, int j, SpriteBatch spriteBatch, Asset<Texture2D> trail)
    {
        Point start = new Point(i, j);
        Point end = GetConnectedTile(i, j);
        Color lightColor = Lighting.GetColor(start.X, end.Y);

        Vector2 startWorld = start.ToWorldCoordinates();
        Vector2 endWorld = end.ToWorldCoordinates();
        Vector2 center = startWorld + endWorld;
        center *= 0.5f;
        float rot = (endWorld - startWorld).ToRotation();

        float w = trail.Width();
        float scaleX = Vector2.DistanceSquared(endWorld, startWorld) / (w * w);
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(trail, center);
        drawer.rotation = rot;
        drawer.scale.X = scaleX;
        drawer.scale.Y *= 0.1f;
        drawer.color = Color.White * 0.5f;
        drawer.color.A = 0;
        spriteBatch.Draw(drawer);

        drawer.scale.Y *= 2f;
        drawer.color = Color.DarkBlue * 0.5f;
        drawer.color.A = 0;
        spriteBatch.Draw(drawer);
    }

    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        base.KillTile(i, j, ref fail, ref effectOnly, ref noItem);
        if (!fail)
        {
            int numThreads = Main.rand.Next(3, 8);
            for (int n = 0; n < numThreads; n++)
            {
                Point start = new Point(i, j);
                Point end = GetConnectedTile(i, j);

                Vector2 tile1 = start.ToWorldCoordinates();
                Vector2 tile2 = end.ToWorldCoordinates();
                Vector2 point = Vector2.Lerp(tile1, tile2, Main.rand.NextFloat(0f, 1f));

                int itemIndex = Item.NewItem(new EntitySource_TileBreak(i, j), point,
                          ModContent.ItemType<MiracleThread>(), 1);
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, itemIndex, 1f);

                for (int s = 0; s < 15; s++)
                {
                    Vector2 spawnPoint = point + Main.rand.NextVector2Circular(32, 32);
                    PS.SilkParticle.Spawn(new()
                    {
                        position = spawnPoint,
                        velocity = Vector2.Zero,
                        timeLeft = 180
                    });
                    
                }
            }
        }

    }
}
public class SilkTileBlock : ModItem
{
    public override void SetStaticDefaults()
    {
        // Tooltip.SetDefault("Super silk!");
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<SilkTile>());
    }
}
public class MiracleSilkTileBlock : ModItem
{
    public override void SetStaticDefaults()
    {
        // Tooltip.SetDefault("Super silk!");
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;

    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<MiracleSilkTile>());
    }
}
