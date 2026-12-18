using Stellamod.Content.Areas.WaterSide.BossesWS;
using Stellamod.Content.Biomes;
using Stellamod.Core.Particles;
using Stellamod.Visual.Particles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.WaterSide;

public class LeviathanHornBubblePlayer : ModPlayer
{
    public float bubbleTimer;
    public override void PostUpdateEquips()
    {
        base.PostUpdateEquips();
        if (bubbleTimer <= 0)
            return;
        bubbleTimer--;
        if (bubbleTimer % 8 == 0)
        {
            Vector2 pos = Player.Center;
            pos.X += Player.direction * 24;
            pos += MRand.NextVector2Circular(32, 32);

            PS.HarmonicBubble.Spawn(new()
            {
                position = pos,
                color = Color.White * 0.7F,
                timeLeft = 360,
                scale = MRand.NextFloat(0.3f, 0.6f),
                velocity = new Vector2(0, -9.2f)
            });
        }
        if (bubbleTimer == 0)
        {
            NPCUtilities.SpawnNPCFromClient(Player.Center + new Vector2(-700, -700), ModContent.NPCType<LeviathanEel>());
        }
    }
}

public class LeviathanHorn : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Items.LeviathanHorn.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.useTime = Item.useAnimation = 120;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.UseSound = AssetReferences.Assets.Sounds.LeviathanEel.LeviBigSmokeHorn.Asset;
        Item.rare = ModContent.RarityType<ShopRarity>();
    }

    public override Vector2? HoldoutOffset()
    {
        return new Vector2(0, 16);
    }
    public override bool CanUseItem(Player player)
    {
        if (!player.ZoneDeepBelowCoralways)
            return false;
        if (NPC.AnyNPCs(ModContent.NPCType<LeviathanEel>()))
            return false;
        return base.CanUseItem(player);
    }

    public override bool? UseItem(Player player)
    {

        player.GetModPlayer<LeviathanHornBubblePlayer>().bubbleTimer = 120;
        return true;
    }
}
