using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Core;
using Stellamod.Core.Rendering.RTs;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Stellamod.Core.DialogueTowning
{
    public class DialogueTowningButtonUI : UIPanel
    {
        bool _isShining;
        private float _realHoverAlpha;
        private float _hoverAlpha;
        private float _timer;
        private float _spriteAlpha;
        public DialogueTowningButtonUI()
        {
            realText = string.Empty;
        }

        public override void OnInitialize()
        {
            base.OnInitialize();
            Width.Pixels = 200;
            Height.Pixels = 42;
            BackgroundColor = Color.Transparent;
            BorderColor = Color.Transparent;
            OnLeftClick += OnButtonClick;
            OnMouseOver += OnMouseHover;
            
        }

        float ShineTime => 0.85f;
        public int index;
        public string realText;
        public Action onClickEvent;
        public float alpha;
        public float shineTimer;
        public void StartShine()
        {
            shineTimer = 0;
            _isShining = true;
        }
        public SpeechBoxTalkingParameters talkingParameters;
        private void OnButtonClick(UIMouseEvent evt, UIElement listeningElement)
        {
            SoundStyle soundStyle = SoundID.MenuTick;
            SoundEngine.PlaySound(soundStyle);
            onClickEvent?.Invoke();
            StartShine();
        }

        private void OnMouseHover(UIMouseEvent evt, UIElement listeningElement)
        {

        }


        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (_isShining)
            {
                shineTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if(shineTimer >= ShineTime)
                {
                    shineTimer = 0;
                    _isShining = false;
                }
            }
            if (IsMouseHovering)
            {
                _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (_timer >= 0.12f)
                {
                    _timer = 0.12f;
                }
            }
            else
            {
                _timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (_timer <= 0)
                {
                    _timer = 0f;
                }
            }
            _hoverAlpha = _timer / 0.12f;
            _realHoverAlpha = MathHelper.Lerp(_realHoverAlpha, _hoverAlpha, (float)gameTime.ElapsedGameTime.TotalSeconds * 32);
            _spriteAlpha = MathHelper.Lerp(_spriteAlpha, alpha, (float)gameTime.ElapsedGameTime.TotalSeconds * 12);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
            bool contains = ContainsPoint(Main.MouseScreen);
            if (contains && !PlayerInput.IgnoreMouseInterface)
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            var terrariaYellow = new Color(255, 230, 71);
            var textColor = Color.Lerp(Color.White, terrariaYellow, _realHoverAlpha);
            CalculatedStyle dimensions = GetDimensions();
            Rectangle rect = dimensions.ToRectangle();
            rect.Y += 8;


            rect = rect.CenterPad((int)(16 * _realHoverAlpha));
            //Daraw the background for the button
            var nameTagDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Content.GooberPortraits.NameTag.Asset, Vector2.Zero);

            nameTagDrawer.worldPosition = Main.screenPosition + rect.Center();
            nameTagDrawer.worldPosition.Y += MathHelper.Lerp(16, 0, _spriteAlpha);
       //     nameTagDrawer.worldPosition.Y += MathHelper.Lerp(0, -8, _realHoverAlpha);

            nameTagDrawer.color = Color.White * ExtraMath.Osc(0.8f, 1f, speed: 3, offset: index) * _spriteAlpha;
            var scale = rect.Size() / AssetReferences.Content.GooberPortraits.NameTag.Asset.Value.Size() ;
            scale *= MathHelper.Lerp(1f, 0.9f, EasingFunction.InOutSine(_spriteAlpha));
            nameTagDrawer.scale = scale;
            nameTagDrawer.CenterOrigin();



            var gradientPass = AssetReferences.Assets.Effects.CrystalShaders.SimpleGradient.CreatePixelPass();
            Color startColor = Color.Lerp(talkingParameters.profile.startGradientColor, Color.Black, 0.25f);
            Color endColor = Color.Lerp(talkingParameters.profile.endGradientColor, Color.Black, 0.25f);
            gradientPass.Parameters.startGradientColor = startColor.ToVector4();
            gradientPass.Parameters.endGradientColor = endColor.ToVector4();
            gradientPass.Apply();

            using (new SpritebatchContext(spriteBatch, spriteBatch.Parameters with { effect = gradientPass.Shader }))
            {
                nameTagDrawer.color *= 0.5f;
                spriteBatch.Draw(nameTagDrawer);
            }

            if(talkingParameters.profile.boxStyle is IButtonStyle buttonStyle)
            {

                //   drawRect = drawRect.CenterPad(-16, -4);

                buttonStyle.RenderButton(new(spriteBatch, nameTagDrawer));
            }

            var nameTagOutlineDrawer = nameTagDrawer;
            nameTagOutlineDrawer.texture = AssetReferences.Content.GooberPortraits.NameTagOutline.Asset.Value;
            nameTagOutlineDrawer.color = Color.Lerp(Color.White, terrariaYellow, _realHoverAlpha) * _spriteAlpha;
            nameTagOutlineDrawer.color *= MathHelper.Lerp(0.25f, 1f, _realHoverAlpha);
            nameTagOutlineDrawer.color *= MathHelper.Lerp(1f, ExtraMath.Osc(0.5f, 1f, speed: 16), _realHoverAlpha);
            spriteBatch.Draw(nameTagOutlineDrawer);

            if(shineTimer > 0)
            {
                using var rt = RT.Context(RenderTargets.ScreenTarget);
                using var rt2 = RT.Context(RenderTargets.ScreenTarget);
                spriteBatch.EndOut(out var oldParameters);

                using(RT.Clear(rt, Color.Transparent))
                {
                    using(new SpritebatchContext(spriteBatch, oldParameters with { matrix = Matrix.Identity }))
                    {
                        spriteBatch.Draw(nameTagDrawer);
                    }
      
                }
                using (RT.Clear(rt2, Color.Transparent))
                {
                    using (new SpritebatchContext(spriteBatch, oldParameters with { matrix = Matrix.Identity }))
                    {
                        var ratio = shineTimer / ShineTime;
                        var ease = EasingFunction.OutQuad(ratio);
                        var inOut = EasingFunction.QuadraticBump(ratio);
                        nameTagDrawer.texture = AssetReferences.Content.GooberPortraits.NameTagShine.Asset.Value;
                        nameTagDrawer.worldPosition.X += MathHelper.Lerp(-32, 256, ease);
                        nameTagDrawer.color = Color.Lerp(Color.Transparent, terrariaYellow, inOut);
                        spriteBatch.Draw(nameTagDrawer);
                    }

                }


                var maskCombine = AssetReferences.Assets.Effects.MaskA.CreatePixelPass();
                maskCombine.Parameters.maskTexture = rt.Target;
                maskCombine.Apply();
                using(new SpritebatchContext(spriteBatch, oldParameters with { effect = maskCombine.Shader }))
                {
                    spriteBatch.Draw(rt2, Vector2.Zero, Color.White);
                }

                spriteBatch.Begin(oldParameters);
 
            }
            Vector2 pos = rect.Center();
            pos -= FontAssets.DeathText.Value.MeasureString(realText) * 0.5f * 0.65f;
        pos.Y += MathHelper.Lerp(16, 0, _spriteAlpha);
            var snippets = TextHelper.ParseMessage(FontAssets.DeathText.Value, realText, pos, Vector2.One * 0.65f, lineSpacing: 65, maxWidth: 400);
            for(var i = 0; i < snippets.Length; i++)
            {
                ref var snippet = ref snippets[i];
                snippet.characterColor = textColor * _spriteAlpha;
            }


            TextHelper.DrawStringIndividually(FontAssets.DeathText.Value, spriteBatch, snippets);
        }
    }
}
