using Stellamod.Core.Shaders;
using Stellamod.Core.Rendering.RTs;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.ResourceSets;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Stellamod.Core.WitchySystem;
public class WitchyPotion : ModResourceDisplaySet
{
    PlayerStatsSnapshot _snapShot;
    PotionLiquidRenderer PotionLiquidRenderer => field ??= new();
    Vector2[] PointBuffer => field ??= new Vector2[64];
    Vector2 TopLeftLiquid => TopLeftBar + new Vector2(0, 0);
    Vector2 TopLeftBar
    {
        get
        {
            var offset = new Vector2();
            offset.X += Main.screenWidth - TowardsLeft - BarOffsetTowardsLeft;
            offset.X -= Steps * 32;
            offset.X -= 16;
            offset.Y += TowardsBottom + BarOffsetTowardsBottom;
            offset.Y -= 100;
            return offset;
        }
    }
    Rectangle LiquidRect
    {
        get
        {
            var rect = new Rectangle((int)TopLeftBar.X, (int)TopLeftBar.Y, LiquidRectWidth, LiquidRectHeight);
            return rect;
        }
    }
    Rectangle PotionGlowMaskRect
    {
        get
        {
            return new(68, 4, 172, 162);
        }
    }
    Rectangle PotionBarGlowMaskRect
    {
        get
        {
            return new(32, 4, 32, 48);
        }
    }
    Rectangle PotionEdgeBarGlowMaskRect
    {
        get
        {
            return new(6, 4, 22, 48);
        }
    }
    Vector2 TopLeftManaStar
    {
        get
        {
            return GetManaStarPosition(0);


        }
    }

    Vector2 GetManaStarPosition(int index)
    {
        var startPosition = new Vector2();
        startPosition.X += Main.screenWidth - TowardsLeft - BarOffsetTowardsLeft;
        startPosition.X += 64;
        startPosition.Y += TowardsBottom;
        //startPosition.X += ExtraLeftOffset;
        var rotatePosition = startPosition;
        rotatePosition.X += 64;
        rotatePosition.Y -= 32;

        Vector2 GetStarOffset(float index)
        {
            var radians = index * -0.23f;
            radians -= 0.6f;
            return startPosition.RotatedBy(radians, rotatePosition);
            //return Vector2.Zero;
        }
        return GetStarOffset(index);
    }
    bool DitheredVersion => false;
    int LiquidRectWidth => 528;
    int LiquidRectHeight => 192;
    int TowardsLeft => 128 + ExtraLeftOffset ;

    int ExtraLeftOffset => 48;
    int TowardsBottom => 111;
    int BarOffsetTowardsLeft => 111;
    int BarOffsetTowardsBottom => 18;
    int BarOffset2TowardsBottom => 32;
    int Steps => ((int)MathF.Min(400, _snapShot.LifeMax) - 200) / 20;
    float HealthInBar
    {
        get
        {
            return 200;
        }
    }
    public override void PreDrawResources(PlayerStatsSnapshot snapshot)
    {
        base.PreDrawResources(snapshot);
        _snapShot = snapshot;

    }

    public override void DrawLife(SpriteBatch spriteBatch)
    {
        base.DrawLife(spriteBatch);

        //TODO: fix the bug where the liquid won't go low
        if (Main.gameMenu)
            return;

        var lfieMax = MathF.Min(_snapShot.LifeMax, 400);
        void DrawInner()
        {
            void DrawReserveManaMask()
            {
                var gradientDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.UI.Witchy.ReserveManaGuard.Asset, Main.screenPosition);
                gradientDrawer.color = Color.White;
                gradientDrawer.worldPosition = TopLeftManaStar + Main.screenPosition;
             //   gradientDrawer.worldPosition += new Vector2(16, 8);
                gradientDrawer.worldPosition += new Vector2(-64, 80);
             //   gradientDrawer.scale *= 14;
                spriteBatch.Draw(gradientDrawer);
            }

            void DrawMask()
            {
                var gradientDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.UI.Witchy.PotionGuardBackingGradient.Asset, Main.screenPosition);
                gradientDrawer.color = Color.White;
                gradientDrawer.worldPosition.X += Main.screenWidth - TowardsLeft;
                gradientDrawer.worldPosition.Y += TowardsBottom;

                spriteBatch.Draw(gradientDrawer);

                var barDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.UI.Witchy.PotionBar.Asset, Main.screenPosition);
                barDrawer.VerticalFrame(2, 4);
                barDrawer.color = Color.White;
                barDrawer.worldPosition.X += Main.screenWidth - TowardsLeft - BarOffsetTowardsLeft;
                barDrawer.worldPosition.Y += TowardsBottom + BarOffsetTowardsBottom + BarOffset2TowardsBottom;
                spriteBatch.Draw(barDrawer);


                var steps = (lfieMax - 200) / 20;
                var x = barDrawer.worldPosition.X;
                barDrawer.VerticalFrame(3, 4);
                barDrawer.color = Color.White;
                for (var i = 0; i < steps - 1; i++)
                {
                    barDrawer.worldPosition.X -= 32;
                    spriteBatch.Draw(barDrawer);
                }


                var barEdgeDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.UI.Witchy.PotionBarEdge.Asset, Main.screenPosition);
                barEdgeDrawer.VerticalFrame(2, 3);
                barEdgeDrawer.color = Color.White;
                barEdgeDrawer.worldPosition.X = barDrawer.worldPosition.X - 32 - 2;
                barEdgeDrawer.worldPosition.Y += TowardsBottom + BarOffsetTowardsBottom;
                spriteBatch.Draw(barEdgeDrawer);
            }

            void DrawGlowMask()
            {
                var tex = DitheredVersion ? AssetReferences.Assets.Textures.UI.Witchy.PotionGuardGlowMaskDithered.Asset : AssetReferences.Assets.Textures.UI.Witchy.PotionGuardGlowMask.Asset;
                var barEdgeDrawer = SpritebatchDrawer.FromTextureGetLightingColor(tex, Main.screenPosition);
                barEdgeDrawer.sourceRect = PotionGlowMaskRect;
                barEdgeDrawer.drawOrigin = Vector2.Zero;
                barEdgeDrawer.color = Color.White * ExtraMath.Osc(0.5f, 1f, speed: 2F);
                barEdgeDrawer.worldPosition = new Vector2(Main.screenWidth - 227, 40) + Main.screenPosition;
                barEdgeDrawer.worldPosition.X -= ExtraLeftOffset;
                spriteBatch.Draw(barEdgeDrawer);

                barEdgeDrawer.sourceRect = PotionBarGlowMaskRect;

                //            barEdgeDrawer.worldPosition = new Vector2(Main.screenWidth - 227, 40) + Main.screenPosition;
                var steps = (lfieMax - (int)HealthInBar) / 20;
                var x = barEdgeDrawer.worldPosition.X;
                barEdgeDrawer.worldPosition.X = x - 32;
                spriteBatch.Draw(barEdgeDrawer);
                for (var i = 0; i < steps - 1; i++)
                {
                    barEdgeDrawer.worldPosition.X -= 32;
                    spriteBatch.Draw(barEdgeDrawer);
                }
                barEdgeDrawer.worldPosition.X -= 22;
                barEdgeDrawer.sourceRect = PotionEdgeBarGlowMaskRect;
                spriteBatch.Draw(barEdgeDrawer);
            }


            var barDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.UI.Witchy.PotionBar.Asset, Main.screenPosition);
            barDrawer.worldPosition.X += Main.screenWidth - TowardsLeft - BarOffsetTowardsLeft;
            barDrawer.worldPosition.Y += TowardsBottom + BarOffsetTowardsBottom + BarOffset2TowardsBottom;
            barDrawer.VerticalFrame(1, 4);
            barDrawer.color = Color.White;
    

            var steps = (lfieMax - (int)HealthInBar) / 20;
            var x = barDrawer.worldPosition.X;
            barDrawer.worldPosition.X = x;
            spriteBatch.Draw(barDrawer);
            for (var i = 0; i < steps - 1; i++)
            {
                barDrawer.worldPosition.X -= 32;
                spriteBatch.Draw(barDrawer);
            }


            var barEdgeDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.UI.Witchy.PotionBarEdge.Asset, Main.screenPosition);
            barEdgeDrawer.color = Color.White;
            barEdgeDrawer.worldPosition.X = barDrawer.worldPosition.X - 32 - 2;
            barEdgeDrawer.worldPosition.Y += TowardsBottom + BarOffsetTowardsBottom;
            barEdgeDrawer.VerticalFrame(1, 3);
            spriteBatch.Draw(barEdgeDrawer);



            DrawMask();


            var drawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.Textures.UI.Witchy.PotionGuard.Asset, Main.screenPosition);
            drawer.color = Color.White;
            drawer.worldPosition.X += Main.screenWidth - TowardsLeft;
            drawer.worldPosition.Y += TowardsBottom;
            spriteBatch.Draw(drawer);

            /*
            var rect = AssetReferences.Assets.GlowMasks.WhiteSquare.Asset;
            spriteBatch.Draw(rect.Value, LiquidRect, Color.White);
            */


            var index = 0;
            var life = (float)_snapShot.Life;
            var remaining = _snapShot.Life - HealthInBar;
            var remainingMax = _snapShot.LifeMax - HealthInBar;

            var lifeRatio = MathHelper.Clamp(life / (float)remainingMax, 0, 1);
            lifeRatio = 1f - lifeRatio;

            //At 400 it's 0
            //At 200 it's 1

            var diff = life - HealthInBar;
            var leftToRightRatio = diff / HealthInBar;
            leftToRightRatio = 1f - leftToRightRatio;
            leftToRightRatio = MathHelper.Clamp(leftToRightRatio, 0f, 1f);

            var lifeRatio2 = (float)MathHelper.Clamp(_snapShot.Life / HealthInBar, 0f, 1f);
            lifeRatio2 = 1f - lifeRatio2;
            //Nowe we need the center point of the ball and to spam points around it
            var ballCenter = new Vector2(Main.screenWidth - 138, 124);
            void Push(Vector2 pos)
            {
                if (PointBuffer.Length <= index)
                    return;
                PointBuffer[index++] = pos;
            }

            var rightBar = new Vector2(TopLeftBar.X + 562, TopLeftBar.Y + 36);
            var midPoint = TopLeftBar.X + rightBar.X;
            midPoint *= 0.5F;
    

            void SetLifePoints()
            {
                index = 0;
                for (var j = 0; j < 3; j++)
                {
                    for (var i = TopLeftBar.X; i <= rightBar.X; i += 32)
                    {
                        if ((j == 1 || j == 2) && i < midPoint)
                            continue;

                        var pos = new Vector2(i + 24, TopLeftBar.Y + 64);
                        if (j == 0)
                        {
                            pos.X = MathHelper.Lerp(
                                pos.X,
                                rightBar.X,
                                lifeRatio * 0.3f);
                        }
                        pos = Vector2.Lerp(pos, rightBar, leftToRightRatio * 0.3f);
                        pos = Vector2.Lerp(pos, pos + new Vector2(0, 252), lifeRatio);

                        //     pos.X = MathHelper.Lerp(pos.X, rightBar.X, lifeRatio);
                        pos.Y += j * 80;
                        Push(pos);
                    }
                }
            }
            void SetManaPoints()
            {
                var fillRatio = Main.LocalPlayer.GetModPlayer<PotionHealthPlayer>().GetReserveManaFillRatio();
                fillRatio = 1f - fillRatio;
                index = 0;
           var worldPosition = TopLeftManaStar;
                //   gradientDrawer.worldPosition += new Vector2(16, 8);
                worldPosition += new Vector2(-64, 80);
                worldPosition.Y += 100;
                for (var i = 0; i < PointBuffer.Length; i++)
                {
                    var pos = worldPosition;
                    var ratio = (float)i / 3f;
                    ratio %= 1.0f;
                    pos.X += ratio * 16;
                    pos.Y += ExtraMath.Osc(-64, 64, speed: 6, i * 2 );
                    pos.Y += MathHelper.Lerp(0, 384, fillRatio);
                    PointBuffer[i] = pos;
                }

            }
            void DrawMana()
            {
                SetManaPoints();
                PotionLiquidRenderer.waveAmplitude = 0.02f;
                PotionLiquidRenderer.waveFrequency = 0.025f;
                PotionLiquidRenderer.SimulateManaWithInitialPotions(PointBuffer, TopLeftBar, LiquidRect.Size());
                PotionLiquidRenderer.SimulateManaBackWithInitialPotions(PointBuffer, TopLeftBar, LiquidRect.Size());

                using var liquidTarget = RT.Context(RenderTargets.ScreenTarget);
                using var potionTarget = RT.Context(RenderTargets.ScreenTarget);
                using var glowMaskOcclusionTarget = RT.Context(RenderTargets.ScreenTarget);

                spriteBatch.EndOut(out var oldParameters);
                using (RT.Clear(new RenderTargetBinding[2] { potionTarget.Target, glowMaskOcclusionTarget.Target }, Color.Transparent))
                {
                    PotionLiquidRenderer.RenderReserveMana(spriteBatch, TopLeftLiquid);
                }
                using (RT.Clear(liquidTarget, Color.Transparent))
                {
                    var white = SpriteWhiteShader.Instance;


                    using (spriteBatch.Ctx(oldParameters with { sortMode = SpriteSortMode.Deferred, effect = white }))
                    {
                        DrawReserveManaMask();
                    }
                    using (spriteBatch.Ctx(oldParameters with { blendState = CustomBlendStates.Multiply, matrix = Matrix.Identity }))
                    {
                        spriteBatch.Draw(potionTarget, Vector2.Zero, Color.White);
                    }
                }



                spriteBatch.Begin(oldParameters with { matrix = Matrix.Identity });
                spriteBatch.Draw(liquidTarget, Vector2.Zero, Color.White);
                spriteBatch.End();


                spriteBatch.Begin(oldParameters);

            }

            void DrawLife()
            {
                SetLifePoints();
                PotionLiquidRenderer.waveAmplitude = 0.02f;
                PotionLiquidRenderer.waveFrequency = 0.025f;
                PotionLiquidRenderer.SimulateWithInitialPotions(PointBuffer, TopLeftBar, LiquidRect.Size());
                PotionLiquidRenderer.SimulateBackWithInitialPotions(PointBuffer, TopLeftBar, LiquidRect.Size());

                using var liquidTarget = RT.Context(RenderTargets.ScreenTarget);
                using var potionTarget = RT.Context(RenderTargets.ScreenTarget);
                using var glowMaskOcclusionTarget = RT.Context(RenderTargets.ScreenTarget);

                spriteBatch.EndOut(out var oldParameters);
                using (RT.Clear(new RenderTargetBinding[2] { potionTarget.Target, glowMaskOcclusionTarget.Target }, Color.Transparent))
                {
                    PotionLiquidRenderer.Render(spriteBatch, TopLeftLiquid);
                }
                using (RT.Clear(liquidTarget, Color.Transparent))
                {
                    var white = SpriteWhiteShader.Instance;


                    using (spriteBatch.Ctx(oldParameters with { sortMode = SpriteSortMode.Deferred, effect = white }))
                    {
                        DrawMask();
                    }
                    using (spriteBatch.Ctx(oldParameters with { blendState = CustomBlendStates.Multiply, matrix = Matrix.Identity }))
                    {
                        spriteBatch.Draw(potionTarget, Vector2.Zero, Color.White);
                    }
                }



                spriteBatch.Begin(oldParameters with { matrix = Matrix.Identity });
                spriteBatch.Draw(liquidTarget, Vector2.Zero, Color.White);
                spriteBatch.End();

                using (RT.Clear(liquidTarget, Color.Transparent))
                {
                    //Draw glow masks

                    var hueShift = AssetReferences.Assets.Effects.Generic.LiquidHealth.HueShift.CreatePixelPass();
                    var hs = Main.LocalPlayer.GetModPlayer<PotionHealthPlayer>().hueShift;
                    if (hs != 0)
                    {

                        hueShift.Parameters.hueShift = hs;
                        hueShift.Apply();
                        using (spriteBatch.Ctx(oldParameters with
                        {
                            effect = hueShift.Shader,
                            sortMode = SpriteSortMode.Deferred,
                            blendState = BlendState.AlphaBlend
                        }))
                        {
                            DrawGlowMask();
                        }
                    }
                    else
                    {
                        using (spriteBatch.Ctx(oldParameters with
                        {
                            sortMode = SpriteSortMode.Deferred,
                            blendState = BlendState.AlphaBlend
                        }))
                        {
                            DrawGlowMask();
                        }
                    }

                }


                var liquidCombine = AssetReferences.Assets.Effects.Generic.LiquidHealth.LiquidCombine.CreatePixelPass();
                liquidCombine.Parameters.mixSampler = new()
                {
                    Texture = glowMaskOcclusionTarget,
                    Sampler = SamplerState.LinearClamp
                };
                liquidCombine.Apply();
                spriteBatch.Begin(oldParameters with { effect = liquidCombine.Shader, matrix = Matrix.Identity });
                spriteBatch.Draw(liquidTarget, Vector2.Zero, Color.White);
                spriteBatch.End();


                if (PotionHealthPlayer.hurtTimer > 0)
                {
                    var white2 = SpriteWhiteShader.Instance;
                    spriteBatch.Begin(oldParameters with { effect = white2, matrix = Matrix.Identity });
                    spriteBatch.Draw(liquidTarget, Vector2.Zero, Color.Red * EasingFunction.OutQuad(PotionHealthPlayer.hurtTimer / 30f));
                    spriteBatch.End();
                }

                spriteBatch.Begin(oldParameters);

            }

            DrawLife();

            DrawMana();

            var font = FontAssets.DeathText.Value;
            var healthText = Main.LocalPlayer.statLife.ToString();
            var size = font.MeasureString(healthText);
            var origin = size * 0.5F;
            var healthScale = 1.25f;
            ballCenter += new Vector2(-ExtraLeftOffset, 0);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font,
            healthText, ballCenter, Color.White, 0, origin, Vector2.One * healthScale);

            var maxHealthText = "/" + Main.LocalPlayer.statLifeMax2.ToString();
            size = font.MeasureString(maxHealthText);
            origin = size * 0.5F;
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font,
                maxHealthText, ballCenter + new Vector2(0, 32), Color.DarkGray, 0, origin, Vector2.One * 0.5F * healthScale);
        }
        float uIScale = Main.UIScale;
        float downScale = uIScale - 0.34F;
        spriteBatch.EndOut(out var oldParameters);
        Main.UIScale = downScale;
        PlayerInput.SetZoom_Scaled(1f / downScale);
        spriteBatch.Begin(oldParameters with { matrix = Main.UIScaleMatrix });

        DrawInner();

        spriteBatch.End();

        Main.UIScale = uIScale;
        PlayerInput.SetZoom_Scaled(1f / uIScale);

        spriteBatch.Begin(oldParameters with { matrix = Main.UIScaleMatrix });

    }
    public override void DrawMana(SpriteBatch spriteBatch)
    {
        base.DrawMana(spriteBatch);
        string vanillaFolder = "Images/UI/PlayerResourceSets/FancyClassic/";

        if (Main.gameMenu)
            return;

        var starBacking = Main.Assets.Request<Texture2D>(vanillaFolder + "Star_Single");
        var starFill = Main.Assets.Request<Texture2D>(vanillaFolder + "Star_Fill");


        var o = 64;
        var startPosition = new Vector2();
        startPosition.X += Main.screenWidth - TowardsLeft - BarOffsetTowardsLeft;
        startPosition.X += o;
        startPosition.Y += TowardsBottom ;

        var rotatePosition = startPosition;
        rotatePosition.X += o;
        rotatePosition.Y -= 32;

        Vector2 GetStarOffset(float index)
        {
            var radians = index * -0.23f;
            radians -= 0.6f;
            if(index >= 10)
            {
                radians += MathHelper.ToRadians(110);
            }
            var o = startPosition.RotatedBy(radians, rotatePosition);
            if(index >= 10)
            {
                var dir = (o - rotatePosition).SafeNormalize(Vector2.Zero);
                dir *= 16;
                o += dir;
            }
  
            return o;
            //return Vector2.Zero;
        }
        var drawer = SpritebatchDrawer.FromTextureWhite(starBacking);

        var manaDrawer = SpritebatchDrawer.FromTextureWhite(starFill);
        var segments = _snapShot.AmountOfManaStars;
        var remainingMana = (float)_snapShot.Mana;
        var div = (float)_snapShot.ManaPerSegment;
      
        for(var i = segments; i > 0; i--)
        {
            var offset = GetStarOffset(i);
            offset.X -= 5;
            offset.Y += 2;
            var fillAmount = MathHelper.Clamp(remainingMana / div, 0f, 1f);
            drawer.worldPosition = offset + Main.screenPosition;
            drawer.worldPosition += new Vector2(40, 8);
            spriteBatch.Draw(drawer);

            manaDrawer.worldPosition = drawer.worldPosition;
            manaDrawer.color = Color.White * fillAmount;
            spriteBatch.Draw(manaDrawer);
            remainingMana -= _snapShot.ManaPerSegment;
        }

    }

}
