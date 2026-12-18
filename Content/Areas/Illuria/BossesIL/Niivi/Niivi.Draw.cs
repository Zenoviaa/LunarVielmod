using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Terraria;
using Terraria.GameContent;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi;

public partial class Niivi
{
    Vector2 FrostChargePoint => NPC.Center;
    Vector2 BeamChargePoint => NPC.Center + NPC.rotation.ToRotationVector2() * 190;
    public static int CrystalFrameCount => 9;
    public static int IceCrystalFrame => 0;
    public static int StarCrystalFrame => 1;
    public static int LightningCrystalFrame => 2;
    public static int CrystalWhiteFrameOffset => 3;
    public static int CrystalOutlineFrameOffset => 6;

    void FK_ArcBody(float arcRadians = -0.2f, float interp = 0.1f)
    {
        for (var i = 0; i < ForwardKinematicsRig.segments.Length; i++)
        {
            ref var segment = ref ForwardKinematicsRig.segments[i];
            var targetAngle = i * arcRadians;
            segment.angleBehind = Utils.AngleLerp(segment.angleBehind, targetAngle, interp);
        }
    }

    void DrawCrystalGlows(SpriteBatch sb, Vector2 sp)
    {
        void DrawGlow(Vector2 pos, Color color)
        {
            var glowDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset, pos);
            glowDrawer.color = color * ExtraMath.Osc(0.5f, 1f, speed: 3) * _invisAlpha * 0.6F;
            glowDrawer.color.A = 0;
            glowDrawer.scale *= 0.35f;
            sb.Draw(glowDrawer);
        }

        DrawGlow(_iceCrystalPosition, Color.SkyBlue);

        DrawGlow(_lightningCrystalPosition, Color.Gold);

        DrawGlow(_starCrystalPosition, Color.DarkBlue);



    }
    void DrawCrystals(SpriteBatch sb, Vector2 screenPos, Color drawColor)
    {

        var iceDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.Illuria.NPCs.NiiviCrystal.Asset, _iceCrystalPosition);
        iceDrawer.color = drawColor;
        iceDrawer.VerticalFrame(IceCrystalFrame, CrystalFrameCount);
        iceDrawer.CenterOrigin();
        sb.Draw(iceDrawer);

        var lightningDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.Illuria.NPCs.NiiviCrystal.Asset, _lightningCrystalPosition);
        lightningDrawer.color = drawColor;
        lightningDrawer.VerticalFrame(LightningCrystalFrame, CrystalFrameCount);
        lightningDrawer.CenterOrigin();
        sb.Draw(lightningDrawer);

        var starDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.Illuria.NPCs.NiiviCrystal.Asset, _starCrystalPosition);
        starDrawer.color = drawColor;
        starDrawer.VerticalFrame(StarCrystalFrame, CrystalFrameCount);
        starDrawer.CenterOrigin();
        sb.Draw(starDrawer);

        if (_crystalCharge > 0.05f)
        {
            iceDrawer.color = lightningDrawer.color = starDrawer.color = Main.DiscoColor* _crystalCharge * ExtraMath.Osc(0.5f, 1f, speed: 16);
            iceDrawer.VerticalFrame(IceCrystalFrame + CrystalWhiteFrameOffset, CrystalFrameCount);
            lightningDrawer.VerticalFrame(LightningCrystalFrame + CrystalWhiteFrameOffset, CrystalFrameCount);
            starDrawer.VerticalFrame(StarCrystalFrame + CrystalWhiteFrameOffset, CrystalFrameCount);

            sb.Draw(iceDrawer);
            sb.Draw(lightningDrawer);
            sb.Draw(starDrawer);
        }


    }
    void DrawHead(SpriteBatch sb, Vector2 screenPos, Color drawColor)
    {
        var i = 0;
        ref var segment = ref SegmentPositions[i];
        var rotation = NPC.rotation;
        var ratio = i / (float)SegmentPositions.Length;
        if (i > 0)
        {
            ref var nextSegment = ref SegmentPositions[i - 1];
            rotation = (nextSegment - segment).ToRotation();
        }

        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(TextureAssets.Npc[Type], segment);
        var frameIndex = SegmentFrameIndices[i];
        drawer.drawOrigin = SegmentOrigins[frameIndex];
        drawer.VerticalFrame(frameIndex, 11);
        drawer.rotation = rotation;
        drawer.scale = new Vector2(SegmentBaseScales[i]);
        drawer.color = drawColor;
        if (ShouldFlipVertically())
            drawer.FlipVertically();
        sb.Draw(drawer);
        SegmentRotations[i] = rotation;
    }

    bool ShouldFlipVertically()
    {
        return NPC.direction == -1;
    }

    void DrawBody(SpriteBatch sb, Vector2 screenPos, Color drawColor)
    {
        using var bodyTarget = RT.Context(RenderTargets.ScreenTarget);

        NiiviIceArenaRenderer.effectTimer = 30;

        //Draw tail first, then all the way up to head
        ref var neckSegment = ref SegmentPositions[ArmSegmentIndex];
        ref var buttSegment = ref SegmentPositions[LegSegmentIndex];
        ref var wingSegment = ref SegmentPositions[WingSegmentIndex];

        var backBackArmDrawer = SpritebatchDrawer.FromTextureGetLightingColor(TextureAssets.Npc[Type], buttSegment);
        backBackArmDrawer.drawOrigin = SegmentOrigins[9];
        backBackArmDrawer.VerticalFrame(10, 13);
        backBackArmDrawer.rotation = SegmentRotations[LegSegmentIndex];
        backBackArmDrawer.scale = new Vector2(SegmentBaseScales[LegSegmentIndex]);
        backBackArmDrawer.color = drawColor;
        if (ShouldFlipVertically())
        {
            backBackArmDrawer.FlipVertically();
        }
        sb.Draw(backBackArmDrawer);

        var bacWingDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.Illuria.NPCs.NiiviWingBack.Asset, wingSegment);
        bacWingDrawer.drawOrigin = BackWingDrawOrigin;
        bacWingDrawer.VerticalFrame(_wingFrame, WingFrameCount);
        bacWingDrawer.rotation = SegmentRotations[WingSegmentIndex];
        bacWingDrawer.scale = new Vector2(SegmentBaseScales[WingSegmentIndex]);
        bacWingDrawer.color = drawColor;
        if (ShouldFlipVertically())
        {
            bacWingDrawer.FlipVertically();
        }
        sb.Draw(bacWingDrawer);

        var frontBackArmDrawer = SpritebatchDrawer.FromTextureGetLightingColor(TextureAssets.Npc[Type], neckSegment);
        frontBackArmDrawer.drawOrigin = SegmentOrigins[7];
        frontBackArmDrawer.VerticalFrame(8, 13);
        frontBackArmDrawer.rotation = SegmentRotations[ArmSegmentIndex];
        frontBackArmDrawer.scale = new Vector2(SegmentBaseScales[ArmSegmentIndex]);
        frontBackArmDrawer.color = drawColor;
        if (ShouldFlipVertically())
        {
            frontBackArmDrawer.FlipVertically();
        }
        sb.Draw(frontBackArmDrawer);

        void DrawRiggedSegments()
        {

            for (var i = SegmentPositions.Length - 1; i >= 0; i--)
            {

                ref var segment = ref SegmentPositions[i];
                var rotation = NPC.rotation;
                var ratio = i / (float)SegmentPositions.Length;
                if (i > 0)
                {
                    ref var nextSegment = ref SegmentPositions[i - 1];
                    rotation = (nextSegment - segment).ToRotation();
                }

                var drawer = SpritebatchDrawer.FromTextureGetLightingColor(TextureAssets.Npc[Type], segment);
                var frameIndex = SegmentFrameIndices[i];
                drawer.drawOrigin = SegmentOrigins[frameIndex];
                drawer.VerticalFrame(frameIndex, 13);
                drawer.rotation = rotation;
                drawer.scale = new Vector2(SegmentBaseScales[i]);
                drawer.color = drawColor;
                if (ShouldFlipVertically())
                {
                    drawer.FlipVertically();
                }
                sb.Draw(drawer);
                SegmentRotations[i] = rotation;
            }
        }
        if (_blend)
        {
            sb.EndOut(out var oldParameters);
            using (RT.Clear(bodyTarget, Color.Transparent))
            {
                using (sb.Ctx(SpritebatchParams.InWorldAndZoomed() with { blendState = CustomBlendStates.Max, matrix = Matrix.Identity }))
                {
                    DrawRiggedSegments();
                }
            }
            sb.Begin(oldParameters);
            sb.Draw(bodyTarget, Vector2.Zero, Color.White);
        }
        else
        {
            DrawRiggedSegments();
        }



        var backFrontArmDrawer = SpritebatchDrawer.FromTextureGetLightingColor(TextureAssets.Npc[Type], buttSegment);
        backFrontArmDrawer.drawOrigin = SegmentOrigins[8];
        backFrontArmDrawer.VerticalFrame(9, 13);
        backFrontArmDrawer.rotation = SegmentRotations[LegSegmentIndex];
        backFrontArmDrawer.scale = new Vector2(SegmentBaseScales[LegSegmentIndex]);
        backFrontArmDrawer.color = drawColor;
        if (ShouldFlipVertically())
        {
            backFrontArmDrawer.FlipVertically();
        }
        sb.Draw(backFrontArmDrawer);

        var frontArmDrawer = SpritebatchDrawer.FromTextureGetLightingColor(TextureAssets.Npc[Type], neckSegment);
        frontArmDrawer.drawOrigin = SegmentOrigins[6];
        frontArmDrawer.VerticalFrame(7, 13);
        frontArmDrawer.rotation = SegmentRotations[ArmSegmentIndex];
        frontArmDrawer.scale = new Vector2(SegmentBaseScales[ArmSegmentIndex]);
        frontArmDrawer.color = drawColor;
        if (ShouldFlipVertically())
        {
            frontArmDrawer.FlipVertically();
        }
        sb.Draw(frontArmDrawer);

        //Draw front wing
        var frontWingDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.Illuria.NPCs.NiiviWingFront.Asset, wingSegment);
        frontWingDrawer.drawOrigin = FrontWingDrawOrigin;
        frontWingDrawer.VerticalFrame(_wingFrame, WingFrameCount);
        frontWingDrawer.rotation = SegmentRotations[WingSegmentIndex];
        frontWingDrawer.scale = new Vector2(SegmentBaseScales[WingSegmentIndex]);
        frontWingDrawer.color = drawColor;
        if (ShouldFlipVertically())
        {
            frontWingDrawer.FlipVertically();

        }
        sb.Draw(frontWingDrawer);
        DrawHead(sb, screenPos, drawColor);
        //Draw frong arms

    }
    public Vector2[] GetSegmentPoints()
    {
        if (_simpleChainRendering)
            return Chain.points;
        else
        {
            Vector2[] points = new Vector2[Segments.Length];
            for(var i = 0; i < points.Length; i++)
            {
                ref var point = ref points[i];
                point = Segments[i].position;
            }
            return points;
        }
    }
  
    void DrawPixelatedStar(SpriteBatch sb, Vector2 sp)
    {

        var starColor = Color.Lerp(Color.Transparent, Main.DiscoColor * ExtraMath.Osc(0.5f, 1f, speed: 12), _blackAlpha);
        starColor.A = 0;
        var starDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.GlowMasks.Star3.Asset, NPC.Center);
        starDrawer.color = starColor;
        starDrawer.scale *= 0.5f;

        sb.Draw(starDrawer);
        starColor = Color.Lerp(Color.Transparent, Color.White * ExtraMath.Osc(0.5f, 1f, speed: 12), _blackAlpha);
        starColor.A = 0;
        starDrawer.color = starColor;
        starDrawer.scale *= 0.8f;

        sb.Draw(starDrawer);

        var glowDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset, NPC.Center);

        starColor = Color.Lerp(Color.Transparent, Main.DiscoColor * ExtraMath.Osc(0.5f, 1f, speed: 12), _blackAlpha);
        starColor.A = 0;
        glowDrawer.color = starColor;
        glowDrawer.scale *= 0.5f;
        sb.Draw(glowDrawer);
    }
    public void DrawForMask(SpriteBatch spriteBatch)
    {
        DrawBody(spriteBatch, Main.screenPosition, Color.White);
    }

    void DrawPrisBeamCharge(SpriteBatch spriteBatch)
    {
        var pass = AssetReferences.Assets.Effects.Niivi.PrismDust.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using(spriteBatch.Ctx(spriteBatch.Parameters with {  effect = pass.Shader }))
        {
            var tex = AssetReferences.Assets.Textures.Illuria.NPCs.PrismRayBall.Asset;
            var drawer = SpritebatchDrawer.FromTextureWhite(tex);
            drawer.worldPosition = BeamChargePoint;
            drawer.color = Color.White;
            drawer.rotation = Main.GlobalTimeWrappedHourly * 3;
            drawer.scale = new Vector2(_prisBeamChargeRatio);
            spriteBatch.Draw(drawer);
        }
    }
    void DrawPixelatedBeamCharge(SpriteBatch spriteBatch, Vector2 sp)
    {
        var pass = AssetReferences.Assets.Effects.Niivi.PrismDust.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, blendState = BlendState.Additive, samplerState = SamplerState.AnisotropicClamp
        }))
        {
            var tex = AssetReferences.Assets.Textures.Illuria.NPCs.PrismRayBall.Asset;
            var drawer = SpritebatchDrawer.FromTextureWhite(tex);
            drawer.worldPosition = BeamChargePoint;
            drawer.color = Color.White;
            drawer.rotation = Main.GlobalTimeWrappedHourly * 3;
            drawer.scale = new Vector2(_prisBeamChargeRatio);
            spriteBatch.Draw(drawer);

            var index = 0F;
            foreach(var offset in Vector2.CardinalOffsets)
            {
                index++;
                var offset2 = offset;
                offset2 = offset2.RotatedBy(Main.GlobalTimeWrappedHourly * 4);
                var d = drawer;
                var strength = ExtraMath.Osc(0.5f, 16f, speed: 2, offset: offset.X * 3);
                d.worldPosition += offset2 * 1 * strength;
                d.color = Color.White * 0.2f;
                d.rotation += index * 0.2f;
                spriteBatch.Draw(d);
            }
        }
    }

    void DrawEyeFlash(SpriteBatch spriteBatch)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.Star2.Asset);
        drawer.worldPosition = NPC.Center;
        drawer.rotation = Main.GlobalTimeWrappedHourly * 3;
        drawer.scale = new Vector2(_eyeFlashScale);
        drawer.color = Color.Lerp(Color.Transparent, 
            Color.Lerp(Color.White, Color.SkyBlue, ExtraMath.Osc(0f, 1f, speed: 16)), _eyeFlashAlpha);
        drawer.color.A = 0;
        spriteBatch.Draw(drawer);
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        drawColor = Color.Lerp(drawColor, Color.Black, _blackAlpha);
        drawColor *= _invisAlpha;
        DrawCrystals(spriteBatch, screenPos, drawColor);

        _blend = true;
        DrawBody(spriteBatch, screenPos, drawColor);

        _blend = false;

        if(_eyeFlashAlpha > 0.01f)
        {
            DrawEyeFlash(spriteBatch);
        }

        if(_prisBeamChargeRatio > 0.01f)
        {
           // DrawPrisBeamCharge(spriteBatch);
            PixelationManager.QueueSpritebatchDrawAction(DrawPixelatedBeamCharge, DrawLayer.OverNPCsAdditive);

        }
        PixelationManager.QueueSpritebatchDrawAction(DrawPixelatedStar, DrawLayer.OverPlayers);

        PixelationManager.QueueSpritebatchDrawAction(DrawCrystalGlows, DrawLayer.OverNPCs);
        return false;
    }
    public void DrawToRenderTargets()
    {
        if (!_outliner.VisibleEnough)
            return;
        void DrawOutlines(SpriteBatch sb)
        {
            DrawBody(sb, Main.screenPosition, _outliner.outlineColor);
            DrawCrystals(sb, Main.screenPosition, _outliner.outlineColor);
        }
        OutlineRenderer.Queue(DrawOutlines);
    }
}
