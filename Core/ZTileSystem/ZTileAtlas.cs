using Stellamod.Core.Atlassing;
using Stellamod.Core.Rendering.RTs;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.ZTileSystem;

public class ZTileAtlas : AAtlas
{
    public override void BuildAtlas(
        ref Dictionary<string, Rectangle> Atlas, 
        ref RenderTarget2D AtlasTarget)
    {

        ZTileLoader zTileLoader = ModContent.GetInstance<ZTileLoader>();
        var zTiles = zTileLoader.Tiles;
        var packing = new AtlasPacking();
        for(var i = 0; i < zTiles.Length; i++)
        {
            var zTile = zTiles[i];
            var textureAsset = ModContent.Request<Texture2D>(zTile.Texture, ReLogic.Content.AssetRequestMode.ImmediateLoad);
            textureAsset.Wait();
            for(var k = 0; k < zTile.frameCount; k++)
            {
                var frameHeight = textureAsset.Value.Height / zTile.frameCount;
                var frame = new Rectangle(0, k * frameHeight, textureAsset.Value.Width, frameHeight);
                packing.AddItem(new(zTile.GetAtlasKey(k), textureAsset, frame, frame));

            }
            if (zTile is IAtlassed atlassed)
            {
                foreach (var extraAsset in atlassed.GetTexturesForAtlas())
                {
                    var frameCount = extraAsset.FrameCount;
                    extraAsset.TextureAsset.Wait();
                    for (var k = 0; k < frameCount; k++)
                    {
                        var frameHeight = extraAsset.TextureAsset.Value.Height / zTile.frameCount;
                        var frame = new Rectangle(0, k * frameHeight, extraAsset.TextureAsset.Value.Width, frameHeight);
                        packing.AddItem(new(extraAsset.GetAtlasKey(k), extraAsset.TextureAsset, frame, frame));

                    }
                }
            }
        }
        packing.Pack();

        Atlas = new();
        AtlasTarget = new RenderTarget2D(Main.graphics.GraphicsDevice,
            (int)packing.AtlasBounds.Width, 
            (int)packing.AtlasBounds.Height, 
            false, 
            SurfaceFormat.Color, 
            DepthFormat.None, 
            0, 
            RenderTargetUsage.PreserveContents);
        
        var spriteBatch = Main.spriteBatch;
        using(RT.Clear(AtlasTarget, Color.Transparent))
        {
            spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None, 
                RasterizerState.CullNone);
            foreach (var item in packing.PackedItems)
            {
                
                var drawer = SpritebatchDrawer.FromTextureWhite(item.Texture);
                drawer.drawOrigin = Vector2.Zero;
                drawer.sourceRect = item.SourceRectangle;
                drawer.color = Color.White;
                drawer.worldPosition = new Vector2(item.Frame.X, item.Frame.Y) + Main.screenPosition;
                spriteBatch.Draw(drawer);
                Atlas.Add(item.Name, item.Frame);
            }
            spriteBatch.End();
        }
        /*
        var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        using (var stream = File.OpenWrite(Path.Combine(desktop, "ZTileAtlas.png")))
        {
            AtlasTarget.SaveAsPng(stream, AtlasTarget.Width, AtlasTarget.Height);
        }*/
        Stellamod.Instance.Logger.Info($"Atlas Size {AtlasTarget.Width}, {AtlasTarget.Height}");
    }
}
