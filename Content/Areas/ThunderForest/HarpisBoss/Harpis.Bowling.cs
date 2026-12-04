using Stellamod.Content.Areas.ThunderForest.HarpisBoss.Projectiles;
using System;
using Terraria;

namespace Stellamod.Content.Areas.ThunderForest.HarpisBoss;

public partial class Harpis
{
    float _bowlingArcHeight;
    float _opp;
    Vector2 _bowlingAlleyTarget;
    ref Vector2 Bowling_InitialVelocity => ref _vec1;
    ref Vector2 Bowling_PosStart => ref _vec2;
    Vector2 Bowling_StartOffset => new Vector2(760, -128);
    float Bowling_ReadyTime => 110;
    float Bowling_ThrowPrepTime => 110;
    float Bowling_ThrowTime => 30;
    float Bowling_EndTime => 55;
    float Bowling_ArcHeight => 512;
    float Bowling_GoSpeed => 0.024F;
    int Bowling_Damage => 50;
    void AI_Bowling()
    {
        void MakeBowlingAlley()
        {
            var bottom = TileUtilities.FallToSolidTile(NPC.Bottom);
            _bowlingArcHeight = Vector2.Distance(NPC.Center, bottom);
            _bowlingArcHeight = MathF.Min(_bowlingArcHeight, Bowling_ArcHeight);
            if (MultiplayerHelper.IsHost)
            {
                var firer = ProjFirer.From<HarpisBowlingAlley>(NPC);
                firer.damage = Bowling_Damage;
                firer.position = Bowling_PosStart;
                _bowlingAlleyTarget = NPC.PlayerImTargeting.Center;
                _bowlingAlleyTarget.Y = Bowling_PosStart.Y;
                
                firer.velocity = _bowlingAlleyTarget;
                firer.ai0 = _bowlingArcHeight;
                firer.New();
            }
        }

        void ThrowBowlingBall()
        {
            HarpisCommon.PlayFeatherThrowSound(NPC.Center);
            HarpisCommon.MakeFeatherBurstEffect(NPC.Center, NPC.velocity.Resize(7));
            if (MultiplayerHelper.IsHost)
            {
                var firer = ProjFirer.From<HarpisBowlingBall>(NPC);
                firer.damage = Bowling_Damage;
                firer.position = Bowling_PosStart;
                firer.velocity = _bowlingAlleyTarget;
                firer.ai0 = _bowlingArcHeight;
  
                firer.ai2 = Bowling_GoSpeed;
                firer.New();
            }
        }

        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if (Timer == 1)
                    {
                        NPC.TargetClosest();
                        Bowling_InitialVelocity = NPC.velocity;
                        if (MultiplayerHelper.IsHost)
                        {
                            var offset = Bowling_StartOffset;
                            offset.X *= MRand.NextBool(2) ? -1 : 1;
                            _opp = MathF.Sign(offset.X);
                            Bowling_PosStart = NPC.PlayerImTargeting.Center + offset;
                            NPC.netUpdate = true;
                        }

                    }

                    _targetAfterImageAlpha = 1f;
                    var ratio = Timer / Bowling_ReadyTime;
                    var ease = EasingFunction.InOutSine(ratio);
                    var posToGoTo = Bowling_PosStart;
                    posToGoTo.Y -= MathHelper.Lerp(0, 128, EasingFunction.QuadraticBump(ratio));
                    var targetVel = (posToGoTo - NPC.Center) * 0.2F;
                    var velToGoTo = Vector2.Lerp(Bowling_InitialVelocity, targetVel, ease);

                    NPC.velocity = velToGoTo;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.04F, 0.1F);
                    NPC.SpriteFaceTarget();
                    NPC.PlayAnimationLooped(ANIM_IDLE);
                    _outliner.warning = true;
                    if(Timer >= Bowling_ReadyTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 1:
                {
                    if(Timer == 1)
                    {
                        MakeBowlingAlley();
                    }
                    _outliner.warning = true;
                    var progress = Timer / Bowling_ThrowPrepTime;
                    var posToGoTo = Bowling_PosStart;
                    posToGoTo.X += _opp * MathHelper.Lerp(0, 128, EasingFunction.QuickOutSlowIn(progress));
                    posToGoTo.Y -= 128;

                    _glintAlpha = progress;
                    var vel = posToGoTo - NPC.Center;
                    vel *= 0.1f;
                    NPC.velocity = vel;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.X * 0.04F, 0.1F);
                    NPC.SpriteFaceTarget();

                    if (Timer % 10 == 0)
                    {
                        PixelPrimitiveCircleFactory.CreateGenericInBoom(NPC.Center, Color.White, Color.SkyBlue, 20, 90, 7);
                    }

                    if (MRand.NextBool(2))
                    {
                        var pos = NPC.Center + MRand.NextVector2CircularEdge(256, 256);
                        var v = (NPC.Center - pos) * 0.12f;
                        var fx = FXUtil.GlowStretch(pos, v);
                        fx.VectorScale.Y *= 0.3f;
                        fx.InnerColor = Color.White;
                        fx.OuterGlowColor = Color.Blue;
                    }

                    if (progress >= 0.2f)
                    {
                        NPC.PlayAnimationLooped(ANIM_FEATHERTHROWREADYHOLD);
                    }
                    else
                    {
                        NPC.PlayAnimationOneShot(ANIM_FEATHERTHROWREADY);
                    }
                    if(Timer >= Bowling_ThrowPrepTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                    _bowlingBallInHand = true;
                }
                break;
            case 2:
                {
                    if(Timer == 1)
                    {
                        var dirToPlayer = (NPC.PlayerImTargeting.Center - NPC.Center).Resize(7);
                        NPC.velocity = dirToPlayer;
                        NPC.velocity.Y = -7;
                        ThrowBowlingBall();
                    }
                    NPC.velocity *= 0.96F;
                    NPC.velocity.Y += 0.2F;
                    NPC.PlayAnimationOneShot(ANIM_FEATHERTHROW);
                    NPC.FaceDirectionsToVelocity();
                    _outliner.attacking = true;
                    _targetAfterImageAlpha = 1f;
                    if(Timer >= Bowling_ThrowTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 3:
                {
                    if(Timer < 20)
                    {
                        NPC.PlayAnimationOneShot(ANIM_TORNADOSPINREADY);
                    }
                    else
                    {
                        NPC.PlayAnimationOneShot(ANIM_TORNADODIVESPIN);
                    }

                    NPC.velocity *= 0.96F;
                    NPC.SpriteFaceTarget();
                    if(Timer >= Bowling_EndTime)
                    {
                        SwitchState(AIState.Idle);
                    }
                }
                break;
        }
    }
}
