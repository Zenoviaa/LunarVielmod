using Stellamod.Assets;
using Stellamod.Core;
using Stellamod.Core.NPCHelpers;
using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using static Terraria.GameContent.Bestiary.IL_BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions;

namespace Stellamod.Content.Areas.WondrousDarkspace.NPCsWD.Critters;

public class DarkLilSpiderItem : ModItem
{

    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.DarkLilSpiderItem.KEY;
    public override void SetStaticDefaults()
    {
        ItemID.Sets.IsLavaBait[Type] = true; // While this item is not bait, this will require a lava bug net to catch.
        //1.4.5 i think
        //   ItemID.Sets.PlaceTileOnAltUse[Type] = true; // Places a critter anchor with right click
    }

    public override void SetDefaults()
    {
        // useStyle = 1;
        // autoReuse = true;
        // useTurn = true;
        // useAnimation = 15;
        // useTime = 10;
        // consumable = true;
        // makeNPC = 361;
        // noUseGraphic = true;
        // createTile = TileID.CritterAnchor;
        // value = Item.sellPrice(0, 0, 10); // Sell for 10 silver 

        // Cloning ItemID.Frog sets the preceding values
        Item.CloneDefaults(ItemID.Frog);
        Item.makeNPC = ModContent.NPCType<DarkLilSpider>();
        Item.value += Item.sellPrice(silver: 5); // Make this critter sell for 5 silver more than the normal frog
        Item.rare = ItemRarityID.Blue;
        Item.bait = 20;
    }
}

public class DarkLilSpider : ModNPC
{
    FastRandom Random
    {
        get
        {


            return new(NPC.whoAmI + SeedOffset);
          //  return field;
        }
    }
    Vector2 _gravity;
    enum AIState : byte
    {
        Idle,
        Crawl
    }
    enum Dir : byte
    {
       
        Right,
        Up,
        Left,
        Down,

    }
    const string ANIM_IDLE = "Idle";
    const string ANIM_CRAWL = "Crawl";
    float _alpha;
    Vector2 _wanderVelocity;
    float Glow => ExtraMath.Osc(0.25f, 0.7f, offset: NPC.whoAmI);
    ref float Timer => ref NPC.ai[0];
    AIState State
    {
        get => (AIState)NPC.ai[1];
        set => NPC.ai[1] = (float)value;
    }
     int SeedOffset => (int)NPC.ai[2];
    ref float SwapTimer => ref NPC.ai[3];
    Dir Direction
    {
        get => (Dir)NPC.ai[3];
        set => NPC.ai[3] = (float)value;
    }
    float IdleTime => 90;
    float CrawlTime => ExtraMath.Osc(90, 240, 0, NPC.whoAmI);
    public override string Texture => TextureRegistry.EmptyTexture;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        NPCSets.UseAseprite[Type] = true;
        NPC.StaticDefaultToCritter();
        this.AddToDarkspaceCritter();
        this.PreferLand();
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_wanderVelocity);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _wanderVelocity = reader.ReadVector2();
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        NPC.width = NPC.height = 16;
        NPC.lifeMax = 32;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.aiStyle = -1;
        NPC.noGravity = true;
        NPC.catchItem = ModContent.ItemType<DarkLilSpiderItem>();
        NPC.lavaImmune = true;
    }

    public override bool CanHitPlayer(Player target, ref int cooldownSlot)
    {
        return false;
    }

    private void FaceMovement()
    {
        if (NPC.velocity.X < 0 || NPC.velocity.Y < 0)
            NPC.spriteDirection = -1;
        else
            NPC.spriteDirection = 1;
    }

    private void FaceMovementReversed()
    {
        if (NPC.velocity.X < 0)
            NPC.spriteDirection = 1;
        else
            NPC.spriteDirection = -1;
    }

    public override void AI()
    {
        base.AI();
        _alpha = 1f;

        switch (State)
        {
            case AIState.Idle:
                AI_Idle();
                break;
            case AIState.Crawl:
                AI_Crawl();
                break;
        }
        NPC.noGravity = IsNearTile();

        NPC.DrawOrigin = new Vector2(15, 9);
        Lighting.AddLight(NPC.Center, Vector3.One * 0.25f);
    }

    void SwitchState(AIState state)
    {
        Timer = 0;
        State = state;
        NPC.netUpdate = true;
    }
    void AI_Idle()
    {
        Timer++;
        NPC.velocity *= 0.9F;
        NPC.PlayAnimationLooped(ANIM_IDLE);
        if (Timer >= IdleTime)
        {
            SwitchState(AIState.Crawl);
        }
    }

    void AI_OldCrawl()
    {
        var tiles = MoonUtils.GetAirTilesAroundTouchingAir(NPC.Center.ToTileCoordinates(), NPC.velocity);
        var down = MoonUtils.GetDownVectorCardinal(NPC.Center, 24);
        var nextTile = MoonUtils.NextAirTile(tiles, Random);
        var vel = (nextTile.World - NPC.Center).SafeNormalize(Vector2.Zero) * 2;

        NPC.velocity = Vector2.Lerp(NPC.velocity, vel, 0.1f);
        NPC.rotation = Utils.AngleLerp(NPC.rotation, down.ToRotation() - MathHelper.PiOver2, 0.2f);
        NPC.noGravity = tiles.Count != 0;

        //NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, _wanderVelocity.X, 0.1f);
        NPC.PlayAnimationLooped(ANIM_CRAWL);
        {
            var downNormal = down.SafeNormalize(Vector2.Zero);
            float threshold = 0.4F;
            bool isUpsideDown = Vector2.Dot(downNormal, -Vector2.UnitY) >= threshold;
            bool isLeftside = Vector2.Dot(downNormal, -Vector2.UnitX) >= threshold;
            bool isRightSide = Vector2.Dot(downNormal, Vector2.UnitY) >= threshold;
            bool isTopSide = Vector2.Dot(downNormal, Vector2.UnitY) >= threshold;

            bool isMovingRightUpsideDown = isUpsideDown && NPC.velocity.X > 0;
            bool isMovingLeftUp = isLeftside && NPC.velocity.Y < 0;
            bool isMovingRightDown = isRightSide && NPC.velocity.Y > 0;
            bool isMovingLeft = isTopSide && NPC.velocity.X < 0;
            if (isMovingRightUpsideDown || isMovingLeftUp || isMovingRightDown || isMovingLeft)
            {
                NPC.spriteDirection = -1;
            }
            else
            {
                NPC.spriteDirection = 1;
            }
        }
    }
    void AI_OldCrawlV2()
    {
        var down = MoonUtils.GetDownVectorCardinal(NPC.Center, 24);
        if (down != default)
            _oldDown = down;
        var downNormal = _oldDown.SafeNormalize(Vector2.Zero);
        var tileInFront = (NPC.Center + _wanderVelocity.SafeNormalize(Vector2.Zero) * 16).ToTileCoordinates();
        var tileUnderneath = (NPC.Center + downNormal * 16).ToTileCoordinates();
        NPC.velocity = Vector2.Lerp(NPC.velocity, _wanderVelocity, 0.1f);
        NPC.noGravity = IsNearTile();
        NPC.spriteDirection = 1;
        NPC.PlayAnimationLooped(ANIM_CRAWL);
        SwapTimer--;
        if (SwapTimer <= 0)
        {
            if (MoonUtils.QuickSolid(tileInFront.X, tileInFront.Y))
            {
                _wanderVelocity = _wanderVelocity.RotatedBy(-MathHelper.PiOver2);
                SwapTimer = 15;
            }
            else if (!MoonUtils.QuickSolid(tileUnderneath.X, tileUnderneath.Y))
            {
                _wanderVelocity = _wanderVelocity.RotatedBy(MathHelper.PiOver2);
                SwapTimer = 15;
            }

        }

    }

    bool IsNearTile()
    {
        var centerTile = NPC.Center.ToTileCoordinates();
        for (var i = -1; i <= 1; i++)
        {
            for (var j = -1; j <= 1; j++)
            {
                var t = centerTile + new Point(i, j);
                if (MoonUtils.QuickSolid(t.X, t.Y))
                {
                    return true;
                }
            }
        }
        return false;
    }
    Vector2 _oldDown;
    void AI_Crawl()
    {
        if (_wanderVelocity == default)
            _wanderVelocity = Vector2.UnitX * 3;
        Timer++;
        if (Timer == 1)
        {

        }
        var dirVec = Vector2.UnitX;
        switch (Direction)
        {
            case Dir.Right:
                dirVec = Vector2.UnitX;
                break;
            case Dir.Up:
                dirVec = -Vector2.UnitY;
                break;
            case Dir.Left:
                dirVec = -Vector2.UnitX;
                break;
            case Dir.Down:
                dirVec = Vector2.UnitY;
                break;
        }
        var tilePosInFront = (NPC.Center + dirVec * 16).ToTileCoordinates();

        var tileInFront = MoonUtils.QuickSolidNoSlope(tilePosInFront.X, tilePosInFront.Y);
        var nearTile = IsNearTile();
        switch (Direction)
        {
            case Dir.Right:
                dirVec = Vector2.UnitX;

                if (tileInFront)
                    Direction = Dir.Up;
                NPC.QuickStepUp();

                break;
            case Dir.Up:
                dirVec = -Vector2.UnitY;
                if (tileInFront)
                    Direction = Dir.Left;
                if (!nearTile)
                {
                    Direction = Dir.Right;
                }
 
                break;
            case Dir.Left:
                dirVec = -Vector2.UnitX;
                if (tileInFront)
                    Direction = Dir.Down;
                break;
            case Dir.Down:
                dirVec = Vector2.UnitY;
                if (tileInFront)
                    Direction = Dir.Right;
                break;
        }

        var targetVelocity = dirVec * 3;
        var targetRotation = dirVec.ToRotation();
        NPC.velocity = Vector2.Lerp(NPC.velocity, targetVelocity, 0.2f);
        NPC.rotation = Utils.AngleLerp(NPC.rotation, targetRotation, 0.1f);

        NPC.PlayAnimationLooped(ANIM_CRAWL);
        NPC.spriteDirection = 1;

        //FaceMovement();
        if (Timer >= CrawlTime)
        {
            SwitchState(AIState.Idle);
        }
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        NPC.DrawAnimator(spriteBatch, drawColor * _alpha);

        Color glowColor = Color.SkyBlue * Glow * 0.4f;
        glowColor.A = 0;
        NPC.DrawAnimator(spriteBatch, glowColor * _alpha);
        return false;
    }

    public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        base.PostDraw(spriteBatch, screenPos, drawColor);
        Texture2D glowCircle = AssetManager.GlowMask.SimpleGlowCircle.Value;
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureWhite(glowCircle);
        drawer.worldPosition = NPC.Center;
        drawer.color = Color.Blue * Glow * 0.2f * _alpha;
        drawer.color.A = 0;
        drawer.scale *= 0.15f;
        spriteBatch.Draw(drawer);
    }

    public override void HitEffect(NPC.HitInfo hit)
    {
        base.HitEffect(hit);
        DarkspaceEnemyCommon.HitAndDeathEffectsMini(NPC);
    }
}
