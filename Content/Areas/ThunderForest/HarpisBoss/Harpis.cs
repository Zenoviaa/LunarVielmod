using ReLogic.Content;
using Stellamod.Core.NPCHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis : ScarletBoss
{
    private enum AIState : byte
    {
        Spawn,
        Despawn,
        Idle,
        Death,
        Feather_Throw,
        Egg_Throw,
        Infinity_Dash,
        Tornado_Dive,
    }

    float _afterImageAlpha;
    float _targetAfterImageAlpha;
    private Outliner _outliner;
    private ref float Timer => ref NPC.ai[0];
    private AIState State
    {
        get => (AIState)NPC.ai[1];
        set => NPC.ai[1] = (float)value;
    }


    PatternManager<AIState> AttackPattern
    {
        get
        {
            if (field == null)
            {
                field = new();
                field.AddPattern(AIState.Feather_Throw, 1f);
                field.AddPattern(AIState.Egg_Throw, 1f);
                field.AddPattern(AIState.Infinity_Dash, 1f);
                field.AddPattern(AIState.Tornado_Dive, 1f);
            }

            return field;
        }
    }

    public override string Texture => TextureRegistry.EmptyTexture;
    public override Asset<Texture2D> BossBarTextureAsset => AssetReferences.Assets.Textures.ThunderForest.Harpis.Harpis_BossBar.Asset;
    public override Asset<Texture2D> BossIconTextureAsset => AssetReferences.Assets.Textures.ThunderForest.Harpis.Harpis_BossIcon.Asset;
    public override bool CanHitPlayer(Player target, ref int cooldownSlot)
    {
        return false;
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        NPCSets.UseAseprite[Type] = true;
        NPCID.Sets.TrailCacheLength[Type] = 12;
        NPCID.Sets.TrailingMode[Type] = 3;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        NPC.width = 128;
        NPC.height = 158;
        NPC.damage = 50;
        NPC.defense = 5;
        NPC.lifeMax = 5200;
        NPC.knockBackResist = 0f;

        NPC.boss = true;
        NPC.npcSlots = 30;

        Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/NostalgicFoe");
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
    }
}
