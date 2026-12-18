using Stellamod.Core.BossTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core;

public class StoneGolemNoonTime : ModSystem
{
    public override void PreUpdateTime()
    {
        base.PreUpdateTime();
        if (!DownedBossTracker.IsDowned(DownedBossFlag.StoneGolem))
        {
            Main.time = 14000;
            Main.dayTime = true;
        }
 
    }
}
