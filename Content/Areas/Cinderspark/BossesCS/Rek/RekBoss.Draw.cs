using ReLogic.Content;
using Stellamod.Assets;
using Stellamod.Common.Shaders;
using Stellamod.Content.Areas.Tundra.Abyss.TilesAB;
using Stellamod.Common.InverseKinematics;
using Stellamod.Common.Pixelation;
using Stellamod.Common.Rendering.RTs;
using Stellamod.Effects.GothinFlames;
using Stellamod.Effects.RekFlames;
using Stellamod.Effects.RoyalMagic;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Cinderspark.BossesCS.Rek;


public delegate void SilhouetteDraw(SpriteBatch sb);

[Autoload(Side = ModSide.Client)]
public class RekSilhouetteSystem : ModSystem
{
    private LazyRenderTargetProvider _maskedTarget = new LazyRenderTargetProvider(RenderTargetParameters.DefaultScreenTargetCreationFunc);
    private LazyRenderTargetProvider _waterMaskRT = new LazyRenderTargetProvider(RenderTargetParameters.DefaultScreenTargetCreationFunc);
    public readonly List<SilhouetteDraw> SilhouettesToDraw = new();
    public readonly List<SilhouetteDraw> TileSilhouettesToDraw = new();
    public readonly List<Point> KelpPoints = new();
    public static event Action OnPrepareSilhouettes;
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += RenderWaterMask;
        On_Main.RenderTiles += RenderTileSilhouetteMask;
        On_Main.DrawInfernoRings += RenderSilhouettes;
    }

    private void RenderTileSilhouetteMask(On_Main.orig_RenderTiles orig, Main self)
    {

        orig(self);
    }

    private void RenderWaterMask(On_Main.orig_CheckMonoliths orig)
    {
        orig();

        if (SilhouettesToDraw.Count <= 0 && TileSilhouettesToDraw.Count <= 0)
            return;
        var kelp = ModContent.GetInstance<AbyssalKelp>();
        if (Main.GameUpdateCount % 15 == 0)
        {
            KelpPoints.Clear();
            (Point topLeft, Point bottomRight) = TileUtilities.CameraTileBounds(192);
            ushort ty = (ushort)ModContent.TileType<AbyssalKelp>();
            for (int x = topLeft.X; x < bottomRight.X; x++)
            {
                for (int y = topLeft.Y; y < bottomRight.Y; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.TileType == ty && tile.HasTile)
                    {
                        KelpPoints.Add(new Point(x, y));
                        // kelp.PrepareSilhouetteDrawing(x, y, this);
                    }
                }
            }
        }

        //We need the water target as a mask.
        //I really hope this isn't glitchy
        SpriteBatch spriteBatch = Main.spriteBatch;
        GraphicsDevice graphicsDevice = spriteBatch.GraphicsDevice;
        graphicsDevice.SetRenderTarget(_waterMaskRT);
        graphicsDevice.Clear(Color.Transparent);
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null,
            Main.GameViewMatrix.TransformationMatrix);
        spriteBatch.Draw(Main.waterTarget, Main.sceneWaterPos - Main.screenPosition, Color.White);
        spriteBatch.End();

        graphicsDevice.SetRenderTarget(_maskedTarget);
        graphicsDevice.Clear(Color.Transparent);
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null,
            Main.GameViewMatrix.TransformationMatrix);
        foreach (var draw in SilhouettesToDraw)
            draw(spriteBatch);

        foreach (var draw in TileSilhouettesToDraw)
            draw(spriteBatch);

        foreach (var point in KelpPoints)
        {
            kelp.DrawWaterSilhouette(point.X, point.Y, spriteBatch);
        }
        spriteBatch.End();
    }


    private void RenderSilhouettes(On_Main.orig_DrawInfernoRings orig, Main self)
    {
        orig(self);

        if (SilhouettesToDraw.Count <= 0 && TileSilhouettesToDraw.Count <= 0)
            return;


        LavaSilShader silShader = ShaderContent.GetInstance<LavaSilShader>();
        silShader.MaskTexture = _waterMaskRT;
        SpriteBatch spriteBatch = Main.spriteBatch;
        spriteBatch.End();
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, silShader.Effect);
        spriteBatch.Draw(_maskedTarget, Vector2.Zero, Color.DarkRed);
        spriteBatch.End();
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);

    }

    public override void PreUpdateNPCs()
    {
        base.PreUpdateNPCs();
        SilhouettesToDraw.Clear();
        OnPrepareSilhouettes?.Invoke();
    }
}

public class SilhouetteGlobalNPC : GlobalNPC
{
    public override void PostAI(NPC npc)
    {
        base.PostAI(npc);
        if (Main.netMode == NetmodeID.Server)
            return;
        if (npc.ModNPC is IWaterSilhouette silhouette)
        {
            silhouette.PrepareSilhouetteDrawing(ModContent.GetInstance<RekSilhouetteSystem>());
        }
    }
}
public class SilhouetteGlobalProjectile : GlobalProjectile
{
    public override void PostAI(Projectile projectile)
    {
        base.PostAI(projectile);
        if (Main.netMode == NetmodeID.Server)
            return;
        if (projectile.ModProjectile is IWaterSilhouette silhouette)
        {
            silhouette.PrepareSilhouetteDrawing(ModContent.GetInstance<RekSilhouetteSystem>());
        }
    }
}
public interface IWaterTileSilhouette
{
    void DrawWaterSilhouette(int i, int j, SpriteBatch spriteBatch);
}

/// <summary>
/// Implement this to draw a silhouette of the NPC over liquids
/// Example implementation in Rek's boss code.
/// </summary>
public interface IWaterSilhouette
{
    void PrepareSilhouetteDrawing(RekSilhouetteSystem system);
}

public partial class RekBoss : IWaterSilhouette
{
    private Vector2[] _oldOuroborosPos;
    private float GetTrailWidth(float ratio)
    {
        return MathHelper.Lerp(284, 89, ratio);
    }
    private float GetTrailWidth2(float ratio)
    {
        return GetTrailWidth(ratio) * 1.5f;
    }
    private float GetTrailWidth3(float ratio)
    {
        return GetTrailWidth(ratio) * 2f;
    }

    private Color GetTrailColor(float ratio)
    {
        Color c = Color.Lerp(Color.Orange, Color.Lerp(Color.OrangeRed, Color.Red, ExtraMath.Osc(0f, 1f, speed: 16)), ratio) * EasingFunction.QuadraticBump(ratio) * _ouroborosAlpha;// * EasingFunction.QuadraticBump(_swingTrailAlpha);
                                                                                                                                                                                    // c.A = 0;
        return c;
    }
    private Color GetTrailColor2(float ratio)
    {
        Color c = Color.Lerp(Color.Orange, Color.Lerp(Color.OrangeRed, Color.Red, ExtraMath.Osc(0f, 1f, speed: 16)), ratio) * 0.24f * EasingFunction.QuadraticBump(ratio) * _ouroborosAlpha;// * EasingFunction.QuadraticBump(_swingTrailAlpha);                                                                                                                     // c.A = 0;
        return c;
    }
    private void DrawFlameTrail(GraphicsDevice gDevice)
    {
        if (_oldOuroborosPos == null)
            return;

        //FixedRichLaserShader shader = ShaderContent.GetInstance<FixedRichLaserShader>();
        AlcadSlashShader shader = ShaderContent.GetInstance<AlcadSlashShader>();
        shader.ScrollingLaser = TrailRegistry.Beamlight.Value;
        shader.Noise = AssetManager.Noise.Whirly.Value;
        shader.Slash = AssetManager.LaserTextures.CometTrail.Value;
        shader.BloomColor = Color.DarkRed;
        shader.Time = Main.GlobalTimeWrappedHourly * 24;
        shader.TransformMatrix = TrailDrawer.WorldViewPoint2;
        shader.Distortion = 0.15f;
        TrailDrawer.Draw(_oldOuroborosPos, GetTrailColor, GetTrailWidth, shader);
        //TrailDrawer.Draw(_oldOuroborosPos, GetTrailColor, GetTrailWidth2, shader);

        FixedRichLaserShader shader2 = ShaderContent.GetInstance<FixedRichLaserShader>();
        shader2.LaserTexture = TrailRegistry.BeamTrail;
        TrailDrawer.Draw(_oldOuroborosPos, GetTrailColor2, GetTrailWidth3, shader2);
    }

    private float GetSlashTrailWidth(float ratio)
    {
        return MathHelper.Lerp(150, 89, ratio) * 0.8f;
    }
    private float GetSlashTrailWidth2(float ratio)
    {
        return GetSlashTrailWidth(ratio) * 1.5f;
    }
    private float GetSlashTrailWidth3(float ratio)
    {
        return GetSlashTrailWidth(ratio) * 2f;
    }
    private float GetSlashTrailWidth4(float ratio)
    {
        return GetSlashTrailWidth(ratio) * 1.45f * MathHelper.SmoothStep(1f, 0, ratio);
    }


    private Color GetSlashTrailColor(float ratio)
    {

        Color inbetweenColor = Color.OrangeRed;
        inbetweenColor = Color.Lerp(inbetweenColor, Color.DarkRed, ExtraMath.Osc(0f, 1f, speed: 9));
        Color c1 = Color.Lerp(Color.Orange, inbetweenColor, ratio);
        Color c2 = Color.Lerp(inbetweenColor, Color.DarkRed, ratio);
        c2 = Color.Lerp(c2, Color.OrangeRed, ExtraMath.Osc(0f, 1f, speed: 16));
        Color c3 = Color.Lerp(c1, c2, ratio);
        c3 *= 0.5f;
        c3 *= _ouroborosAlpha;
        c3 *= EasingFunction.QuadraticBump(ratio);
        // c3.A = 0;
        return c3;
    }

    private Color GetSlashTrailColor2(float ratio)
    {
        Color c = GetSlashTrailColor(ratio) * 0.24f * EasingFunction.QuadraticBump(ratio);// * EasingFunction.QuadraticBump(_swingTrailAlpha);     
        c *= EasingFunction.QuadraticBump(ratio);
        // c.A = 0;
        c *= _ouroborosAlpha;
        return c;
    }
    private Color GetSlashTrailColor3(float ratio)
    {
        Color c = Color.Orange;
        c = Color.Lerp(Color.OrangeRed, c, ratio);
        c = Color.Lerp(c, Color.DarkRed, ExtraMath.Osc(0f, 1f, speed: 9));
        c *= EasingFunction.QuadraticBump(ratio);
        c *= _ouroborosAlpha;// * EasingFunction.QuadraticBump(_swingTrailAlpha);                                                                                                                     // c.A = 0;
        return c;
    }

    private Vector2 CalculateSwingOffset(float interpolant)
    {
        Vector2 v = Vector2.UnitY;
        v = v.RotatedBy(MathHelper.TwoPi * interpolant * MathHelper.Lerp(1f, 1.5f, EasingFunction.InOutSine(Timer / 90)));
        v = v.RotatedBy(_spinRot);
        v *= 144;
        return v;
    }
    private Vector2 CalculateSwingOffset(float interpolant, float dist)
    {
        Vector2 v = Vector2.UnitY;
        v = v.RotatedBy(MathHelper.TwoPi * interpolant * MathHelper.Lerp(1f, 1.5f, EasingFunction.InOutSine(Timer / 90)));
        v = v.RotatedBy(_spinRot);
        v *= dist;
        return v;
    }


    private void DrawSlashEffect(GraphicsDevice gDevice)
    {
        Vector2[] position = new Vector2[64];
        for (int i = 0; i < position.Length; i++)
        {
            //Here we use parent.center cause projectil.center might be the wrong spottt
            float ratio = i / (float)position.Length;
            Vector2 v = CalculateSwingOffset(ratio);
            v = v.RotatedBy(MathHelper.ToRadians(180));
            Vector2 point = _ouroborosOrigin + v;
            position[i] = point;
        }

        //FixedRichLaserShader shader = ShaderContent.GetInstance<FixedRichLaserShader>();
        AlcadSlashShader shader = ShaderContent.GetInstance<AlcadSlashShader>();
        shader.ScrollingLaser = TrailRegistry.Beamlight.Value;
        shader.Noise = AssetManager.Noise.Whirly.Value;
        shader.Slash = AssetManager.GlowMask.SwordSlash.Value;
        shader.BloomColor = Color.Red;
        shader.Time = Main.GlobalTimeWrappedHourly * 24;
        shader.TransformMatrix = TrailDrawer.WorldViewPoint2;
        shader.Distortion = 0.15f;
        TrailDrawer.Draw(position, GetSlashTrailColor, GetSlashTrailWidth, shader);
        TrailDrawer.Draw(position, GetSlashTrailColor, GetSlashTrailWidth, shader);

        FixedRichLaserShader shader2 = ShaderContent.GetInstance<FixedRichLaserShader>();
        shader2.LaserTexture = TrailRegistry.BeamTrail;
        shader2.LaserColor = Color.Lerp(Color.OrangeRed, Color.DarkRed, ExtraMath.Osc(0f, 1f, speed: 8));
        TrailDrawer.Draw(position, GetSlashTrailColor2, GetSlashTrailWidth3, shader2);

        for (int i = 0; i < position.Length; i++)
        {
            //Here we use parent.center cause projectil.center might be the wrong spottt
            float ratio = i / (float)position.Length;
            Vector2 v = CalculateSwingOffset(MathHelper.Lerp(0.75f, 1f, ratio), 244);
            v = v.RotatedBy(MathHelper.ToRadians(180 - 45));
            Vector2 point = _ouroborosOrigin + v;
            position[i] = point;
        }

    }
    private void DrawSegmentWetWhite(int index)
    {
        ref RekSegment segment = ref Segments[index];
        Asset<Texture2D> textureAsset = BodySegmentsTextures[segment.bodyFrame];
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, segment.position);
        drawer.rotation = segment.rotation;
        switch (segment.bodyFrame)
        {
            default:
                drawer.VerticalFrame(0, 3);
                drawer.CenterOrigin();
                break;
            case 5:
            case 6:
                drawer.CenterOrigin();
                break;
        }
        Color color = Color.White;
        drawer.color = color ;
        Main.spriteBatch.Draw(drawer);
    }
    private void DrawWetWhite(SpriteBatch spriteBatch)
    {
        spriteBatch.EndOut(out var oldParameters);
        using var rekRT = RT.Context(RenderTargets.ScreenTarget);
        using(RT.Clear(rekRT, Color.Transparent))
        {
            spriteBatch.Begin(oldParameters);
            NPC.DrawAnimator(spriteBatch, Color.Red);
            for (int i = 1; i < Segments.Length; i++)
            {
                DrawSegmentWetWhite(i);
            }
            spriteBatch.End();
        }

        spriteBatch.Begin(oldParameters with { matrix = Matrix.Identity });
        spriteBatch.Draw(rekRT, Vector2.Zero, Color.White * _globalAlpha);
        spriteBatch.End();
        spriteBatch.Begin(oldParameters);

        for (int i = 1; i < Segments.Length; i++)
        {

            DrawSaw(i);
        }
    }

    public void PrepareSilhouetteDrawing(RekSilhouetteSystem system)
    {
        system.SilhouettesToDraw.Add(DrawWetWhite);
    }
    private bool IsSegmentFacingLeft(int index) => Vector2.Dot(-Vector2.UnitX, Segments[index].rotation.ToRotationVector2()) > 0;
    private SpriteEffects GetSegmentSpriteEffects(int index)
    {
        if (_saw)
        {
            return SpriteEffects.None;
        }
        bool isFacingLeft = Vector2.Dot(-Vector2.UnitX, Segments[index].rotation.ToRotationVector2()) > 0;
        if (isFacingLeft)
        {
            return SpriteEffects.None;
        }
        return SpriteEffects.FlipVertically;
    }
    private void DrawSaw(int index)
    {
        if (_saw && index % 2 == 0)
            return;
        ref RekSegment segment = ref Segments[index];
        if (segment.sawBladeAlpha <= 0)
            return;

        Asset<Texture2D> textureAsset = SawTextureAsset;
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, segment.position);

        drawer.rotation = segment.rotation;
        drawer.scale = Vector2.One * segment.sawBladeAlpha;
        if (IsSegmentFacingLeft(index) && !_saw)
        {
            drawer.TopCenterOrigin();
            drawer.spriteEffects = SpriteEffects.FlipVertically | SpriteEffects.FlipHorizontally;
        }
        else
        {
            drawer.BottomCenterOrigin();
            drawer.spriteEffects = SpriteEffects.FlipHorizontally;
        }


        Main.spriteBatch.Draw(drawer);



        Vector2 pos = drawer.worldPosition;
        for (float f = 0; f < MathHelper.TwoPi; f += MathHelper.PiOver2)
        {
            drawer.worldPosition = pos + (f + Main.GlobalTimeWrappedHourly * 4 + index).ToRotationVector2() * 3;
            drawer.color = Color.LightGoldenrodYellow * 0.3f * segment.sawBladeAlpha;

            Main.spriteBatch.Draw(drawer);
        }
    }
    private void DrawSawGlow(int index)
    {
        if (_saw && index % 2 == 0)
            return;
        ref RekSegment segment = ref Segments[index];
        if (segment.sawBladeAlpha <= 0)
            return;

        Asset<Texture2D> textureAsset = AssetRegistry.GlowMasks.SimpleGlowCircle;
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, segment.position);
        drawer.BottomCenterOrigin();
        drawer.drawOrigin.Y -= 80;
        drawer.scale = Vector2.One * segment.sawBladeAlpha * 0.5f;
        drawer.color = Color.Goldenrod * 0.4f * ExtraMath.Osc(0.5f, 1f, speed: 6, index) * segment.sawBladeAlpha;
        drawer.color.A = 0;
        Main.spriteBatch.Draw(drawer);

    }

    private void DrawSpear()
    {

        Vector2 GetDirection(int index)
        {
            switch (index)
            {
                default:
                case 0:
                    return Vector2.UnitY;
                case 1:
                    return -Vector2.UnitY;
                case 2:
                    return Vector2.UnitX;
            }
        }
        for (int i = 0; i < _spearAlphas.Length; i++)
        {
            SpritebatchDrawer sprite = SpritebatchDrawer.FromTextureGetLightingColor(SpearTextureAsset, NPC.Center);
            sprite.rotation = NPC.rotation;
            sprite.VerticalFrame(i, _spearAlphas.Length);
            sprite.LeftCenterOrigin();
            sprite.drawOrigin.X += 128;
            sprite.color = Color.Lerp(Color.Teal, Color.LightGreen, ExtraMath.Osc(0.6f, 1f, 32)) * _spearAlphas[i];
            sprite.color *= _spearAlphas[i];
            sprite.color.A = 0;
            sprite.scale *= Vector2.Lerp(Vector2.One * 6, Vector2.One, _spearAlphas[i]);
            Vector2 offset = GetDirection(i);
            offset *= MathHelper.Lerp(256, 0, _spearAlphas[i]);
            sprite.worldPosition += offset;
            Main.spriteBatch.Draw(sprite);
        }
    }
    private void DrawSpearBright()
    {

        Vector2 GetDirection(int index)
        {
            switch (index)
            {
                default:
                case 0:
                    return Vector2.UnitY;
                case 1:
                    return -Vector2.UnitY;
                case 2:
                    return Vector2.UnitX;
            }
        }
        for (int i = 0; i < _spearAlphas.Length; i++)
        {
            SpritebatchDrawer sprite = SpritebatchDrawer.FromTextureGetLightingColor(SpearTextureAsset, NPC.Center);
            sprite.rotation = NPC.rotation;
            sprite.VerticalFrame(i, _spearAlphas.Length);
            sprite.LeftCenterOrigin();
            sprite.drawOrigin.X += 128;
            sprite.scale *= 0.9f;
            sprite.color = Color.Lerp(Color.Teal, Color.LightGreen, ExtraMath.Osc(0f, 1f, 16)) * _spearAlphas[i];
            sprite.color *= _spearAlphas[i];
            sprite.color.A = 0;
            Vector2 offset = GetDirection(i);
            offset *= MathHelper.Lerp(256, 0, _spearAlphas[i]);
            sprite.worldPosition += offset;
            Main.spriteBatch.Draw(sprite);
        }
    }

    private void DrawSegment(int index)
    {
        ref RekSegment segment = ref Segments[index];
        Asset<Texture2D> textureAsset = BodySegmentsTextures[segment.bodyFrame];
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, segment.position);
        drawer.rotation = segment.rotation;
        drawer.spriteEffects = GetSegmentSpriteEffects(index);
        drawer.color = Color.Lerp(drawer.color, Color.Black, _huskAlpha);
        switch (segment.bodyFrame)
        {
            default:
                drawer.VerticalFrame(0, 3);
                drawer.CenterOrigin();
                break;
            case 5:
            case 6:
                drawer.CenterOrigin();
                break;
        }

        Main.spriteBatch.Draw(drawer);
        switch (segment.bodyFrame)
        {
            default:
                drawer.VerticalFrame(1, 3);
                drawer.CenterOrigin();
                drawer.color = Color.White * segment.burnAlpha * ExtraMath.Osc(0.5f, 1f, speed: 3) * 0.5f;
                drawer.color.A = 0;
                Main.spriteBatch.Draw(drawer);

                Vector2 pos = drawer.worldPosition;
                for (float f = 0; f < MathHelper.TwoPi; f += MathHelper.PiOver2)
                {
                    Main.spriteBatch.Draw(drawer with { worldPosition = pos + (f + Main.GlobalTimeWrappedHourly * 2).ToRotationVector2() * ExtraMath.Osc(4f, 8f, speed: 2) * segment.burnAlpha });
                }
                for (float f = 0; f < MathHelper.TwoPi; f += MathHelper.PiOver2)
                {
                    Main.spriteBatch.Draw(drawer with { worldPosition = pos + (f + Main.GlobalTimeWrappedHourly * 2).ToRotationVector2() * ExtraMath.Osc(4f, 8f, speed: 2) * 0.3f });
                }
                break;
            case 5:
            case 6:

                break;
        }
    }
    private void DrawSegmentGlow(int index)
    {
        ref RekSegment segment = ref Segments[index];
        Asset<Texture2D> textureAsset = BodySegmentsTextures[segment.bodyFrame];
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, segment.position);
        drawer.rotation = segment.rotation;
        drawer.spriteEffects = GetSegmentSpriteEffects(index);
        drawer.color = Color.Lerp(drawer.color, Color.Black, _huskAlpha);
        switch (segment.bodyFrame)
        {
            default:
                drawer.VerticalFrame(0, 3);
                drawer.CenterOrigin();
                break;
            case 5:
            case 6:
                drawer.CenterOrigin();
                break;
        }

        Main.spriteBatch.Draw(drawer);
        switch (segment.bodyFrame)
        {
            default:
                drawer.VerticalFrame(1, 3);
                drawer.CenterOrigin();
                drawer.color = Color.White * segment.burnAlpha * ExtraMath.Osc(0.5f, 1f, speed: 3) * 0.5f;
                drawer.color.A = 0;
                Main.spriteBatch.Draw(drawer);

                Vector2 pos = drawer.worldPosition;
                for (float f = 0; f < MathHelper.TwoPi; f += MathHelper.PiOver2)
                {
                    Main.spriteBatch.Draw(drawer with { worldPosition = pos + (f + Main.GlobalTimeWrappedHourly * 2).ToRotationVector2() * ExtraMath.Osc(4f, 8f, speed: 2) * segment.burnAlpha });
                }
                for (float f = 0; f < MathHelper.TwoPi; f += MathHelper.PiOver2)
                {
                    Main.spriteBatch.Draw(drawer with { worldPosition = pos + (f + Main.GlobalTimeWrappedHourly * 2).ToRotationVector2() * ExtraMath.Osc(4f, 8f, speed: 2) * 0.3f });
                }
                break;
            case 5:
            case 6:

                break;
        }
    }
    private void DrawSegmentWhite(int index)
    {
        ref RekSegment segment = ref Segments[index];
        if (segment.isBurningNoWarning)
            return;
        Asset<Texture2D> textureAsset = BodySegmentsTextures[segment.bodyFrame];
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, segment.position);
        drawer.rotation = segment.rotation;
        drawer.spriteEffects = GetSegmentSpriteEffects(index);
        switch (segment.bodyFrame)
        {
            default:
                drawer.VerticalFrame(0, 3);
                drawer.CenterOrigin();
                break;
            case 5:
            case 6:
                drawer.CenterOrigin();
                break;
        }
        Color color = Color.Yellow * segment.burnAlpha;
        if (segment.deadly)
            color = Color.Red * segment.burnAlpha;
        drawer.color = color ;
        Main.spriteBatch.Draw(drawer);
    }
    private void DrawSegmentHeat(int index)
    {
        ref RekSegment segment = ref Segments[index];
        if (!segment.isBurningNoWarning)
            return;
        var glowCircle = AssetManager.GlowMask.SimpleGlowCircle;
        SpritebatchDrawer glowDrawer = SpritebatchDrawer.FromTextureGetLightingColor(glowCircle, segment.position);
        glowDrawer.scale *= 0.48f;
        glowDrawer.color = Color.Lerp(Color.OrangeRed, Color.Red, ExtraMath.Osc(0f, 1f, speed: 12)) * ExtraMath.Osc(0.5f, 0.75f, speed: 8) * segment.burnAlpha * 0.2f;
        glowDrawer.color.A = 0;
        Main.spriteBatch.Draw(glowDrawer);
    }

    private void DrawSegmentAura(int index)
    {
        ref RekSegment segment = ref Segments[index];
        var glowCircle = AssetManager.GlowMask.SimpleGlowCircle;
        SpritebatchDrawer glowDrawer = SpritebatchDrawer.FromTextureGetLightingColor(glowCircle, segment.position);
        glowDrawer.scale *= 0.38f * MathHelper.Lerp(1f, 0.2f, index / (float)Segments.Length);
        glowDrawer.color = Color.White * 0.33f;
        glowDrawer.color = Color.Lerp(glowDrawer.color, Color.Black, _huskAlpha);
        glowDrawer.color.R = (byte)(index * 9);
        glowDrawer.color.A = 0;
        Main.spriteBatch.Draw(glowDrawer);
    }

    private void DrawMouthAura(SpriteBatch spriteBatch)
    {
        SpritebatchDrawer spotLight = SpritebatchDrawer.FromTextureGetLightingColor(AssetManager.GlowMask.Spotlight, NPC.Center);
        spotLight.color = Color.Red * _mouthAuraAlpha;
        spotLight.color.A = 0;
        spotLight.LeftCenterOrigin();
        spotLight.drawOrigin.X += 36;
        spotLight.rotation = NPC.rotation;
        spotLight.scale.Y *= 2.6f;
        spriteBatch.Draw(spotLight);

        spotLight.color = Color.Yellow * _mouthAuraAlpha;
        spotLight.color.A = 0;
        spotLight.scale *= 0.8f;
        spriteBatch.Draw(spotLight);
    }

    void DrawSawEffect(SpriteBatch spriteBatch, Vector2 sp)
    {
        var sawBlade = AssetReferences.Assets.GlowMasks.SuperSaw.Asset;
        var drawer = SpritebatchDrawer.FromTextureWhite(sawBlade);
        drawer.worldPosition = _ouroborosOrigin;
        drawer.rotation = _sawbladeRotation * 0.5F;
        drawer.scale *= ExtraMath.Osc(0.96F, 1f, speed: 6) * 1.2f;
        drawer.color = Color.Lerp(Color.DarkOrange, Color.Red, ExtraMath.Osc(0f, 1f, speed: 24)) * _sawbladeAlpha  * 0.45F;
        drawer.color.A = 0;
        spriteBatch.Draw(drawer);

        drawer.color = Color.Lerp(Color.DarkOrange, Color.Gold, ExtraMath.Osc(0f, 1f, speed: 24, 5.5F)) * _sawbladeAlpha * 0.45F;
        drawer.color.A = 0;
        drawer.rotation = _sawbladeRotation * 0.25F;
        spriteBatch.Draw(drawer);
     
    }

    private void DrawFireballOrb(SpriteBatch spriteBatch)
    {
        SpritebatchDrawer spotLight = SpritebatchDrawer.FromTextureGetLightingColor(AssetManager.GlowMask.SimpleGlowCircle, NPC.Center);
        spotLight.color = Color.Red * _rekfireballAlpha;
        spotLight.color.A = 0;
        spotLight.LeftCenterOrigin();
        spotLight.drawOrigin.X += 36;
        spotLight.rotation = NPC.rotation;
        spotLight.scale *= _rekfireballAlpha * 0.5f;
        spriteBatch.Draw(spotLight);

        spotLight.color = Color.Yellow * _rekfireballAlpha;
        spotLight.color.A = 0;
        spotLight.scale *= 0.8f;
        spriteBatch.Draw(spotLight);

        spotLight.color = Color.White * _rekfireballAlpha;
        spotLight.color.A = 0;
        spotLight.scale *= 0.95f;
        spriteBatch.Draw(spotLight);
    }

    void DrawFlameHalo(SpriteBatch spriteBatch)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Content.Areas.Cinderspark.BossesCS.Rek.RekBossHalo.Asset);
        drawer.worldPosition = NPC.Center;
        drawer.rotation = NPC.rotation;
        drawer.color = Color.Lerp(drawer.color, Color.Transparent, ExtraMath.Osc(0.65f, 0.8F));
        drawer.color.A = 0;
        drawer.spriteEffects = NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        drawer.spriteEffects |= Animator.spriteEffects;
        drawer.VerticalFrame(Animator.Frame, Animator.FrameCount);
        drawer.CenterOrigin();
        drawer.scale *= 2;
        spriteBatch.Draw(drawer);

        Vector2 pos = drawer.worldPosition;
        for (float f = 0; f < MathHelper.TwoPi; f += MathHelper.PiOver2)
        {
            spriteBatch.Draw(drawer with { worldPosition = pos + (f + Main.GlobalTimeWrappedHourly * 2).ToRotationVector2() * ExtraMath.Osc(4f, 8f, speed: 2) });
        }
        for (float f = 0; f < MathHelper.TwoPi; f += MathHelper.PiOver2)
        {
            spriteBatch.Draw(drawer with { worldPosition = pos + (f + Main.GlobalTimeWrappedHourly * 2).ToRotationVector2() * ExtraMath.Osc(4f, 8f, speed: 2) * 0.3f });
        }
    }

    private void DrawAfterImages(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        for (int i = 0; i < NPC.oldPos.Length; i++)
        {
            float ratio = i / (float)NPC.oldPos.Length;
            Vector2 pos = NPC.oldPos[i] + NPC.Size * 0.5f;
            drawColor = Color.Lerp(Color.Red, Color.Transparent, ratio) * _afterImageAlpha;
            drawColor.A = 0;
            NPC.DrawAnimator(spriteBatch, drawColor, pos);
        }
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (_ouroborosAlpha > 0)
        {
            PixelationManager.QueuePrimitivesDrawAction(DrawSlashEffect, DrawLayer.OverNPCsAdditive);
            PixelationManager.QueuePrimitivesDrawAction(DrawFlameTrail, DrawLayer.OverNPCsAdditive);

        }
        if(_sawbladeAlpha > 0)
        {
            PixelationManager.QueueSpritebatchDrawAction(DrawSawEffect, DrawLayer.OverPlayers);
        }
        spriteBatch.EndOut(out var oldParameters);
        using var rekRT = RT.Context(RenderTargets.ScreenTarget);
        using(RT.Clear(rekRT, Color.Transparent ))
        {
            spriteBatch.Begin(oldParameters);
            for (int i = 1; i < Segments.Length; i++)
            {
                DrawSaw(i);
            }
            for (int i = 1; i < Segments.Length; i++)
            {
                DrawSawGlow(i);
            }
            //Ok, so we draw everything here yah?
            for (int i = 1; i < Segments.Length; i++)
            {
                DrawSegment(i);
            }
            for (int i = 1; i < Segments.Length; i++)
            {
                DrawSegmentHeat(i);
            }

            RekAuraShader torchShader = ShaderContent.GetInstance<RekAuraShader>();
            torchShader.Time = Main.GlobalTimeWrappedHourly * 4;
            torchShader.Strength = 0.5f;
            torchShader.NoiseTexture = AssetManager.Noise.Whirly.Value;
            torchShader.InnerColor = Color.Lerp(Color.Yellow, Color.OrangeRed, 0.35f);
            torchShader.BloomColor = Color.Red;
            torchShader.DitherTexture = AssetManager.Dithering.Dither8x8Double;
            torchShader.SpriteSize = AssetManager.GlowMask.SimpleGlowCircle.Size();
            SpritebatchParams @params = SpritebatchParams.InWorldAndZoomed() with { effect = torchShader.Effect };
            using (new SpritebatchContext(spriteBatch, @params))
            {
                for (int i = 1; i < Segments.Length; i++)
                {
                    DrawSegmentAura(i);
                }
            }


            DrawAfterImages(spriteBatch, screenPos, drawColor);
            drawColor = Color.Lerp(drawColor, Color.Black, _huskAlpha);
            NPC.DrawAnimator(spriteBatch, drawColor);
            DrawFlameHalo(spriteBatch);
            if (_mouthAuraAlpha > 0)
            {
                DrawMouthAura(spriteBatch);
            }
            if (_rekfireballAlpha > 0)
            {
                DrawFireballOrb(spriteBatch);
            }

            if (_spearAlphas[0] > 0)
            {
                FlameBowShader flamebowShader = ShaderContent.GetInstance<FlameBowShader>();
                flamebowShader.Time = Main.GlobalTimeWrappedHourly * -24;
                flamebowShader.FlameNoiseTexture = AssetManager.Noise.InvertedVoronoi;
                flamebowShader.InsideColor = Color.Yellow;
                flamebowShader.BloomColor = Color.Red;
                flamebowShader.DissipateThreshold = MathHelper.Lerp(1f, 0f, 1f);
                flamebowShader.DistortionStrength = 0.6f;

                SpritebatchParams spearParams = SpritebatchParams.InWorldAndZoomed() with { effect = flamebowShader.Effect };
                using (new SpritebatchContext(spriteBatch, spearParams))
                {
                    DrawSpear();
                }

                flamebowShader.InsideColor = Color.Lerp(Color.Yellow, Color.OrangeRed, ExtraMath.Osc(0f, 1f, 24));
                flamebowShader.BloomColor = Color.DarkBlue;
                using (new SpritebatchContext(spriteBatch, spearParams))
                {
                    DrawSpearBright();
                }
            }
            spriteBatch.End();
        }
        spriteBatch.Begin(oldParameters with { matrix = Matrix.Identity });
        spriteBatch.Draw(rekRT, Vector2.Zero, Color.White * _globalAlpha);
        spriteBatch.End();
        spriteBatch.Begin(oldParameters);

        OutlineRenderer.Queue(DrawWhite);
        return false;
    }

    private void DrawWhite(SpriteBatch spriteBatch)
    {
        NPC.DrawAnimator(spriteBatch, _outliner.outlineColor);
        for (int i = 1; i < Segments.Length; i++)
        {
            DrawSegmentWhite(i);
        }
    }

    public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        base.PostDraw(spriteBatch, screenPos, drawColor);
    }


}
