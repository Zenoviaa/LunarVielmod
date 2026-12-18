using Stellamod.Content.Areas.Collosseum.BossesCL.CommanderGintzia.Hands;
using Stellamod.Content.Areas.Collosseum.BossesCL.EliteCommander.Projectiles;
using Stellamod.Core.BossTracking;
using Stellamod.Core.CameraHelpers;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Visual.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.BossesSH.StarrVeriplant;

public class StarrVeriplant : ScarletBoss,
    IDrawToRenderTarget
{
    private enum ActionState
    {
        Spawn,
        Idle,
        Stomp,
        Stomp_Multi,
        Stomp_Super,
        Despawn,
        Death
    }

    private ActionState State
    {
        get => (ActionState)NPC.ai[0];
        set => NPC.ai[0] = (float)value;
    }

    float _wiggleTimer;
    Outliner _outliner;
    int _currentFrame;
    private ref float Timer => ref NPC.ai[1];
    private ref float AttackCounter => ref NPC.ai[2];
    private ref float StompCounter => ref NPC.ai[3];

    private Player Target => Main.player[NPC.target];


    private bool InPhase2 => NPC.life < NPC.lifeMax / 2;
    private bool HasDoneStomp;
    private bool CanSuperStomp;
    private bool CanMultiStomp;
    private float StompSpeed = 1;
    private Vector2 StompPos;

    Vector2 _targetFallPosition;
    Vector2 _fallVelocity;

    public void DrawToRenderTargets()
    {
        if (!_outliner.VisibleEnough)
            return;
        OutlineRenderer.Queue(DrawWhite);
    }

    public override bool CanHitPlayer(Player target, ref int cooldownSlot)
    {
        bool isInStompState = State == ActionState.Stomp || State == ActionState.Stomp_Multi || State == ActionState.Stomp_Super;
        switch (State)
        {
            case ActionState.Stomp:
                return AttackCounter == 2;
            case ActionState.Stomp_Multi:
                return AttackCounter == 1;
            case ActionState.Stomp_Super:
                return AttackCounter == 2;
        }
        return false;
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.npcFrameCount[Type] = 5;
        NPCID.Sets.TrailCacheLength[Type] = 10;
        NPCID.Sets.TrailingMode[Type] = 1;
        NPCID.Sets.BossBestiaryPriority.Add(Type);
        NPCID.Sets.MPAllowedEnemies[NPC.type] = true;
    }

    public override void SetDefaults()
    {
        NPC.width = 80;
        NPC.height = 128;
        NPC.damage = 25;
        NPC.lifeMax = 400;
        NPC.HitSound = new SoundStyle("Stellamod/Assets/Sounds/Gintze_Hit") with { PitchVariance = 0.1f };
        NPC.DeathSound = new SoundStyle("Stellamod/Assets/Sounds/Gintze_Death") with { PitchVariance = 0.1f };
        NPC.knockBackResist = 0f;
        NPC.noGravity = true;
        NPC.noTileCollide = true;
        NPC.boss = false;
        NPC.npcSlots = 10f;
        NPC.aiStyle = -1;
        if (!Main.dedServ)
        {
            Music = AssetReferences.Assets.Music.StoneGolem.Slot;
        }
    }
    public override void FindFrame(int frameHeight)
    {
        base.FindFrame(frameHeight);
        NPC.frame.Y = frameHeight * (int)MathHelper.Lerp(5, 0, (float)NPC.life / (float)NPC.lifeMax);
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (State == ActionState.Spawn && Timer < 5)
            return false;
        var afDrawer = SpritebatchDrawer.FromNPC(NPC);
        spriteBatch.End();
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

        Color startTrailColor = Color.LightGoldenrodYellow;
        Color endTrailColor = Color.DarkGoldenrod;
        startTrailColor *= 0.25f;
        endTrailColor *= 0.25f;
        for (int k = 0; k < NPC.oldPos.Length; k++)
        {
            Vector2 drawPos = NPC.oldPos[k] + NPC.Size * 0.5f;
            afDrawer.worldPosition = drawPos;
            afDrawer.color = Color.Lerp(startTrailColor, endTrailColor, k / (float)NPC.oldPos.Length);
            spriteBatch.Draw(afDrawer);
        }

        spriteBatch.End();
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

        var drawer = SpritebatchDrawer.FromNPC(NPC);
        spriteBatch.Draw(drawer);
        return false;
        // return base.PreDraw(spriteBatch, screenPos, drawColor);
    }

    void DrawWhite(SpriteBatch sb)
    {
        var drawer = SpritebatchDrawer.FromNPC(NPC);
        drawer.color = _outliner.outlineColor;
        sb.Draw(drawer);
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(StompPos);
        writer.Write(StompSpeed);
        writer.Write(HasDoneStomp);
        writer.Write(CanMultiStomp);
        writer.Write(CanSuperStomp);
        writer.WriteVector2(_targetFallPosition);
        writer.WriteVector2(_fallVelocity);

    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        StompPos = reader.ReadVector2();
        StompSpeed = reader.ReadSingle();
        HasDoneStomp = reader.ReadBoolean();
        CanMultiStomp = reader.ReadBoolean();
        CanSuperStomp = reader.ReadBoolean();
        _targetFallPosition = reader.ReadVector2();
        _fallVelocity = reader.ReadVector2();
    }

    int GetHealthFrame() => (int)MathF.Floor(MathHelper.Lerp(5, 0, (float)NPC.life / (float)NPC.lifeMax));
    public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
    {
        NPC.lifeMax = (int)(NPC.lifeMax * balance);
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        // Sets the description of this NPC that is listed in the bestiary
        bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
            new MoonLordPortraitBackgroundProviderBestiaryInfoElement(), // Plain black background
				new FlavorTextBestiaryInfoElement(LangText.Bestiary(this, "A beloved magical stone guardian, protected the natural life and would petrify anyone who disturbs it."))
        });
    }

    public override bool? CanFallThroughPlatforms()
    {
        bool isStompState = State == ActionState.Stomp || State == ActionState.Stomp_Multi;
        if (isStompState && NPC.HasValidTarget && Main.player[NPC.target].Top.Y > NPC.Bottom.Y)
        {
            // If Flutter Slime is currently falling, we want it to keep falling through platforms as long as it's above the player
            return true;
        }

        return false;
        // You could also return null here to apply vanilla behavior (which is the same as false for custom AI)
    }

    public override bool AllowNameplateToBeShown()
    {
        return State != ActionState.Spawn;
    }

    public override void AI()
    {
        base.AI();

        Vector2 startPos = NPC.position;
        Vector2 endPos = Target.position;

        //Only check vertically
        endPos.X = startPos.X;
        NPC.noTileCollide = !Collision.CanHitLine(startPos, 1, 1, endPos, 1, 1);
        if (InPhase2)
        {
            float finalStompSpeed = 0.5f;
            //Gradually faster over time, but we limit it so it doesn't get out of hand
            StompSpeed -= 0.001f;
            StompSpeed = MathF.Max(StompSpeed, finalStompSpeed);
        }

        var rot = MathHelper.Lerp(NPC.rotation, NPC.velocity.X * 0.05f, 0.1f);
        if(_wiggleTimer > 0)
        {
            _wiggleTimer--;
            rot += MathF.Sin(_wiggleTimer * 0.06f) * (_wiggleTimer / 60f) * 0.05f;
        }
        NPC.rotation = rot;
        NPC.spriteDirection = 1;

        if (!NPC.HasValidTarget)
        {
            NPC.TargetClosest();
            if (!NPC.HasValidTarget && State != ActionState.Despawn)
            {
                SwitchState(ActionState.Despawn);
                return;
            }

        }


        _currentFrame = GetHealthFrame();
        _outliner.SetDefaults();

        if (State != ActionState.Spawn)
            NPC.boss = true;

        //AI States
        switch (State)
        {
            case ActionState.Despawn:
                AI_Despawn();
                break;
            case ActionState.Spawn:
                AI_Spawn();

                break;
            case ActionState.Idle:
                AI_Idle();
                break;
            case ActionState.Stomp:
                AI_Stomp();
                break;
            case ActionState.Stomp_Multi:
                AI_MultiStomp();
                break;
            case ActionState.Stomp_Super:
                AI_StompSuper();
                break;
            case ActionState.Death:
                AI_Death();
                break;
        }
        _outliner.Update();
    }

    private void AI_Despawn()
    {
        Timer++;
        if (Timer >= 90)
            NPC.active = false;
        NPC.noTileCollide = true;
        NPC.velocity -= Vector2.UnitY;
    }
    private void AI_Death()
    {
        Timer++;
        if (Timer == 1)
        {
            NPC.TargetClosest();
        }

        NPC.velocity.X *= 0.94f;
        NPC.velocity.Y *= 0.94f;
        NPC.rotation *= 0.94f;
        NPC.noTileCollide = false;
        CameraTargetSystem.AddTarget(NPC.Center);
        CameraTargetSystem.SetLingerTime(120);

        if (Timer % 4 == 0)
        {
            float range = Main.rand.NextFloat(128, 256);
            Vector2 pos = NPC.Center + Main.rand.NextVector2CircularEdge(range, range);
            Vector2 vel = (NPC.Center - pos);
            vel *= 0.1f;
            FXUtil.GlowStretch(pos, vel);
        }

        if (Timer % 4 == 0)
        {
            float range = Main.rand.NextFloat(252, 400);
            Vector2 pos = NPC.Center + Main.rand.NextVector2CircularEdge(range, range);
            Vector2 vel = (NPC.Center - pos);
            vel *= 0.1f;
            var fx = FXUtil.GlowStretch(pos, vel);
            fx.OuterGlowColor = Color.Lerp(Color.White, Color.Blue, Main.rand.NextFloat(0f, 1f));
            fx.VectorScale *= 0.5f;
        }

        if (Timer >= 120)
        {
            var fx = FXUtil.GlowCircleBoom(NPC.Center, Color.White, Color.LightGray, Color.Black, duration: 45, baseSize: 0.24f);
            fx.Scale *= 1.5f;

            var fx2 = FXUtil.GlowCircleBoom(NPC.Center, Color.White, Color.LightGray, Color.Black, duration: 45, baseSize: 0.18f);
            fx2.Scale *= 1.5f;
            for (float f = 0; f < 32; f++)
            {
                var d = DustParticle.Spawn(NPC.Center, Main.rand.NextVector2Circular(24, 24));
                d.outerColor = Color.Black;
                d.Scale *= 2.1f;
                d.dampening = 0.05f;
                d.noTileCollide = true;
                d.gravity = 0;
            }

            ShakeScreenPosition.Shake = 8;
            FXUtil.ShakeCamera(NPC.Center, 1024, 4);
            if (Main.netMode != NetmodeID.Server)
            {
                int headGore = Mod.Find<ModGore>($"{Name}_Gore_0").Type;
                int legGore = Mod.Find<ModGore>($"{Name}_Gore_1").Type;
                int legGore2 = Mod.Find<ModGore>($"{Name}_Gore_2").Type;

                // Spawn the gores. The positions of the arms and legs are lowered for a more natural look.
                Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, headGore, 1f);
                Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(0, 34), NPC.velocity, legGore);
                Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(0, 34), NPC.velocity, legGore2);
            }
            SoundStyle roarSound = new SoundStyle("Stellamod/Assets/Sounds/SunStalker_Bomb_Explode") with { PitchVariance = 0.3f };
            SoundEngine.PlaySound(roarSound, MyTarget.Center);
            NPC.Kill();
        }
    }

    private void AI_Spawn()
    {
        Timer++;
        var ground = GetRestingPoint();
        var vel = (ground - NPC.Center);
        NPC.velocity = vel;
        NPC.boss = false;
        if(NPC.life != NPC.lifeMax)
        {
            FXUtil.ShakeCamera(NPC.Center, 1024, 15);
            for (int i = 0; i < 16; i++)
            {
                float radius = 150;
                Vector2 offset = Vector2.UnitX * Main.rand.Next(-1, 1);
                offset *= Main.rand.NextFloat(1f, radius);
                offset += new Vector2(radius / 2, 0);

                Vector2 velocity = Vector2.UnitX * Main.rand.Next(-1, 1);
                velocity *= Main.rand.NextFloat(1f, 2f);
                Dust.NewDustPerfect(NPC.Bottom + offset, ModContent.DustType<Dusts.TSmokeDust>(), velocity, 0, Color.Black * 0.5f,
                    Main.rand.NextFloat(0.3f, 0.7f));
            }

            SwitchState(ActionState.Idle);
        }
    }

    private void AI_Idle()
    {
        //Idle state and then choose attack
        Timer++;
        if (Timer >= 90)
        {
            if (MultiplayerHelper.IsHost)
            {
                //We want him to always use multi stomp the moment he goes into phase 2
                //So we have a bool for that
                bool doStomp = !HasDoneStomp || Main.rand.NextBool(3) && CanMultiStomp;
                bool doSuperStomp = Main.rand.NextBool(2) && CanSuperStomp;
                if (InPhase2 && doStomp)
                {
                    CanMultiStomp = false;
                    HasDoneStomp = true;
                    SwitchState(ActionState.Stomp_Multi);
                }
                else if (InPhase2 && doSuperStomp)
                {
                    CanSuperStomp = false;
                    SwitchState(ActionState.Stomp_Super);
                }
                else
                {
                    SwitchState(ActionState.Stomp);
                }
            }
        }
    }

    void SetPositionToFallPoint()
    {
        NPC.Bottom = new Vector2(NPC.Bottom.X, _targetFallPosition.Y);
    }

    Vector2 CalculateFallToPosition()
    {
        Vector2 myPosition = NPC.PlayerImTargeting.Top;
        Vector2 stoneBottom = NPC.Bottom;

        Vector2 startFallPosition = myPosition.Y > stoneBottom.Y ? myPosition : stoneBottom;
        Vector2 fallPosition = TileUtilities.FallToSolidTile(startFallPosition);
        fallPosition.X = NPC.Bottom.X;
        fallPosition.Y -= 24;
        return fallPosition;
    }


    void BreakEffect()
    {
        _wiggleTimer = 60;
        var sound = AssetReferences.Assets.Sounds.RockBreak.Asset with { PitchVariance = 1f };
        SoundEngine.PlaySound(sound, NPC.position);
        FXUtil.ShakeCamera(NPC.Center, 1024, 16);
        for(var i = 0; i < 16; i++)
        {
            var pos = NPC.Center + Main.rand.NextVector2Circular(64, 64);
            var vel = (pos - NPC.Center);
            vel = vel * 0.05f;
            Dust.NewDustPerfect(pos, DustID.Stone, vel);
        }

        for (var i = 0; i < 16; i++)
        {
            var pos = NPC.Center + Main.rand.NextVector2Circular(64, 64);
            PS.RoughSmoke.Spawn(new()
            {
                position = pos,
                timeLeft = 52,
                color = DrawUtilities.InterpolateColorArray(MRand.NextFloat(0f, 1f), Color.DarkGray, Color.White, Color.DarkSlateGray, Color.RosyBrown),
                scale = Main.rand.NextFloat(0.5f, 0.8f),
                rotation = Main.rand.NextFloat(6f)
            });
        }
    }

    void MakeFallLines()
    {
        if(Timer % 2 == 0)
        {
            var pos = NPC.Bottom;
            pos.X += MRand.NextBool(2) ? -32 : 32;
            pos.X += MRand.NextFloat(-8f, 8f);
            var fx = FXUtil.GlowStretch(pos, -Vector2.UnitY);
            fx.VectorScale.Y *= 0.4f;
        }

    }
    void MakeSmokeEffects()
    {
        for(var i = 0; i < 6; i++)
        {
            var pos = NPC.Bottom + Main.rand.NextVector2Circular(64, 32);
            PS.RoughSmoke.Spawn(new()
            {
                position = pos,
                timeLeft = 52,
                color = DrawUtilities.InterpolateColorArray(MRand.NextFloat(0f, 1f), Color.DarkGray, Color.White, Color.DarkSlateGray, Color.RosyBrown),
                scale = Main.rand.NextFloat(0.5f, 0.8f),
                rotation = Main.rand.NextFloat(6f)
            });
        }
    }
    private void AI_Stomp()
    {
        switch (AttackCounter)
        {
            case 0:
                //Target a player
                Timer++;

                _outliner.warning = true;
                if (Timer == 1)
                {
                    NPC.TargetClosest();
                    SoundEngine.PlaySound(SoundID.Item69, NPC.position);
                }

                //Hover up
                Vector2 targetPos = Target.Center + new Vector2(0, -232);
                Vector2 targetVelocity = (targetPos - NPC.Center).SafeNormalize(Vector2.Zero);
                float distanceToTarget = Vector2.Distance(NPC.Center, targetPos);
                float moveSpeed = MathF.Min(distanceToTarget, 12);
                targetVelocity *= moveSpeed;
                NPC.velocity = targetVelocity;
                if (distanceToTarget <= 2 || Timer > 60)
                {
                    Timer = 0;
                    AttackCounter++;
                    NPC.velocity.X = 0;
                    NPC.velocity.Y = 0;
                }
                break;

            case 1:
                //Hover Left/Right
                Timer++;

                _outliner.warning = true;
                Vector2 horizontalVelocity = Target.Center - NPC.Center;
                float xMove = horizontalVelocity.X;

                if (Timer > 60 * StompSpeed)
                {
                    NPC.velocity.X *= 0.95f;
                }
                else
                {
                    NPC.velocity.X = xMove;
                }

                if (Timer >= 100 * StompSpeed)
                {
                    NPC.velocity.X = 0;
                    Timer = 0;
                    AttackCounter++;
                }
                break;

            case 2:
                Timer++;

                _outliner.attacking = true;
                //Give some initial velocity
                if (Timer == 1)
                {
                    //   NPC.velocity.Y = -9;
                    _targetFallPosition = CalculateFallToPosition();
                    _fallVelocity.Y = -7;
                }

                //Calculate Stomp Velocity

                if (_fallVelocity.Y > 1)
                {
                    _fallVelocity.Y *= MathHelper.Lerp(1.01f, 1.12f, EasingFunction.InExpo(Timer / 30f));
                    MakeFallLines();
                }
                else
                {
                    _fallVelocity.Y += 0.5f;
                }

                NPC.velocity.Y = 0;
                NPC.position.Y += _fallVelocity.Y;
                if (HasReachedStompPosition())
                {
                    MakeSmokeEffects();
                    SetPositionToFallPoint();
                    HurtSelf();
                    FXUtil.ShakeCamera(NPC.Center, 1024, 30f);
                    ShakeScreenPosition.Shake = 2;
                    SoundStyle boom = SoundID.DD2_ExplosiveTrapExplode;
                    boom.PitchVariance = 0.3f;
                    SoundEngine.PlaySound(boom, NPC.position);
                    for (int i = 0; i < 16; i++)
                    {
                        float radius = 150;
                        Vector2 offset = Vector2.UnitX * Main.rand.Next(-1, 1);
                        offset *= Main.rand.NextFloat(1f, radius);
                        offset += new Vector2(radius / 2, 0);

                        Vector2 velocity = Vector2.UnitX * Main.rand.Next(-1, 1);
                        velocity *= Main.rand.NextFloat(1f, 2f);
                        Dust.NewDustPerfect(NPC.Bottom + offset, ModContent.DustType<Dusts.TSmokeDust>(), velocity, 0, Color.Black * 0.5f,
                            Main.rand.NextFloat(0.3f, 0.7f));
                    }

                    FXUtil.GlowCircleBoom(NPC.Bottom,
                       innerColor: Color.White,
                       glowColor: Color.Black,
                       outerGlowColor: Color.Black, duration: 25, baseSize: 0.24f);
                    for (float i = 0; i < 4; i++)
                    {
                        float progress = i / 4f;
                        float rot = progress * MathHelper.ToRadians(240);
                        Vector2 offset = rot.ToRotationVector2() * 24;
                        var particle = FXUtil.GlowCircleDetailedBoom1(NPC.Bottom,
                            innerColor: Color.White,
                            glowColor: Color.Black,
                            outerGlowColor: Color.Black,
                            baseSize: 0.24f);
                        particle.Rotation = rot + MathHelper.ToRadians(45);
                    }

                    for (int i = 0; i < 7; i++)
                    {
                        Vector2 velocity = -Vector2.UnitY.RotatedByRandom(MathHelper.ToRadians(30)) * Main.rand.NextFloat(15f, 35f);
                        var particle = FXUtil.GlowStretch(NPC.Bottom, velocity);
                        particle.InnerColor = Color.White;
                        particle.GlowColor = Color.LightCyan;
                        particle.OuterGlowColor = Color.Black;
                        particle.Duration = Main.rand.NextFloat(25, 50);
                        particle.BaseSize = Main.rand.NextFloat(0.045f, 0.09f);
                        particle.VectorScale *= 0.5f;
                    }

                    SoundEngine.PlaySound(new SoundStyle("Stellamod/Assets/Sounds/Vinger"), NPC.position);
                    //Stomp happens, so the code would be here
                    NPC.velocity.Y = 0;
      
                    Timer = 0;
                    AttackCounter++;
                }
                break;

            case 3:
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
                CanMultiStomp = true;
                Timer++;
                if (Timer >= 24 * StompSpeed)
                {
                    //Stomp
                    SwitchState(ActionState.Idle);
                }
                break;
        }
    }

    private void AI_MultiStomp()
    {
        switch (AttackCounter)
        {
            case 0:
                //Target a player
                Timer++;

                _outliner.warning = true;
                if (Timer == 1)
                {
                    NPC.TargetClosest();
                    StompPos = NPC.Center + new Vector2(0, -252 - StompCounter * 16);
                    SoundEngine.PlaySound(SoundID.Item69, NPC.position);
                }

                //Hover up
                Vector2 targetVelocity = (StompPos - NPC.Center).SafeNormalize(Vector2.Zero);
                float distanceToTarget = Vector2.Distance(NPC.Center, StompPos);
                float moveSpeed = MathF.Min(distanceToTarget, 12);
                targetVelocity *= moveSpeed;
                NPC.velocity = targetVelocity;
                if (distanceToTarget <= 2 || Timer > 60)
                {
                    Timer = 0;
                    AttackCounter++;
                    NPC.velocity.X = 0;
                    NPC.velocity.Y = 0;
                }
                break;

            case 1:
                Timer++;
                _outliner.attacking = true;
                //Give some initial velocity
                if (Timer == 1)
                {
                    _targetFallPosition = CalculateFallToPosition();
                    _fallVelocity.Y = 1;

             //       NPC.velocity.Y = 1;
                }
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
                //Calculate Stomp Velocity
                if (Timer < 8)
                {
                    _fallVelocity.Y *= 1.5F;
                    
                }
                NPC.velocity.Y = 0;
                NPC.position.Y += _fallVelocity.Y;

                if (HasReachedStompPosition())
                {
                    MakeSmokeEffects();
                    SetPositionToFallPoint();
                    FXUtil.ShakeCamera(NPC.Center, 1024, 30f);
                    ShakeScreenPosition.Shake = 2;
                    SoundStyle boom = SoundID.DD2_ExplosiveTrapExplode;
                    boom.PitchVariance = 0.3f;
                    SoundEngine.PlaySound(boom, NPC.position);
                    for (int i = 0; i < 16; i++)
                    {
                        float radius = 150;
                        Vector2 offset = Vector2.UnitX * Main.rand.Next(-1, 1);
                        offset *= Main.rand.NextFloat(1f, radius);
                        offset += new Vector2(radius / 2, 0);

                        Vector2 velocity = Vector2.UnitX * Main.rand.Next(-1, 1);
                        velocity *= Main.rand.NextFloat(1f, 2f);
                        Dust.NewDustPerfect(NPC.Bottom + offset, ModContent.DustType<Dusts.TSmokeDust>(), velocity, 0, Color.Black * 0.5f,
                            Main.rand.NextFloat(0.3f, 0.7f));
                    }

                    HurtSelf();
                    if (MultiplayerHelper.IsHost)
                    {
                        //This is the part where you spawn the cool ahh shockwaves
                        //But we have to make cool ahh shockwaves :(
                        int shockwaveDamage = 20;
                        int knockback = 1;
                        var pos = NPC.Bottom;
                        pos.Y += 10;
                        Vector2 velocity = Vector2.UnitX;
                        velocity *= 4;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, velocity,
                            ModContent.ProjectileType<WindShockwave>(), shockwaveDamage, knockback, Main.myPlayer);
                        velocity = -velocity;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, velocity,
                            ModContent.ProjectileType<WindShockwave>(), shockwaveDamage, knockback, Main.myPlayer);
                    }

                    FXUtil.GlowCircleBoom(NPC.Bottom,
                       innerColor: Color.White,
                       glowColor: Color.Black,
                       outerGlowColor: Color.Black, duration: 25, baseSize: 0.18f);
                    for (float i = 0; i < 4; i++)
                    {
                        float progress = i / 4f;
                        float rot = progress * MathHelper.ToRadians(240);
                        Vector2 offset = rot.ToRotationVector2() * 24;
                        var particle = FXUtil.GlowCircleDetailedBoom1(NPC.Bottom,
                            innerColor: Color.White,
                            glowColor: Color.Black,
                            outerGlowColor: Color.Black,
                            baseSize: 0.24f);
                        particle.Rotation = rot + MathHelper.ToRadians(45);
                    }

                    for (int i = 0; i < 4; i++)
                    {
                        Vector2 velocity = -Vector2.UnitY.RotatedByRandom(MathHelper.ToRadians(30)) * Main.rand.NextFloat(15f, 50f);
                        var particle = FXUtil.GlowStretch(NPC.Bottom, velocity);
                        particle.InnerColor = Color.White;
                        particle.GlowColor = Color.LightCyan;
                        particle.OuterGlowColor = Color.Black;
                        particle.Duration = Main.rand.NextFloat(25, 50);
                        particle.BaseSize = Main.rand.NextFloat(0.045f, 0.09f);
                        particle.VectorScale *= 0.5f;
                    }

                    //Stomp happens, so the code would be here
                    NPC.velocity.Y = 0;

                    Timer = 0;
                    AttackCounter++;
                }
                break;

            case 2:
                CanSuperStomp = true;
                StompCounter++;
                if (StompCounter >= 3)
                {
                    SwitchState(ActionState.Idle);
                }
                else
                {
                    Timer = 0;
                    AttackCounter = 0;
                }
                break;
        }
    }

    Vector2 GetRestingPoint()
    {
        var point = NPC.Center - new Vector2(0, 32);
        point = TileUtilities.FallToSolidTile(point);
        point.Y -= NPC.height / 2;
        point.Y -= 24;
        //point.Y += 40;
        return point;
    }

    bool HasReachedStompPosition()
    {
        return NPC.Bottom.Y >= _targetFallPosition.Y;
    }

    void OldSuperMovement()
    {
        if (Timer == 1)
        {
            NPC.velocity.Y = -9;
        }

        //Calculate Stomp Velocity
        if (NPC.velocity.Y > 1)
        {
            NPC.velocity.Y *= MathHelper.Lerp(1.01f, 1.12f, EasingFunction.InExpo(Timer / 30f));
            if (Timer % 5 == 0)
            {
                LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Center, -NPC.velocity.SafeNormalize(Vector2.Zero));
            }
        }
        else
        {
            NPC.velocity.Y += 0.5f;
        }
        NPC.noTileCollide = false;
    }

    void NewSuperMovement()
    {
        if (Timer == 1)
        {
            //   NPC.velocity.Y = -9;
            _targetFallPosition = CalculateFallToPosition();
            _fallVelocity.Y = -9;
        }

        //Calculate Stomp Velocity
        if (_fallVelocity.Y > 1)
        {
            _fallVelocity.Y *= MathHelper.Lerp(1.01f, 1.12f, EasingFunction.InExpo(Timer / 30f));
            MakeFallLines();
        }
        else
        {
            _fallVelocity.Y += 0.5f;
        }
        NPC.velocity.Y = 0;
        NPC.position.Y += _fallVelocity.Y;
    }

    bool OldSuperCheck()
    {
        return (NPC.collideY && Timer > 45) || Timer > 160;
    }

    private void AI_StompSuper()
    {
        switch (AttackCounter)
        {
            case 0:
                //Target a player
                Timer++;

                _outliner.warning = true;
                if (Timer == 1)
                {
                    NPC.TargetClosest();
                    SoundEngine.PlaySound(SoundID.Item69, NPC.position);
                }

                //Hover up
                Vector2 targetPos = Target.Center + new Vector2(0, -384);
                Vector2 targetVelocity = (targetPos - NPC.Center).SafeNormalize(Vector2.Zero);
                float distanceToTarget = Vector2.Distance(NPC.Center, targetPos);
                float moveSpeed = MathF.Min(distanceToTarget, 12);
                targetVelocity *= moveSpeed;
                NPC.velocity = targetVelocity;
                if (distanceToTarget <= 2 || Timer > 60)
                {
                    Timer = 0;
                    AttackCounter++;
                    NPC.velocity.X = 0;
                    NPC.velocity.Y = 0;
                }
                break;

            case 1:
                //Hover Left/Right
                Timer++;
                Vector2 horizontalVelocity = Target.Center - NPC.Center;
                float xMove = horizontalVelocity.X;

                if (Timer > 60 * StompSpeed)
                {
                    NPC.velocity.X *= 0.95f;
                }
                else
                {
                    NPC.velocity.X = xMove;
                }

                if (Timer >= 150 * StompSpeed)
                {
                    NPC.velocity.X = 0;
                    Timer = 0;
                    AttackCounter++;
                }
                break;

            case 2:
                Timer++;

                _outliner.attacking = true;
                //Give some initial velocity

                NewSuperMovement();
            
                if (HasReachedStompPosition())
                {
                    MakeSmokeEffects();
                    SetPositionToFallPoint();
                    for (int i = 0; i < 16; i++)
                    {
                        float radius = 150;
                        Vector2 offset = Vector2.UnitX * Main.rand.Next(-1, 1);
                        offset *= Main.rand.NextFloat(1f, radius);
                        offset += new Vector2(radius / 2, 0);

                        Vector2 velocity = Vector2.UnitX * Main.rand.Next(-1, 1);
                        velocity *= Main.rand.NextFloat(1f, 2f);
                        Dust.NewDustPerfect(NPC.Bottom + offset, ModContent.DustType<Dusts.TSmokeDust>(), velocity, 0, Color.Black * 0.5f,
                            Main.rand.NextFloat(0.3f, 0.7f));
                    }

                    for (int i = 0; i < 16; i++)
                    {
                        float radius = 150;
                        Vector2 offset = Vector2.UnitX * Main.rand.Next(-1, 1);
                        offset *= Main.rand.NextFloat(1f, radius);
                        offset += new Vector2(radius / 2, 0);

                        Vector2 velocity = Vector2.UnitX * Main.rand.Next(-1, 1);
                        velocity *= Main.rand.NextFloat(1f, 2f);
                        Dust.NewDustPerfect(NPC.Bottom + offset, ModContent.DustType<Dusts.TSmokeDust>(), velocity, 0, Color.Black * 0.5f,
                            Main.rand.NextFloat(0.3f, 0.7f));
                    }

                    FXUtil.GlowCircleBoom(NPC.Bottom,
                       innerColor: Color.White,
                       glowColor: Color.Black,
                       outerGlowColor: Color.Black, duration: 25, baseSize: 0.34f);
                    for (float i = 0; i < 4; i++)
                    {
                        float progress = i / 4f;
                        float rot = progress * MathHelper.ToRadians(240);
                        Vector2 offset = rot.ToRotationVector2() * 24;
                        var particle = FXUtil.GlowCircleDetailedBoom1(NPC.Bottom,
                            innerColor: Color.White,
                            glowColor: Color.Black,
                            outerGlowColor: Color.Black,
                            baseSize: 0.34f);
                        particle.Rotation = rot + MathHelper.ToRadians(45);
                    }

                    for (int i = 0; i < 15; i++)
                    {
                        Vector2 velocity = -Vector2.UnitY.RotatedByRandom(MathHelper.ToRadians(30)) * Main.rand.NextFloat(15f, 50f);
                        var particle = FXUtil.GlowStretch(NPC.Bottom, velocity);
                        particle.InnerColor = Color.White;
                        particle.GlowColor = Color.LightCyan;
                        particle.OuterGlowColor = Color.Black;
                        particle.Duration = Main.rand.NextFloat(25, 50);
                        particle.BaseSize = Main.rand.NextFloat(0.045f, 0.09f);
                        particle.VectorScale *= 0.5f;
                    }


                    ShakeScreenPosition.Shake = 16;
                    FXUtil.ShakeCamera(NPC.position, 1024, 129);
                    SoundStyle boom = new SoundStyle("Stellamod/Assets/Sounds/RocketExplosion");
                    boom.PitchVariance = 0.3f;
                    SoundEngine.PlaySound(boom, NPC.position);

                    HurtSelf();
                    if (MultiplayerHelper.IsHost)
                    {
                        //This is the part where you spawn the cool ahh shockwaves
                        //But we have to make cool ahh shockwaves :(
                        int shockwaveDamage = 40;
                        int knockback = 1;

                        var pos = NPC.Bottom;
                        pos.Y += 10;
                        Vector2 velocity = Vector2.UnitX;
                        velocity *= 4;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, velocity,
                            ModContent.ProjectileType<SuperWindShockwave>(), shockwaveDamage, knockback, Main.myPlayer, ai2: 1);
                        velocity = -velocity;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, velocity,
                            ModContent.ProjectileType<SuperWindShockwave>(), shockwaveDamage, knockback, Main.myPlayer, ai2: 1);
                    }

                    //Stomp happens, so the code would be here
                    NPC.velocity.Y = 0;
                    Timer = 0;
                    AttackCounter++;
                }
                break;
            case 3:
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
                CanMultiStomp = true;
                Timer++;
                if (Timer >= 24 * StompSpeed)
                {
                    //Stomp
                    SwitchState(ActionState.Idle);
                }
                break;
        }
    }

    private void SwitchState(ActionState state)
    {
        State = state;
        Timer = 0;
        AttackCounter = 0;
        StompCounter = 0;
        NPC.netUpdate = true;
    }

    void HurtSelf()
    {
        float healthToLose = NPC.lifeMax * 0.01f;
        NPC.SimpleStrikeNPC((int)healthToLose, 0);
    }

    public override void HitEffect(NPC.HitInfo hit)
    {
        base.HitEffect(hit);
        int newFrame = GetHealthFrame();
        if(_currentFrame != newFrame)
        {
            BreakEffect();
        }
        if (NPC.life <= 0)
        {
            if (State != ActionState.Death)
            {
                SwitchState(ActionState.Death);
            }
            NPC.life = 1;
        }
    }
    public override void OnKill()
    {
        DownedBossTracker.ClearFlag(DownedBossFlag.StoneGolem);
    }

    public override bool CanFight()
    {
        return !DownedBossTracker.IsDowned(DownedBossFlag.StoneGolem);
    }
}
