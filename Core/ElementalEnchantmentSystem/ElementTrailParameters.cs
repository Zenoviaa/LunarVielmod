using System;
using Terraria;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public readonly record struct ElementTrailParameters(Projectile Projectile, Vector2[] TrailCache,
    Func<float, float> TrailWidthFunctionOverride = null, float Interpolant = 0F
    );
