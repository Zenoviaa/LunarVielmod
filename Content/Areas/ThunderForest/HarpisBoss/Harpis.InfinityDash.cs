using Stellamod.Common.Particles;
using Stellamod.Common.ShockCircleSystem;
using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using System;
using Terraria;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{
    bool _madeTrail;
    float _figure8Speed;
    float _figure8Timer;
    ref Vector2 InfinityDash_InitialVelocity => ref _vec1;
    ref Vector2 InfinityDash_CenterPoint => ref _vec2;
    Vector2 InfinityDash_StartOffset => new Vector2(-64, 0);
    float InfinityDash_PrepTime => 60;
    float InfinityDash_PrepTime2 => 60;

    /*
     * 
     *            float x = scale * MathF.Cos(t);
            float y = scale * MathF.Sin(2 * t) / 2;
     */
    int InfinityDash_Damage => 54;
    float InfinityDash_Time => 460;
    float InfinityDash_XRadius => 384;
    float InfinityDash_YRadius => InfinityDash_XRadius * 0.5F;
    float InfinityDash_XSpeed => 0.1F;
    float InfinityDash_YSpeed => InfinityDash_XSpeed * 1f;
    float InfinityDash_EndTime => 60;
    float InfinityDash_MinSpeed => 0.05F;
    float InfinityDash_ZoomPrepTime => 100;

    void MakeTrail()
    {
        if (MultiplayerHelper.IsHost)
        {
            var firer = ProjFirer.From<HarpisInfinityDashTrail>(NPC);
            firer.ai1 = NPC.whoAmI;
            firer.damage = InfinityDash_Damage;
            firer.position = NPC.Center;
            firer.New();
        }
    }

    void AI_InfinityDash()
    {
        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if (Timer == 1)
                    {
                        _madeTrail = false;
                        NPC.TargetClosest();
                        InfinityDash_InitialVelocity = NPC.velocity;
                    }

                    var ratio = Timer / InfinityDash_PrepTime;
                    var posToMoveTo = NPC.PlayerImTargeting.Center + InfinityDash_StartOffset;
                    var velTo = (posToMoveTo - NPC.Center);
                    var vel = Vector2.Lerp(InfinityDash_InitialVelocity, velTo, EasingFunction.InOutCubic(ratio));
                    NPC.velocity = vel;
                    NPC.PlayAnimationLooped(ANIM_IDLE);
                    NPC.SpriteFaceTarget();
                    NPC.rotation = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    if (Timer >= InfinityDash_PrepTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;

            case 1:
                {
                    _targetAfterImageAlpha = 1f;
                    if (Timer == 1)
                    {
                        NPC.TargetClosest();
                        InfinityDash_InitialVelocity = NPC.velocity;
                    }
                    _outliner.warning = true;
                    var ratio = Timer / InfinityDash_PrepTime2;
                    var posToMoveTo = NPC.PlayerImTargeting.Center + InfinityDash_StartOffset * 2;
                    var velTo = (posToMoveTo - NPC.Center);
                    var vel = Vector2.Lerp(InfinityDash_InitialVelocity, velTo, EasingFunction.InOutCubic(ratio));
                    NPC.velocity = vel;
                    NPC.PlayAnimationOneShot(ANIM_LONGDASH);
                    NPC.SpriteFaceTarget();
                    NPC.rotation = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    if (Timer >= InfinityDash_PrepTime2)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;

            case 2:
                {
                    if (Timer == 1)
                    {
                        _figure8Speed = 0;
                                InfinityDash_InitialVelocity = NPC.velocity;
                    }

                    _targetAfterImageAlpha = 1f;
                    InfinityDash_CenterPoint = Vector2.Lerp(InfinityDash_CenterPoint, NPC.PlayerImTargeting.Center, 0.04f);
                    var posToMoveTo = InfinityDash_CenterPoint;
                    _figure8Timer += _figure8Speed;
                    if (_figure8Speed > InfinityDash_MinSpeed)
                    {
                        if (Timer % 4 == 0)
                        {
                            FXUtil.GlowDonut(NPC.Center, -NPC.velocity.SafeNormalize(Vector2.Zero), Color.White, Color.SkyBlue, Color.DarkBlue);
                        }
                        _figure8Speed -= 0.003f;
                    } else if(_figure8Speed < InfinityDash_MinSpeed)
                    {
                        _figure8Speed = MathHelper.Lerp(_figure8Speed, InfinityDash_MinSpeed, 0.06f);
                    }

                    AttackCount++;
                    var step = InfinityDash_ZoomPrepTime * 0.6F;
                    var otherHalf = InfinityDash_ZoomPrepTime * 0.4F;
                    if (AttackCount >= step)
                    {
                        _glintAlpha = MathHelper.Lerp(0f, 1f, (AttackCount - step) / otherHalf);
                        if(Timer % 15 == 0)
                        {
                            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
                            {
                                position = NPC.Center + MRand.NextVector2Circular(64, 64),
                                velocity = -NPC.velocity.Resize(5),
                                color = Color.White.ToVector4(),
                                outerColor = Color.White.ToVector4(),
                                innerColor = Color.White.ToVector4(),
                                timeLeft = 45,
                                scale = new Vector2(1f),
                            });
                        }
                    }

                    if (AttackCount >= InfinityDash_ZoomPrepTime)
                    {
                        if (!_madeTrail)
                        {
                            MakeTrail();
                            _madeTrail = true;
                        }
                        FXUtil.ShakeCamera(NPC.Center, 1024, 8);
                        ShockCircles.CreateQuickWhiteFlash(NPC.Center);
                        HarpisCommon.PlayFeatherThrowSound(NPC.Center);
                        HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));

                        _figure8Speed *= 3.7F;
                        AttackCount = 0;
                    }

                    posToMoveTo.X += MathF.Cos(_figure8Timer) * InfinityDash_XRadius;
                    posToMoveTo.Y += MathF.Sin(2 * _figure8Timer) * InfinityDash_XRadius * 0.36F;
                    var velTo = (posToMoveTo - NPC.Center);
                    var vel = Vector2.Lerp(InfinityDash_InitialVelocity, velTo, EasingFunction.InOutCubic(Timer / 144F));
                    NPC.PlayAnimationLooped(ANIM_LONGDASHLOOP);
                    NPC.velocity = vel;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, vel.ToRotation(), 0.2f);
                    _outliner.attacking = true;
                    if (Timer >= InfinityDash_Time)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 3:
                {
                    NPC.velocity.X *= 0.95F;
                    if(NPC.velocity.Y > -5)
                        NPC.velocity.Y -= 0.3f;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, 0, 0.2f);
                    if (Timer >= InfinityDash_EndTime)
                    {
                        SwitchState(AIState.Idle);
                    }
                }
                break;
        }
    }


}
