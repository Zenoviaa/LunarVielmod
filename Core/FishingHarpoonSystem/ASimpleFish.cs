using Newtonsoft.Json.Linq;
using Stellamod.Content.Areas.WaterSide.NPCsWS;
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
        PanicSwim,
        HookSwim,
    }


    float _pullBackSpeed;
    protected ref float Timer => ref NPC.ai[0];
    AIState State
    {
        get => (AIState)NPC.ai[1];
        set => NPC.ai[1] = (float)value;
    }

    ref float TooStrong => ref NPC.ai[2];
    public Player PullingPlayer => Main.player[(int)NPC.ai[3]];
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

        if(_pullBackSpeed > 0)
        {
            _pullBackSpeed *= 0.85f;
            var pullingPlayer = PullingPlayer;
            var harpooningPlayer = pullingPlayer.GetModPlayer<HarpooningPlayer>();
            ref var harpoonedPosition = ref harpooningPlayer.harpoonedPosition;
            var dirToPlayer = (PullingPlayer.Center - NPC.Center);
            dirToPlayer = dirToPlayer.SafeNormalize(Vector2.Zero);
            dirToPlayer = -dirToPlayer;
            harpoonedPosition = harpoonedPosition.MoveTowards(NPC.Center + dirToPlayer * 8, _pullBackSpeed);
        }

        switch (State)
        {
            case AIState.Swim:
                AI_Swim();
                break;
            case AIState.PanicSwim:
                AI_PanicSwim();
                break;
            case AIState.HookSwim:
                AI_HookSwim();
                break;
        }
        Lighting.AddLight(NPC.Center, new Vector3(0.8F));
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
    public virtual void SwimmingAI() { }
    public virtual void PanickingAI() { }
    public virtual void HookSwimmingAI() { }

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
    protected void Pull(float pullAmount)
    {
        var pullingPlayer = PullingPlayer;

        var dist = Vector2.Distance(NPC.Center, pullingPlayer.Center);
        if(dist < 384)
            _pullBackSpeed = pullAmount;
        else
        {
            BreakLine();
        }
    }
    protected void MakeBubble()
    {
        var pos = NPC.Center;
        pos += Rnd.NextVector2Circular(24, 24);
        PS.HarmonicBubble.Spawn(new()
        {
            position = pos,
            scale = 0.27f,
            color = Color.White,
            timeLeft = 60,
            velocity = -NPC.velocity.SafeNormalize(Vector2.Zero)
        });
    }
    void BreakLine()
    {
        TooStrong = 1;
        SwitchState(AIState.Swim);
     
    }

    void AI_HookSwim()
    {
        Timer++;
        if(NPC.wet)
            HookSwimmingAI();
        NPC.spriteDirection = NPC.Center.X < PullingPlayer.Center.X ? -1 : 1;
        var harpooningPlayer = PullingPlayer.GetModPlayer<HarpooningPlayer>();
        if (harpooningPlayer.harpooningTimer <= 0)
        {
            SwitchState(AIState.Swim);
        }
    }
    void AI_Swim()
    {

        Timer++;
        
        SwimmingAI();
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
                scale = 0.3f,
                color = Color.White,
                timeLeft = 60,
                velocity = -NPC.velocity.SafeNormalize(Vector2.Zero)
            });
        }
        PanickingAI();
        if (!IsDangerNearby())
        {
            SwitchState(AIState.Swim);
        }
        if (TooStrong == 2)
            SwitchState(AIState.HookSwim);
    }

    void Draw(SpriteBatch sb)
    {
        var drawer = SpritebatchDrawer.FromNPC(NPC);
        if (NPC.spriteDirection == -1 && State == AIState.HookSwim)
            drawer.rotation -= MathHelper.Pi;
        sb.Draw(drawer);
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        ModContent.GetInstance<HarmonicFishRenderer>().QueueDraw(Draw);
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
