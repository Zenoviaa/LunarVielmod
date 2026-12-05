using Stellamod.Common.Pixelation;

namespace Stellamod.Common.Rendering;

public interface IDrawBatch
{
    public DrawLayer DrawLayer { get; set; }
    bool NeedsFlushing();
    void Flush(GraphicsDevice gDevice);
}
