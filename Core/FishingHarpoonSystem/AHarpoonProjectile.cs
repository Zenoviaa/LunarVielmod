using ReLogic.Utilities;
using Stellamod.Core.InverseKinematics;
using Stellamod.Core.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Shaders;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Stellamod.Core.FishingHarpoonSystem;
public abstract class AHarpoonProjectile : ModProjectile
{
    enum AIState
    {
        Charge,
        Throw,
        Fail,
        Hook,
        ReelBack
    }

    bool _canClickAgain;
    float _shakeTimer;
    Vector2 _shakeOffset;
    Vector2 _reelbackOffset;
    bool _isWet;
    bool _hasFailed;
    float _shineTimer;
    float _chargeLevels;
    float _chargeTimer;
    float _startRot;
    float _endRot;
    float _traveledDistance;
    float _maxThrowDistance;
    Vector2 _hookedNpcOffset;
    Player Owner => Main.player[Projectile.owner];
    ref float Timer => ref Projectile.ai[0];
    int HookedNpc
    {
        get
        {
            return (int)Projectile.ai[1];
        }
        set
        {
            Projectile.ai[1] = value;
        }
    }
    AIState State
    {
        get => (AIState)Projectile.ai[2];
        set => Projectile.ai[2] = (float)value;
    }
    Vector2 TipPoint
    {
        get => Projectile.Center + Projectile.rotation.ToRotationVector2() * 46;
    }
    float ChargeTimePerLevel => 60;
    float WiggleRange => 0.45F;
    float HookTime => 60;
    float MaxCharge => 3;
    float FailTime => 39;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(16);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.friendly = true;
        Projectile.timeLeft = 1800;
        Projectile.width = Projectile.height = 16;
        Projectile.light = 0.3f;
        Projectile.ignoreWater = true;
        Projectile.LocalHitOnce = true;
        Projectile.hide = true;
    }
    public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
    {
        base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        behindNPCs.Add(index);

    }
    public override void OnSpawn(IEntitySource source)
    {
        base.OnSpawn(source);
        HookedNpc = -1;
        _maxThrowDistance = Projectile.velocity.Length();
        Projectile.velocity = Vector2.Zero;
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_hookedNpcOffset);
        writer.Write(_maxThrowDistance);
        writer.Write(_chargeLevels);
        writer.Write(_hasFailed);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _hookedNpcOffset = reader.ReadVector2();
        _maxThrowDistance = reader.ReadSingle();
        _chargeLevels = reader.ReadSingle();
        _hasFailed = reader.ReadBoolean();
    }

    bool IsWet()
    {
        var pos = Projectile.Center.ToTileCoordinates();
        var tile = Main.tile[pos];
        if (tile.LiquidAmount > 0)
            return true;
        return false;
    }
    private void ProduceWaterRipples()
    {
        WaterShaderData shaderData = (WaterShaderData)Filters.Scene["WaterDistortion"].GetShader();
        // A universal time-based sinusoid which updates extremely rapidly. GlobalTime is 0 to 3600, measured in seconds.
        float waveSine = 0.1f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 20f);
        Vector2 rippleSize = new Vector2(32, 32);
        Vector2 ripplePos = Projectile.Center;

        // WaveData is encoded as a Color.
        Color waveData = new Color(2.5f, waveSine * 0.3f, 0, 1f) * Math.Abs(waveSine);
        shaderData.QueueRipple(ripplePos, waveData, rippleSize, RippleShape.Square, rotation: 0);

    }

    public override void AI()
    {
        base.AI();

        if(_shineTimer > 0)
        {
            _shineTimer--;
        }
        if(Main.netMode != NetmodeID.Server)
        {
            if (IsWet())
            {
                ProduceWaterRipples();
       
            }

            if(IsWet() && !_isWet)
            {
                var emerge = AssetReferences.Assets.Sounds.RefreshNAmbience.Watersubmerge.Asset with { PitchVariance = 0.4f };
                SoundEngine.PlaySound(emerge, Projectile.position);
                _isWet = true;
            }

            if(_isWet && !IsWet())
            {
                var emerge = AssetReferences.Assets.Sounds.RefreshNAmbience.WaterEmerge.Asset with { PitchVariance = 0.4f };
                SoundEngine.PlaySound(emerge, Projectile.position);
                _isWet = false;
            }
        }

        if (Owner.wet)
        {
            Projectile.Kill();
        }
        Owner.GetModPlayer<HarpooningPlayer>().harpooningTimer = 3;
        Owner.GetModPlayer<HarpooningPlayer>().isUsingHarpoon = true;
        HandleHookedNPC();
        switch (State)
        {
            case AIState.Charge:
                AI_Charge();
                break;
            case AIState.Throw:
                AI_Throw();
                break;
            case AIState.Fail:
                AI_Fail();
                break;
            case AIState.Hook:
                AI_Hook();
                break;
            case AIState.ReelBack:
                AI_ReelBack();
                break;
        }
        HandleHand();
    }

    public override void PostAI()
    {
        base.PostAI();

    }

    void SwitchState(AIState state)
    {
        if (this.OwnedByLocalClient())
        {
            Timer = 0;
            State = state;
            Projectile.netUpdate = true;
        }
    }

    public override bool ShouldUpdatePosition()
    {
        if (State == AIState.Charge)
            return false;
        return base.ShouldUpdatePosition();
    }

    void HandleHand()
    {
        var degrees = State == AIState.Charge ? 135 : 90;
        var rot = (Projectile.Center - Owner.Center).ToRotation();
        Owner.itemTime = 32;
        Owner.itemAnimation = 32;
        // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
        Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rot - MathHelper.ToRadians(degrees));// set arm position (90 degree offset since arm starts lowered)
      //  Owner.heldProj = Projectile.whoAmI;
    }

    void AI_Charge()
    {
        Timer++;

        if (_chargeLevels < MaxCharge)
        {
            if (Rnd.NextBool(4))
            {
                var pos = TipPoint;
                pos += Rnd.NextVector2CircularEdge(128, 128);
                var vel = (TipPoint - pos) * 0.1f;

                var fx = FXUtil.GlowStretch(pos, vel);
                fx.VectorScale.Y *= 0.5f;
                fx.Scale *= 0.4f;
                fx.VectorScale *= 0.5f;
                fx.VectorScale.X *= 0.5f;
                fx.Duration = 12;
            }

            _chargeTimer++;
            if (_chargeTimer >= ChargeTimePerLevel)
            {
                CreateChargeEffect();
                _chargeTimer = 0;
                _chargeLevels++;
            }
        }

        if (_chargeLevels >= MaxCharge)
        {
            _shakeTimer++;
            if(_shakeTimer >= 4)
            {
                _shakeOffset = Rnd.NextVector2Circular(4, 4);
                _shakeTimer = 0;
            }
        }
        var targetOffset = ( - Projectile.velocity.Resize(_chargeLevels * 15)) + Projectile.velocity.Resize(36);
        _reelbackOffset = _reelbackOffset.MoveTowards(targetOffset, MathHelper.SmoothStep(0, 6, Timer / 30F));
        Projectile.Center = Owner.Center + Projectile.velocity * 8 + _reelbackOffset;
        if (this.OwnedByLocalClient())
        {
            Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.Zero);
            Projectile.netUpdate = true;
        }
        if (Projectile.velocity.X < 0)
            Owner.ChangeDir(-1);
        else
            Owner.ChangeDir(1);
        Projectile.rotation = Projectile.velocity.ToRotation();
     
        if (!Owner.channel && Timer >= 8)
        {
            SwitchState(AIState.Throw);
        }
    }

    void AI_Throw()
    {
        Timer++;
        Projectile.extraUpdates = 1;
        _traveledDistance += Vector2.Distance(Projectile.position, Projectile.oldPosition);
        if (Timer == 1)
        {
            var sound = AssetReferences.Assets.Sounds.AssassinsSlashProj2.Asset with { PitchVariance = 0.5f };
            SoundEngine.PlaySound(sound, Projectile.position);
            if (this.OwnedByLocalClient())
            {
                Projectile.velocity = (Main.MouseWorld - Projectile.Center).Resize((_chargeLevels / MaxCharge) * 16);
                Projectile.netUpdate = true;
            } 
        }

      
        {
            var pos = Projectile.Center;
            pos += Rnd.NextVector2Circular(24, 24);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = Vector2.Zero,
                timeLeft = 120,
                innerColor = Color.White.ToVector4(),
                outerColor = Color.White.ToVector4(),
                color = Color.White.ToVector4(),
                scale = new Vector2(0.7F),
            });
        }

        Projectile.velocity.Y += 0.25f;
        Projectile.rotation = Projectile.velocity.ToRotation();
        if (_traveledDistance >= _maxThrowDistance)
        {
            SwitchState(AIState.Fail);
        }
        if (HookedNpc != -1)
        {
            SwitchState(AIState.Hook);
        }
    }

    void AI_Fail()
    {
        Timer++;
        if (Timer == 1)
        {
            _startRot = Projectile.rotation - WiggleRange;
            _endRot = Projectile.rotation + WiggleRange;

        }
        ref var harpoonedPosition = ref Owner.GetModPlayer<HarpooningPlayer>().harpoonedPosition;
        harpoonedPosition = Projectile.Center;
        Projectile.velocity = Vector2.Zero;

        var midRot = _startRot + _endRot;
        midRot *= 0.5f;
        var progress = Timer / HookTime;
        Projectile.rotation = MathHelper.Lerp(midRot, ExtraMath.Osc(_startRot, _endRot, speed: 6), MathHelper.SmoothStep(1f, 0f, progress));
        if (Timer >= FailTime)
        {
            SwitchState(AIState.ReelBack);
        }
    }

    void CreateChargeEffect()
    {
        _shineTimer = 60;
        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Moonly, new Vector2(5, 12));
        ParticleUtils.CreateSwirlingDustCircle(fac);
        var charge = AssetReferences.Assets.Sounds.HarpoonCharge.Asset;
        SoundEngine.PlaySound(charge, Projectile.position);
    }

    void CreateHookEffect()
    {
        var pos = Projectile.Center;
        for(var i = 0; i < 6; i++)
        {
            var vel = Rnd.NextVector2Circular(16, 16);
            PS.BloodMist.Spawn(new()
            {
                position = pos,
                velocity = vel,
                timeLeft = 120
            });
        }

        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Bloody, new Vector2(4, 12));
        ParticleUtils.CreateSwirlingDustCircle(fac);
        for (var i = 0; i < 8; i++)
        {
            var pos2 = pos + Rnd.NextVector2Circular(32, 32);
            var velocity = Projectile.velocity.RotatedByRandom(0.5f).SafeNormalize(Vector2.Zero) * Main.rand.NextFloat(5, 17);
            Dust.NewDustPerfect(pos2, DustID.Blood, velocity, Scale: 1.5f);
        }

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

    void AI_Hook()
    {
        Timer++;
        if (Timer == 1)
        {
            _startRot = Projectile.rotation - WiggleRange;
            _endRot = Projectile.rotation + WiggleRange;
            CreateHookEffect();
            Owner.GetModPlayer<HarpooningPlayer>().harpoonedPosition = Projectile.Center;
        }

        Owner.GetModPlayer<HarpooningPlayer>().harpooningPullSpeed = 0;
        Projectile.velocity = Vector2.Zero;

        var midRot = _startRot + _endRot;
        midRot *= 0.5f;
        var progress = Timer / HookTime;
        Projectile.rotation = MathHelper.Lerp(midRot, ExtraMath.Osc(_startRot, _endRot, speed: 16), MathHelper.SmoothStep(1f, 0f, progress));
        if (Timer >= HookTime)
        {
            SwitchState(AIState.ReelBack);
        }
    }
    SlotId _reelingSound;

    void AI_ReelBack()
    {
        ref var harpoonedPosition = ref Owner.GetModPlayer<HarpooningPlayer>().harpoonedPosition;
        ref var harpooningPullSpeed = ref Owner.GetModPlayer<HarpooningPlayer>().harpooningPullSpeed;

        Timer++;
        
        if(HookedNpc != -1)
        {
            var npc = Main.npc[HookedNpc];
            npc.ai[3] = Owner.whoAmI;
            if (npc.ai[2] == 1)
            {
                CreateHookEffect();
                harpooningPullSpeed += 16;
                npc.ai[2] = 0;
                HookedNpc = -1;
            }
            else
            {
                npc.ai[2] = 2;
            }
       
        }

        if(!SoundEngine.TryGetActiveSound(_reelingSound, out var activeSound) ||
            activeSound.Style.SoundPath != AssetReferences.Assets.Sounds.RefreshNAmbience.FishingRodWind.KEY)
        {
            if((Owner.controlUseItem && _canClickAgain))
            {
                var sound = AssetReferences.Assets.Sounds.RefreshNAmbience.FishingRodWind.Asset;
                sound.Volume = 0.85f;
                sound.Pitch = -0.5f;
                _reelingSound = SoundEngine.PlaySound(sound, Owner.position);
            }
 
        }
        

        if ((Owner.controlUseItem && _canClickAgain) || !IsWet())
        {
            if (_canClickAgain)
            {
                if(HookedNpc != -1)
                {
                    harpooningPullSpeed += 12;
                }
                else
                {
                    harpooningPullSpeed += 4;
                }
         
            }
            else
            {
                harpooningPullSpeed += 4;
            }
            _canClickAgain = false;
      
           
        }
        if (!Owner.controlUseItem)
        {
            _canClickAgain = true;
        }
        if(HookedNpc == -1)
        {
            _canClickAgain = true;
        }

        Projectile.extraUpdates = 0;
        Projectile.velocity = Vector2.Lerp(Projectile.velocity, Vector2.Zero, 0.02f);


        var d = (Projectile.Center - Owner.Center).ToRotation();
        Projectile.rotation = Utils.AngleLerp(Projectile.rotation, d, 0.01f);


        harpoonedPosition = harpoonedPosition.MoveTowards(Owner.Center, harpooningPullSpeed);
        harpooningPullSpeed *= 0.5f;


        Projectile.Center = harpoonedPosition;


        var dist = Vector2.Distance(Projectile.Center, Owner.Center);
        if (dist <= 8)
        {
            ReelBack();
        }
    }

    void ReelBack()
    {
        if (HookedNpc != -1)
        {
            var npc = Main.npc[HookedNpc];
            if(npc.ModNPC is IHookable hookable)
            {
                hookable.ReelIn();
            }
            //var item = new Item
            npc.active = false;
        }
        Projectile.active = false;
    }
    void HandleHookedNPC()
    {
        if (HookedNpc == -1)
        {
            return;
        }

        var npc = Main.npc[HookedNpc];
        if (!npc.active)
        {
            HookedNpc = -1;
            return;
        }

        npc.Center = Projectile.Center + _hookedNpcOffset;
        npc.velocity = Vector2.Zero;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {

        if(State == AIState.Charge)
        {
            return false;
        }
        if (!_hasFailed)
        {
            _hasFailed = true;
            SwitchState(AIState.Fail);
        }
        return false;
        //return base.OnTileCollide(oldVelocity);
    }

    void DrawShine(SpriteBatch sb, Vector2 sp)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.Star3.Asset);
        var progress = _shineTimer / 60F;
        drawer.color = Color.Lerp(Color.Transparent, Color.White, progress);
        drawer.color.A = 0;
        drawer.scale = new Vector2(MathHelper.SmoothStep(0f, 1f, progress));
        drawer.worldPosition = Projectile.Center;
        drawer.worldPosition += Projectile.rotation.ToRotationVector2() * 46;
        sb.Draw(drawer);
    }

    void DrawChain(SpriteBatch sb, Vector2 sp)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.Particle.HarpooningLine.Asset);
        drawer.color = new Color(25, 25, 25);
        drawer.LeftCenterOrigin();

        var dist = Vector2.Distance(Projectile.Center, Owner.Center);
        var steps = (float)dist / (float)drawer.Width;
        for(var s  = 0; s < steps; s++)
        {
            var p = s / steps;
            var pos = Vector2.Lerp(Owner.Center, Projectile.Center, p);
            drawer.worldPosition = pos;
            drawer.rotation = (Projectile.Center - Owner.Center).ToRotation();
            sb.Draw(drawer);
        }
    }
    void DrawHarpoon(SpriteBatch sb, Vector2 sp)
    {
        var d = Projectile.Drawer;
        d.rotation += MathHelper.PiOver4;
        if(State == AIState.Charge)
            d.worldPosition += _shakeOffset;
        var drawer3 = SpritebatchDrawer.FromTextureGetLightingColor(
          AssetReferences.Assets.Textures.SpringHills.Items.IronHarpoonSplit.Asset, Owner.MountedCenter);
        drawer3.rotation = (Projectile.Center - Owner.MountedCenter).ToRotation() + MathHelper.PiOver4;
        drawer3.worldPosition += (drawer3.rotation-MathHelper.PiOver4).ToRotationVector2() * 15;
        drawer3.VerticalFrame(0, 2);
        drawer3.LeftCenterOrigin();
        drawer3.drawOrigin.Y = drawer3.Height;
        drawer3.scale = d.scale;
        sb.Draw(drawer3);


        var drawer2 = SpritebatchDrawer.FromTextureGetLightingColor(
            AssetReferences.Assets.Textures.SpringHills.Items.IronHarpoonSplit.Asset, d.worldPosition);
        drawer2.rotation = d.rotation;
        drawer2.VerticalFrame(1, 2);
        drawer2.CenterOrigin();
        drawer2.scale = d.scale;
        sb.Draw(drawer2);



    }
    void DrawReelPopup(SpriteBatch sb, Vector2 sp)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.UI.ReelPopup.Asset);
        var centerPos = Owner.Top;
        centerPos.Y -= 56;
        drawer.worldPosition = centerPos;
        drawer.scale *= ExtraMath.Osc(0.8f, 1f, speed: 12);
        drawer.color = Color.Black;
        sb.Draw(drawer);

        string text = LangText.Common("Reel");
        var size = FontAssets.DeathText.Value.MeasureString(text);
        var origin = size * 0.5f;
        ChatManager.DrawColorCodedString(sb, FontAssets.DeathText.Value, text,
            centerPos - Main.screenPosition, Color.White, 0, origin, Vector2.One * ExtraMath.Osc(1f, 1.2f, 12) * 0.7f);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        DrawChain(Main.spriteBatch, Main.screenPosition);
        if(State == AIState.Throw)
        {
            var d = Projectile.Drawer;
            d.rotation += MathHelper.PiOver4;
  
            for (var i = 0; i < Projectile.oldPos.Length; i++)
            {
                var ratio = (float)i / (float)Projectile.oldPos.Length;
                var color = Color.Lerp(Color.White, Color.Transparent, ratio) * 0.15f;
                color.A = 0;
                d.color = color;
                d.rotation = Projectile.oldRot[i] + MathHelper.PiOver4;
                d.worldPosition = Projectile.oldPos[i] + Projectile.Size * 0.5f;
                Main.spriteBatch.Draw(d);
            }
        }

        DrawHarpoon(Main.spriteBatch, Main.screenPosition);
        DrawShine(Main.spriteBatch, Main.screenPosition);
        if(State == AIState.ReelBack && HookedNpc != -1)
            DrawReelPopup(Main.spriteBatch, Main.screenPosition);
        return false;
    }

    public override bool? CanHitNPC(NPC target)
    {
        if (State != AIState.Throw)
            return false;
        return base.CanHitNPC(target);
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        if (HookedNpc != -1)
            return;
        if (target.boss)
            return;
        if (target.friendly)
            return;
        if (!NPCID.Sets.SwimmingFish[target.type])
            return;
        HookedNpc = target.whoAmI;
        target.AddBuff(ModContent.BuffType<Hooked>(), 180);
        _hookedNpcOffset = (target.Center - Projectile.Center);
        Projectile.netUpdate = true;
    }
}
