using Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;
using Stellamod.Core.CameraHelpers;
using System;
using Terraria;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi;

public partial class Niivi
{
    float _startHeadRotation;
    float AsrielLightning_OutTime => 60;
    float AsrielLightning_StrikeTime => MathHelper.Lerp(130, 100, AttackCount / AsrielLightning_StrikeCount);
    float AsrielLightning_StrikeCount => 5;
    float AsrielLightning_SwoopOutTime => 60;
    float AsrielLightning_ChargeUpTime => 100;
    float AsrielLightning_TeleportInTime => 60;
    int AsrielLightning_Damage => 76;
    void AI_AsrielLightning()
    {
        Timer++;
        switch (AttackCycle)
        {
            case 0:
                {
                    if (Timer == 1)
                    {
                        _startHeadRotation = NPC.rotation;
                        NPC.TargetClosest();
                    }
                    _outliner.warning = true;
                    _isBLACK = true;
  
                    _crystalRotationRadians += MathHelper.Lerp(0F, 0.05F, Timer / AsrielLightning_OutTime);
                    _crystalCharge = MathHelper.Lerp(0F, 1F, Timer / AsrielLightning_OutTime);

                    //Charge up crystals and start looking upward
                    if (Main.rand.NextBool(4))
                    {
                        CreateLightningSparks(RandomPositionOnBody);
                    }

                    NPC.velocity.Y -= 0.06f;
                    NPC.velocity.X *= 0.96F;
                    NPC.rotation = Utils.AngleLerp(_startHeadRotation, Angle.Up, EasingFunction.InOutSine(Timer / AsrielLightning_OutTime));
                    _simpleChainRendering = true;
                    LimpIKTarget();
                    CameraTargetSystem.AddTarget(Vector2.Lerp(Main.LocalPlayer.Center, NPC.Center, 0.2f));
                    if (Timer >= AsrielLightning_OutTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;

            case 1:
                {
                    _isBLACK = true;
                    _outliner.warning = true;
                    _crystalRotationRadians += 0.05F;
                    _crystalCharge = 1f;
                  
                    _invisAlpha = MathHelper.Lerp(0f, 1f, Timer / AsrielLightning_ChargeUpTime);


                    _simpleChainRendering = true;
                    LimpIKTarget();

                    if (Main.rand.NextBool(8))
                    {
                        var pos = RandomPositionOnBody;
                        MakeRainbowLightningSpark(pos);
                    }

                    if (Main.rand.NextBool(2))
                    {
                        CreateLightningSparks(RandomPositionOnBody);
                    }

                    NPC.velocity.X *= 0.96F;
                    NPC.velocity.Y -= 0.35F;
                    if(Timer >= AsrielLightning_ChargeUpTime)
                    {
                        Timer = 0;
                        AttackCycle++;
                    }
                }
                break;

            case 2:
                {
                    OffsetCameraModifier.FocusTargetOffset = new Vector2(0, -128);
                    _invisAlpha = 1f;
                    _outliner.attacking = true;
                    _isBLACK = true;
                    _useFK = true;
                    _crystalRotationRadians += 0.05f;
                    _crystalCharge = 1F;
                    NPC.velocity *= 0.96F;
                    NPC.velocity.Y += MathF.Sin(Timer * 0.04f) * 0.1f;
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, 0.2f, 0.1f);
                    FK_ArcBody(-0.2f * ExtraMath.Osc(0.5f, 1.2f), 0.1f);
                    if (Timer == 1)
                    {
                        if (MultiplayerHelper.IsHost)
                        {
                            var firer = ProjFirer.From<NiiviLightningStrike>(NPC);
                            firer.damage = AsrielLightning_Damage;
                            firer.position = MyTarget.Center;
                            firer.ai2 = AsrielLightning_StrikeTime;
                            firer.New();
                        }
                    }
                    if (Timer >= AsrielLightning_StrikeTime * 1.1f)
                    {
                        Timer = 0;
                        AttackCount++;
                        if (AttackCount >= AsrielLightning_StrikeCount)
                        {
                            AttackCycle++;
                        }
                    }
                }
                break;
            case 3:
                {
                    if(Timer == 1)
                    {
                        NPC.velocity.X = 0;
                        NPC.velocity.Y = 4;
                        var teleportPos = MyTarget.Center + new Vector2(0, 128);
                        Teleport(teleportPos);
                        PixelPrimitiveCircleFactory.CreateElectricBoom(teleportPos);
                        PlayLightningSound(teleportPos);
                    }

                    _invisAlpha = MathHelper.Lerp(1f, 0f, Timer / AsrielLightning_TeleportInTime);
                    var rotationToPlayer = (MyTarget.Center - NPC.Center).ToRotation();
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, rotationToPlayer, 0.1f);
                    NPC.velocity.Y *= 0.96F;
                    NPC.velocity.X = 0;

                    _useFK = true;
                    FK_ArcBody(-0.2f * ExtraMath.Osc(0.5f, 1.2f), 0.1f);
                    if(Timer >= AsrielLightning_TeleportInTime)
                    {
                        SwitchState(AIState.Idle);
                    }
                }
                break;
        }
    }
}
