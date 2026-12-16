using Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;
using Stellamod.Core.CameraHelpers;
using System;
using Terraria;
using static tModPorter.ProgressUpdate;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi;

public partial class Niivi
{
    float SPR_SideDistance => 512;
    float SPR_SideHeight => 384;
    float SPR_ReadyTime => 190;
    float SPR_ChargeTime => 80;
    float SPR_ChargeCount => 3;
    float SPR_QuickBlastTime => 45;
    float SPR_LongBlastTime => 540;
    float SPR_Recoil => 24;
    float SPR_CircleDistance => 384;
    int SPR_Damage => 140;
    float SPR_EyeFlashTime => 60;
    float SPR_ChargeTime2 => 100;
    void AI_SuperPrismaticRay()
    {
        Timer++;
        ref float Side = ref _vec1.X;
        ref float ChargeCount = ref _vec1.Y;
        ref Vector2 InitialVelocity = ref _vec2;

        switch (AttackCycle)
        {
            case 0:
                {
                    //Alright, let's just code this attack
                    //So first niivi needs to fly on a side of you
                    //Probably just randomize and offset and ease to it

                    //She'll then start charging up a ball while looking at you, and there'll be three big circles that come in as usual
                    //The ball is all prismatic and cool and uses the new shaders that we made, make a lot of lines like the prismatic blob attack
                    if (Timer == 1)
                    {
                        _didBreath = false;
                        NPC.TargetClosest();
                        _startHeadRotation = NPC.rotation;
                        if (MultiplayerHelper.IsHost)
                        {
                            Side = MRand.NextBool(2) ? -1 : 1;
                            NPC.netUpdate = true;
                        }
                        InitialVelocity = NPC.velocity;
                    }

                    var progress = Timer / SPR_ReadyTime;
                    var ease = EasingFunction.InOutCubic(progress);


                    var targetVelocity = Vector2.Zero;
                    targetVelocity.Y = MathHelper.Lerp(targetVelocity.Y, MathF.Sin(Timer * 0.05f) * 0.8f, 0.1f);
                    NPC.velocity = Vector2.Lerp(InitialVelocity, targetVelocity, ease);

                    //Have niivi start looking at the player
                    var targetRot = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    NPC.rotation = Utils.AngleLerp(_startHeadRotation, targetRot, ease);

                    //Slow down the wing animation too
                    _wingFrameCounter += MathHelper.Lerp(0, 1.6f, ease);

                    _useFK = true;
                    FK_ArcBody(-0.2f, 0.1f);
                    CameraTargetSystem.AddTarget(Vector2.Lerp(Main.LocalPlayer.Center, NPC.Center, 0.2f));
                    if (progress >= 1f)
                    {
                        ChargeCount = 0;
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
       

                    }

                    var progress = Timer / SPR_ChargeTime;
                    var rotMin = ChargeCount * 0.1f;
                    var rotMax = rotMin + 0.1f;
                    _crystalRotationRadians += MathHelper.Lerp(rotMin, rotMax, progress);
                    _crystalCharge = MathHelper.Lerp(0F, 1F, progress);


                    //Use the simple chain IK renderering
                    _useFK = true;
                    FK_ArcBody(-0.2f, 0.1f);
                    //    LimpIKTarget();


                    //Warng the player of what's about to happen
                    _wingFrameCounter += 1.6F;
                    _outliner.warning = true;
                    NPC.velocity *= 0.96f;
                    NPC.velocity.Y -= MathF.Sin(Timer * 0.05f) * 0.1f;


                    var targetRot = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    NPC.rotation = Utils.AngleLerp(_startHeadRotation, targetRot, progress);


                    var min = ChargeCount / 3f;
                    var max = (ChargeCount + 1) / 3f;
                    _prisBeamChargeRatio = MathHelper.Lerp(min, max, EasingFunction.OutExpo(progress));
                    SuckRainbow(BeamChargePoint);

                    CameraTargetSystem.AddTarget(Vector2.Lerp(Main.LocalPlayer.Center, NPC.Center, 0.3f));
                    if (Timer >= SPR_ChargeTime)
                    {
                        SuckChargeCircle(BeamChargePoint, MathHelper.Clamp(ChargeCount / 3f, 0.33f, 1f));
                        PlayGrowSound((int)ChargeCount);
                        ChargeCount++;
                        Timer = 0;
                        if(ChargeCount >= SPR_ChargeCount)
                        {
                            AttackCycle++;
                        }
                    }
                }
                break;
            case 2:
                {
                    _isBLACK = true;
                    _crystalRotationRadians += 0.3f;
                    _crystalCharge = 1f;

                    _wingFrameCounter += 1.6F;
                    _outliner.warning = true;
                    _prisBeamChargeRatio = 1f;
                    var ratio = Timer / SPR_EyeFlashTime;
                    if(ratio < 0.6f)
                    {
                        _eyeFlashAlpha = MathHelper.Clamp(ratio / 0.6f, 0f, 1f);
                        _eyeFlashScale = EasingFunction.OutQuad(ratio / 0.6f) * 1.8f;
                    }

                    NPC.velocity *= 0.96f;

                    if(Timer %  10 == 0 && Timer >= 20 && Timer < 50)
                    {
                        PixelPrimitiveCircleFactory.CreateGenericBoom(BeamChargePoint, DrawUtilities.Prismatic, Color.White, 20, 1512);
                    }

                    var targetRot = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, targetRot, 0.3f);
                    CameraTargetSystem.AddTarget(Vector2.Lerp(Main.LocalPlayer.Center, NPC.Center, 0.35f));
                    _useFK = true;
                    FK_ArcBody(-0.2f, 0.1f);
                    if (ratio >= 1f)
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
                        _startHeadRotation = NPC.rotation;
                        _didBreath = true;
                        var fireVelocity = (NPC.PlayerImTargeting.Center - NPC.Center);
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<NiiviPrisblastBreath>(NPC);
                            firer.damage = SPR_Damage;
                            firer.velocity = fireVelocity.Resize(2400);
                            firer.ai1 = NPC.whoAmI;
                            firer.ai2 = SPR_QuickBlastTime;
                            firer.New();
                        }

                        var fireVelocityNormal = fireVelocity.SafeNormalize(Vector2.Zero);
                        NPC.velocity = fireVelocityNormal * -SPR_Recoil;
                    }
                    var progress = Timer / SPR_QuickBlastTime;
                    var ease = EasingFunction.OutExpo(progress);
                    _prisBeamChargeRatio = MathHelper.Lerp(1f, 0.5f, ease);

                    _crystalRotationRadians += 0.1f;
                    _crystalCharge = 1f;

                    _outliner.attacking = true;
                    NPC.velocity *= 0.96F;

                    _useFK = true;
                    var targetArc = -MathHelper.Lerp(0.2f, 0.05f, EasingFunction.InSine(Timer / SPR_QuickBlastTime));
                    FK_ArcBody(targetArc, 0.1f);

                    if (Timer >= SPR_QuickBlastTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;

            //Temp, we'll make an actual out state hwne we code hte movement, im doing the visuals first, since they're hte hardest part
            case 4:
                {

                    var progress = Timer / SPR_ChargeTime2;
                    var ease = EasingFunction.InOutQuad(progress);
                    _crystalRotationRadians += MathHelper.Lerp(0.1f, 0.4f, ease);
                    _crystalCharge = 1;
                    _prisBeamChargeRatio = MathHelper.SmoothStep(0.5f, 1f, ease);

                    if (Timer == 1)
                    {
                        _startHeadRotation = NPC.rotation;
                    }

                    _outliner.warning = true;
                    NPC.velocity *= 0.96f;

                    var targetRot = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    NPC.rotation = Utils.AngleLerp(_startHeadRotation, Angle.Down, EasingFunction.InOutQuad(progress));

                    _useFK = true;
                    IdleMovement();
                    var targetArc = -MathHelper.Lerp(0.05f, 0.2f, progress);
                    FK_ArcBody(targetArc, 0.1f);

                    if (progress >= 1f)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 5:
                {

                    if (Timer == 1)
                    {
                        _startHeadRotation = NPC.rotation;
                        _didBreath = true;
                        var fireVelocity = (NPC.PlayerImTargeting.Center - NPC.Center);
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<NiiviPrisblastBreath>(NPC);
                            firer.damage = SPR_Damage;
                            firer.velocity = new Vector2(0, 2400);//.Resize(2400);
                            firer.ai0 = 1;
                            firer.ai1 = NPC.whoAmI;
                            firer.ai2 = SPR_LongBlastTime;
                            firer.New();
                        }

                        var fireVelocityNormal = fireVelocity.SafeNormalize(Vector2.Zero);
                        NPC.velocity = fireVelocityNormal * -SPR_Recoil * 0.3f;
                    }
                    OffsetCameraModifier.FocusTargetOffset = new Vector2(0, 128);
                    var progress = Timer / SPR_LongBlastTime;
                    var ease = EasingFunction.OutExpo(progress);
                    _prisBeamChargeRatio = MathHelper.Lerp(1f, 0f, ease);

                    _crystalRotationRadians += 0.1f;
                    _crystalCharge = 1f;

                    _outliner.attacking = true;
                    NPC.velocity *= 0.96F;

                    _useFK = true;
                    var targetArc = -MathHelper.Lerp(0.2f, 0.05f, EasingFunction.InSine(progress));
                    FK_ArcBody(targetArc, 0.1f);

                    if (progress >= 1f)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;
            case 6:
                {
                    SwitchState(AIState.Idle);
                }
                break;
        }
    }
}
