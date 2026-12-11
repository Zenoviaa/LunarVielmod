using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Assets;
using Stellamod.Core.Shaders;
using Stellamod.Content.Areas.Collosseum.BossesCL.CommanderGintzia.Hands;
using Stellamod.Content.Areas.Collosseum.BossesCL.EliteCommander.Projectiles;
using Stellamod.Content.Areas.Illuria.BossesIL.CrumblingTowerOfIlluria.Projectiles;
using Stellamod.Content.Areas.SpringHills.BossesSH.StarrVeriplant.Projectiles;
using Stellamod.Content.Dusts;
using Stellamod.Core;
using Stellamod.Core.CameraHelpers;
using Stellamod.Core.Particles;
using Stellamod.Core.Utilities;
using Stellamod.Visual.Particles;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Stellamod.Core.BossTracking;

namespace Stellamod.Content.Areas.Illuria.BossesIL.CrumblingTowerOfIlluria
{
    public struct TowerOfIlluraDraw
    {
        public Color outlineColor;
        public Vector2 towerDrawCenter;
        public float afterImageAlpha;
        public Vector2 scale;
        public void SetDefaults()
        {
            outlineColor = Color.Transparent;
            afterImageAlpha = 1f;
            scale = Vector2.One;
        }
    }
    public class CrumblingTowerOfIlluria : ScarletBoss,
        IDrawOutlines
    {

        private bool _contactDamage;
        private float _miniBounceCount;
        private int _heartCount;
        private float _shineTimer;
        private float _hoverTimer;
        private bool _inPhase2;
        private bool _showNamePlate;
        private bool _setTowerPosition;
        private bool _summonedHearts;
        private Vector2 _shakeOffset;

        private float _squishTimer;
        private float _shootTimer;
        private Vector2 _squishScale;
        private Vector2 _startSquish;


        private Vector2 _chargeScale;
        private float _chargeAlpha;
        private Vector2 _startDeath;
        private Vector2 _rollVelocity;
        private TowerOfIlluraDraw _draw;
        private enum AIState
        {
            Spawn,
            Idle,
            Despawn,
            Death,

            LaserBolt,
            LaserBolt_Enrage,
            PhaseTransition,

            BouncingIdle,
            WhiteWhips,
            DiscoHead,

            SpawnIdle,
            MegaSlam,

            Roll_Fall,
            Roll_Start,
            Roll,
            Roll_End,

            Scatter_Start,
            Scatter,

            Scatter_TopStart,
            Scatter_Top
        }


        private ref float Timer => ref NPC.ai[0];
        private AIState State
        {
            get => (AIState)NPC.ai[1];
            set => NPC.ai[1] = (float)value;
        }
        private ref float BounceTimer => ref NPC.ai[2];
        private ref float AttackCounter => ref NPC.ai[3];

        private PatternManager<AIState> _p1PatternBackingField;
        private PatternManager<AIState> P1PatternManager
        {
            get
            {
                if (_p1PatternBackingField == null)
                {
                    _p1PatternBackingField = new PatternManager<AIState>(
                        new Tuple<AIState, float>(AIState.Scatter_Start, 1.0f),
                        new Tuple<AIState, float>(AIState.LaserBolt, 1.0f));
                }
                return _p1PatternBackingField;
            }
        }

        private PatternManager<AIState> _p2PatternBackingField;
        private PatternManager<AIState> P2PatternManager
        {
            get
            {
                if(_p2PatternBackingField == null)
                {
                    _p2PatternBackingField = new PatternManager<AIState>(
                        new Tuple<AIState, float>(AIState.WhiteWhips, 1.0f),
                        new Tuple<AIState, float>(AIState.DiscoHead, 1.0f),
                        new Tuple<AIState, float>(AIState.Roll_Fall, 1.0f),
                        new Tuple<AIState, float>(AIState.MegaSlam, 2.0f),
                        new Tuple<AIState, float>(AIState.Scatter_TopStart, 1.0f));
                }
                return _p2PatternBackingField;
            }
        }

        private bool AllHeartsDead => !NPC.AnyNPCs(ModContent.NPCType<TowerHeart>());
        private Color TargetOutlineColor;
        private int IllurianSnipeDamage => 28;
        private int ShockwaveDamage => 40;
        private int WhiteWhipDamage => 15;
        private int HomingWhiteMothDamage => 18;
        private int ExplodingMothDamage => 20;
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(_setTowerPosition);
            writer.Write(_inPhase2);
            writer.WriteVector2(_startDeath);
            writer.Write(_miniBounceCount);
            writer.WriteVector2(_rollVelocity);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            _setTowerPosition = reader.ReadBoolean();
            _inPhase2 = reader.ReadBoolean();
            _startDeath = reader.ReadVector2();
            _miniBounceCount = reader.ReadSingle();
            _rollVelocity = reader.ReadVector2();
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = 1;
            NPCID.Sets.TrailCacheLength[NPC.type] = 16;
            NPCID.Sets.TrailingMode[Type] = 3;
            NPCID.Sets.MPAllowedEnemies[NPC.type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            _draw.SetDefaults();
            _squishScale = Vector2.One;
            NPC.width = NPC.height = 144;

            NPC.damage = 100;
            NPC.defense = 30;
            NPC.lifeMax = 28000;
            NPC.scale = 1f;
            NPC.aiStyle = -1;

            NPC.value = Item.buyPrice(gold: 5);
            NPC.knockBackResist = 0f;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.npcSlots = 30f;

            Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/MothlightBoss");
            NPC.HitSound = new SoundStyle("Stellamod/Assets/Sounds/Gintze_Hit") with { PitchVariance = 0.1f, Pitch = -0.5f, Volume = 0.2f };
            NPC.DeathSound = new SoundStyle("Stellamod/Assets/Sounds/Gintze_Death") with { PitchVariance = 0.1f, Pitch = -0.5f, Volume = 0.2f };
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return base.CanHitPlayer(target, ref cooldownSlot) && _contactDamage;
        }

        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitByProjectile(projectile, ref modifiers);
            if (_inPhase2)
                return;

            //Here we want to set the damage of the projectile to NOTHING if it's not the IllurianSoul
            modifiers.FinalDamage *= 0;
        }

        private int CountHearts()
        {
            int count = 0;
            foreach(var npc in Main.ActiveNPCs)
            {
                if(npc.type == ModContent.NPCType<TowerHeart>() && npc.ai[1] == NPC.whoAmI)
                {
                    count++;
                }
            }

            return count;
        }
        private void Shine()
        {
            if (!MultiplayerHelper.IsHost)
                return;
            _shineTimer++;
            if(_shineTimer >= 100)
            {
                float radians = Main.rand.NextFloat(0f, 1f) * MathHelper.TwoPi;
                Vector2 velocity = radians.ToRotationVector2();
                velocity *= 800;
                Projectile.NewProjectile(SourceFromThis, NPC.Center, velocity,
                    ModContent.ProjectileType<DiscoLight>(), WhiteWhipDamage, 1, Main.myPlayer, ai1: Main.rand.Next(2, 4), ai2: NPC.whoAmI);
                _shineTimer = 0;
            }

        }

        private void KillAllProjectiles()
        {
            foreach(var proj in Main.ActiveProjectiles)
            {
                if (proj.type == ModContent.ProjectileType<IllurianSnipe>() || proj.type == ModContent.ProjectileType<HomingWhiteMoth>())
                    proj.Kill();
            }
        }
        public override void AI()
        {
            base.AI();
            if (!NPC.HasValidTarget)
            {
                NPC.TargetClosest();
                if (!NPC.HasValidTarget && State != AIState.Despawn)
                {
                    SwitchState(AIState.Despawn);
                }
            }
            _draw.outlineColor = Color.Lerp(_draw.outlineColor, TargetOutlineColor, 0.1f);
            if(_shootTimer > 0)
            {
                _shootTimer--;
            }
            ManageTowerPosition();
            SummonHearts();
            Shine();
            int newHeartCount = CountHearts();
            if (newHeartCount < _heartCount)
            {
             
                _heartCount = newHeartCount;
                SwitchState(AIState.LaserBolt_Enrage);
            }
            _squishTimer++;
            float squishTime = 30;
            float squishCompletionRatio = _squishTimer / squishTime;
            float ease = EasingFunction.InOutSine(squishCompletionRatio);
            _squishScale = Vector2.Lerp(_startSquish, Vector2.One, ease);
            Inner_AI();
        }
        private void Inner_AI()
        {
            //   NPC.Center = MyTarget.Center - Vector2.UnitY * 128;
            _chargeAlpha = MathHelper.Lerp(_chargeAlpha, 0f, 0.1f);
            _chargeScale = Vector2.Lerp(_chargeScale, Vector2.Zero, 0.1f);
            switch (State)
            {
                case AIState.SpawnIdle:
                    AI_SpawnIdle();
                    break;
                case AIState.Spawn:
                    AI_Spawn();
                    break;
                case AIState.Idle:
                    AI_Idle();
                    break;
                case AIState.Despawn:
                    AI_Despawn();
                    break;
                case AIState.Death:
                    AI_Death();
                    break;
                case AIState.LaserBolt:
                    AI_LaserBolt();
                    break;
                case AIState.LaserBolt_Enrage:
                    AI_LaserBoltEnrage();
                    break;
                case AIState.PhaseTransition:
                    AI_PhaseTransition();
                    break;
                case AIState.BouncingIdle:
                    AI_BouncingIdle();
                    break;
                case AIState.WhiteWhips:
                    AI_WhiteWhips();
                    break;
                case AIState.DiscoHead:
                    AI_DiscoHead();
                    break;
                case AIState.MegaSlam:
                    AI_BigSlam();
                    break;

                case AIState.Roll_Fall:
                    AI_RollFall();
                    break;
                case AIState.Roll_Start:
                    AI_RollStart();
                    break;
                case AIState.Roll:
                    AI_Roll();
                    break;
                case AIState.Roll_End:
                    AI_RollEnd();
                    break;

                case AIState.Scatter_Start:
                    AI_ScatterStart();
                    break;
                case AIState.Scatter:
                    AI_Scatter();
                    break;

                case AIState.Scatter_TopStart:
                    AI_ScatterTopStart();
                    break;
                case AIState.Scatter_Top:
                    AI_ScatterTop();
                    break;
            }
        }

        private void SwitchState(AIState state)
        {
            if (MultiplayerHelper.IsHost)
            {
                Timer = 0;
                State = state;
                NPC.netUpdate = true;
            }
        }

        #region Tower of Illuria

        private void SummonHearts()
        {
            if (!MultiplayerHelper.IsHost)
                return;

            if (_summonedHearts)
                return;

            
            SummonHeart(0, 200, 150);
            SummonHeart(MathHelper.Pi, 200, 150);
            SummonHeart(MathHelper.PiOver2, 200, 150);
            SummonHeart(MathHelper.Pi + MathHelper.PiOver2, 200, 150);

            SummonHeart(0, 400, 100);
            SummonHeart(MathHelper.PiOver2, 400, 100);
            SummonHeart(MathHelper.PiOver2 * 2, 400, 100);
            SummonHeart(MathHelper.PiOver2 * 3, 400, 100);
            _heartCount = 8;
            _summonedHearts = true;

        }

        private void SummonHeart(float radiansOffset, float xRadius, float yRadius)
        {
            int heartType = ModContent.NPCType<TowerHeart>();
            int x = (int)NPC.Center.X;
            int y = (int)NPC.Center.Y;
            NPC.NewNPC(SourceFromThis, x, y, heartType, ai0: radiansOffset, ai1: NPC.whoAmI, ai2: xRadius, ai3: yRadius);
        }
        private void ManageTowerPosition()
        {
            if (!MultiplayerHelper.IsHost)
                return;

            if (!_setTowerPosition)
            {
                Vector2 ground = FindGround();
                ground.Y -= 125;
                _draw.towerDrawCenter = ground;
                NPC.Center = ground - new Vector2(0, 250);
                NPC.netUpdate = true;
                _setTowerPosition = true;
            }
        }

        private Vector2 FindGround()
        {
            Vector2 groundPoint = CollisionHelper.RayCast(NPC.Top, Vector2.UnitY, 2000, 3);
            return groundPoint;
        }

        #endregion
        private void AI_PhaseTransition()
        {
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
                NPC.velocity.Y = -5;
                KillAllProjectiles();
            }

            TargetOutlineColor = Color.Yellow;
            CameraTargetSystem.AddTarget(NPC.Center);
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.velocity.X = 0;
            NPC.rotation = 0;
            if (NPC.collideY)
            {
                CreateShockwaveParticles();
                NPC.velocity.Y = -2;
                LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Bottom, -Vector2.UnitY, Color.White, Scale: 0.2f);
            }
            if(Timer >= 100)
            {
                SwitchState(AIState.BouncingIdle);
            }
        }

        private void CreateShockwaveParticles()
        {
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
        }

        private void AI_ScatterTopStart()
        {
            Timer++;
            if (Timer == 1)
            {
                NPC.TargetClosest();
            }
            float releaseTime = 60;
            float completionRatio = Timer / releaseTime;
            float ease = EasingFunction.Anticipation(completionRatio);
            _draw.scale = Vector2.Lerp(Vector2.One * 0.8f, Vector2.One * 1.1f, ease);
            TargetOutlineColor = Color.Yellow;
            if (Timer >= releaseTime)
            {
                SwitchState(AIState.Scatter_Top);
            }
        }

        private void AI_ScatterTop()
        {
            Timer++;
            if (Timer == 1)
            {
                NPC.TargetClosest();
            }


            TargetOutlineColor = Color.Yellow;
            float scatterTime = 120;
            float completionRatio = Timer / scatterTime;
            _draw.scale = Vector2.Lerp(Vector2.One * 1.1f, Vector2.One, completionRatio);

            FloatAround();
            if (Timer % 20 == 0)
            {
                var part = LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Center, Vector2.Zero, Color.White);
                part.Scale *= 4;
                part.shrink = true;
                part.noStretch = true;
                if (MultiplayerHelper.IsHost)
                {
                    Vector2 leftMothPos = NPC.Top + new Vector2(-Main.rand.NextFloat(0, 50), Main.rand.NextFloat(-100f, 0));
                    Projectile.NewProjectile(SourceFromThis, leftMothPos, Vector2.Zero, ModContent.ProjectileType<ExplodingMoth>(), ExplodingMothDamage, 1, Main.myPlayer);

                    Vector2 rightMothPos = NPC.Top + new Vector2(Main.rand.NextFloat(0, 50), Main.rand.NextFloat(-100f, 0));
                    Projectile.NewProjectile(SourceFromThis, rightMothPos, Vector2.Zero, ModContent.ProjectileType<ExplodingMoth>(), ExplodingMothDamage, 1, Main.myPlayer);
                }
            }

            if (Timer >= scatterTime)
            {
                SwitchState(AIState.BouncingIdle);
            }
        }


        private void AI_ScatterStart()
        {
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
            }
            float releaseTime = 60;
            float completionRatio = Timer / releaseTime;
            float ease = EasingFunction.Anticipation(completionRatio);
            _draw.scale = Vector2.Lerp(Vector2.One * 0.9f, Vector2.One * 1.05f, ease);
            Hover();
            TargetOutlineColor = Color.Yellow;
            if(Timer >= releaseTime)
            {
                SwitchState(AIState.Scatter);
            }
        }

        private void AI_Scatter()
        {
            //Scatter moths everywhere
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
            }


            TargetOutlineColor = Color.Yellow;
            float scatterTime = 120;
            float completionRatio = Timer / scatterTime;
            _draw.scale = Vector2.Lerp(Vector2.One * 1.05f, Vector2.One * 1f, completionRatio);
            _shakeOffset = Main.rand.NextVector2Circular(2, 2);

            NPC.velocity.X *= 0.95f;
            NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, MathF.Sin(Timer * 0.05f) * 2, 0.2f);

            Vector2 ground = FindGround();
            float yGroundDist = MathF.Abs(ground.Y - NPC.Center.Y);

            float range = 150;
            if (yGroundDist < range)
            {
                NPC.velocity.Y -= 1;
            }
            else if (MathF.Abs(NPC.velocity.Y) > 3)
            {
                NPC.velocity.Y *= 0.5f;
            }

            if (Timer % 30 == 0)
            {
                var part = LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Center, Vector2.Zero, Color.White);
                part.Scale *= 3;
                part.shrink = true;
                part.noStretch = true;
                if (MultiplayerHelper.IsHost)
                {
                    Projectile.NewProjectile(SourceFromThis, NPC.Center, Main.rand.NextVector2CircularEdge(3, 3), 
                        ModContent.ProjectileType<HomingWhiteMoth>(), HomingWhiteMothDamage, 1, Main.myPlayer);
                }
            
            }
            if (Timer >= scatterTime)
            {
                SwitchState(AIState.Idle);
            }
        }

        private void AI_RollFall()
        {    
            //Rolls along the ground during phase 2, trying to ram you, hitting walls to bounce back and forth at high speeds (has contact damage)
            Timer++;
            if (Timer == 1)
            {
                NPC.TargetClosest();
            }
            NPC.noTileCollide = false;
            NPC.GravityMultiplier *= 2;
            NPC.velocity.X *= 0.95f;
            if (NPC.collideY)
            {
                SwitchState(AIState.Roll_Start);
            }
        }

        private void AI_RollStart()
        {
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
            }

            float dirToSpin = MyTarget.Center.X > NPC.Center.X ? 1 : -1;
            TargetOutlineColor = Color.Yellow;
            float rollPrepTime = 60;
            float completionRatio = Timer / rollPrepTime;
            float ease = EasingFunction.Anticipation(completionRatio);
            NPC.rotation += ease * 0.3f * dirToSpin;
            NPC.velocity.X *= 0.95f;
            if(Timer >= rollPrepTime * 2)
            {
                SwitchState(AIState.Roll);
            }
        }
        private void AI_Roll()
        { 
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
                _rollVelocity = MyTarget.Center.X > NPC.Center.X ? Vector2.UnitX : -Vector2.UnitX;
                _rollVelocity *= 20;
                NPC.velocity.X = _rollVelocity.X;
            }
            TargetOutlineColor = Color.Red;
            NPC.rotation += NPC.velocity.X * 0.2f;
 
            if (NPC.collideX)
            {
                _rollVelocity.X *= -1;
                _rollVelocity.X *= 1.005f;
                var donut = LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Center, -_rollVelocity);
                donut.Scale *= 0.5f;

                SoundStyle boom = SoundID.DD2_ExplosiveTrapExplode;
                boom.PitchVariance = 0.3f;
                SoundEngine.PlaySound(boom, NPC.position);
                AttackCounter++;
            }
            NPC.velocity.X = _rollVelocity.X;
            if (AttackCounter >= 5)
            {
                SwitchState(AIState.Roll_End);
            }
            _contactDamage = true;
        }
        
        private void AI_RollEnd()
        {
            _contactDamage = false;
            TargetOutlineColor = Color.Yellow;
            Timer++;
            NPC.velocity.X *= 0.95f;
            NPC.rotation += NPC.velocity.X * 0.5f;
            if(Timer == 58)
            {
                NPC.velocity.Y = -7;
            }
            if(Timer >= 60)
            {
                SwitchState(AIState.BouncingIdle);
            }
        }

        private void Bounce()
        {
            BounceTimer++;
            NPC.GravityMultiplier *= 1.5f;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            float baseX = MathF.Sin(BounceTimer * 0.015f) * 5;
            float slightX = MyTarget.Center.X > NPC.Center.X ? 1 : -1;
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, baseX + slightX, 0.1f);
            NPC.rotation += NPC.velocity.X * 0.03f;
            if (NPC.collideY)
            {
                SoundStyle bounceSound = Main.rand.NextBool(2) ? AssetRegistry.Sounds.Bishinine.BellHit1 : AssetRegistry.Sounds.Bishinine.BellHit2;
                bounceSound.PitchVariance = 0.3f;
                SoundEngine.PlaySound(bounceSound, NPC.position);
                Squish();
                if (MultiplayerHelper.IsHost)
                {
                    if (_miniBounceCount <= 0)
                    {
                        //This is the part where you spawn the cool ahh shockwaves
                        //But we have to make cool ahh shockwaves :(
                        int knockback = 1;
                        Vector2 velocity = Vector2.UnitX;
                        velocity *= 8;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Bottom, velocity,
                            ModContent.ProjectileType<WindShockwave>(), ShockwaveDamage, knockback, Main.myPlayer);
                        velocity = -velocity;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Bottom, velocity,
                            ModContent.ProjectileType<WindShockwave>(), ShockwaveDamage, knockback, Main.myPlayer);
                    }

                    if (Main.rand.NextBool(4) && _miniBounceCount <= 0)
                    {
                        _miniBounceCount = 3;
                        NPC.netUpdate = true;
                    }
                }
                if (_miniBounceCount > 0)
                {
                    NPC.velocity.Y = -5;
                    _miniBounceCount--;
                } 
                else
                {
                    NPC.velocity.Y = -15;
                }
                
                LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Bottom, -Vector2.UnitY, Color.White, Scale: 0.2f);
                CreateShockwaveParticles();

            }
        }

        private void AI_BouncingIdle()
        {
            _contactDamage = false;
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
            }
            AttackCounter = 0;
            TargetOutlineColor = Color.Transparent;
            Bounce();


            if(Timer % 10 == 0)
            {
                Dust.NewDust(NPC.position, NPC.width, NPC.height, 
                    ModContent.DustType<Sparkle>());
            }

            if(Timer >= 360 && NPC.velocity.Y < -2)
            {
                ChoosePhase2Attack();
            }
        }

        private void AI_WhiteWhips()
        {
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
                float numDust = 8;
                for(float d = 0; d < numDust; d++)
                {
                    Vector2 velocity = Main.rand.NextVector2Circular(16, 16);
                    Vector2 spawnPos = NPC.Center;
                    Dust.NewDustPerfect(spawnPos, ModContent.DustType<GlowDust>(), velocity,
                        newColor: Color.White, 
                        Scale: Main.rand.NextFloat(0.5f, 1.5f));
                }

                var magicalIce = AssetRegistry.Sounds.Illuria.MagicalIce;
                magicalIce.PitchVariance = 0.3f;
                SoundEngine.PlaySound(magicalIce, NPC.position);
            }

            NPC.velocity.X *= 0.95f;
            NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, MathF.Sin(Timer * 0.05f) * 2, 0.2f);
        
            Vector2 ground = FindGround();
            float yGroundDist = MathF.Abs(ground.Y - NPC.Center.Y);

            float range = 150;
            if (yGroundDist < range)
            {
                NPC.velocity.Y -= 1;
            }
            else if (MathF.Abs(NPC.velocity.Y) > 3)
            {
                NPC.velocity.Y *= 0.5f;
            }
    

            NPC.rotation += NPC.velocity.X * 0.05f + 0.05f;
            NPC.noGravity = true;


            //Bounce();
             TargetOutlineColor = Color.Yellow;

    
            float totalNumWhips = 36;
            float loops = 4;
            if(Timer % 10 == 0 && Timer < 100)
            {
                if (MultiplayerHelper.IsHost)
                {
                    float radians = (AttackCounter / totalNumWhips) * MathHelper.TwoPi * loops;
                    radians += Timer * 0.05f;
                    radians *= 2;
                    Vector2 velocity = radians.ToRotationVector2();
                    velocity *= 7;
                    velocity = velocity.RotatedByRandom(0.5);
                    Projectile.NewProjectile(SourceFromThis, NPC.Center, velocity, 
                        ModContent.ProjectileType<WhiteWhip>(), WhiteWhipDamage, 1, Main.myPlayer, ai2: NPC.whoAmI);
                    AttackCounter++;
       
                }
            }
            if(Timer >= 200)
            { 
                Timer = 0;
                if (AttackCounter >= totalNumWhips)
                {
                    SwitchState(AIState.BouncingIdle);
                }
            }
        }


        private void AI_BigSlam()
        {
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
                NPC.velocity.Y = -18;
                var donuit = LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Bottom, Vector2.UnitY);

            }

            NPC.noGravity = true;
            NPC.velocity.X *= 0.95f;
            if(NPC.velocity.Y < 25)
                NPC.velocity.Y += 0.5f;

            bool isAbovePlayer = MyTarget.Top.Y > NPC.Bottom.Y;
            NPC.noTileCollide = NPC.velocity.Y < 0 || isAbovePlayer;
            if (Timer % 5 == 0)
            {
                var p2 = LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Bottom, -NPC.velocity);
                p2.Scale *= 0.5f;
            }
            TargetOutlineColor = Color.Yellow;
            if (NPC.collideY)
            {
                Squish();
                ShakeScreenPosition.Shake = 16;
                FXUtil.ShakeCamera(NPC.position, 1024, 129);
                SoundStyle boom = new SoundStyle("Stellamod/Assets/Sounds/RocketExplosion");
                boom.PitchVariance = 0.3f;
                SoundEngine.PlaySound(boom, NPC.position);

                SoundStyle bounceSound = AssetRegistry.Sounds.Bishinine.BigBellGroundhit;
                bounceSound.PitchVariance = 0.3f;
                SoundEngine.PlaySound(bounceSound, NPC.position);
                if (MultiplayerHelper.IsHost)
                {
                    //This is the part where you spawn the cool ahh shockwaves
                    //But we have to make cool ahh shockwaves :(
                    int shockwaveDamage = 80;
                    int knockback = 1;
                    Vector2 velocity = Vector2.UnitX;
                    velocity *= 4;
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Bottom, velocity,
                        ModContent.ProjectileType<SuperWindShockwave>(), shockwaveDamage, knockback, Main.myPlayer);
                    velocity = -velocity;
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Bottom, velocity,
                        ModContent.ProjectileType<SuperWindShockwave>(), shockwaveDamage, knockback, Main.myPlayer);
                }
                SwitchState(AIState.BouncingIdle);
            }
        }
        private Vector2 FindCeiling()
        {
            Vector2 groundPoint = CollisionHelper.RayCast(NPC.Bottom, -Vector2.UnitY, 2000, 3);
            return groundPoint;
        }

        private void FloatAround()
        {

            NPC.velocity.X *= 0.9f;
            if (NPC.collideX)
            {
                NPC.velocity.X *= -1;
            }

            Vector2 ceiling = FindCeiling();
            float yDist = MathF.Abs(ceiling.Y - NPC.Center.Y);


            Vector2 ground = FindGround();
            float yGroundDist = MathF.Abs(ground.Y - NPC.Center.Y);

            float range = 150;
            if (yDist < range)
            {
                NPC.velocity.Y += 1;
            }
            else if (yGroundDist < range)
            {
                NPC.velocity.Y -= 1;
            }
            else
            {
                NPC.velocity.Y *= 0.5f;
            }
            NPC.rotation += NPC.velocity.X * 0.02f + 0.02f;
            NPC.noGravity = true;

        }
        private void AI_DiscoHead()
        {
            Timer++;
            if(Timer == 1)
            {
                NPC.TargetClosest();
            }


            if (Timer % 10 == 0)
            {
                Dust.NewDust(NPC.position, NPC.width, NPC.height,
                    ModContent.DustType<Sparkle>());
            }

            FloatAround();

            TargetOutlineColor = Color.Yellow;
            float totalNumLights = 36;
            if (Timer % 16 == 0)
            {
                if (MultiplayerHelper.IsHost)
                {
                    float radians = Main.rand.NextFloat(0f, 1f) * MathHelper.TwoPi;
                    Vector2 velocity = radians.ToRotationVector2();
                    velocity *= 800;
                    Projectile.NewProjectile(SourceFromThis, NPC.Center, velocity,
                        ModContent.ProjectileType<DiscoLight>(), WhiteWhipDamage, 1, Main.myPlayer, ai1: Main.rand.Next(0, 2), ai2: NPC.whoAmI);
                    AttackCounter++;
                    if (AttackCounter >= totalNumLights)
                    {
                        SwitchState(AIState.BouncingIdle);
                    }
                }
            }
            float scatterTime = 159;
            float completionRatio = Timer % 150 / scatterTime;
            _draw.scale = Vector2.Lerp(Vector2.One * 1, Vector2.One * 1.2f, completionRatio);
            if (Timer % 150 == 0)
            {
                var part = LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Center, Vector2.Zero, Color.White);
                part.Scale *= 3;
                part.shrink = true;
                part.noStretch = true;
                if (MultiplayerHelper.IsHost)
                {
                    Vector2 offset = Main.rand.NextVector2Circular(16, 16);
                    Vector2 spawnPos = NPC.Center + offset;
                    Vector2 velocity = -Vector2.UnitY * 3.5f;

                    Projectile.NewProjectile(SourceFromThis, spawnPos, velocity, 
                        ModContent.ProjectileType<HomingWhiteMoth>(), HomingWhiteMothDamage, 1, Main.myPlayer);
                }
            }
        }
        public void ChargeParticles(Vector2 center, in float timer)
        {
            if (timer % 4 == 0)
            {
                Vector2 pos = center + Main.rand.NextVector2CircularEdge(252, 252);
                Vector2 vel = (center - pos);
                vel *= 0.05f;
                var fx = FXUtil.GlowStretch(pos, vel);
                fx.VectorScale *= 0.5f;
            }

            if (timer % 4 == 0)
            {
                Vector2 pos = center + Main.rand.NextVector2CircularEdge(252, 252);
                Vector2 vel = (center - pos);
                vel *= 0.15f;
                var dp = DustParticle.Spawn(pos, vel);
                dp.dampening = 0.15f;
                dp.gravity = 0;
                dp.noTileCollide = true;
                dp.Scale *= 0.35f;
                dp.outerColor = Color.Violet;
            }
        }
        public void ChargeParticlesBig(Vector2 center, in float timer)
        {
            if (timer % 4 == 0)
            {
                Vector2 pos = center + Main.rand.NextVector2CircularEdge(768, 768);
                Vector2 vel = (center - pos);
                vel *= 0.09f;
                var fx = FXUtil.GlowStretch(pos, vel);
                fx.VectorScale *= 0.5f;
            }
            if (timer % 4 == 0)
            {
                Vector2 pos = center + Main.rand.NextVector2CircularEdge(768, 768);
                Vector2 vel = (center - pos);
                vel *= 0.09f;
                var fx = FXUtil.GlowStretch(pos, vel);
                //   fx.VectorScale *= 0.5f;
            }
            if (timer % 4 == 0)
            {
                Vector2 pos = center + Main.rand.NextVector2CircularEdge(768, 768);
                Vector2 vel = (center - pos);
                vel *= 0.09f;
                var fx = FXUtil.GlowStretch(pos, vel);
                //   fx.VectorScale *= 0.5f;
            }

            if (timer % 4 == 0)
            {
                Vector2 pos = center + Main.rand.NextVector2CircularEdge(768, 768);
                Vector2 vel = (center - pos);
                vel *= 0.09f;
                var dp = DustParticle.Spawn(pos, vel);
                dp.dampening = 0.1f;
                dp.noTileCollide = true;
                dp.Scale *= 0.35f;
                dp.outerColor = Color.Violet;
                dp.gravity = 0;
            }
        }


        private void AI_LaserBolt()
        {
            Timer++;
            if (Timer == 1)
            {
                NPC.TargetClosest();
            }

            TargetOutlineColor = Color.Yellow;
            Hover();

            _chargeScale = Vector2.Lerp(Vector2.One * 2, Vector2.Zero, Timer / 60f);
            _chargeAlpha = MathHelper.Lerp(0f, 1f, EasingFunction.QuadraticBump(Timer / 60f));

            if(Timer < 60)
            {
                ChargeParticles(NPC.Center, Timer);
            }

            if(Timer == 60)
            {
                _shootTimer = 25;
            }
            if (Timer == 60 && MultiplayerHelper.IsHost)
            {
                Projectile.NewProjectile(SourceFromThis, NPC.Center, Vector2.UnitX * 8,
                    ModContent.ProjectileType<IllurianSnipe>(), IllurianSnipeDamage, 1, Main.myPlayer, ai2: NPC.whoAmI);
            }

            if (Timer >= 120)
            {
                SwitchState(AIState.Idle);
            }
        }
        private void AI_LaserBoltEnrage()
        {
            Timer++;
            if (Timer == 1)
            {
                var part = LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Center, Vector2.Zero, Color.White);
                part.Scale *= 4;
                part.shrink = true;
                part.noStretch = true;
                NPC.TargetClosest();
            }

            TargetOutlineColor = Color.Yellow;
            Hover();
            Hover();
            ShakeScreenPosition.Shake = 2;
            _shakeOffset = Main.rand.NextVector2Circular(3, 3);
            if(Timer % 20 == 0)
            {
                _shootTimer = 25;
            }
            if (Timer % 20 == 0 && MultiplayerHelper.IsHost)
            {
                Projectile.NewProjectile(SourceFromThis, NPC.Center, Vector2.UnitX * 8,
                    ModContent.ProjectileType<IllurianSnipe>(), IllurianSnipeDamage, 1, Main.myPlayer, ai2: NPC.whoAmI);
            }

            NPC.AddBuff(BuffID.Frostburn, 2);
            if (Timer >= 120)
            {
                SwitchState(AIState.Idle);
            }
        }

        private void AI_SpawnIdle()
        {

        }

        private void AI_Spawn()
        {
            Timer++;
            if (Timer == 1)
            {
                NPC.TargetClosest();
            }

            ShakeScreenPosition.Shake = 4;
            if (Timer % 7 == 0)
            {
                LegacyParticle.NewParticle<ShockParticle>(NPC.Center, Vector2.Zero, Color.White);
            }

            Hover();
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            CameraTargetSystem.AddTarget(NPC.Center);
            if (Timer >= 100)
            {
                SwitchState(AIState.Idle);
            }
        }

        private void Squish()
        {
            _squishTimer = 0;
            _squishScale = new Vector2(1.2f, 0.9f);
            _startSquish = new Vector2(1.2f, 0.9f);
        }

        private void Hover()
        {
            _hoverTimer++;
            Vector2 startPosition = _draw.towerDrawCenter;
            startPosition.Y += MathF.Sin(_hoverTimer * 0.025f) * 32;
            startPosition.Y -= 180;
            Vector2 h = startPosition - NPC.Center;
            NPC.velocity = h;
        }

        private void AI_Idle()
        {
            _contactDamage = false;
              Timer++;
            if (Timer == 1)
            {
                NPC.TargetClosest();
            }
            if (!_showNamePlate)
            {
                ShowNamePlate();
                _showNamePlate = true;
            }
            //Check for all hearts dying to do the phase transition
            if (MultiplayerHelper.IsHost && !_inPhase2 && AllHeartsDead)
            {
                SwitchState(AIState.PhaseTransition);
                _inPhase2 = true;
            }
            AttackCounter = 0;
            _draw.afterImageAlpha = MathHelper.Lerp(_draw.afterImageAlpha, 1f, 0.1f);
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            Hover();

            NPC.rotation = 0;
            TargetOutlineColor = Color.Transparent;
            if (Timer >= 120)
            {
                if (!_inPhase2)
                {
                    ChoosePhase1Attack();
                }
            }
        }

        private void ChoosePhase1Attack()
        {
            AIState nextState = P1PatternManager.NextPattern();
            SwitchState(nextState);
        }

        private bool IsAllowed(AIState state)
        {
            if (state == AIState.Roll_Fall)
                return NPC.life < NPC.lifeMax * 0.5f;
            if (state == AIState.MegaSlam)
                return NPC.life < NPC.lifeMax * 0.75f;
            return true;
        }
        private void ChoosePhase2Attack()
        {
            if (!MultiplayerHelper.IsHost)
                return;
            AIState nextState = P2PatternManager.NextPattern();
            if (!IsAllowed(nextState))
            {
                ChoosePhase2Attack();
                return;
            }
            SwitchState(nextState);
        }

        private void AI_Despawn()
        {
            Timer++;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.velocity.X *= 0.5f;
            NPC.velocity.Y += 0.5f;
            if (Timer >= 100)
            {
                NPC.active = false;
            }
        }

        private void AI_Death()
        {
            Timer++;
            if(Timer == 1)
            {
                _startDeath = NPC.Center;
            }

            if (Timer % 16 == 0)
            {
                if (MultiplayerHelper.IsHost)
                {
                    float radians = Main.rand.NextFloat(0f, 1f) * MathHelper.TwoPi;
                    Vector2 velocity = radians.ToRotationVector2();
                    velocity *= 800;
                    Projectile.NewProjectile(SourceFromThis, NPC.Center, velocity,
                        ModContent.ProjectileType<DiscoLight>(), WhiteWhipDamage, 1, Main.myPlayer, ai1: Main.rand.Next(0, 2), ai2: NPC.whoAmI);
                }
            }

            if (Timer % 10 == 0)
            {
                Vector2 spawnPos = NPC.Center + Main.rand.NextVector2CircularEdge(200, 200);
                Vector2 spawnVelocity = (NPC.Center - spawnPos).SafeNormalize(Vector2.Zero);
                spawnVelocity *= 24;
                var stretch = FXUtil.GlowStretch(spawnPos, spawnVelocity);
                stretch.Scale *= Main.rand.NextFloat(0.5f, 1f);
                stretch.VectorScale.X *= Main.rand.NextFloat(0.5f, 1f);
            }

            CameraTargetSystem.AddTarget(NPC.Center);
            ShakeScreenPosition.Shake = 4;
            NPC.noTileCollide = true;
            NPC.noGravity = true;

            float deathTime = 400;
            float completionRatio = Timer / deathTime;
            float ease = EasingFunction.Anticipation2(completionRatio);
            Vector2 endDeath = _startDeath + new Vector2(0, -252);
            Vector2 inBetwen = Vector2.Lerp(_startDeath, endDeath, ease);
            Vector2 v = (inBetwen - NPC.Center);
            NPC.velocity = Vector2.Lerp(NPC.velocity, v, 0.1f);

            if (Timer >= deathTime)
            {
                FXUtil.ShakeCamera(NPC.position, 1024, 32);
                ShakeScreenPosition.Shake = 20;
                var boom = FXUtil.GlowCircleBoom(NPC.Center, Color.White, Color.Cyan, Color.Purple);
                boom.Scale *= 2f;

                boom = FXUtil.GlowCircleBoom(NPC.Center, Color.White, Color.Cyan, Color.Purple);
                boom.Scale *= 1.2f;
                float numDust = 16;
                for(float n = 0; n < numDust; n++)
                {
                    Vector2 vel = Main.rand.NextVector2Circular(64, 64);
                    Dust.NewDustPerfect(NPC.Center, ModContent.DustType<GlowDust>(), vel, newColor: Color.LightCyan, Scale: Main.rand.NextFloat(0.5f, 1f));
                }
                for (float f = 0; f < 42; f++)
                {
                    Vector2 velocity = Main.rand.NextVector2Circular(128, 128);
                    FXUtil.GlowStretch(NPC.Center, velocity);
                }
                for (float i = 0; i < 8; i++)
                {
                    float progress = i / 4f;
                    float rot = progress * MathHelper.ToRadians(360);
                    rot += Main.rand.NextFloat(-0.5f, 0.5f);
                    Vector2 offset = rot.ToRotationVector2() * 24;
                    var particle = FXUtil.GlowCircleDetailedBoom1(NPC.Center,
                        innerColor: Color.White,
                        glowColor: Color.LightCyan,
                        outerGlowColor: Color.Blue,
                        baseSize: Main.rand.NextFloat(0.1f, 0.2f),
                        duration: Main.rand.NextFloat(15, 25));
                    particle.Rotation = rot + MathHelper.ToRadians(45);
                    particle.Scale *= 4;
                }

                for (float f = 0; f < 16; f++)
                {
                    Vector2 pVelocity = Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi);
                    pVelocity *= Main.rand.NextFloat(0.5f, 8f);
                    var spark = LegacyParticle.NewParticle<EmberParticle>(NPC.Center + Main.rand.NextVector2Circular(64, 64), pVelocity);
                }
        
                var donut = LegacyParticle.NewParticle<GlowDonutParticle>(NPC.Center, Vector2.Zero, newColor: Color.Cyan);
                donut.shrink = true;
                NPC.Kill();
            }
        }

        public override void OnKill()
        {
            base.OnKill();
            DownedBossTracker.ClearFlag(DownedBossFlag.CrumblingTowerOfIlluria);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            base.HitEffect(hit);
            if (NPC.life <= 0 && State != AIState.Death)
            {
                NPC.life = 1;
                SwitchState(AIState.Death);
            }


            if (NPC.life <= 0)
            {
                NPC.life = 1;
            }
        }

        #region Draw Code
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            DrawAfterImages(spriteBatch, screenPos + _shakeOffset, drawColor);
            DrawBase(spriteBatch, screenPos + _shakeOffset, drawColor);
            DrawSprite(spriteBatch, NPC.Center - screenPos + _shakeOffset, drawColor);
            DrawGlow(spriteBatch, screenPos + _shakeOffset, drawColor);
            _shakeOffset = Vector2.Zero;
            return false;
        }

        private Vector2 ShootScale => Vector2.Lerp(Vector2.One, Vector2.One * 1.35f, _shootTimer / 60f);

        private void DrawAfterImages(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            int trailLength = NPC.oldPos.Length;
            for (int i = 0; i < trailLength; i++)
            {
                float f = i;
                float numAfterImages = trailLength;
                float completionRatio = f / numAfterImages;
                Color afterImageColor = Color.Lerp(Color.White, Color.Transparent, completionRatio);
                afterImageColor *= 0.2f;
                afterImageColor *= _draw.afterImageAlpha;
                Vector2 drawPosition = NPC.oldPos[i] + NPC.Size / 2f;
                DrawSprite(spriteBatch, drawPosition - screenPos, afterImageColor);
            }
        }

        private void DrawBase(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D towerTexture = ModContent.Request<Texture2D>(Texture + "_Tower").Value;
            Rectangle? frame = null;
            Vector2 drawOrigin = towerTexture.Size() / 2f;
            Vector2 drawCenter = _draw.towerDrawCenter - screenPos;
            spriteBatch.Draw(towerTexture, drawCenter, frame, drawColor, 0, drawOrigin, 1, SpriteEffects.None, 0);
        }

        private void DrawOnlySprite(SpriteBatch spriteBatch, Vector2 drawPosition, Color drawColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Rectangle frame = NPC.frame;
            Vector2 drawOrigin = frame.Size() / 2f;
            spriteBatch.Draw(texture, drawPosition, frame, drawColor, NPC.rotation, drawOrigin, _draw.scale * _squishScale * ShootScale, SpriteEffects.None, 0);

        }
        private void DrawSprite(SpriteBatch spriteBatch, Vector2 drawPosition, Color drawColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Rectangle frame = NPC.frame;
            Vector2 drawOrigin = frame.Size() / 2f;
            spriteBatch.Draw(texture, drawPosition, frame, drawColor, NPC.rotation, drawOrigin, _draw.scale * _squishScale * ShootScale, SpriteEffects.None, 0);

            float hsootAlhpa = EasingFunction.InOutSine(_shootTimer / 25f);
            Color flashColor = DrawUtilities.InterpolateColorArray(ExtraMath.Osc(0f, 1f, speed: 16), Color.Blue, Color.SkyBlue, Color.Purple, Color.White);
            if (hsootAlhpa > 0)
            {
                SpritebatchParams @params = SpritebatchParams.InWorldAndZoomed() with { effect = SpriteWhiteShader.Instance };
                using(SpritebatchStarter.Begin(spriteBatch, @params))
                {
                    spriteBatch.Draw(texture, drawPosition, frame, flashColor * hsootAlhpa * 0.3f, NPC.rotation, drawOrigin, _draw.scale * _squishScale * ShootScale, SpriteEffects.None, 0);
                }
            }

            if (_chargeAlpha <= 0)
                return;
            SpritebatchDrawer circle = SpritebatchDrawer.FromTextureGetLightingColor(AssetManager.GlowMask.WhiteCircle, NPC.Center);
            circle.color = Color.Lerp(Color.Blue, Color.Yellow, ExtraMath.Osc(0f, 1f, speed: 16)) * 0.1f;
            circle.color *= _chargeAlpha;
            circle.color.A = 0;
            circle.scale = _chargeScale;
            spriteBatch.Draw(circle);
   
        }

        private void DrawGlow(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            float numAfterImages = 8;
            for (float n = 0; n < numAfterImages; n++)
            {
                float completionRatio = n / numAfterImages;
                float rot = MathHelper.TwoPi * completionRatio;
                Vector2 offset = rot.ToRotationVector2();
                offset *= ExtraMath.Osc(16, 24, speed: 2);
                Color glowColor = Color.White;
                glowColor.A = 0;
                glowColor *= 0.2f;
                glowColor *= ExtraMath.Osc(0.2f, 0.5f, speed: 1);
                DrawSprite(spriteBatch, NPC.Center - screenPos + offset, glowColor);
            }
        }

        public void DrawOutlines(SpriteBatch spriteBatch, Vector2 screenPos, Color lightColor)
        {
            float outlineOffset = 2;
            Vector2 v = Vector2.UnitX * outlineOffset;
            Vector2 h = Vector2.UnitY * outlineOffset;
            DrawOnlySprite(spriteBatch, NPC.Center - screenPos + v, _draw.outlineColor);
            DrawOnlySprite(spriteBatch, NPC.Center - screenPos - v, _draw.outlineColor);
            DrawOnlySprite(spriteBatch, NPC.Center - screenPos + h, _draw.outlineColor);
            DrawOnlySprite(spriteBatch, NPC.Center - screenPos - h, _draw.outlineColor);
        }
        #endregion
    }
}
