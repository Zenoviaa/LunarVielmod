using Stellamod.Common.ShockCircleSystem;
using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using Stellamod.Core.Camera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{

    ref float EggBurstTimer => ref _vec1.X;
    int EggThrow_Damage => 42;
    float EggThrow_ThrustSpeed => 4;
    float EggThrow_ReadyTime => 120;
    float EggThrow_EndTime => 90;
    int EggThrow_NumEggsToThrow => 9;
    int EggThrow_NumFakeEggsToThrow => 3;
    float EggThrow_ReadyStartTime => 90;
    float EggThrow_ThrowTime => 300;

    float EggThrow_BurstTime => 100;
    float FakeEggThrow_ReadyTime => 60;
    float FakeEggThrow_ThrowTime => 60;

    void AI_EggThrow()
    {
        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if(Timer == 1)
                    {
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

                    NPC.AnimationSpeed = 2.45F;
                    EggBurstTimer++;
                    if(EggBurstTimer % 20 == 0 && EggBurstTimer < 61)
                    {
                        NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(-EggThrow_ThrustSpeed);
                        HarpisCommon.PlayFeatherThrowSound(NPC.Center);
                        HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<HarpisEgg>(NPC);
                            firer.damage = EggThrow_Damage;
                            var numProjs = EggThrow_NumEggsToThrow;

                            var dir = (NPC.PlayerImTargeting.Center.X > NPC.Center.X) ? 1 : -1;
                            var offset = MRand.NextFloat(-2, 2);
                            var playerOffset = (NPC.PlayerImTargeting.Center.X - NPC.Center.X) / 64F;
                            var skipLow = 2;
                            var skipEnd = skipLow + 4;
                            for (var f = 0F; f < numProjs; f++)
                            {
                                if (f >= skipLow && f < skipEnd)
                                    continue;

                                var ratio = f / numProjs;

                                firer.velocity = new Vector2(dir * (offset + MathHelper.Lerp(1f, 7, ratio)), -22);
                                firer.velocity.X += playerOffset;
                                firer.New();
                            }
                        }
                    }
                    if(EggBurstTimer == 71)
                    {
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(EggThrow_ThrustSpeed * 1.4F);
                    }
                    if(EggBurstTimer >= EggThrow_BurstTime)
                    {
                        EggBurstTimer = 0;
                    }


                    OffsetCameraModifier.FocusTargetOffset = new Vector2(0, -100);
                    _outliner.attacking = true;
                    NPC.velocity *= 0.95F;
                    NPC.PlayAnimationOneShot(ANIM_FEATHERTHROW);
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
                    if (Timer == 1)
                    {
                        FeatherThrow_InitialVelocity = NPC.velocity;
                        NPC.PlayAnimationOneShot(ANIM_IDLE);
                    }

                    _outliner.warning = true;
                    var ratio = Timer / FakeEggThrow_ReadyTime;
                    _glintAlpha = ratio;

                    NPC.velocity *= 0.96F;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.04F, 0.1F);
                    NPC.SpriteFaceTarget();
                    NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);

                    if(Timer % 10 == 0)
                    {
                        PixelPrimitiveCircleFactory.CreateGenericInBoom(NPC.Center, Color.White, Color.SkyBlue, 20, 90, 7);
                    }
                    if (MRand.NextBool(2))
                    {
                        var pos = NPC.Center + MRand.NextVector2CircularEdge(256, 256);
                        var vel = (NPC.Center - pos) * 0.12f;
                        var fx = FXUtil.GlowStretch(pos, vel);
                        fx.VectorScale.Y *= 0.3f;
                        fx.InnerColor = Color.White;
                        fx.OuterGlowColor = Color.Blue;
                    }
                    if (Timer >= FakeEggThrow_ReadyTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 4:
                {
                    _targetAfterImageAlpha = 1f;
                    if (Timer == 1)
                    {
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
                            var numProjs = EggThrow_NumFakeEggsToThrow;

                            var dir = (NPC.PlayerImTargeting.Center.X > NPC.Center.X) ? 1 : -1;
                            var offset = MRand.NextFloat(-2, 2);
                            var playerOffset = (NPC.PlayerImTargeting.Center.X - NPC.Center.X) / 64F;
  
                            for (var f = 0F; f < numProjs; f++)
                            {
  
                                var ratio = f / numProjs;

                                firer.velocity = new Vector2(dir * (offset + MathHelper.Lerp(1f, 7, ratio)), -22 + MRand.NextFloat(0, 4));
                                firer.velocity.X += playerOffset;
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
                    NPC.PlayAnimationOneShot(ANIM_FEATHERTHROW);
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
                    if (Timer >= EggThrow_EndTime)
                    {
                        SwitchState(AIState.Idle);
                    }
                }
                break;
        }

    }


}
