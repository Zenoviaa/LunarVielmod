using Stellamod.Content.Areas.SpringHills.Items;
using Stellamod.Core.FishingHarpoonSystem;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.NPCsSH;

public class ScaredyBlueFish : ASimpleFish
{
    Vector2 _swimDirection;
    float PanicSpeed => 13;
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.NPCs.ScaredyBlueFish.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_swimDirection);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _swimDirection = reader.ReadVector2();
    }

    public override IEnumerable<Item> GetFishingLoot()
    {
        yield return new Item(ModContent.ItemType<SpringWaterFishItem>(), 1);
    }

    public override void AI()
    {
        base.AI();
        if (_swimDirection == default(Vector2))
        {
            _swimDirection = new Vector2(1, 0);
        }
    }
    public override void HookSwimmingAI()
    {
        base.HookSwimmingAI();
        if (Timer % 15 == 0)
        {
            Pull(5);
        }

        if (Timer % 4 == 0)
        {
            MakeBubble();
        }

        var rot = (NPC.Center - PullingPlayer.Center).ToRotation();
        NPC.rotation = Utils.AngleLerp(NPC.rotation, rot, 0.1f);
    }

    public override void SwimmingAI()
    {
        base.SwimmingAI();
        NPC.velocity = Vector2.Lerp(NPC.velocity, _swimDirection, 0.1f);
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
        if (playerClosestPlayer != null)
        {
            if (Vector2.Distance(NPC.Center, playerClosestPlayer.Center) < 128)
            {

                var dirToPlayer = (NPC.Center - playerClosestPlayer.Center).SafeNormalize(Vector2.Zero);
                NPC.velocity += dirToPlayer;
            }
        }

    }
}
