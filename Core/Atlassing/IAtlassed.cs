using System.Collections.Generic;

namespace Stellamod.Core.Atlassing;

public interface IAtlassed
{
    /// <summary>
    /// Extra textures to load for the sprite atlas
    /// </summary>
    /// <returns></returns>
    public IEnumerable<ExtraTexture> GetTexturesForAtlas();
}
