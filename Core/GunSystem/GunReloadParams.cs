namespace Stellamod.Core.GunSystem
{
    public struct GunReloadParams
    {
        public int maxAmmo;
        public float reloadWindow;
        public GunReloadParams()
        {
            maxAmmo = 6;
            reloadWindow = 30;
        }
    }
}
