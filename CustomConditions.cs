using Stellamod.Core.BossTracking;
using Stellamod.Helpers;
using Terraria;

namespace Stellamod
{
    public class CustomConditions
    {
        public static readonly Condition PostFenix = new Condition("Defeated Fenix", () => DownedBossTracker.IsDowned(DownedBossFlag.RoyalFox));
        public static readonly Condition PostSingularity = new Condition("Killed Singularity Fragment", () => DownedBossTracker.IsDowned(DownedBossFlag.Verlian_Singularity));
        public static readonly Condition PostDaedus = new Condition("Defeated Daedus", () => DownedBossTracker.IsDowned(DownedBossFlag.Daedus));
        public static readonly Condition PostGintzia = new Condition("Defeated Commander Gintzia", () => DownedBossTracker.IsDowned(DownedBossFlag.Commander_Gintzia));
    }
}
