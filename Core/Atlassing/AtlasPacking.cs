using RectpackSharp;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;

namespace Stellamod.Core.Atlassing;

/// <summary>
/// Handles packing items into a single texture
/// </summary>
public class AtlasPacking
{
    public record class AtlasItem(string Name, Asset<Texture2D> Texture, Rectangle SourceRectangle, PackingRectangle Frame);
    List<AtlasItem> _itemsToPack = new();
    public List<AtlasItem> PackedItems { get; private set; }
    public PackingRectangle AtlasBounds { get; private set; }
    public void AddItem(AtlasItem item) => _itemsToPack.Add(item);
    public void Pack()
    {
        PackedItems = new();
        List<PackingRectangle> rectanglesToPack = new();
        foreach(var item in _itemsToPack)
        {
            rectanglesToPack.Add(item.Frame);
        }

        PackingRectangle[] rectangles = rectanglesToPack.ToArray();
        RectanglePacker.Pack(rectangles, out PackingRectangle bounds);
        List<PackingRectangle> rectanglesToGet = rectangles.ToList();
        while(_itemsToPack.Count > 0)
        {
            var item = _itemsToPack[0];
            _itemsToPack.RemoveAt(0);
            var rect = rectanglesToGet.Find(x => x.Width == item.Frame.Width && x.Height == item.Frame.Height);
            rectanglesToGet.Remove(rect);
            PackedItems.Add(new(item.Name, item.Texture, item.SourceRectangle, rect));
        }
        AtlasBounds = bounds;
    }
}
