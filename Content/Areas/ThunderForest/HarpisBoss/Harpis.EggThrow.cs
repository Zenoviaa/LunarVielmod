using Stellamod.Core.ShockCircleSystem;
using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using Stellamod.Core.CameraHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{
    bool _isBack;
    ref float EggBurstTimer => ref _vec1.X;
    int EggThrow_Damage => 42;
    float EggThrow_ThrustSpeed => 4;
    float EggThrow_ReadyTime => 120;
    float EggThrow_EndTime => 90;
    int EggThrow_NumEggsToThrow => 16;
    int EggThrow_NumFakeEggsToThrow => 3;
    float EggThrow_ReadyStartTime => 90;
    float EggThrow_ThrowTime => 300;


    float EggThrow_Spread => 900;
    float EggThrow_BurstTime => 100;
    float FakeEggThrow_ReadyTime => 60;
    float FakeEggThrow_ThrowTime => 60;
    float FakeEggThrow_QuickReadyTime => 30;
    void AI_EggThrow()
    {
        void HandleSwipeAnimation()
        {
            if (_isBack)
            {
                NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWBACK);
            }
            else
            {
                NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWFORWARD);
            }

        }
        void HandleHoldAnimation()
        {
            if (!_isBack)
            {
                NPC.PlayAnimationLooped(ANIM_FEATHERTHROWREADYBACKHOLD);
            }
            else
            {
                NPC.PlayAnimationLooped(ANIM_FEATHERTHROWREADYHOLD);
            }
        }
        void ChargeGoNextStateAtEnd(float chargeTime)
        {
            if (Timer == 1)
            {
                FeatherThrow_InitialVelocity = NPC.velocity;
          //      NPC.PlayAnimationOneShot(ANIM_IDLE);
            }

            _outliner.warning = true;
            var ratio = Timer / chargeTime;
            _glintAlpha = ratio;

            NPC.velocity *= 0.96F;
            NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.04F, 0.1F);
            NPC.SpriteFaceTarget();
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

            if (ratio >= 0.2f)
            {
                HandleHoldAnimation();
              //  NPC.PlayAnimationLooped(ANIM_FEATHERTHROWREADYHOLD);

            }
            else
            {
             //   NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);

            }
     
            OffsetCameraModifier.FocusTargetOffset = new Vector2(0, -100);
            if (Timer >= chargeTime)
            {
                Timer = 0;
                AttackCycle++;
            }
        }
        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if(Timer == 1)
                    {
                        _isBack = false;
                        NPC.TargetClosest();
                        if (MultiplayerHelper.IsHost)
                        {
                            FeatherThrow_SideToGoOn = GetFeatherThrowSideOffset(MRand.NextBool(2) ? -1 : 1);
                            NPC.netUpdate = true;
                        }
                        FeatherThrow_InitialVelocity = NPC.velocity;
                        HarpisCommon.PlayGruntReadySound(NPC.Center);
                    }

                    _targetAfterImageAlpha = 1f;
                    var ratio = Timer / EggThrow_ReadyStartTime;
                    var ease = EasingFunction.InOutSine(ratio);
                    var posToGoTo = NPC.PlayerImTargeting.Center + FeatherThrow_SideToGoOn;
                    posToGoTo.Y -= MathHelper.Lerp(0, 128, EasingFunction.QuadraticBump(ratio));
                    var velToGoTo = Vector2.Lerp(FeatherThrow_InitialVelocity, (posToGoTo - NPC.Center) * 0.1f, ease);

                    NPC.velocity = velToGoTo;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.04F, 0.1F);
                    NPC.SpriteFaceTarget();
                    NPC.PlayAnimationLooped(ANIM_IDLE);
                    _outliner.warning = true;
                    if (Timer >= FeatherThrow_ReadyTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 1:
                {
                    if (Timer == 1)
                    {                        
                        FeatherThrow_InitialVelocity = NPC.velocity;
                    }
      
                    _outliner.warning = true;
                    var ratio = Timer / EggThrow_ReadyTime;
                    _glintAlpha = ratio;

                    NPC.velocity *= 0.96F;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.04F, 0.1F);
                    NPC.SpriteFaceTarget();
                    if(ratio >= 0.2f)
                    {
                        NPC.PlayAnimationLooped(ANIM_FEATHERTHROWREADYHOLD);

                    }
                    else
                    {
                        NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);

                    }

                    if (MRand.NextBool(4))
                    {
                        var pos = NPC.Center + MRand.NextVector2CircularEdge(256, 256);
                        var vel = (NPC.Center - pos) * 0.12f;
                        var fx = FXUtil.GlowStretch(pos, vel);
                        fx.VectorScale.Y *= 0.3f;
                        fx.InnerColor = Color.White;
                        fx.OuterGlowColor = Color.Blue;
                    }
                    if (Timer >= EggThrow_ReadyTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                    OffsetCameraModifier.FocusTargetOffset = new Vector2(0, -100);
                }
                break;
            case 2:
                {
                    _targetAfterImageAlpha = 1f;
                    if (Timer == 1)
                    {
                        ShockCircles.CreateQuickWhiteFlash(NPC.Center);
                        EggBurstTimer = 0;
                    }

            
                    EggBurstTimer++;
                    if(EggBurstTimer % 20 == 0 && EggBurstTimer < 46)
                    {
                        _isBack = !_isBack;
                   //    NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(-EggThrow_ThrustSpeed);
                        HarpisCommon.PlayFeatherThrowSound(NPC.Center);
                        HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<HarpisEgg>(NPC);
                            firer.damage = EggThrow_Damage;
                            var numProjs = EggThrow_NumEggsToThrow;

    
                            var playerOffset = (NPC.PlayerImTargeting.Center.X - NPC.Center.X);
                            var skipLow = MRand.Next(2, 6);
                            var skipEnd = skipLow + 4;
                            var halfSpread = EggThrow_Spread * 0.5F;
                            for (var f = 0F; f < numProjs; f++)
                            {
                                if (f >= skipLow && f < skipEnd)
                                    continue;

                                var ratio = f / numProjs;


        
                                var spread = MathHelper.Lerp(-EggThrow_Spread * 0.5F, EggThrow_Spread  * 0.75F, ratio);
                                firer.velocity = new Vector2(playerOffset + spread, 384);
                                firer.velocity.X += NPC.PlayerImTargeting.velocity.X * 24;
                                firer.New();
                            }
                        }
                    }
                    if(EggBurstTimer == 54)
                    {
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(EggThrow_ThrustSpeed * 1.4F);
                        Timer = 0;
                        AttackCycle = 6;
                    }


                    OffsetCameraModifier.FocusTargetOffset = new Vector2(0, -100);
                    _outliner.attacking = true;
                    NPC.velocity *= 0.95F;
                    HandleSwipeAnimation();
               
                    NPC.SpriteFaceTarget();
                    if (Timer >= EggThrow_ThrowTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 3:
                {
                    
                    ChargeGoNextStateAtEnd(FakeEggThrow_ReadyTime);
                }
                break;
            case 4:
                {
                    _targetAfterImageAlpha = 1f;
                    if (Timer == 1)
                    {
                        _isBack = !_isBack;
                        ShockCircles.CreateQuickWhiteFlash(NPC.Center);
                   //     NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(EggThrow_ThrustSpeed);
                        HarpisCommon.PlayFeatherThrowSound(NPC.Center);
                        HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<HarpisEgg>(NPC);
                            firer.damage = EggThrow_Damage;
                            firer.ai1 = 1;
                            var numProjs = EggThrow_NumFakeEggsToThrow;

                            var playerOffset = (NPC.PlayerImTargeting.Center.X - NPC.Center.X) ;
  
                            for (var f = 0F; f < numProjs; f++)
                            {
  
                                var ratio = f / numProjs;
                                firer.velocity.X = playerOffset;
                                firer.velocity.X += MRand.NextFloat(-100, 100);
                                firer.velocity.Y = 252 + MRand.NextFloat(-100, 0);
                                firer.New();
                            }
                        }
                    }
   

                    if(Timer == 14)
                    {
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(EggThrow_ThrustSpeed * 1.4F);
                    }
                    _outliner.attacking = true;
                    NPC.velocity *= 0.95F;
                    HandleSwipeAnimation();

                    NPC.FaceDirectionsToVelocity();
                    if (Timer >= FakeEggThrow_ThrowTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 5:
                {
                    NPC.velocity *= 0.95F;
                    if (!_isBack)
                    {
                        NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWBACK);
                    }
                    if (Timer >= EggThrow_EndTime)
                    {
                        SwitchState(AIState.Idle);
                    }
                }
                break;
            case 6:
                {
                    ChargeGoNextStateAtEnd(FakeEggThrow_QuickReadyTime);
                }
                break;
            case 7:
                {
                    _targetAfterImageAlpha = 1f;
                    if (Timer == 1)
                    {
                        _isBack = !_isBack;
                        ShockCircles.CreateQuickWhiteFlash(NPC.Center);
                        NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(EggThrow_ThrustSpeed);
                        HarpisCommon.PlayFeatherThrowSound(NPC.Center);
                        HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<HarpisEgg>(NPC);
                            firer.damage = EggThrow_Damage;
                            firer.ai1 = 1;
                            var offset = MRand.NextFloat(-2, 2);
                            var playerOffset = (NPC.PlayerImTargeting.Center.X - NPC.Center.X);
                            firer.velocity.X += playerOffset + offset;
                            firer.velocity.Y = 252;
                            firer.New();
                        }
                    }


                    OffsetCameraModifier.FocusTargetOffset = new Vector2(0, -100);
                    if (Timer == 14)
                    {
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(EggThrow_ThrustSpeed * 1.4F);
                    }
                    _outliner.attacking = true;
                    NPC.velocity *= 0.95F;
                    HandleSwipeAnimation();
                    NPC.FaceDirectionsToVelocity();
                    if (Timer >= FakeEggThrow_ThrowTime)
                    {
                        Timer = 0;
                        AttackCycle = 2;
                        AttackCount++;
                        if(AttackCount >= 3)
                        {
                            AttackCycle = 3;
                        }
                    }
                }
                break;
        }

    }


}
