using System;
using Terraria;

namespace Stellamod.Core.WitchySystem;

public class PotionLiquidRenderer
{
    float BackLiquidTimeOffset => 2.4f;
    float BaseFrequency => 0.6f;
    float BaseSpeed => 2f;
    float Size => 528;
    public Vector2[] metaballs = new Vector2[40];
    public Vector2[] backMetaballs = new Vector2[40];

    public Vector2[] manaMetaballs = new Vector2[40];
    public Vector2[] manaBackMetaballs = new Vector2[40];

    public float waveAmplitude;
    public float waveFrequency;
    public Color? OverrideBloodColor = null;
    public Color? OverrideDarkBloodColor = null;
    public Color BloodColor
    {
        get
        {
            if (OverrideBloodColor.HasValue)
                return OverrideBloodColor.Value;
            return Main.LocalPlayer.GetModPlayer<PotionHealthPlayer>().bloodColor;
        }
    }
    public Color DarkBloodColor
    {
        get
        {
            if (OverrideDarkBloodColor.HasValue)
                return OverrideDarkBloodColor.Value;
            return Main.LocalPlayer.GetModPlayer<PotionHealthPlayer>().darkBloodColor;
        }
    }
    public void SimulateManaBackWithInitialPotions(Vector2[] referencePoints, Vector2 topLeft, Vector2 size)
    {
        // Main.NewText(size);
        float t = Main.GlobalTimeWrappedHourly;
        for (var i = 0; i < referencePoints.Length && i < manaBackMetaballs.Length; i++)
        {
            ref var rp = ref referencePoints[i];
            var offset = (rp - topLeft);

            ref var metaball = ref manaBackMetaballs[i];
            var targetX = (offset.X / Size) + (MathF.Cos(BackLiquidTimeOffset + t * BaseSpeed + offset.Y * BaseFrequency * waveFrequency) * waveAmplitude);
            var targetY = (offset.Y / Size) + (MathF.Sin(BackLiquidTimeOffset + t * BaseSpeed + offset.X * BaseFrequency * waveFrequency) * waveAmplitude);

            metaball.X = MathHelper.Lerp(metaball.X, targetX, 0.1F);
            metaball.Y = MathHelper.Lerp(metaball.Y, targetY, 0.1F);
        }
    }
    public void SimulateManaWithInitialPotions(Vector2[] referencePoints, Vector2 topLeft, Vector2 size)
    {
        for (var i = 0; i < referencePoints.Length && i < manaMetaballs.Length; i++)
        {
            ref var rp = ref referencePoints[i];
            var offset = (rp - topLeft);

            ref var metaball = ref manaMetaballs[i];
            var targetX = (offset.X / Size) + (MathF.Cos(Main.GlobalTimeWrappedHourly * BaseSpeed + offset.Y * BaseFrequency * waveFrequency) * waveAmplitude);
            var targetY = (offset.Y / Size) + (MathF.Sin(Main.GlobalTimeWrappedHourly * BaseSpeed + offset.X * BaseFrequency * waveFrequency) * waveAmplitude);
            metaball.X = MathHelper.Lerp(metaball.X, targetX, 0.1F);
            metaball.Y = MathHelper.Lerp(metaball.Y, targetY, 0.1F);
        }
    }
    public void SimulateBackWithInitialPotions(Vector2[] referencePoints, Vector2 topLeft, Vector2 size)
    {
        // Main.NewText(size);
        float t = Main.GlobalTimeWrappedHourly;
        for (var i = 0; i < referencePoints.Length && i < backMetaballs.Length; i++)
        {
            ref var rp = ref referencePoints[i];
            var offset = (rp - topLeft);

            ref var metaball = ref backMetaballs[i];
            var targetX = (offset.X / Size) + (MathF.Cos(BackLiquidTimeOffset + t * BaseSpeed + offset.Y * BaseFrequency * waveFrequency) * waveAmplitude);
            var targetY = (offset.Y / Size) + (MathF.Sin(BackLiquidTimeOffset + t * BaseSpeed + offset.X * BaseFrequency * waveFrequency) * waveAmplitude);

            metaball.X = MathHelper.Lerp(metaball.X, targetX, 0.1F);
            metaball.Y = MathHelper.Lerp(metaball.Y, targetY, 0.1F);
        }
    }
    public void SimulateWithInitialPotions(Vector2[] referencePoints, Vector2 topLeft, Vector2 size)
    {
        for (var i = 0; i < referencePoints.Length && i < metaballs.Length; i++)
        {
            ref var rp = ref referencePoints[i];
            var offset = (rp - topLeft);

            ref var metaball = ref metaballs[i];
            var targetX = (offset.X / Size) + (MathF.Cos(Main.GlobalTimeWrappedHourly * BaseSpeed + offset.Y * BaseFrequency * waveFrequency) * waveAmplitude);
            var targetY = (offset.Y / Size) + (MathF.Sin(Main.GlobalTimeWrappedHourly * BaseSpeed + offset.X * BaseFrequency * waveFrequency) * waveAmplitude);
            metaball.X = MathHelper.Lerp(metaball.X, targetX, 0.1F);
            metaball.Y = MathHelper.Lerp(metaball.Y, targetY, 0.1F);
        }
    }
    public void Simulate()
    {
        //      SimulateBack();
        //SimulateFront();
    }


    public void RenderReserveMana(SpriteBatch spriteBatch, Vector2 pos)
    {
        var noiseTex = AssetReferences.Assets.Textures.UI.Witchy.PotionLiquid.Asset;
        var ditherTex = AssetReferences.Assets.Dithering.Dither8x8DoubleScaled.Asset;
        if (!noiseTex.IsLoaded || !ditherTex.IsLoaded)
        {
            return;
        }
        var manaColor = new Color(48, 64, 236);

        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(noiseTex, pos + Main.screenPosition) with
        {
            drawOrigin = Vector2.Zero,
            color = Color.Lerp(Color.Aqua, Color.Black, 0.3f)
        };

        var noMaskPass = AssetReferences.Assets.Effects.Generic.LiquidHealth.NoMaskPotionLiquid.CreateNoMaskPass();
        noMaskPass.Parameters.time = Main.GlobalTimeWrappedHourly + BackLiquidTimeOffset;
        noMaskPass.Parameters.outsideColor = Color.White.ToVector4();
        noMaskPass.Parameters.insideColor = Color.Lerp(Color.DarkBlue, Color.Black, 0.25f).ToVector4();
        noMaskPass.Parameters.metaballRadius = 0.19F;
        noMaskPass.Parameters.metaballStrength = 0.05f;
        noMaskPass.Parameters.metaballs = manaBackMetaballs;
        noMaskPass.Parameters.outlineColor = Color.Lerp(Color.Aqua, Color.White, 0.3f).ToVector4();
        noMaskPass.Parameters.spriteSize = noiseTex.Size();
        noMaskPass.Parameters.noiseTexelSize = ditherTex.GetTexelSize();
        noMaskPass.Parameters.noiseSampler = new()
        {
            Texture = ditherTex.Value,
            Sampler = SamplerState.LinearWrap
        };
        noMaskPass.Apply();

        var d2 = drawer with { spriteEffects = SpriteEffects.None };
        drawer.worldPosition.Y -= 16;

        var startParameters = SpritebatchParams.UI with
        {
            sortMode = SpriteSortMode.Deferred,
            effect = noMaskPass.Shader,
            samplerState = SamplerState.LinearWrap,
        };
        spriteBatch.Begin(startParameters);
        spriteBatch.Draw(drawer);
        spriteBatch.End();

        var pass = AssetReferences.Assets.Effects.Generic.LiquidHealth.PotionLiquid.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly + BackLiquidTimeOffset;
        pass.Parameters.outsideColor = Color.White.ToVector4();
        pass.Parameters.insideColor = Color.Lerp(Color.DarkBlue, Color.Black, 0.25f).ToVector4();
        pass.Parameters.metaballRadius = 0.19F;
        pass.Parameters.metaballStrength = 0.05f;
        pass.Parameters.metaballs = manaMetaballs;
        pass.Parameters.outlineColor = Color.Lerp(Color.Aqua, Color.White, 0.3f).ToVector4();

        pass.Parameters.spriteSize = noiseTex.Size();
        pass.Parameters.noiseTexelSize = ditherTex.GetTexelSize();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.metaballs = metaballs;
        pass.Parameters.noiseSampler = new()
        {
            Texture = ditherTex.Value,
            Sampler = SamplerState.LinearWrap
        };
        pass.Apply();
        startParameters.effect = pass.Shader;
        spriteBatch.Begin(startParameters);
        spriteBatch.Draw(d2);
        spriteBatch.End();
    }
    public void Render(SpriteBatch spriteBatch, Vector2 pos)
    {
        var noiseTex = AssetReferences.Assets.Textures.UI.Witchy.PotionLiquid.Asset;
        var ditherTex = AssetReferences.Assets.Dithering.Dither8x8DoubleScaled.Asset;
        if(!noiseTex.IsLoaded || !ditherTex.IsLoaded)
        {
            return;
        }
        var manaColor = new Color(48, 64, 236);

        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(noiseTex, pos + Main.screenPosition) with
        {
            drawOrigin = Vector2.Zero,
            color = Color.Lerp(DarkBloodColor, Color.Black, 0.3f)
        };

        var noMaskPass = AssetReferences.Assets.Effects.Generic.LiquidHealth.NoMaskPotionLiquid.CreateNoMaskPass();
        noMaskPass.Parameters.time = Main.GlobalTimeWrappedHourly + BackLiquidTimeOffset;
        noMaskPass.Parameters.outsideColor = Color.White.ToVector4();
        noMaskPass.Parameters.insideColor = Color.Lerp(DarkBloodColor, Color.Black, 0.25f).ToVector4();
        noMaskPass.Parameters.metaballRadius = 0.19F;
        noMaskPass.Parameters.metaballStrength = 0.05f;
        noMaskPass.Parameters.metaballs = backMetaballs;
        noMaskPass.Parameters.outlineColor = Color.Lerp(BloodColor, Color.White, 0.3f).ToVector4();
        noMaskPass.Parameters.spriteSize = noiseTex.Size();
        noMaskPass.Parameters.noiseTexelSize = ditherTex.GetTexelSize();
        noMaskPass.Parameters.noiseSampler = new()
        {
            Texture = ditherTex.Value,
            Sampler = SamplerState.LinearWrap
        };
        noMaskPass.Apply();

        var d2 = drawer with { spriteEffects = SpriteEffects.None };
        drawer.worldPosition.Y -= 16;

        var startParameters = SpritebatchParams.UI with
        {
            sortMode = SpriteSortMode.Immediate,
            effect = noMaskPass.Shader,
            samplerState = SamplerState.LinearWrap,
        };
        spriteBatch.Begin(startParameters);
        spriteBatch.Draw(drawer);
        spriteBatch.End();

        var pass = AssetReferences.Assets.Effects.Generic.LiquidHealth.PotionLiquid.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly + BackLiquidTimeOffset;
        pass.Parameters.outsideColor = Color.White.ToVector4();
        pass.Parameters.insideColor = Color.Lerp(DarkBloodColor, Color.Black, 0.25f).ToVector4();
        pass.Parameters.metaballRadius = 0.19F;
        pass.Parameters.metaballStrength = 0.05f;
        pass.Parameters.metaballs = backMetaballs;
        pass.Parameters.outlineColor = Color.Lerp(BloodColor, Color.White, 0.3f).ToVector4();

        pass.Parameters.spriteSize = noiseTex.Size();
        pass.Parameters.noiseTexelSize = ditherTex.GetTexelSize();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.metaballs = metaballs;
        pass.Parameters.noiseSampler = new()
        {
            Texture = ditherTex.Value,
            Sampler = SamplerState.LinearWrap
        };
        pass.Apply();
        startParameters.effect = pass.Shader;
        spriteBatch.Begin(startParameters);
        spriteBatch.Draw(d2);
        spriteBatch.End();
    }
}
