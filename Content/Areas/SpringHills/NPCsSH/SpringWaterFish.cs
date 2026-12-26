using Stellamod.Content.Areas.SpringHills.Items;
using Stellamod.Core.FishingHarpoonSystem;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.NPCsSH;
public class SpringWaterFish : ASimpleFish
{
    Vector2 _swimDirection;
    float _swimTimer;
    float _rotateSpeed;
    float _swimmingSpeed;
    float PanicSpeed => 13;
    float MinSwimmingSpeed => 1;
    float MaxSwimmingSpeed => 1.5F;
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.NPCs.SpringWaterFish.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_swimDirection);
        writer.Write(_swimTimer);
        writer.Write(_rotateSpeed);
        writer.Write(_swimmingSpeed);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _swimDirection = reader.ReadVector2();
        _swimTimer = reader.ReadSingle();
        _rotateSpeed = reader.ReadSingle();
        _swimmingSpeed = reader.ReadSingle();
    }

    public override IEnumerable<Item> GetFishingLoot()
    {
        yield return new Item(ModContent.ItemType<SpringWaterFishItem>(), 1);
    }

    public override void AI()
    {
        base.AI();
        if(_swimmingSpeed == 0)
        {
            if (MultiplayerHelper.IsHost)
            {
                _swimmingSpeed = Rnd.NextFloat(MinSwimmingSpeed, MaxSwimmingSpeed);
                NPC.netUpdate = true;
            }
        }
        if (_swimDirection == default(Vector2))
        {
            _swimDirection = new Vector2(1, 0);
        }
        if (!NPC.wet)
        {
            NPC.noGravity = false;
        }
        else
        {
            NPC.noGravity = true;
        }
    }
    public override void HookSwimmingAI()
    {
        base.HookSwimmingAI();
        if(Timer % 15 == 0)
        {
            Pull(5);
        }

        if(Timer % 4 == 0)
        {
            MakeBubble();
        }

        var rot = (NPC.Center - PullingPlayer.Center).ToRotation();
        NPC.rotation = Utils.AngleLerp(NPC.rotation, rot, 0.1f);
    }
    bool IsTooCloseToSurface(int maxTilesDown, bool allowPlatforms)
    {
        var pos = NPC.Bottom;
        for (var i = 0; i < maxTilesDown; i++)
        {
            var tilePos = pos.ToTileCoordinates();
            var tile = Framing.GetTileSafely(tilePos);// Main.tile[tilePos];
            if (!tile.HasTile && tile.LiquidAmount <= 0)
            {
                return true;
            }
            pos.Y -= 16;
        }
        return false;
    }

    bool IsTooCloseToSurface()
    {
        return IsTooCloseToSurface(4, false);
    }
    bool IsTooCloseToGround()
    {
        return NPC.IsGrounded(4, false);
    }
    void SwimmingMovement()
    {
        if (_swimTimer > 0)
        {
            _swimTimer--;

        }
        if (_swimTimer <= 0 && MultiplayerHelper.IsHost)
        {
            _swimDirection.X *= -1;
            _swimTimer = Rnd.Next(180, 360);
            _rotateSpeed = Rnd.NextFloat(-0.01f, 0.01f);
            NPC.netUpdate = true;
        }
        _swimDirection = _swimDirection.RotatedBy(_rotateSpeed);
        if (IsTooCloseToGround())
            _swimDirection = Vector2.Lerp(_swimDirection, new Vector2(0, -1), 0.1f);
        else if (IsTooCloseToSurface())
            _swimDirection = Vector2.Lerp(_swimDirection, new Vector2(0, 4), 0.1f);
        else
        {
            if (MathF.Abs(_swimDirection.Y) > 1f)
                _swimDirection.Y *= 0.96f;
        }
    }
    public override void SwimmingAI()
    {
        base.SwimmingAI();
        SwimmingMovement();

        //Alright, so we'll keep another timer for randomly changing the direction sometimes
        var swimVelocity = _swimDirection;
        swimVelocity.X *= 1.5f;
        swimVelocity *= _swimmingSpeed;
        NPC.velocity = Vector2.Lerp(NPC.velocity, swimVelocity, 0.1f);
        if (NPC.velocity.X < 0)
        {
            NPC.spriteDirection = -1;
        }
        else
        {
            NPC.spriteDirection = 1;
        }
        NPC.rotation = Utils.AngleLerp(NPC.rotation, 0, 0.1f);
        if (NPC.collideX && Timer >= 10)
        {
            Timer = 0;
            _swimDirection.X *= -1;
            NPC.netUpdate = true;
        }
    }

    public override void PanickingAI()
    {
        base.PanickingAI();
        _swimDirection.Y *= 0.8f;
    //    SwimmingMovement();
        NPC.velocity = Vector2.Lerp(NPC.velocity, _swimDirection * PanicSpeed, 0.1f);
        if (NPC.velocity.X < 0)
        {
            NPC.spriteDirection = -1;
        }
        else
        {
            NPC.spriteDirection = 1;
        }
        NPC.rotation = Utils.AngleLerp(NPC.rotation, 0, 0.1f);
        if (NPC.collideX && Timer >= 10)
        {
            Timer = 0;
            _swimDirection.X *= -1;
            NPC.netUpdate = true;
        }
        var playerClosestPlayer = PlayerHelper.FindClosestPlayer(NPC.Center, 512);
        if(playerClosestPlayer != null)
        {
            if(Vector2.Distance(NPC.Center, playerClosestPlayer.Center) < 128)
            {

                var dirToPlayer = (NPC.Center - playerClosestPlayer.Center).SafeNormalize(Vector2.Zero);
                NPC.velocity += dirToPlayer;
            }
        }
  
    }
}
