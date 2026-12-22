using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.Atlassing;

public abstract class AAtlas : ModType
{
    RenderTarget2D _atlasTarget;
    Dictionary<string, Rectangle> _atlas;
    public Texture2D AtlasTexture => _atlasTarget;

    public override void Unload()
    {
        base.Unload();
        Main.QueueMainThreadAction(() => 
        { 
            _atlasTarget?.Dispose(); 
            _atlasTarget = null; 
        });
    }
    protected override void Register()
    {
        ModTypeLookup<AAtlas>.Register(this);
    }
    public sealed override void SetupContent()
    {
        base.SetupContent();
        SetStaticDefaults();
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }
    public void BuildAtlas() => BuildAtlas(ref _atlas, ref _atlasTarget);
    public abstract void BuildAtlas(ref Dictionary<string, Rectangle> Atlas, ref RenderTarget2D AtlasTarget);
    public Rectangle GetSourceRectangle(string key)
    {
        if (!_atlas.ContainsKey(key))
            return Rectangle.Empty;
        return _atlas[key];
    }
}
