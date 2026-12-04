using Stellamod.Common.Particles;
using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{
    ref Vector2 TornadoDive_InitialVelocity => ref _vec1;

    ref Vector2 TornadoDive_LandPoint => ref _vec2;
    float _tornadoDirection;
    Vector2 _correctionVelocity;
    Vector2 TornadoDiveStartOffset => new Vector2(0, -256);
    float TornadoDive_JumpDistance => MathHelper.Lerp(128, 256, EasingFunction.InSine(AttackCount / (float)TornadoDive_Count));
    float TornadoDive_ReadyTime => 90;
    float TornadoDive_QuickReadyTime => 30;
    float TornadoDive_JumpTime => MathHelper.Lerp(90, 55, EasingFunction.OutExpo(AttackCount / (float)TornadoDive_Count));
    float TornadoDive_JumpHeight => MathHelper.Lerp(348, 200, EasingFunction.InSine(AttackCount / (float)TornadoDive_Count));
    float TornadoDive_EndTime => 55;
    int TornadoDive_Count => 6;
    int TornadoDive_Damage => 66;
    float TornadoDive_FeatherCount => 9;
    float TornadoDive_SpinRevTime => 90;
    void MakeTornado()
    {
        if (MultiplayerHelper.IsHost)
        {
            var firer = ProjFirer.From<HarpisTornadoDive>(NPC);
            firer.damage = TornadoDive_Damage;
            firer.ai0 = NPC.whoAmI;
            firer.New();
        }
    }
    void MakeTornadoImpact()
    {
        if (MultiplayerHelper.IsHost)
        {
            var speed = 8;
            var firer = ProjFirer.From<HarpisDeadlyFeather>(NPC);
            firer.damage = TornadoDive_Damage;
            firer.position.Y -= 24;
            for (var i = 0F; i < TornadoDive_FeatherCount; i++)
            {
                var ratio = i / TornadoDive_FeatherCount;
                firer.velocity = Vector2.UnitY.RotatedBy(MathHelper.TwoPi * ratio) * speed;
  
                firer.New();
            }

            firer = ProjFirer.From<HarpisEggBoom>(NPC);
            firer.New();

            firer = ProjFirer.From<InstantLightningStrike>(NPC);
            firer.velocity = new Vector2(0, 512);
            firer.New();
        }
        HarpisCommon.MakeLightningBolt(NPC.Center);
    }
    void MakeTornadoParticles()
    {
        if (MRand.NextBool(4))
        {
            var pos = NPC.Bottom;
            pos.X += MRand.NextFloat(-24, 24);
            var vel = -Vector2.UnitY * 5;
            var fx = FXUtil.GlowStretch(pos, vel);
          //  fx.VectorScale.Y *= 0.4f;
        }

        if (MRand.NextBool(4))
        {
            var pos = NPC.Center + MRand.NextVector2Circular(32, 32);
            HarpisCommon.MakeFeatherParticle(pos, -Vector2.UnitY);
        }

        if (MRand.NextBool(4))
        {
            var pos = NPC.Center + MRand.NextVector2Circular(32, 32);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = -Vector2.UnitY * 2,
                timeLeft = 60,
                scale = new Vector2(0.5f),
                color = Color.White.ToVector4(),
                outerColor = Color.White.ToVector4(),
                innerColor = Color.White.ToVector4(),
            });
        }
    }


    bool IsBelowTarget()
    {
        return NPC.Top.Y > NPC.PlayerImTargeting.Bottom.Y;
    }
    void AI_TornadoDive()
    {
        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if(Timer == 1)
                    {
                        NPC.TargetClosest();
                        TornadoDive_InitialVelocity = NPC.velocity;
                        TornadoDive_LandPoint = NPC.PlayerImTargeting.Center + TornadoDiveStartOffset;
                    }

                    //Ok so what we need to do is make her ready up and fly above the player, then she comes down
                    //So this is the fly above state
                    if (MRand.NextBool(32))
                    {
                        var pos = NPC.Center + MRand.NextVector2Circular(12, 12);
                        HarpisCommon.MakeFeatherParticle(pos, MRand.NextVector2Circular(1, 1));
                    }
                    
                    if (MRand.NextBool(32))
                    {
                        var pos = NPC.Center + MRand.NextVector2Circular(32, 32);
                        Dust.NewDustPerfect(pos, DustID.GemDiamond, Scale: 0.7F);
                    }

                    _targetAfterImageAlpha = 0.5F;
                    var ratio = Timer / TornadoDive_ReadyTime;
                    var ease = EasingFunction.InOutQuad(ratio);
                    if(ratio < 0.5F)
                    {
                        TornadoDive_LandPoint = NPC.PlayerImTargeting.Center + TornadoDiveStartOffset;
                        NPC.PlayAnimationOneShot(ANIM_TORNADOSPINREADY);
                    }
                    else
                    {
                        NPC.PlayAnimationLooped(ANIM_TORNADODIVESPIN);
                    }
                    var posToMoveTo = TornadoDive_LandPoint;
                    posToMoveTo.Y += MathHelper.Lerp(0, 129, ease);
                    var velToMoveTo = posToMoveTo - NPC.Center;
                    velToMoveTo *= 0.1F;
                    var myVelocity = Vector2.Lerp(TornadoDive_InitialVelocity, velToMoveTo, ease);
                    NPC.velocity = myVelocity;
                    NPC.SpriteFaceTarget();
                 
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.01f, 0.1f);
                    _outliner.warning = true;
                    if (Timer >= TornadoDive_ReadyTime)
                    {
                        Timer = 0;
                        AttackCycle=2;
                    }
                }
                break;
            case 1:
                {
                    if (Timer == 1)
                    {
                        NPC.TargetClosest();
                        TornadoDive_InitialVelocity = NPC.velocity;
                    }

                    //Ok so what we need to do is make her ready up and fly above the player, then she comes down
                    //So this is the fly above state
                    if (MRand.NextBool(32))
                    {
                        var pos = NPC.Center + MRand.NextVector2Circular(12, 12);
                        HarpisCommon.MakeFeatherParticle(pos, MRand.NextVector2Circular(1, 1));
                    }

                    if (MRand.NextBool(32))
                    {
                        var pos = NPC.Center + MRand.NextVector2Circular(32, 32);
                        Dust.NewDustPerfect(pos, DustID.GemDiamond, Scale: 0.7F);
                    }

                    _targetAfterImageAlpha = 0.5F;
                    var ratio = Timer / TornadoDive_QuickReadyTime;
                    var ease = EasingFunction.InOutSine(ratio);
                    var posToMoveTo = NPC.PlayerImTargeting.Center + TornadoDiveStartOffset;
                    posToMoveTo.X += NPC.PlayerImTargeting.velocity.X * 4;
                    var velToMoveTo = posToMoveTo - NPC.Center;
                    var myVelocity = Vector2.Lerp(TornadoDive_InitialVelocity, velToMoveTo, ease);
                    NPC.velocity = myVelocity;
                    NPC.SpriteFaceTarget();
              
                    NPC.PlayAnimationOneShot(ANIM_TORNADOSPINREADY);
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.03f, 0.1f);
                    _outliner.warning = true;
                    if (Timer >= TornadoDive_QuickReadyTime)
                    {
                        Timer = 0;
                        AttackCycle = 2;
                    }
                }
                break;
            case 2:
                {
                    //Move up and fall down, then after going past the target bounce up and try to reposition again (it's predictive)
                    if(Timer == 1)
                    {

                        HarpisCommon.CreateMusicCircleStep(NPC.Bottom);
                        FXUtil.ShakeCamera(NPC.Center, 1024, 12);
                        MakeTornado();
                    }

                    _outliner.attacking = true;
                    _targetAfterImageAlpha = 1f;
                    NPC.AnimationSpeed = MathHelper.Lerp(1, 2f, Timer / TornadoDive_SpinRevTime);
                    NPC.velocity.X *= 0.94F;
                    NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, -MathHelper.Lerp(0, 5, EasingFunction.InCubic(Timer/ TornadoDive_SpinRevTime)), 0.1f);
                    NPC.PlayAnimationLooped(ANIM_TORNADODIVESPIN);
                    NPC.SpriteFaceTarget();
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, 0, 0.1f);
                    if (Timer >= TornadoDive_SpinRevTime)
                    {
                        _tornadoDirection = (NPC.PlayerImTargeting.Center.X < NPC.Center.X) ? -1 : 1;
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 3:
                {
                    if(Timer == 1)
                    {
                        HarpisCommon.CreateMusicCircleStep(NPC.Bottom);
                        FXUtil.ShakeCamera(NPC.Center, 1024, 12);
                        MakeTornadoImpact();
                        _squishScale = new Vector2(1.5f, 0.9F);
                        TornadoDive_InitialVelocity = NPC.Center;
                        var dif = MathF.Abs(NPC.PlayerImTargeting.Center.X - NPC.Center.X);
                        var mult = 1F;
                        if (dif > 512)
                            mult = 1.5F;
          
                        TornadoDive_LandPoint = TornadoDive_InitialVelocity + new Vector2(dif * _tornadoDirection * mult, 0);
                        TornadoDive_LandPoint.Y = NPC.PlayerImTargeting.Bottom.Y + 32;
                        _correctionVelocity = Vector2.Zero;            
                    }


                    _targetAfterImageAlpha = 1f;
                    var ratio = Timer / TornadoDive_JumpTime;
                    _glintAlpha = ratio;
                    var posToMoveTo = Vector2.Lerp(TornadoDive_InitialVelocity, TornadoDive_LandPoint, ratio);

                  
                    var yUp = MathHelper.Lerp(0, -TornadoDive_JumpHeight, EasingFunction.OutExpo(ratio));
                    var yDown = MathHelper.Lerp(yUp, 0, EasingFunction.InExpo(ratio));
                    posToMoveTo.Y += yDown;
                    var vel = posToMoveTo - NPC.Center;
                    NPC.AnimationSpeed = 2;
                    NPC.velocity = vel;
                    NPC.SpriteFaceTarget();
                    NPC.PlayAnimationLooped(ANIM_TORNADODIVESPIN);
                    if (NPC.velocity.Y > 0)
                        MakeTornadoParticles();
                    _outliner.attacking = true;
                    var bottom = NPC.Bottom.ToTileCoordinates();
                    if(Timer >= TornadoDive_JumpTime ||  (MoonUtils.QuickSolid(bottom.X, bottom.Y) && NPC.velocity.Y > 0))
                    {
                        var nextDir = (NPC.PlayerImTargeting.Center.X < NPC.Center.X) ? -1 : 1;
                        if(MathF.Sign(_tornadoDirection) == MathF.Sign(nextDir))
                        {
                            _tornadoDirection *= 1.5f;
                        }
                        else
                        {
                            _tornadoDirection = nextDir;
                        }
     
                        Timer = 0;
                        AttackCount++;
                        if (AttackCount >= TornadoDive_Count)
                            AttackCycle++;
                    }
                }
                break;
            case 4:
                {
                    if (Timer == 1)
                    {
                        HarpisCommon.CreateMusicCircleStep(NPC.Bottom);
                        FXUtil.ShakeCamera(NPC.Center, 1024, 12);
                        MakeTornadoImpact();
                        TornadoDive_InitialVelocity = NPC.Center;
                        var dif = MathF.Abs(NPC.PlayerImTargeting.Center.X - NPC.Center.X);
                        TornadoDive_LandPoint = TornadoDive_InitialVelocity + new Vector2(dif * _tornadoDirection, 0);
                
                    }


                    _targetAfterImageAlpha = 1f;
                    var ratio = Timer / TornadoDive_JumpTime;
                    _glintAlpha = ratio;
                    var posToMoveTo = Vector2.Lerp(TornadoDive_InitialVelocity, TornadoDive_LandPoint, ratio);


                    var yUp = MathHelper.Lerp(0, -TornadoDive_JumpHeight, EasingFunction.OutExpo(ratio));
                    posToMoveTo.Y += yUp;
                    var vel = posToMoveTo - NPC.Center;
                    NPC.AnimationSpeed = 2;
                    NPC.velocity = vel;
                    NPC.SpriteFaceTarget();
                    NPC.PlayAnimationLooped(ANIM_TORNADODIVESPIN);
                    if (NPC.velocity.Y > 0)
                        MakeTornadoParticles();


                    if (Timer >= TornadoDive_EndTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 5:
                {
                    NPC.velocity *= 0.96F;
                    NPC.SpriteFaceTarget();
                    NPC.PlayAnimationLooped(ANIM_TORNADODIVESPIN);
                    NPC.AnimationSpeed = MathHelper.Lerp(2f, 0.5F, EasingFunction.InSine(Timer / TornadoDive_EndTime));
                    if (Timer >= TornadoDive_EndTime * 1.4F)
                    {
                        SwitchState(AIState.Idle);
                    }
                }
                break;
        }
    }
}
