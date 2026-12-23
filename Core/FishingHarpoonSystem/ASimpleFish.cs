using Stellamod.Core.Particles;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.FishingHarpoonSystem;

public abstract class ASimpleFish : ModNPC, 
    IHookable
{
    enum AIState
    {
        Swim,
        PanicSwim
    }
    Vector2 _swimDirection;
    float PanicSpeed => 13;
    ref float Timer => ref NPC.ai[0];
    AIState State
    {
        get => (AIState)NPC.ai[1];
        set => NPC.ai[1] = (float)value;
    }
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
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        NPCID.Sets.SwimmingFish[Type] = true;
        NPCID.Sets.TrailCacheLength[Type] = 8;
        NPCID.Sets.TrailingMode[Type] = 0;
        NPCID.Sets.SpawnStyle[Type] = SpawnStyle.OnlyInWater;
        this.AddToSpringCavesFish();
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        NPC.defense = 8;
        NPC.damage = 1;
        NPC.width = 32;
        NPC.height = 32;
        NPC.lifeMax = 80;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.noGravity = true;
    }

    public override bool CanBeHitByNPC(NPC attacker)
    {
        return false;
    }
    public override bool CanHitPlayer(Player target, ref int cooldownSlot)
    {
        return false;
    }
    public override void AI()
    {
        base.AI();
        if (_swimDirection == default(Vector2))
        {
            _swimDirection = new Vector2(1, 0);
        }

        switch (State)
        {
            case AIState.Swim:
                AI_Swim();
                break;
            case AIState.PanicSwim:
                AI_PanicSwim();
                break;
        }
    }

    void SwitchState(AIState state)
    {
        if (MultiplayerHelper.IsHost)
        {
            Timer = 0;
            State = state;
            NPC.netUpdate = true;
        }

    }

    public abstract IEnumerable<Item> GetFishingLoot();

    bool IsDangerNearby()
    {
        foreach(var player in Main.ActivePlayers)
        {
            if(player.wet && Vector2.DistanceSquared(NPC.Center, player.Center) < 384 * 384)
            {
                return true;
            }
            if (player.GetModPlayer<HarpooningPlayer>().harpooningTimer > 0)
            {
                return true;
            }
        }
        return false;
    }
    void AI_Swim()
    {

        Timer++;
        NPC.velocity = Vector2.Lerp(NPC.velocity, _swimDirection, 0.1f);
        if(NPC.velocity.X < 0)
        {
            NPC.spriteDirection = -1;
        }
        else
        {
            NPC.spriteDirection = 1;
        }
        NPC.rotation = 0;
        if (NPC.collideX && Timer >= 10)
        {
            Timer = 0;
            _swimDirection.X *= -1;
            NPC.netUpdate = true;
        }
        if (IsDangerNearby())
        {
            SwitchState(AIState.PanicSwim);
        }
    }

    void AI_PanicSwim()
    {
        Timer++;
        if(Timer < 18 && Timer % 3 == 0)
        {
            var pos = NPC.Center;
            pos += Rnd.NextVector2Circular(24, 24);
            PS.HarmonicBubble.Spawn(new()
            {
                position = pos,
                scale = 0.7f,
                color = Color.White,
                timeLeft = 60,
                velocity = -NPC.velocity.SafeNormalize(Vector2.Zero)
            });
        }

        NPC.velocity = Vector2.Lerp(NPC.velocity, _swimDirection * PanicSpeed, 0.1f);
        if (NPC.velocity.X < 0)
        {
            NPC.spriteDirection = -1;
        }
        else
        {
            NPC.spriteDirection = 1;
        }
        NPC.rotation = 0;
        if (NPC.collideX && Timer >= 10)
        {
            Timer = 0;
            _swimDirection.X *= -1;
            NPC.netUpdate = true;
        }
        if (!IsDangerNearby())
        {
            SwitchState(AIState.Swim);
        }
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        var drawer = SpritebatchDrawer.FromNPC(NPC);
        spriteBatch.Draw(drawer);
        return false;
    }
    public void ReelIn()
    {
        if (MultiplayerHelper.IsHost)
        {
            foreach (var item in GetFishingLoot())
            {
                int itemIndex = Item.NewItem(NPC.GetSource_FromThis(), NPC.getRect(),
                            item.type, item.stack);
                if(Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, itemIndex, 1f);
            }
        }
    
        NPC.active = false;
        //throw new NotImplementedException();
    }
}
