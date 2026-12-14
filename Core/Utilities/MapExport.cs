using Stellamod.WorldG;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Map;

namespace Stellamod.Core.Utilities;

public static class MapExport
{
    public static void TakeSnapshotOfMap(Rectangle tileRect)
    {
        void Snapshot()
        {

            Main.NewText($"Take Map Snapshot {tileRect.TopLeft()} {tileRect.BottomRight()}, {tileRect.Width} {tileRect.Height}");
            var tex = new Texture2D(Main.graphics.GraphicsDevice, tileRect.Width, tileRect.Height);
            var colors = new Color[tileRect.Width * tileRect.Height];
            for(var x = tileRect.Left; x < tileRect.Right; x++)
            {
                for(var y = tileRect.Top; y < tileRect.Bottom; y++)
                {
                    MapTile mapTile = Main.Map[x, y];
                    var tile = Main.tile[x, y];
                    var index = TextureUtilities.GetPixelIndex(tileRect.Width, x - tileRect.Left, y - tileRect.Top);
                    Color mapTileXnaColor = MapHelper.GetMapTileXnaColor(ref mapTile);
                    colors[index] = mapTileXnaColor;
                }
            }
            tex.SetData(colors);
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            using (var stream = File.OpenWrite(Path.Combine(desktop, "Map.png")))
            {
                tex.SaveAsPng(stream, tex.Width, tex.Height);
            }
       
        }
        Main.QueueMainThreadAction(Snapshot);
    }
}

