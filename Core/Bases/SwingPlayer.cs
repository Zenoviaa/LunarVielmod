using Terraria.ModLoader;

namespace Stellamod.Common.Bases
{
    public class SwingPlayer : ModPlayer
    {
        private int _swingDirection = -1;
        public int SwingDirection
        {
            get
            {
                _swingDirection *= -1;
                return _swingDirection;
            }
        }
    }
}
