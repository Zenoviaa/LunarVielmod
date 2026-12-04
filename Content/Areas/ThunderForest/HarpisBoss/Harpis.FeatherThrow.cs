using Stellamod.Common.Particles;
using Stellamod.Common.ShockCircleSystem;
using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using Terraria;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{
    ref Vector2 FeatherThrow_SideToGoOn => ref _vec1;
    ref Vector2 FeatherThrow_InitialVelocity => ref _vec2;
    int Damage_FeatherThrow => 44;

    float FeatherThrow_NumFeathersToThrow => 6;
    float FeatherThrow_NumFeathersFinalWave => 9;
    float FeatherThrow_Spread => 2.5F;
    float FeatherThrow_ReallyReadyTime => 45;
    float FeatherThrow_ReadyTime => 80;
    float FeatherThrow_ThrustSpeed => 7;
    float FeatherThrow_ThrowSpeed => 12;
    float FeatherThrow_ThrowTime => 45;
    float FeatherThrow_EndTime => 30;
    Vector2 GetFeatherThrowSideOffset(float side)
    {
        return new Vector2(side * 252, -128);
    }

    void AI_FeatherThrow()
    {
        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if (Timer == 1)
                    {
                        NPC.TargetClosest();
                        if (MultiplayerHelper.IsHost)
                        {
             
                            FeatherThrow_SideToGoOn = GetFeatherThrowSideOffset(AttackCount % 2 == 0 ? -1 : 1);
                            NPC.netUpdate = true;
                        }
                        FeatherThrow_InitialVelocity = NPC.velocity;
                    }
                    _targetAfterImageAlpha = 1f;
                    var ratio = Timer / FeatherThrow_ReadyTime;
                    var ease = EasingFunction.InOutSine(ratio);
                    var posToGoTo = NPC.PlayerImTargeting.Center + FeatherThrow_SideToGoOn;
                    posToGoTo.Y -= MathHelper.Lerp(0, 128, EasingFunction.QuadraticBump(ratio));
                    var velToGoTo = Vector2.Lerp(FeatherThrow_InitialVelocity, (posToGoTo - NPC.Center) * 0.15f, ease);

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
                    float t = FeatherThrow_ReallyReadyTime;
                    if(Timer == 1)
                    {

                        FeatherThrow_InitialVelocity = NPC.velocity;
                        HarpisCommon.CreateMusicCircleStep(NPC.Bottom + new Vector2(0, 64));
                    }
                    if (AttackCount >= 2)
                        t *= 1.5F;
                    _glintAlpha = Timer / t;
                    var posToGoTo = NPC.PlayerImTargeting.Center + FeatherThrow_SideToGoOn * MathHelper.Lerp(1f, 1.2f, _glintAlpha);
                    var velToGoTo = (posToGoTo - NPC.Center) * 0.15f;
                    if (Timer < t * 0.5F)
                        NPC.velocity = Vector2.Lerp(FeatherThrow_InitialVelocity, velToGoTo, EasingFunction.InSine(Timer / (t * 0.5F)));
                    else
                        NPC.velocity *= 0.95F;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.04F, 0.1F);
                    NPC.SpriteFaceTarget();
                    NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);
                    _outliner.warning = true;
                    if (AttackCount >= 2)
                    {
                        if (Timer % 12 == 0)
                        {
                            PS.MusicNote.Spawn(new()
                            {
                                position = NPC.Top + MRand.NextVector2Circular(64, 64),
                                timeLeft = 60,
                                velocity = -Vector2.UnitY,
                                color = Color.Orange,
                            });
                        }
                        if (Timer % 15 == 0)
                        {
                            PixelPrimitiveCircleFactory.CreateGenericInBoom(NPC.Center, Color.White, Color.Transparent, 15, 128);
                        }
                    }

                    if (Timer >= t)
                    {
                        Timer = 0;
                        AttackCycle++;
                        if (AttackCount >= 2)
                        {
                            AttackCycle = 10;
                        }
                    }
                }
                break;
            case 2:
                {
                    _targetAfterImageAlpha = 1f;
                    if (Timer == 1)
                    {
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(FeatherThrow_ThrustSpeed);

                        HarpisCommon.PlayFeatherThrowSound(NPC.Center);
                        HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<HarpisDeadlyFeather>(NPC);
                            firer.damage = Damage_FeatherThrow;
                            var numFeathers = FeatherThrow_NumFeathersToThrow;
                            var halfSpread = FeatherThrow_Spread * 0.5F;
                            var dir = NPC.velocity.SafeNormalize(Vector2.Zero);
                            dir = dir.RotatedBy(MRand.NextFloat(-1f, 1f));
                            for (var f = 0F; f < numFeathers; f++)
                            {
                                var ratio = f / numFeathers;
                                var radians = MathHelper.Lerp(-halfSpread, halfSpread, ratio);
                                firer.velocity = dir.RotatedBy(radians) * FeatherThrow_ThrowSpeed;
                                firer.New();
                            }
                            firer.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * FeatherThrow_ThrowSpeed;
                            firer.New();
                        }
                    }

                    _outliner.attacking = true;
                    NPC.velocity *= 0.95F;
                    NPC.PlayAnimationOneShot(ANIM_FEATHERTHROW);
                    NPC.FaceDirectionsToVelocity();
                    if (Timer >= FeatherThrow_ThrowTime)
                    {
                        Timer = 0;
                        AttackCount++;
                        if (AttackCount >= 3)
                        {
                            AttackCycle++;
                        }
                        else
                        {
                            AttackCycle = 0;
                        }
                    }
                }
                break;
            case 3:
                {
                    NPC.velocity *= 0.95F;
                    if (Timer >= FeatherThrow_EndTime)
                    {
                        SwitchState(AIState.Idle);
                    }

                }
                break;
            case 10:
                {
                    _targetAfterImageAlpha = 1f;
                    if(Timer == 1)
                    {
                        ShockCircles.CreateQuickWhiteFlash(NPC.Center);
                    }
                    if (Timer % 15 == 0 && Timer < 50)
                    {
                        NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);
                        NPC.velocity = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(FeatherThrow_ThrustSpeed);
                        HarpisCommon.PlayFeatherThrowSound(NPC.Center);
                        HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<HarpisDeadlyFeather>(NPC);
                            firer.damage = Damage_FeatherThrow;
                            var numFeathers = FeatherThrow_NumFeathersToThrow;
                            var halfSpread = FeatherThrow_Spread * 0.5F;
                            var dir = NPC.velocity.SafeNormalize(Vector2.Zero);
                            dir = dir.RotatedBy(MRand.NextFloat(-1f, 1f));
                            for (var f = 0F; f < numFeathers; f++)
                            {
                                var ratio = f / numFeathers;
                                var radians = MathHelper.Lerp(-halfSpread, halfSpread, ratio);
                                firer.velocity = dir.RotatedBy(radians) * FeatherThrow_ThrowSpeed;
                                firer.New();
                            }
                            firer.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * FeatherThrow_ThrowSpeed;
                            firer.New();
                        }
                    }

                    _outliner.attacking = true;
                    NPC.velocity *= 0.95F;
                    NPC.PlayAnimationOneShot(ANIM_FEATHERTHROW);
                    NPC.FaceDirectionsToVelocity();
                    if (Timer >= FeatherThrow_ThrowTime)
                    {
                        Timer = 0;
                        AttackCycle = 3;
                    }
                }
                break;
        }
    }

}
