using System;

namespace Stellamod.Core.Particles;

public record struct ParticleFrameData(string Texture, int FrameCount)
{
    public static ParticleFrameData Create(Type type, int frameCount)
    {
        return new ParticleFrameData($"Stellamod/Assets/Textures/Particle/{type.Name}".Replace('.', '/'), frameCount);
    }
}
