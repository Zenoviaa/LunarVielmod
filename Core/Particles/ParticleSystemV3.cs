using Stellamod.Core.Metaballs;
using Stellamod.Core.Particles.Electric;
using Stellamod.Content.Ambient;
using Stellamod.Content.Areas.Fable;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.Particles;

//Helper methods for spawning particles
public sealed class PS : ModSystem
{
    private List<IParticleUpdater> _particleUpdaters;

    //TODO: look into source genning these

    /// <summary>
    /// A glowy dust that stretches and collides with particles
    /// </summary>
    public static readonly BitDust BitDust = new();

    /// <summary>
    /// A firey dust used for raging flame torches
    /// </summary>
    public static readonly RagingFlameDust RagingFlameDust = new();
    
    public static readonly FaintSmokeDust FaintSmokeDust = new();
    public static readonly CinderEmberDust CinderEmberDust = new();
    public static readonly CinderEmberDustBackground CinderEmberDustBackground = new();
    public static readonly SwirlingFlameDust SwirlingFlameDust = new();
    public static readonly RoarDust RoarDust = new();
    public static readonly FeatherDust FeatherDust = new();
    public static readonly AbyssFloatingFlowerDust AbyssFloatingFlowerDust = new();

    /// <summary>
    /// A circle particle that draws on the water target, creating the illusion of splashing water
    /// </summary>
    public static readonly WaterDust WaterDust = new();
    public static readonly BloodyMurderDust BloodyMurderDust = new();
    public static readonly WaterfallCrashDust WaterfallCrashDust = new();
    public static readonly TinyWhiteMothDust TinyWhiteMothDust = new();
    public static readonly InDonutDust InDonutDust = new();
    public static readonly CometMagicDust CometMagicDust = new();
    public static readonly CrackImpactDust CrackDust = new();
    public static readonly GoldenLeaf GoldenLeaf = new();
    public static readonly GoldenLeaf GoldenLeafTornado = new();
    public static readonly Sparklemist Sparklemist = new();
    public static readonly FallingBigGoldenLeaf FallingBigGoldenLeaf = new();
    public static readonly StarDonutDust StarDonut = new();
    public static readonly StarSmokeDust StarSmoke = new();
    public static readonly LightningSpark LightningSpark = new();
    public static readonly LightningBolt LightningBolt = new();
    public static readonly LightningImpact LightningImpact = new();
    public static readonly LightningBoltBig LightningBoltBig = new();
    public static readonly LightningSpikeySpark LightningSpikeySpark = new();
    public static readonly LightningArcCrawl LightningArcCrawl = new();
    public static readonly LightningCrackedGround LightningCrackedGround = new();
    public static readonly SplatDust SplatDust = new();
    public static readonly IvynLeaf IvynLeaf = new();
    public static readonly RoughSmoke RoughSmoke = new();
    public static readonly MusicNote MusicNote = new();
    public static readonly IceShard IceShard = new();
    public static readonly GlowingDust GlowDust = new();
    public static readonly BackCloud BackCloud = new();
    public static readonly ToxicBubbleDust ToxicBubbleDust = new();
    public static readonly RocketFire RocketFire = new();
    public static readonly FlyingZ FlyingZee = new();
    public static readonly StabTriangle StabTriangle = new();
    public static readonly WoodenCrateShard WoodenCrate = new();
    public static readonly CeramicPotShard CeramicPot = new();
    public static readonly DiamondSparkle DiamondSparkle = new();
    public static readonly NiiviIceSpike IceSpike = new();
    public static readonly NiiviIceCrack IceCrack = new();
    public static readonly NiiviLightningImpact NiiviLightningImpact = new();
    public static readonly NiiviIceRockGore NiiviIceRockGore = new();
    public static readonly MetaballParticles LavaMetaballs = new();
    public static readonly MetaballParticles LavaMetaballsFront = new();
    public static readonly DarkspaceRock DarkspaceRock = new();
    public static readonly DarkspaceStars StarryShimmerRiverStars = new();
    public static readonly FallingDarkspaceStar FallingDarkspaceStar = new();
    public static readonly SmokeImpact SmokeImpact = new();
    public static readonly SmokeBoom SmokeBoom = new();
    public static readonly HypnoticSparkle HypnoticSparkle = new();
    public static readonly DarkspacePotShard DarkspacePot = new();
    public static readonly HarpisFeather HarpisFeather = new();
    public static readonly HarpisEggShell HarpisEggShell = new();
    public static readonly PrismDust PrismDust = new();
    public static readonly PrismRingDust PrismRingDust = new();
    public static readonly IceImpactDust IceImpactDust = new();
    public static readonly AuroraWaveDust AuroraWaveDust = new();
    public static readonly HarmonicBubble HarmonicBubble = new();
    public static readonly ForestOrbs ForestOrbs = new();
    public static readonly MossDrop MossDrop = new();
    public static readonly TreasureSparkle TreasureSparkle = new();
    public static readonly BloodMist BloodMist = new();

    //Ported Legacy Particles
    public static readonly CircleStep CircleStep = new();
    public static readonly GlowParticleOld GlowParticleOld = new();
    public static readonly WaxParticle WaxParticle = new();
    public static readonly SilkParticle SilkParticle = new();
    public static readonly SkullParticle SkullParticle = new();
    public static readonly SleepParticle SleepParticleOld = new();
    public static readonly LetterParticle LetterParticle = new();
    public static readonly BloodSparkleParticle BloodSparkle = new();
    public static readonly RosePetalParticle RosePetalParticle = new();
    public static readonly FireParticle FireParticle = new();
    public static readonly FireSmoke FireSmokeParticle = new();
    public static readonly FireGlow FireGlowParticle = new();


    public static readonly UvilisDrip UvilisDrip = new();
    public static readonly UvilisSplash UvilisSplash = new();
    public static readonly DeeyaBit DeeyaBit = new();
    public static readonly SpiralSmoke SpiralSmoke = new();
    public static readonly SpiralSmokeStars SpiralSmokeStars = new();
    public static readonly DarkBlood DarkBlood = new();
    public static readonly FireworkStar FireworkStar = new();
    public override void Load()
    {
        base.Load();
        _particleUpdaters = new List<IParticleUpdater>
        {
            BitDust,
            RagingFlameDust,
            FaintSmokeDust,
            CinderEmberDust,
            CinderEmberDustBackground,
            SwirlingFlameDust,
            RoarDust,
            WaterDust,
            AbyssFloatingFlowerDust,
            FeatherDust,
            BloodyMurderDust,
            WaterfallCrashDust,
            TinyWhiteMothDust,
            InDonutDust,
            CometMagicDust,
            CrackDust,
            GoldenLeaf,
            GoldenLeafTornado,
            Sparklemist,
            FallingBigGoldenLeaf,
            IvynLeaf,

            StarDonut,
            StarSmoke,

            LightningSpark,
            LightningBolt,
            LightningImpact,
            LightningBoltBig,
            LightningSpikeySpark,
            LightningArcCrawl,
            LightningCrackedGround,
            SplatDust,
            RoughSmoke,
            MusicNote,
            IceShard,
            GlowDust,
            BackCloud,
            ToxicBubbleDust,
            RocketFire,
            FlyingZee,
            StabTriangle,
            WoodenCrate,
            CeramicPot,
            DiamondSparkle,
            IceSpike,
            IceCrack,
            NiiviLightningImpact,
            NiiviIceRockGore,
            LavaMetaballs,
            LavaMetaballsFront,
            DarkspaceRock,
            StarryShimmerRiverStars,
            FallingDarkspaceStar,
            SmokeImpact,
            SmokeBoom,
            HypnoticSparkle,
            DarkspacePot,
            HarpisFeather,
            HarpisEggShell,
            PrismDust,
            PrismRingDust,
            IceImpactDust,
            AuroraWaveDust,
            HarmonicBubble,
            ForestOrbs,
            MossDrop,
            TreasureSparkle,
            BloodMist,
            CircleStep,
            GlowParticleOld,
            WaxParticle,
            SilkParticle,
            SkullParticle,
            SleepParticleOld,
            LetterParticle,
            BloodSparkle,
            RosePetalParticle,
            FireParticle,
            FireSmokeParticle,
            FireGlowParticle,
            UvilisDrip,
            UvilisSplash,
            DeeyaBit,
            SpiralSmoke,
            SpiralSmokeStars,
            DarkBlood,
            FireworkStar
        };

        if (Main.netMode == NetmodeID.Server)
            return;

        for (int i = 0; i < _particleUpdaters.Count; i++)
        {
            if (_particleUpdaters[i] is ILoadable loadable)
            {
                loadable.Load(Mod);
            }
        }
    }

    public override void Unload()
    {
        base.Unload();
        if (_particleUpdaters == null)
            return;
        if (Main.netMode == NetmodeID.Server)
            return;

        for (int i = 0; i < _particleUpdaters.Count; i++)
        {
            if (_particleUpdaters[i] is ILoadable loadable)
            {
                loadable.Unload();
            }
        }
        _particleUpdaters.Clear();
        _particleUpdaters = null;
    }


    public override void PostUpdateDusts()
    {
        base.PostUpdateDusts();
        for (int i = 0; i < _particleUpdaters.Count; i++)
        {
            _particleUpdaters[i].Update();
        }
    }
}
