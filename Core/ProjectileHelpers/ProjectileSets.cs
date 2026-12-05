using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Common.ProjectileHelpers;

[Flags]
public enum DebuffFlags
{
    None = 0,
    Burning_Serpent = 1
}


public class ProjectileSets : ModSystem
{
    public static bool[] UsesAseprite;
    public static bool[] ResistedByFlamecrestShield;
    public static bool[] ResetBossMultihitDamageFalloff;
    public static bool[] BossMultihitDamageFalloff;
    public static DebuffFlags[] CommonDebuffs;
    public override void ResizeArrays()
    {
        base.ResizeArrays();
        ResistedByFlamecrestShield = ProjectileID.Sets.Factory.CreateBoolSet(false);
        ResetBossMultihitDamageFalloff = ProjectileID.Sets.Factory.CreateBoolSet(false);
        BossMultihitDamageFalloff = ProjectileID.Sets.Factory.CreateBoolSet(false);
        CommonDebuffs = ProjectileID.Sets.Factory.CreateCustomSet<DebuffFlags>(DebuffFlags.None);
        UsesAseprite = ProjectileID.Sets.Factory.CreateBoolSet(false);
    }
}


public static class ProjectileSetExtensions
{
    extension(ProjectileID.Sets)
    {
        public static bool[] UsesAseprite => ProjectileSets.UsesAseprite;
    }

    public static void AddCommonDebuff(this ModProjectile proj, DebuffFlags flags)
    {
        ProjectileSets.CommonDebuffs[proj.Type] |= flags;
    }
}