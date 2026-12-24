using Stellamod.Assets;
using Stellamod.Content.Areas.PunkerTown.TilesPT;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Shaders;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.Bases
{
    public class GrapplePlayer : ModPlayer
    {
        public Vector2? ropePosition;
        public bool slowFall;
        public bool jump;
        public override void PreUpdateMovement()
        {
            base.PreUpdateMovement();
            if (ropePosition.HasValue)
            {
                Vector2 positionToRopeTo = ropePosition.Value;
                Vector2 targetVelocity = positionToRopeTo - Player.Center;
                Player.velocity = targetVelocity;
                Player.noFallDmg = true;
       
                ropePosition = null;
            }
         
            if (jump)
            {
                if(Player.velocity.Y > -6)
                    Player.velocity.Y = -6;
                jump = false;
            }
            if (slowFall)
            {
                Player.velocity.Y *= 0.95f;
                slowFall = false;
            }
        }
    }

    public class GrappleGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => true;
        public float grappleLineTileDistance;
        public bool isGrapple;

        public override bool AltFunctionUse(Item item, Player player)
        {
            if (isGrapple)
            {
                return true;
            }
            return base.AltFunctionUse(item, player);
        }
        public override bool CanShoot(Item item, Player player)
        {
            return base.CanShoot(item, player);
        }
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (isGrapple && player.ownedProjectileCounts[item.shoot] == 0)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai2: grappleLineTileDistance * 16 * 2);
                return false;
            }

            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }
    }

    public interface IGrapplable
    {
        Rectangle GetHookRectangle(int tileX, int tileY);
    }

    public class GrappleLineHookSystem : ModSystem
    {
        private static List<Rectangle> _hookPoints;
        public override void OnModLoad()
        {
            base.OnModLoad();
            _hookPoints = new List<Rectangle>();
        }
        public override void Unload()
        {
            base.Unload();
            _hookPoints = null;
        }

        public static bool IsCollidingWithHookTile(Vector2 hookPoint)
        {
            _hookPoints.Clear();
            Vector2 centerSearchPoint = hookPoint;
            Vector2 topLeftWorld = centerSearchPoint - new Vector2(128);
            Vector2 bottomRightWorld = centerSearchPoint + new Vector2(128);

            Point topLeftTile = topLeftWorld.ToTileCoordinates();
            Point bottomRightTile = bottomRightWorld.ToTileCoordinates();
            for (int x = topLeftTile.X; x < bottomRightTile.X; x++)
            {
                for (int y = topLeftTile.Y; y < bottomRightTile.Y; y++)
                {
                    Point tilePoint = new Point(x, y);
                    Tile tile = Main.tile[tilePoint];
                    if (!tile.HasTile)
                        continue;
                    if (tile.TileType == ModContent.TileType<AcaciaTreeTop>())
                    {
                        Rectangle acaciaTreeHookRectangle = new Rectangle(0, 0, 170, 54);
                        Vector2 worldCoordinates = tilePoint.ToWorldCoordinates();
                        acaciaTreeHookRectangle.X = (int)(worldCoordinates.X - acaciaTreeHookRectangle.Width / 2);
                        acaciaTreeHookRectangle.Y = (int)(worldCoordinates.Y - acaciaTreeHookRectangle.Height / 2);
                        acaciaTreeHookRectangle.Y -= 64;
                        _hookPoints.Add(acaciaTreeHookRectangle);
                    }
                    else if (tile.TileType == ModContent.TileType<MangroveTreeTop>())
                    {
                        Rectangle mangroveTreeHookRectangle = new Rectangle(0, 0, 584, 92);
                        Vector2 worldCoordinates = tilePoint.ToWorldCoordinates();
                        mangroveTreeHookRectangle.X = (int)(worldCoordinates.X - mangroveTreeHookRectangle.Width / 2);
                        mangroveTreeHookRectangle.Y = (int)(worldCoordinates.Y - mangroveTreeHookRectangle.Height / 2);
                        mangroveTreeHookRectangle.Y -= 64;
                        _hookPoints.Add(mangroveTreeHookRectangle);
                    }
                }
            }
            for (int i = 0; i < _hookPoints.Count; i++)
            {
                Rectangle hookRectangle = _hookPoints[i];
                if (hookRectangle.Contains(hookPoint.ToPoint()))
                    return true;
            }
            return false;
        }

    }

    public abstract class GrappleLine : ModProjectile
    {
        bool _canReelIn;
        float _segmentLength;
        float _reelTimer;
        float _maxLineLength;
        float _maxSegmentLength;
        private enum AIState
        {
            Shoot,
            Hook,
            Retract
        }

        private float _traveledDistance;

        private Vector2[] _grappleLinePoints;
        private Vector2[] GrappleLinePoints
        {
            get
            {
                if (_grappleLinePoints == null || _grappleLinePoints.Length != VerletChain.points.Length)
                {
                    _grappleLinePoints = new Vector2[VerletChain.points.Length];
                }

                VerletChain.FillArr(_grappleLinePoints);
                return _grappleLinePoints;
            }
        }
        float ReelTime => 30;
        private Vector2 TargetHookPoint;
        private Vector2 ResizeShrinkPosition;
        float _initialLength;
        private VerletChain VerletChain;
        private ref float Timer => ref Projectile.ai[0];
        private AIState State
        {
            get => (AIState)Projectile.ai[1];
            set => Projectile.ai[1] = (float)value;
        }

        private ref float Distance => ref Projectile.ai[2];
        private Player Owner => Main.player[Projectile.owner];
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(ResizeShrinkPosition);
            writer.WriteVector2(TargetHookPoint);
            writer.Write(_reelTimer);
            writer.Write(_segmentLength);
            writer.Write(_maxLineLength);
            writer.Write(_maxSegmentLength);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            ResizeShrinkPosition = reader.ReadVector2();
            TargetHookPoint = reader.ReadVector2();
            _reelTimer = reader.ReadSingle();
            _segmentLength = reader.ReadSingle();
            _maxLineLength = reader.ReadSingle();
            _maxSegmentLength = reader.ReadSingle();
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = false;
        }

        public override void AI()
        {
            base.AI();
            if (!Owner.controlUseItem)
            {
                _canReelIn = true;
            }

            switch (State)
            {
                case AIState.Shoot:
                    AI_Shoot();
                    break;
                case AIState.Hook:
                    AI_Hook();
                    break;
                case AIState.Retract:
                    AI_Retract();
                    break;
            }
            Projectile.timeLeft = 2;
            VerletChain?.gravity = 0.4f;
            VerletChain?.pointRadius = 2;
            VerletChain?.subdivisionCount = 64;
            VerletChain?.Update();
        }
        void CreateHookEffect()
        {
            var pos = Projectile.Center;


            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Moonly, new Vector2(4, 12));
            ParticleUtils.CreateSwirlingDustCircle(fac);


            for (float i = 0; i < 2; i++)
            {
                float progress = i / 2f;
                float rot = progress * MathHelper.ToRadians(360);
                rot += Main.rand.NextFloat(-0.5f, 0.5f);
                Vector2 offset = rot.ToRotationVector2() * 24;
                var particle = FXUtil.GlowCircleLongBoom(pos,
                    innerColor: Color.White,
                    glowColor: Color.LightGray,
                    outerGlowColor: Color.Black,
                    baseSize: Main.rand.NextFloat(0.05f, 0.1f),
                    duration: Main.rand.NextFloat(5, 10));
                particle.Rotation = rot + MathHelper.ToRadians(45);
                particle.VectorScale.X *= 2f;
            }

            FXUtil.ShakeCamera(pos, 1024, 4);
            FXUtil.GlowCircleBoom(pos,
                innerColor: Color.White,
                glowColor: Color.Black,
                outerGlowColor: Color.Black, duration: 12, baseSize: 0.24f);
            var hitSound = AssetReferences.Assets.Sounds.AssassinsKnifeHit2.Asset with { PitchVariance = 0.7F };
            SoundEngine.PlaySound(hitSound, Projectile.position);
        }
        private void SwitchState(AIState state)
        {
            if (this.OwnedByLocalClient())
            {
                Timer = 0;
                State = state;
                Projectile.netUpdate = true;
            }
        }


        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            switch (State)
            {
                case AIState.Shoot:

                    SwitchState(AIState.Hook);
                    break;
            }


            return false;
        }

        private void AI_Shoot()
        {
            Timer++;
            if (Timer == 1)
            {
                if (this.OwnedByLocalClient())
                {
                    TargetHookPoint = Main.MouseWorld;
                    Projectile.netUpdate = true;
                }

                SoundStyle hookSound = AssetRegistry.Sounds.Gun.GrappleShoot;
                hookSound.PitchVariance = 0.3f;
                SoundEngine.PlaySound(hookSound, Projectile.Center);
            }

            if (Timer >= 2)
            {
                float distance = Vector2.Distance(Projectile.position, Projectile.oldPosition);
                _traveledDistance += distance;
                if (_traveledDistance >= Distance)
                {
                    SwitchState(AIState.Retract);
                }
            }

            if (GrappleLineHookSystem.IsCollidingWithHookTile(Projectile.Center) &&
                Vector2.Distance(Projectile.Center, TargetHookPoint) < 256)
                SwitchState(AIState.Hook);

            GrapplePlayer grapplePlayer = Owner.GetModPlayer<GrapplePlayer>();
            grapplePlayer.slowFall = true;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.extraUpdates = 2;
        }

        public override bool ShouldUpdatePosition()
        {
            if (State == AIState.Hook)
                return false;
            return base.ShouldUpdatePosition();
        }

        private void AI_Retract()
        {
            Timer++;
            Projectile.extraUpdates = 1;
            Vector2 directionToPlayer = (Owner.Center - Projectile.Center).SafeNormalize(Vector2.Zero);
            Vector2 velocityToPlayer = directionToPlayer * Projectile.velocity.Length();
            Projectile.velocity = velocityToPlayer;
            Projectile.rotation = -Projectile.velocity.ToRotation();
            float distance = Vector2.Distance(Owner.Center, Projectile.Center);
            if (distance <= 32 || Timer >= 60)
            {
                Projectile.Kill();
            }
        }
        private void AI_Hook()
        {
            Projectile.extraUpdates = 0;
            Timer++;
            if (Timer == 1)
            {
                float segmentLength = 8;
                var pos = Owner.Center;
              //  pos = pos.MoveTowards(Projectile.Center, 64);
                VerletChain = new VerletChain(pos, Projectile.Center, segmentLength);
              
                _initialLength = Vector2.Distance(pos, Projectile.Center);
                _maxLineLength = Distance;
                _maxSegmentLength = _maxLineLength / (float)VerletChain.points.Length;

                SoundStyle hookSound = AssetRegistry.Sounds.Gun.GrappleCharge;
                hookSound.PitchVariance = 0.3f;
                SoundEngine.PlaySound(hookSound, Projectile.Center);

                CreateHookEffect();

                _segmentLength = segmentLength;
            }
            if (VerletChain == null)
                return;


            if (VerletChain.points.Length <= 1)
            {
                Projectile.Kill();
                return;
            }


            //Shrink if you hold the use down
            if (this.OwnedByLocalClient() && Owner.HeldItem.shoot == Type)
            {
                if ((Main.mouseRight || Owner.controlDown) && _canReelIn)
                {
                    _reelTimer++;
                    ref var segmentLength = ref VerletChain.segmentLength;
                    segmentLength = MathHelper.Lerp(segmentLength, _maxSegmentLength, MathHelper.Lerp(0f, 0.01f, EasingFunction.InSine(_reelTimer / ReelTime)));
                    _segmentLength = segmentLength;
                    Projectile.netUpdate = true;
                }
                else if ((Owner.controlUseItem || Owner.controlUp) && _canReelIn)
                {
                    _reelTimer++;
                    ref var segmentLength = ref VerletChain.segmentLength;
                    segmentLength = MathHelper.Lerp(segmentLength, 1f, MathHelper.Lerp(0f, 0.03f, EasingFunction.InSine(_reelTimer / ReelTime)));
                    _segmentLength = segmentLength;
                    Projectile.netUpdate = true;
                }
                else
                {
                    _reelTimer--;
                }
                _reelTimer = MathHelper.Clamp(_reelTimer, 0f, ReelTime);
            }
            else
            {
                VerletChain.points[0].pinned = false;
            }

            VerletChain.segmentLength = _segmentLength;
            ref VerletPoint point = ref VerletChain.points[VerletChain.points.Length - 1];
            point.position = Projectile.Center;
            if (Owner.controlLeft || Owner.controlRight)
                VerletChain.externalForces = Owner.direction * Vector2.UnitX * 0.1f;
            else
                VerletChain.externalForces = Vector2.Zero;
            point.pinned = true;

            Vector2 ropePosition = VerletChain.points[0].position;
            GrapplePlayer grapplePlayer = Owner.GetModPlayer<GrapplePlayer>();
            grapplePlayer.ropePosition = ropePosition;
            Projectile.rotation = (Projectile.Center - Owner.Center).ToRotation();
            Owner.itemRotation = Projectile.rotation;
            if (Owner.direction == -1)
            {
                Owner.itemRotation -= MathHelper.Pi;
            }

            if (Owner.controlJump)
            {
                grapplePlayer.jump = true;
                Projectile.Kill();
            }
        }

        private Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.White, Color.LightGray, completionRatio);
        }

        private float WidthFunction(float completionRatio)
        {
            return 4;
        }

        public void DrawPixelated(GraphicsDevice graphicsDevice)
        {
            switch (State)
            {
                case AIState.Shoot:
                    DrawHookingTrail();
                    break;
                case AIState.Hook:
                    DrawGrappleLinePoints();
                    break;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawHook(ref lightColor);
            PixelationManager.QueuePrimitivesDrawAction(DrawPixelated);
            return false;
        }
        private void DrawHook(ref Color lightColor)
        {
            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawOrigin = texture.Size() / 2f;
            Vector2 drawCenter = Projectile.Center - Main.screenPosition;
            spriteBatch.Draw(texture, drawCenter, null, lightColor, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
        }
        private void DrawHookingTrail()
        {

            var shader = BasicLaserAlphaShader.Instance;
            shader.LaserTexture = TrailRegistry.GlowTrailNoBlack;
            shader.BlendState = BlendState.AlphaBlend;
            shader.SamplerState = SamplerState.PointWrap;

            float segmentLength = 16;
            float numPoints = Vector2.Distance(Owner.Center, Projectile.Center) / segmentLength;
            numPoints += 1;

            List<Vector2> hookTrail = new List<Vector2>();
            for (float n = 0; n < numPoints; n++)
            {
                float completionRatio = n / (numPoints - 1);
                Vector2 position = Vector2.Lerp(Owner.Center, Projectile.Center, completionRatio);
                hookTrail.Add(position);
            }
  
            //This just applis the shader changes
            TrailDrawer.Draw(Main.spriteBatch, hookTrail.ToArray(), ColorFunction, WidthFunction, shader);
        }

        private void DrawGrappleLinePoints()
        {
            if (VerletChain == null)
                return;
            if (GrappleLinePoints.Length <= 2)
                return;

            var shader = BasicLaserAlphaShader.Instance;
            shader.LaserTexture = TrailRegistry.LightningTrail2;
            shader.BlendState = BlendState.AlphaBlend;
            shader.SamplerState = SamplerState.PointWrap;

            //This just applis the shader changes
            TrailDrawer.Draw(Main.spriteBatch, GrappleLinePoints, ColorFunction, WidthFunction, shader);
        }
    }
}
