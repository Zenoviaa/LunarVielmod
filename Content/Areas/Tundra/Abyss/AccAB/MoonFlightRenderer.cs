using ReLogic.Content;
using Stellamod.Assets;
using Stellamod.Core.Shaders;
using Stellamod.Content.Areas.Tundra.MoonspiralTower.VerliaBoss;
using Stellamod.Core.Palettes;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Tundra.Abyss.AccAB;

[Autoload(Side = ModSide.Client)]
public class MoonFlightRenderer : ModSystem
{
    private Player _renderPlayer;
    private Asset<Texture2D> _wingTextureAsset;
    private Asset<Texture2D> _wingOutlineTextureAsset;
    private Asset<Texture2D> _wingTextureAsset2;
    public LazyRenderTargetProvider moonFlightRT = new LazyRenderTargetProvider(() => RenderTargetParameters.DefaultScreenTarget with { Width = 256, Height = 256 });
    public LazyRenderTargetProvider moonFlightSwapRT = new LazyRenderTargetProvider(() => RenderTargetParameters.DefaultScreenTarget with { Width = 256, Height = 256 });
    public override void OnModLoad()
    {
        base.OnModLoad();
        PrepareRenderTargetDrawsSystem.OnRenderTargetDrawsReady += RenderWings;
    }

    private void RenderWings()
    {
        bool shouldDrawMoonflight = false;
        foreach (var player in Main.ActivePlayers)
        {           
            if (player.GetModPlayer<FastFlightPlayer>().hasMoonFlight)
            {
                shouldDrawMoonflight = true;
                break;
            }
        }
        if (!shouldDrawMoonflight)
            return;

        string texture = ModContent.GetInstance<Verlia>().Texture;
        _wingTextureAsset ??= ModContent.Request<Texture2D>(texture + "_Wing");
        _wingOutlineTextureAsset ??= ModContent.Request<Texture2D>(texture + "_WingOutline");
        _wingTextureAsset2 ??= ModContent.Request<Texture2D>(texture + "_WingSprite");

        GraphicsDevice gDevice = Main.graphics.GraphicsDevice;
        gDevice.SetRenderTarget(moonFlightRT);
        gDevice.Clear(Color.Transparent);

        SpriteBatch spriteBatch = Main.spriteBatch;



        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null);
        foreach (var player in Main.ActivePlayers)
        {
            _renderPlayer = player;
            if (player.GetModPlayer<FastFlightPlayer>().hasMoonFlight)
            {
                DrawWings(spriteBatch, Vector2.Zero, Color.White);
            }
        }
        spriteBatch.End();

        gDevice.SetRenderTarget(moonFlightSwapRT);
        gDevice.Clear(Color.Transparent);

        PalettizerShader palettizerShader = PalettizerShader.Instance;
        palettizerShader.PaletteTexture = PaletteAssets.FromPaletteFile(PaletteAssets.MOONSPIRALTOWER).Value.ColorAtlas;//PaletteHelper.GetColorSpectrum("MoonspiralTower.pal");
        palettizerShader.Progress = 1f;
        palettizerShader.ImageSize = new Vector2(131, 312) * 4f;
        palettizerShader.DitherAlpha = 0.125f;
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, palettizerShader.Effect);
        spriteBatch.Draw(moonFlightRT, Vector2.Zero, Color.White);
        spriteBatch.End();
        gDevice.SetRenderTarget(null);
    }

    private float HeightOffset
    {
        get
        {
            return 0;
        }
    }

    private float WingOffset
    {
        get
        {
            return -12;
        }
    }

    private float WingVelocity
    {
        get
        {
            return 15;
        }
    }
    private Vector2 LeftWingScale
    {
        get
        {
            Vector2 leftWingScale = Vector2.One;
            leftWingScale.X = MathHelper.Lerp(1f, 0.3f, EasingFunction.Clamp(_renderPlayer.velocity.X / -WingVelocity));
            return leftWingScale;
        }
    }
    private float LeftWingRotation
    {
        get
        {
            float rot = MathHelper.Lerp(0, MathHelper.ToRadians(12), EasingFunction.Clamp(_renderPlayer.velocity.X / -WingVelocity));
            return rot;
        }
    }
    private Vector2 RightWingScale
    {
        get
        {
            Vector2 leftWingScale = Vector2.One;
            leftWingScale.X = MathHelper.Lerp(1f, 0.3f, EasingFunction.Clamp(_renderPlayer.velocity.X / WingVelocity));
            return leftWingScale;
        }
    }
    private float RightWingRotation
    {
        get
        {
            float rot = MathHelper.Lerp(0, MathHelper.ToRadians(-12), EasingFunction.Clamp(_renderPlayer.velocity.X / -WingVelocity));
            return rot;
        }
    }

    private Vector2 GetDrawPosition()
    {
        return Main.screenPosition + moonFlightRT.Size * 0.5f;
    }

    private void DrawWings_Inner(SpriteBatch spriteBatch)
    {

        float degrees = -MathHelper.Lerp(8, 15, ExtraMath.Osc(0f, 1f, speed: 3));
        SpritebatchDrawer glowDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetManager.GlowMask.SimpleGlowCircle, _renderPlayer.Center);
        glowDrawer.color = Color.DeepSkyBlue * 0.4f;
        glowDrawer.color.A = 0;
        glowDrawer.scale.Y *= 0.66f;
        glowDrawer.scale *= 0.6f;
        glowDrawer.rotation = MathHelper.ToRadians(degrees);

        glowDrawer.drawOrigin = new Vector2(AssetManager.GlowMask.SimpleGlowCircle.Width() * 0.2f, AssetManager.GlowMask.SimpleGlowCircle.Height() * 0.5f);
        spriteBatch.Draw(glowDrawer);

        glowDrawer.rotation = MathHelper.ToRadians(-degrees);
        glowDrawer.drawOrigin.X = glowDrawer.texture.Size().X - glowDrawer.drawOrigin.X;
        spriteBatch.Draw(glowDrawer);

        SpritebatchDrawer wingDrawer = SpritebatchDrawer.FromTextureGetLightingColor(_wingTextureAsset, GetDrawPosition());
        wingDrawer.LeftCenterOrigin();
        wingDrawer.drawOrigin.X += WingOffset;
        // wingDrawer.drawOrigin.X = WingOffset;
        wingDrawer.worldPosition.Y -= HeightOffset;
        wingDrawer.color = Color.DarkBlue;

        wingDrawer.scale = RightWingScale;
        wingDrawer.rotation = MathHelper.ToRadians(degrees) + RightWingRotation;
        spriteBatch.Draw(wingDrawer);

        wingDrawer.scale = LeftWingScale;
        wingDrawer.rotation = MathHelper.ToRadians(-degrees) + LeftWingRotation;
        wingDrawer.drawOrigin.X = wingDrawer.texture.Size().X - wingDrawer.drawOrigin.X;
        wingDrawer.spriteEffects = SpriteEffects.FlipHorizontally;
        spriteBatch.Draw(wingDrawer);
    }

    private void DrawWings(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        VerlianWingsShader wingShader = VerlianWingsShader.Instance;
        wingShader.BloomColorStart = Color.White;
        wingShader.BloomColorEnd = Color.Lerp(Color.Lerp(Color.Blue, Color.Black, 0.5f), Color.DarkBlue, ExtraMath.Osc(0f, 1f, speed: 2));
        wingShader.PerlinNoiseTexture = AssetManager.Noise.Whirly.Value;
        wingShader.ScrollingTexture = TrailRegistry.WaterTrail.Value;
        wingShader.DistortionStrength = 0.15f;
        wingShader.MaskSize = _wingTextureAsset.Size();
        wingShader.Frequency = 1f;
        wingShader.Tiling = Vector2.One * 2.5f;
        wingShader.ScrollOffset = new Vector2(-Main.GlobalTimeWrappedHourly * 0.4f, 0.0f);
        DrawWings_Inner(spriteBatch);

        float degrees = -MathHelper.Lerp(8, 15, ExtraMath.Osc(0f, 1f, speed: 3));
        spriteBatch.End();
        spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, wingShader.Effect);

        SpritebatchDrawer wingDrawer;

        //Draw main wings
        wingDrawer = SpritebatchDrawer.FromTextureGetLightingColor(_wingTextureAsset, GetDrawPosition());
        wingDrawer.LeftCenterOrigin();
        wingDrawer.drawOrigin.X += WingOffset;
        wingDrawer.worldPosition.Y -= HeightOffset;
        wingDrawer.color = Color.Lerp(Color.White, Color.Black, 0.5f) * 0.5f;
        wingDrawer.rotation = MathHelper.ToRadians(degrees) + RightWingRotation;
        wingDrawer.scale = RightWingScale;
        spriteBatch.Draw(wingDrawer);

        wingDrawer.rotation = MathHelper.ToRadians(-degrees) + LeftWingRotation;
        wingDrawer.drawOrigin.X = wingDrawer.texture.Size().X - wingDrawer.drawOrigin.X;
        wingDrawer.scale = LeftWingScale;
        wingDrawer.spriteEffects = SpriteEffects.FlipHorizontally;
        spriteBatch.Draw(wingDrawer);

        //Draw stars in wings
        spriteBatch.End();
        spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, wingShader.Effect);

        wingShader.Tiling = Vector2.One * 16f;
        wingShader.ScrollingTexture = ModContent.Request<Texture2D>("Stellamod/Assets/NoiseTextures/BlurryPerlinNoise2").Value;
        wingDrawer = SpritebatchDrawer.FromTextureGetLightingColor(_wingTextureAsset, GetDrawPosition());
        wingDrawer.LeftCenterOrigin();
        wingDrawer.drawOrigin.X += WingOffset;
        wingDrawer.worldPosition.Y -= HeightOffset;
        wingDrawer.color = Color.Lerp(Color.White, Color.Black, 0.35f) * 0.6f;
        wingDrawer.color.A = 0;
        wingDrawer.scale = RightWingScale;
        wingDrawer.rotation = MathHelper.ToRadians(degrees) + RightWingRotation;
        spriteBatch.Draw(wingDrawer);

        wingDrawer.rotation = MathHelper.ToRadians(-degrees) + LeftWingRotation;
        wingDrawer.drawOrigin.X = wingDrawer.texture.Size().X - wingDrawer.drawOrigin.X;
        wingDrawer.spriteEffects = SpriteEffects.FlipHorizontally;
        wingDrawer.scale = LeftWingScale;
        spriteBatch.Draw(wingDrawer);



        wingShader.BloomColorEnd = Color.White;
        wingDrawer = SpritebatchDrawer.FromTextureGetLightingColor(_wingOutlineTextureAsset, GetDrawPosition());

        wingDrawer.LeftCenterOrigin();
        wingDrawer.drawOrigin.X += WingOffset;
        wingDrawer.worldPosition.Y -= HeightOffset;
        wingDrawer.color = Color.White;
        wingDrawer.scale = RightWingScale;
        wingDrawer.rotation = MathHelper.ToRadians(degrees) + RightWingRotation;
        spriteBatch.Draw(wingDrawer);

        wingDrawer.rotation = MathHelper.ToRadians(-degrees) + LeftWingRotation;
        wingDrawer.drawOrigin.X = wingDrawer.texture.Size().X - wingDrawer.drawOrigin.X;
        wingDrawer.spriteEffects = SpriteEffects.FlipHorizontally;
        wingDrawer.scale = LeftWingScale;
        spriteBatch.Draw(wingDrawer);

        spriteBatch.End();
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null);
    }
}
