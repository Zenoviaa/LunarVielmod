using Microsoft.Xna.Framework;

namespace Stellamod.Common.LunarLightingSystem
{
    public interface IBackLightModifier
    {
        void ModifyBackLight(ref Color backLightColor);
    }
}
