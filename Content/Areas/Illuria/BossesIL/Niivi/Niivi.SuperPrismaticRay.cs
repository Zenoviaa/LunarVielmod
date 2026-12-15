using Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;
using Stellamod.Core.CameraHelpers;
using Terraria;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi;

public partial class Niivi
{
    float SPR_SideDistance => 512;
    float SPR_SideHeight => 384;
    float SPR_ReadyTime => 120;
    float SPR_ChargeTime => 80;
    float SPR_ChargeCount => 3;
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

                    Vector2 positionToFlyTo = NPC.PlayerImTargeting.Center + new Vector2(Side * SPR_SideDistance, -SPR_SideHeight);
                    var progress = Timer / SPR_ReadyTime;
                    var ease = EasingFunction.InOutQuint(progress);
                    Vector2 velToFlyTo = positionToFlyTo - NPC.Center;
                    Vector2 easedVelocity = Vector2.Lerp(InitialVelocity, velToFlyTo, ease);
                    NPC.velocity = easedVelocity;

                    //Have niivi start looking at the player
                    var targetRot = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    NPC.rotation = Utils.AngleLerp(_startHeadRotation, targetRot, ease);

                    //Slow down the wing animation too
                    _wingFrameCounter -= MathHelper.Lerp(0, 0.6f, ease);


                    //Slowly arcing body as it gets ready
                    _outliner.warning = true;
                    _useFK = true;
                    FK_ArcBody(-MathHelper.Lerp(0.2f, 0.35f, EasingFunction.InSine(progress)), 0.1f);

                    /*
                    var progress = Timer / FrostBreath_LookTime;
                    var chargeEase = EasingFunction.InQuad(progress);
                    _crystalRotationRadians += MathHelper.Lerp(0F, 0.1F, chargeEase);
                    _crystalCharge = MathHelper.Lerp(0F, 1F, chargeEase);
                    _wingFrameCounter -= MathHelper.Lerp(0, 0.6f, chargeEase);

                    //Alright, so niivi should fly backwards first
                    var targetVelocityX = (NPC.PlayerImTargeting.Center.X > NPC.Center.X) ? -1F : 1F;
                    targetVelocityX *= MathHelper.Lerp(0.01f, 3.8f, EasingFunction.InOutSine(progress / 0.5F) * EasingFunction.QuadraticBump(progress));

                    NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, targetVelocityX, 0.1f);
                    NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, 1.5f, 0.1f);

                    //Look at you and then look up
                    var targetRotOffset = (targetVelocityX < 0) ? 1 : -1;
                    var targetHeadRot = FrostBreath_RotBend * targetRotOffset;
                    FK_ArcBody(-MathHelper.Lerp(0.2f, 0.35f, EasingFunction.InSine(Timer / FrostBreath_LookTime)), 0.1f);

                    var headEase = EasingFunction.InOutQuad(progress);
                    NPC.rotation = _startHeadRotation + targetHeadRot * headEase;


                    _outliner.warning = true;
                    _useFK = true;
                    */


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
                    var targetRot = (NPC.PlayerImTargeting.Center - NPC.Center).ToRotation();
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, targetRot, 0.1F);

                    _wingFrameCounter -= 0.6F;
                    _outliner.warning = true;
                    _useFK = true;
                    FK_ArcBody(-0.35f, 0.1f);
                    if(Timer >= SPR_ChargeTime)
                    {

                    }
                }
                break;

            case 2:
                {
                    if (Timer == 1)
                    {
                        _startHeadRotation = NPC.rotation;
                        _didBreath = true;
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<NiiviPrisblastBreath>(NPC);
                            firer.damage = FrostBreath_Damage;
                            firer.velocity = new Vector2(15, 0);
                            firer.ai1 = NPC.whoAmI;
                            firer.ai2 = FrostBreath_SwingTime - 30;
                            firer.New();
                        }

                    }


                    _crystalRotationRadians += 0.1f;
                    _crystalCharge = 1f;

                    _outliner.attacking = true;
                    NPC.velocity *= 0.96F;
                    NPC.rotation = Angle.Right;//MathHelper.Lerp(_startHeadRotation, targetRot, EasingFunction.InOutQuad(Timer / FrostBreath_SwingTime));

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

            //Temp, we'll make an actual out state hwne we code hte movement, im doing the visuals first, since they're hte hardest part
            case 3:
                {

                    var progress = Timer / FrostBreath_OutTime;
                    var ease = EasingFunction.InOutQuad(progress);
                    _crystalRotationRadians += MathHelper.Lerp(0.1f, 0f, ease);
                    _crystalCharge = MathHelper.Lerp(1f, 0f, ease);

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
            case 4:
                {
                    SwitchState(AIState.Idle);
                }
                break;
        }
    }
}
