using ReLogic.Content;
using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using Stellamod.Core.BossTracking;
using Stellamod.Core.CameraHelpers;
using Stellamod.Core.NPCHelpers;
using System;
using System.IO;
using Terraria;
using Terraria.ID;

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
        BOWLING
    }

    float _idleDir;
    bool _canPlaySound;
    bool _bowlingBallInHand;
    float FlapSpeedInSeconds => 0.72F;
    float _glintAlpha;
    float _eyeFlash;
    float _flapTimer;
    float _flapIndex;
    Vector2 _vec1;
    Vector2 _vec2;
    float _afterImageAlpha;
    float _targetAfterImageAlpha;
    float _targetGlintAlpha;
    private Outliner _outliner;
    private ref float Timer => ref NPC.ai[0];
    private AIState State
    {
        get => (AIState)NPC.ai[1];
        set => NPC.ai[1] = (float)value;
    }
    ref float AttackCycle => ref NPC.ai[2];
    ref float AttackCount => ref NPC.ai[3];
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
                field.AddPattern(AIState.BOWLING, 1f);
            }

            return field;
        }
    }

    Vector2 _squishScale;
    Vector2 _idleVelocity;
    ref Vector2 SpawnInitialVelocity => ref _vec1;

    ref Vector2 Idle_InitialVelocity => ref _vec1;
    ref Vector2 Idle_HoverCenter => ref _vec2;

    float IdleHoverXRadius => 187;
    float IdleHoverYRadius => 64;
    float IdleHoverXSpeed => 0.025F;
    float IdleHoverYSpeed => 0.05F;

    public override string Texture => TextureRegistry.EmptyTexture;
    public override Asset<Texture2D> BossBarTextureAsset => AssetReferences.Assets.Textures.ThunderForest.Harpis.Harpis_BossBar.Asset;
    public override Asset<Texture2D> BossIconTextureAsset => AssetReferences.Assets.Textures.ThunderForest.Harpis.Harpis_BossIcon.Asset;

    float DespawnTime => 100;
    float SpawnTime => 90;
    float IdleTime => 180;

    float DeathReadyTime => 60;
    float DeathReadyAnnoyedTime => 120;
    float DeathTime => 240;
    Vector2 SpawnHoverOffset => new Vector2(0, -120);
    #region Animations

    const string ANIM_IDLE = "Idle";
    const string ANIM_FEATHERTHROWREADYHOLD = "FeatherThrowReadyHold";
    const string ANIM_FEATHERTHROWREADYBACKHOLD = "FeatherThrowReadyBackHold";
    const string ANIM_FEATHERTHROWREADY = "FeatherThrowReady";
    const string ANIM_FEATHERTHROW = "FeatherThrow";
    const string ANIM_FEATHERTHROWBACK = "FeatherThrowBack";
    const string ANIM_FEATHERTHROWFORWARD = "FeatherThrowForward";
    const string ANIM_LONGDASH = "LongDash";
    const string ANIM_LONGDASHLOOP = "LongDashLoop";
    const string ANIM_TORNADOSPINREADY = "TornadoSpinReady";
    const string ANIM_TORNADODIVESPIN = "TornadoDiveSpin";
    const string ANIM_ANNOYED = "Annoyed";
    const string ANIM_LONGDASHOUT = "LongDashOut";
    #endregion
    public override bool CanHitPlayer(Player target, ref int cooldownSlot)
    {
        return false;
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_vec1);
        writer.WriteVector2(_vec2);
        writer.Write(_idleDir);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _vec1 = reader.ReadVector2();
        _vec2 = reader.ReadVector2();
        _idleDir = reader.ReadSingle();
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
        NPC.width = NPC.height = 64;
        NPC.damage = 50;
        NPC.defense = 24;
        NPC.defense = 40;
        NPC.lifeMax = 88000;
        NPC.knockBackResist = 0f;

        NPC.boss = true;
        NPC.npcSlots = 30;
        NPC.noGravity = true;
        NPC.noTileCollide = true;
        if (!Main.dedServ)
            Music = AssetReferences.Assets.Music.NostalgicFoe.Slot;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
    }

    public override void AI()
    {
        base.AI();
        if (!NPC.HasValidTarget)
        {
            NPC.TargetClosest();
            if (!NPC.HasValidTarget && State != AIState.Despawn)
                SwitchState(AIState.Despawn);
        }

        _bowlingBallInHand = false;
        _targetAfterImageAlpha = 0f;
        _targetGlintAlpha = 0F;
        _outliner.SetDefaults();
        _squishScale = Vector2.Lerp(_squishScale, Vector2.One, 0.1F);
        _eyeFlash = MathHelper.Lerp(_eyeFlash, 1f, 0.1f);
        NPC.AnimationSpeed = 1f;
        switch (State)
        {
            case AIState.Spawn:
                AI_Spawn();
                break;
            case AIState.Despawn:
                AI_DeSpawn();
                break;
            case AIState.Idle:
                AI_Idle();
                break;
            case AIState.Death:
                AI_Death();
                break;
            case AIState.Feather_Throw:
                AI_FeatherThrow();
                break;
            case AIState.Egg_Throw:
                AI_EggThrow();
                break;
            case AIState.Infinity_Dash:
                AI_InfinityDash();
                break;
            case AIState.Tornado_Dive:
                AI_TornadoDive();
                break;
            case AIState.BOWLING:
                AI_Bowling();
                break;

        }
        Lighting.AddLight(NPC.Center, new Vector3(0.7F));
        NPC.VectorScale = _squishScale;
        NPC.DrawOrigin = new Vector2(76, 64);
        _glintAlpha = MathHelper.Lerp(_glintAlpha, _targetGlintAlpha, 0.1f);
        _afterImageAlpha = MathHelper.Lerp(_afterImageAlpha, _targetAfterImageAlpha, 0.1f);
        _outliner.Update();
    }

    void ChooseAttack()
    {
        var state = AttackPattern.NextPattern();
        SwitchState(state);
     //   SwitchState(AIState.Egg_Throw);
    }

    void SwitchState(AIState state)
    {
        if (MultiplayerHelper.IsHost)
        {
            Timer = 0;
            State = state;
            AttackCycle = 0;
            AttackCount = 0;
            NPC.netUpdate = true;
        }
    }
    public override bool AllowNameplateToBeShown()
    {
        return State != AIState.Spawn;
        //return base.AllowNameplateToBeShown();
    }
    void AI_Spawn()
    {
        Timer++;
        if (Timer == 1)
        {
            SpawnInitialVelocity = NPC.velocity;
            NPC.TargetClosest();
            HarpisCommon.PlayGruntReadySound(NPC.Center);
        }


        var spawnRatio = Timer / SpawnTime;
        var easeSpawn = EasingFunction.InOutSine(spawnRatio);
        var posToMoveTo = NPC.PlayerImTargeting.Center + SpawnHoverOffset;
        var velToMoveTo = posToMoveTo - NPC.Center;
        var myVel = Vector2.Lerp(SpawnInitialVelocity, velToMoveTo, easeSpawn);
        NPC.velocity = myVel;
        NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.05f, 0.1f);
        NPC.PlayAnimationLooped(ANIM_IDLE);
        NPC.SpriteFaceTarget();
        if (MoonUtils.Rand.NextBool(16))
        {
            HarpisCommon.MakeFeatherParticle(NPC.Center + MRand.NextVector2Circular(32, 32), MRand.NextVector2Circular(1, 1));
        }

        if (Timer >= SpawnTime)
        {
            SwitchState(AIState.Idle);
        }
    }

    void AI_DeSpawn()
    {
        Timer++;
        NPC.velocity.X *= 0.96F;
        NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, -0.1f, 0.1f);
        var rot = NPC.velocity.X * 0.05F;
        NPC.rotation = Utils.AngleLerp(NPC.rotation, rot, 0.1f);
        NPC.PlayAnimationLooped(ANIM_IDLE);
        NPC.FaceDirectionsToVelocity();
        if (Timer >= DespawnTime)
        {
            NPC.active = false;
        }
    }

    void AI_Idle()
    {

        //I want her to anchor at where she's at and basically fly back and forth while going up and down
        //So two sin waves from a center point
        //And she's facing you while doing this, p-simple
        Timer++;
        if (Timer == 1)
        {
            _flapTimer = 0.25F;
            _flapIndex = 0;
            Idle_HoverCenter = NPC.Center;
            Idle_InitialVelocity = NPC.velocity;
            if (MultiplayerHelper.IsHost)
            {
                _idleDir = MRand.NextBool(2) ? -1 : 1;
                NPC.netUpdate = true;
            }
        }

        if(Timer % 16 == 0)
        {
            var pos = NPC.Center + new Vector2(0, -48).RotatedBy(NPC.rotation);
            pos += MRand.NextVector2Circular(16, 16);
            HarpisCommon.CreateMusicNoteOverHead(pos);
        }

        if(Main.netMode != NetmodeID.Server)
        {

            var frame = NPC.GetAnimator().Frame;
            if (frame == 3 && _canPlaySound)
            {
                if (MRand.NextBool(2))
                {
                    HarpisCommon.PlayFlappingSound2(NPC.Center);
                }
                else
                {
                    HarpisCommon.PlayFlappingSound(NPC.Center);
                }
                _canPlaySound = false;
            }
            if(frame == 7)
            {
                _canPlaySound = true;
            }
        }


        _flapTimer+= 1/60f;

        if (Vector2.DistanceSquared(NPC.PlayerImTargeting.Center, Idle_HoverCenter) > 252 * 252)
        {
            var vecToPlayer = (NPC.PlayerImTargeting.Center - Idle_HoverCenter).Resize(6);
            _idleVelocity = Vector2.Lerp(_idleVelocity, vecToPlayer, 0.1f);
        }
        else
        {
            _idleVelocity *= 0.96F;
        }

        Idle_HoverCenter += _idleVelocity;

        var xOffset = MathHelper.Lerp(-IdleHoverXRadius, IdleHoverXRadius, MathF.Sin(Timer * IdleHoverXSpeed * _idleDir) * 0.5f + 0.5f);
        var yOffset = MathHelper.Lerp(-IdleHoverYRadius, IdleHoverYRadius, MathF.Cos(Timer * IdleHoverYSpeed) * 0.5f + 0.5f);
        var posToMoveTo = Idle_HoverCenter + new Vector2(xOffset, yOffset);
        var velToMoveTo = Vector2.Lerp(Idle_InitialVelocity, posToMoveTo - NPC.Center, EasingFunction.InQuad(Timer / 70F));
        NPC.velocity = velToMoveTo;
        NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.05f, 0.1f);
        NPC.PlayAnimationLooped(ANIM_IDLE);
        NPC.SpriteFaceTarget();
        if (Timer >= IdleTime)
        {
            ChooseAttack();
        }
    }

    void AI_Death()
    {
        //Pause for a bit and then fly up off screen and die
        Timer++;
        if (Timer == 1)
        {
            HarpisCommon.PlayLoseSound(NPC.Center);
        }

        if (Timer < DeathReadyTime)
        {
            CameraTargetSystem.AddTarget(NPC.Center);
            CameraZoomSystem.TargetZoomMultiplier = 1.2f;
            NPC.velocity *= 0.92F;
            NPC.rotation *= 0.96F;
            NPC.PlayAnimationOneShot(ANIM_TORNADOSPINREADY);

            if (MRand.NextBool(2))
            {
                var pos = NPC.Center + MRand.NextVector2CircularEdge(256, 256);
                var vel = (NPC.Center - pos) * 0.12f;
                var fx = FXUtil.GlowStretch(pos, vel);
                fx.VectorScale.Y *= 0.3f;
                fx.InnerColor = Color.White;
                fx.OuterGlowColor = Color.Blue;
            }

            if (Timer % 10 == 0)
            {
                PixelPrimitiveCircleFactory.CreateGenericInBoom(NPC.Center, Color.White, Color.SkyBlue, 20, 90, 7);
            }

        }
        else if (Timer < DeathReadyAnnoyedTime)
        {
            CameraTargetSystem.AddTarget(NPC.Center);
            CameraZoomSystem.TargetZoomMultiplier = 1.2f;
            NPC.velocity *= 0.92F;
            NPC.rotation *= 0.96F;
            NPC.PlayAnimationLooped(ANIM_ANNOYED);

            if (MRand.NextBool(2))
            {
                var pos = NPC.Center + MRand.NextVector2CircularEdge(256, 256);
                var vel = (NPC.Center - pos) * 0.12f;
                var fx = FXUtil.GlowStretch(pos, vel);
                fx.VectorScale.Y *= 0.3f;
                fx.InnerColor = Color.White;
                fx.OuterGlowColor = Color.Blue;
            }

            if (Timer % 10 == 0)
            {
                PixelPrimitiveCircleFactory.CreateGenericInBoom(NPC.Center, Color.White, Color.SkyBlue, 20, 90, 7);
            }

        }
        else
        {
            CameraTargetSystem.AddTarget(NPC.Center);
            CameraTargetSystem.SetLingerTime(90);
            CameraZoomSystem.TargetZoomMultiplier = MathHelper.Lerp(1.2f, 1.4f, (Timer - DeathReadyAnnoyedTime) / 120F);
            NPC.velocity.X *= 0.92F;
            NPC.rotation *= 0.96F;
            var targetY = MathF.Sin(Timer * 0.5F) - 1f;
            NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, targetY, 0.03f);
            NPC.rotation = Utils.AngleLerp(NPC.rotation, 0, 0.1f);
            NPC.AnimationSpeed = MathHelper.Lerp(0.1f, 4f, (Timer - DeathReadyAnnoyedTime) / 120F);
            NPC.PlayAnimationLooped(ANIM_TORNADODIVESPIN);
            NPC.SpriteFaceTarget();
            if (MRand.NextBool(8))
            {
                HarpisCommon.MakeFeatherParticle(NPC.Center + MRand.NextVector2Circular(32, 32), MRand.NextVector2Circular(1, 1));
            }
            if (Timer >= DeathTime)
            {
                if (MultiplayerHelper.IsHost)
                {

                    var firer = ProjFirer.From<HarpisEggBoom>(NPC);
                    firer.New();
                }
                NPC.Kill();
            }
        }
    }


    public override void HitEffect(NPC.HitInfo hit)
    {
        base.HitEffect(hit);
        if (MRand.NextBool(16))
        {
            HarpisCommon.MakeFeatherParticle(NPC.Center + MRand.NextVector2Circular(32, 32), MRand.NextVector2Circular(4, 4));
        }
        if (NPC.life <= 0)
        {
            NPC.life = 1;
            if (State != AIState.Death)
                SwitchState(AIState.Death);
        }
    }

    public override void OnKill()
    {
        base.OnKill();
        DownedBossTracker.ClearFlag(DownedBossFlag.Harpis);
    }
}
