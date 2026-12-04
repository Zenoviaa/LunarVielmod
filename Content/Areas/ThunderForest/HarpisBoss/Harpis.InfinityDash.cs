using Stellamod.Common.Particles;
using Stellamod.Common.ShockCircleSystem;
using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using System;
using Terraria;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{
    Vector2 _endPosition;
    Vector2 _lastDashVelocity;
    float _burstNum;
    bool _madeTrail;
    float _figure8Speed;
    float _figure8Timer;
    ref Vector2 InfinityDash_InitialVelocity => ref _vec1;
    ref Vector2 InfinityDash_CenterPoint => ref _vec2;
    Vector2 InfinityDash_StartOffset => new Vector2(-64 * InfinityDash_CenterPoint.X, 0);
    float InfinityDash_PrepTime => 90;
    float InfinityDash_PrepTime2 => 90;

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
    float InfinityDash_Speed => 7.5F;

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
        void MakeSonicBoom()
        {
            if(AttackCount == 0)
            {
                HarpisCommon.PlayAirDashInitial(NPC.Center);
            }
            else
            {
                HarpisCommon.PlayHarpisBounce(NPC.Center);
            }
        
            FXUtil.ShakeCamera(NPC.Center, 1024, 8);
            ShockCircles.CreateQuickWhiteFlash(NPC.Center);
            HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));
        }
        void RotateToButAlwaysUp(Vector2 pos, Vector2 end)
        {
            var diff = (end - pos);
            float rot = (end - pos).ToRotation();
            if(diff.X < 0)
            {
                rot -= MathHelper.Pi;
                NPC.spriteDirection = -1;
                NPC.direction = -1;
            }
            NPC.rotation = Utils.AngleLerp(NPC.rotation, rot, 0.1f);
        }
        void Prepare()
        {
            if (Timer == 1)
            {
                NPC.TargetClosest();
                InfinityDash_InitialVelocity = NPC.velocity;
                if (MultiplayerHelper.IsHost)
                {
                    InfinityDash_CenterPoint.X = MRand.NextBool(2) ? -1 : 1;
                }
            }

            var ratio = Timer / InfinityDash_PrepTime;
            var posToMoveTo = NPC.PlayerImTargeting.Center + InfinityDash_StartOffset;
            var velTo = (posToMoveTo - NPC.Center);
            velTo *= 0.1F;
            var vel = Vector2.Lerp(InfinityDash_InitialVelocity, velTo, EasingFunction.InOutCubic(ratio));
            NPC.velocity = vel;
            NPC.PlayAnimationLooped(ANIM_IDLE);
            NPC.SpriteFaceTarget();

  

            RotateToButAlwaysUp(NPC.Center, NPC.PlayerImTargeting.Center);
            if (Timer >= InfinityDash_PrepTime)
            {
                Timer = 0;
                AttackCycle=1;
            }
        }
        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if(Timer == 1)
                    {
                        _burstNum = 4;
                    }
                    Prepare();
                }
                break;

            case 1:
                {
                    _targetAfterImageAlpha = 1f;
                    if (Timer == 1)
                    {
                        NPC.TargetClosest();
                        InfinityDash_InitialVelocity = NPC.velocity;
                        HarpisCommon.PlayHarpisStartupSound(NPC.Center);
                    }

                    _outliner.warning = true;
                    var ratio = Timer / InfinityDash_PrepTime2;
                    var backPosToMoveTo = NPC.PlayerImTargeting.Center + InfinityDash_StartOffset * 7;
                    var forwardPosToMoveTo = NPC.PlayerImTargeting.Center + InfinityDash_StartOffset * -2;
                    var posToMoveTo = Vector2.Lerp(backPosToMoveTo, forwardPosToMoveTo, EasingFunction.InExpo(ratio));
                    var velTo = (posToMoveTo - NPC.Center);
                    velTo *= 0.06f;
                    var vel = Vector2.Lerp(InfinityDash_InitialVelocity, velTo, EasingFunction.OutSine(Timer / 24F));
                    _squishScale.Y = MathHelper.Lerp(1f, 0.85f, ratio);
                    NPC.velocity = vel;
                    NPC.PlayAnimationOneShot(ANIM_LONGDASH);
                    NPC.SpriteFaceTarget();
                    _eyeFlash = EasingFunction.InOutSine(ratio / 0.5f);
                    RotateToButAlwaysUp(NPC.Center, NPC.PlayerImTargeting.Center);
                    if(Timer == 78)
                    {
                 
                    }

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
                        var dirToPlayer = (NPC.PlayerImTargeting.Center - NPC.Center);
                        InfinityDash_InitialVelocity = NPC.Center;
                        InfinityDash_CenterPoint = NPC.Center + dirToPlayer + dirToPlayer.Resize(384);
                        MakeSonicBoom();
                        MakeTrail();
                    }

                    _targetAfterImageAlpha = 1f;
                    _outliner.attacking = true;

                    NPC.velocity = Vector2.Zero;

                    var reachedDest = Vector2.Distance(NPC.Center, InfinityDash_CenterPoint);
                    float dashSpeedMult = MathHelper.Lerp(1,   3, Vector2.Distance(InfinityDash_InitialVelocity, InfinityDash_CenterPoint) / 384);
                    float dashSpeed = InfinityDash_Speed * dashSpeedMult * MathHelper.Lerp(1.5f, 1f, MathHelper.Clamp(reachedDest / 384f, 0f, 1f));
                    var nextPos = NPC.Center.MoveTowards(InfinityDash_CenterPoint, dashSpeed);
                    _lastDashVelocity = (nextPos - NPC.Center);
                    _squishScale.Y = MathHelper.Lerp(1f, 0.85f, dashSpeed / 15F);
                    NPC.Center = nextPos;
                    var rot = (InfinityDash_CenterPoint - InfinityDash_InitialVelocity).ToRotation();
                  
                    NPC.FaceDirectionsToVelocity();
                    RotateToButAlwaysUp(InfinityDash_InitialVelocity, InfinityDash_CenterPoint);
                    NPC.PlayAnimationLooped(ANIM_LONGDASHLOOP);

                    if (MRand.NextBool(2))
                    {
                        HarpisCommon.MakeFeatherParticle(NPC.Center + MRand.NextVector2Circular(64, 64), MRand.NextVector2Circular(1, 1));
                    }
                    _outliner.attacking = true;
                    if (reachedDest <= 86)
                    {
                        Timer = 0;
                        AttackCount++;
                        if(AttackCount >= _burstNum)
                        {
                            AttackCount = 0;
                            AttackCycle = 4;
                            _burstNum++;
                            if(_burstNum >= 7)
                            {
                                AttackCycle = 3;
                                Timer = 0;
                            }
                        }
                    }
                }
                break;
            case 3:
                {
                    if(Timer == 1)
                    {
                        NPC.velocity = _lastDashVelocity;
                        InfinityDash_InitialVelocity = NPC.Center;
                        InfinityDash_CenterPoint = NPC.Center + _lastDashVelocity.SafeNormalize(Vector2.Zero) * 384;
                    }


                    var ratio = Timer / InfinityDash_EndTime;
                    var ease = EasingFunction.OutCubic(ratio);
                    NPC.velocity = Vector2.Zero;
                    NPC.Center = Vector2.Lerp(InfinityDash_InitialVelocity, InfinityDash_CenterPoint, ease);
                    NPC.rotation *= 0.9f;

                    //NPC.velocity *= 0.9F;
                    NPC.PlayAnimationOneShot(ANIM_LONGDASHOUT);                    
                    //NPC.rotation = Utils.AngleLerp(NPC.rotation, 0, 0.2f);
                    if (Timer >= InfinityDash_EndTime)
                    {
                        SwitchState(AIState.Idle);
                    }
                }
                break;

            case 4:
                {
                    if (Timer == 1)
                    {
                        NPC.velocity = _lastDashVelocity;
                    }

                    NPC.velocity *= 0.89F;
                    NPC.velocity.Y -= 1;
                    NPC.rotation *= 0.9f;
                    NPC.PlayAnimationOneShot(ANIM_LONGDASHOUT);
                    if(Timer >= 30)
                    {
                        Timer = 0;
                        AttackCycle = 5;
                    }
       
                }
                break;
            case 5:
                {
                    Prepare();
                }
                break;
        }
    }


}
