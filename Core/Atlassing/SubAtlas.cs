namespace Stellamod.Core.Atlassing;

public record class SubAtlas(AAtlas Atlas, string Texture, int FrameCount)
{
    public Rectangle[] ExtraAtlasSourceRectangles
    {
        get
        {
            if (field == null)
            {
                var atlas = Atlas;
                field = new Rectangle[FrameCount];
                for (var i = 0; i < field.Length; i++)
                {
                    ref var rectangle = ref field[i];
                    var atlasKey = ExtraTexture.GetAtlasKey(Texture, i);
                    rectangle = atlas.GetSourceRectangle(atlasKey);
                }
            }
            return field;
        }
    }
}
