using Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;
using Stellamod.Core.CameraHelpers;
using System;
using Terraria;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi;

public partial class Niivi
{
    bool _didBreath;
    int FrostBreath_Damage => 90;
    float FrostBreath_LookTime => 100;
    float FrostBreath_ChargeTime => 130;
    float FrostBreath_SwingTime => 210;
    float FrostBreath_OutTime => 60;
    float FrostBreath_RotBend => 0.8F;
    float FrostBreath_OutDistance => 544;
    float FrostBreath_Arc => 2.4F;
    void AI_FrostBreath()
    {

        ref var StartPosition = ref _vec1;
        ref var Angles = ref _vec2;
        ref var Forward = ref _vec3;
        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if (Timer == 1)
                    {
                        _didBreath = false;
                        NPC.TargetClosest();
                        _startHeadRotation = NPC.rotation;
                    }

                    //Slo wing movement
                    SuckInIceDust();
                    if(Timer % 20 == 0 && Timer < 80)
                    {
                        if (MultiplayerHelper.IsHost)
                        {
                            var pos = FrostChargePoint;
                            var firer = ProjFirer.From<NiivChargingStreak>(NPC);
                            firer.ai1 = pos.X;
                            firer.ai2 = pos.Y;
                            firer.velocity = MRand.NextVector2CircularEdge(25, 25);
                            firer.New();
                        }
                    }

                    var progress = Timer / FrostBreath_LookTime;
                    var chargeEase = EasingFunction.InQuad(progress);
                    _crystalRotationRadians += MathHelper.Lerp(0F, 0.1F, chargeEase);
                    _crystalCharge = MathHelper.Lerp(0F, 1F, chargeEase);
                    _wingFrameCounter -= MathHelper.Lerp(0, 0.6f, chargeEase);

                    //Alright, so niivi should fly backwards first
                    var targetVelocityX = (NPC.PlayerImTargeting.Center.X > NPC.Center.X) ? -1F : 1F;
                    targetVelocityX *= MathHelper.Lerp(0.01f, 3.8f,  EasingFunction.InOutSine(progress / 0.5F) * EasingFunction.QuadraticBump(progress));

                    NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, targetVelocityX, 0.1f);
                    NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, 1.5f, 0.1f);

                    //Look at you and then look up
                    var targetRotOffset = (targetVelocityX < 0) ? 1 : -1;
                    var targetHeadRot =  FrostBreath_RotBend * targetRotOffset;
                    FK_ArcBody(-MathHelper.Lerp(0.2f, 0.35f, EasingFunction.InSine(Timer / FrostBreath_LookTime)), 0.1f);

                    var headEase = EasingFunction.InOutQuad(progress);
                    NPC.rotation = _startHeadRotation + targetHeadRot * headEase;


                    _outliner.warning = true;
                    _useFK = true;
               
                    CameraTargetSystem.AddTarget(Vector2.Lerp(Main.LocalPlayer.Center, NPC.Center, 0.2f));
                    if (Timer >= FrostBreath_LookTime )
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
                        _startHeadRotation = NPC.rotation;
                        StartPosition = NPC.Center;
                        Forward = (MyTarget.Center.X > NPC.Center.X) ? Vector2.UnitX : -Vector2.UnitX;
                        Angles.X = (Forward.X > 0) ? -1 : 1;
                    }
     
                    var ratio = Timer / FrostBreath_SwingTime;
                    if(ratio < 0.04f)
                    {
               
                        _eyeFlashAlpha = MathHelper.Clamp(ratio / 0.04f, 0f, 1f);
                    }
                    _eyeFlashScale = EasingFunction.OutQuad(ratio / 0.04f) * 1.8f;
                    if (ratio >= 0.18f && !_didBreath)
                    {
                        _didBreath = true;
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<NiiviFrostBreath>(NPC);
                            firer.damage = FrostBreath_Damage;
                            firer.ai1 = NPC.whoAmI;
                            firer.ai2 = FrostBreath_SwingTime - 30;
                            firer.New();
                        }

                    }

                    _crystalRotationRadians += 0.1f;
                    _crystalCharge = 1f;

                    _outliner.attacking = true;
                    NPC.velocity += Forward * 0.1f;
                    Forward = Forward.RotatedBy(Angles.X * 0.03f);
                    var targetRot = _startHeadRotation + Angles.X * FrostBreath_Arc;
                    
                    NPC.rotation = MathHelper.Lerp(_startHeadRotation, targetRot, EasingFunction.InOutQuad(Timer / FrostBreath_SwingTime));
          
                    _simpleChainRendering = true;
                    _useFK = true;
                    var targetArc = -MathHelper.Lerp(0.2f, 0.05f, EasingFunction.InSine(Timer / (FrostBreath_SwingTime / 2f)));
                    FK_ArcBody(targetArc, 0.1f);

                    if (Timer >= FrostBreath_SwingTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 2:
                {
         
                    var progress = Timer / FrostBreath_OutTime;
                    var ease = EasingFunction.InOutQuad(progress);
                    _crystalRotationRadians += MathHelper.Lerp(0.1f, 0f, ease);
                    _crystalCharge = MathHelper.Lerp(1f, 0f, ease) ;

                    if (Timer == 1)
                    {
                        _startHeadRotation = NPC.rotation;
                    }
                    var targetRot = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    NPC.rotation = Utils.AngleLerp(_startHeadRotation, targetRot, EasingFunction.InOutQuad(progress));

                    _useFK = true;
                    IdleMovement();
                    var targetArc = -MathHelper.Lerp(0.05f, 0.2f, EasingFunction.InOutSine(Timer / FrostBreath_OutTime));
                    FK_ArcBody(targetArc, 0.1f);
                    if (Timer >= FrostBreath_OutTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 3:
                {
                    SwitchState(AIState.Idle);
                }
                break;
        }
    }
}
