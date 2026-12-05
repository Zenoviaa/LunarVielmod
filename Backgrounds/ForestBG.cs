using Stellamod.Content.Biomes;
using Stellamod.Common.Backgrounds;
using Stellamod.Common.Effects;
using Terraria;

namespace Stellamod.Backgrounds;

public class ForestBG : CustomBG
{
    public CustomBGLayer BleedLayer;
    public CustomBGLayer BackLayer;
    public CustomBGLayer MidLayer;
    public CustomBGLayer FrontLayer;

    public float FarParallax => 0.08f;
    public float MidParallax => 0.11f;
    public float CloseParallax => 0.13f;

    private void AddFarLayer()
    {
        BackLayer = new CustomBGLayer();
        BackLayer.SetTexture("Assets/Textures/Backgrounds/ForestFar");
        BackLayer.Parallax = FarParallax;
        BackLayer.DrawOffset = Vector2.Zero;
        AddLayer(BackLayer);

    }

    private void AddMidLayer()
    {
        MidLayer = new CustomBGLayer();
        MidLayer.SetTexture("Assets/Textures/Backgrounds/ForestMid");
        MidLayer.Parallax = MidParallax;
        MidLayer.DrawOffset = Vector2.Zero;
        AddLayer(MidLayer);
    }

    private void AddCloseLayer()
    {
        FrontLayer = new CustomBGLayer();
        FrontLayer.SetTexture("Assets/Textures/Backgrounds/ForestFront");
        FrontLayer.Parallax = CloseParallax;
        FrontLayer.DrawOffset = Vector2.Zero;
        AddLayer(FrontLayer);
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        DrawScale = 1f;
        AddFarLayer();
        AddMidLayer();
        AddCloseLayer();

        BleedLayer = new CustomBGLayer();
        BleedLayer.SetTexture("Assets/Textures/Backgrounds/ForestUnderground");
        BleedLayer.Parallax = CloseParallax;
        BleedLayer.DrawOffset = new Vector2(0, BleedLayer.Texture.Size().Y * DrawScale * 2);
        AddLayer(BleedLayer);
    }

    public override bool IsActive()
    {
        FrontLayer.Parallax = CloseParallax;
        DrawScale = 1f;
        DrawOffset = new Vector2(0, 400);
        ParallaxYFactor = 0.35f;

        BiomePlayer biomePlayer = Main.LocalPlayer.GetModPlayer<BiomePlayer>();
        bool isActive = biomePlayer.ZoneForest || biomePlayer.ZoneSpringHills || biomePlayer.ZoneEveroseVillage || Main.LocalPlayer.GetModPlayer<MyPlayer>().ZoneVillage;
        return isActive;
    }
}
