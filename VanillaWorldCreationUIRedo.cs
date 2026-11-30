using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Reflection;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace Stellamod
{
    [Autoload(Side = ModSide.Client)]
    public class VanillaWorldCreationUIRedo : ModSystem
    {
        private Asset<Texture2D> _BorderTexture => AssetReferences.Assets.Textures.UI.PreviewBorder.Asset;
        private Asset<Texture2D> _BackgroundExpertTexture;
        private Asset<Texture2D> _BackgroundNormalTexture;
        private Asset<Texture2D> _BackgroundMasterTexture;
        private Asset<Texture2D> _BunnyExpertTexture => AssetReferences.Assets.Textures.UI.PreviewDifficultyExpert.Asset;
        private Asset<Texture2D> _BunnyNormalTexture => AssetReferences.Assets.Textures.UI.PreviewDifficultyNormal.Asset;
        private Asset<Texture2D> _BunnyCreativeTexture => AssetReferences.Assets.Textures.UI.PreviewDifficultyMJourny.Asset;
        private Asset<Texture2D> _BunnyMasterTexture => AssetReferences.Assets.Textures.UI.PreviewDifficultyMaster.Asset;
        private Asset<Texture2D> _EvilRandomTexture => AssetReferences.Assets.Textures.UI.PreviewBlankWorld.Asset;
        private Asset<Texture2D> _EvilCorruptionTexture => AssetReferences.Assets.Textures.UI.PreviewBlankWorld.Asset;
        private Asset<Texture2D> _EvilCrimsonTexture => AssetReferences.Assets.Textures.UI.PreviewBlankWorld.Asset;
        private Asset<Texture2D> _SizeSmallTexture => AssetReferences.Assets.Textures.UI.PreviewSizeWorldVeil.Asset;
        private Asset<Texture2D> _SizeMediumTexture => AssetReferences.Assets.Textures.UI.PreviewSizeWorldVeil.Asset;
        private Asset<Texture2D> _SizeLargeTexture => AssetReferences.Assets.Textures.UI.PreviewSizeWorldVeil.Asset;
        public override void Load()
        {
            base.Load();
            _BackgroundNormalTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyNormal1");
            _BackgroundExpertTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyExpert1");
            _BackgroundMasterTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyMaster1");
            On_UIWorldCreationPreview.DrawSelf += DrawWorldPreviewUI;
        }

        public override void Unload()
        {
            base.Unload();
            _BackgroundNormalTexture = null;
            _BackgroundExpertTexture = null;
            _BackgroundMasterTexture = null;
        }

        private void DrawWorldPreviewUI(On_UIWorldCreationPreview.orig_DrawSelf orig, UIWorldCreationPreview self, SpriteBatch spriteBatch)
        {
            if (!LunarVeilClientConfig.Instance.VanillaUIRespritesToggle)
            {
                orig(self, spriteBatch);
                return;
            }

            DrawWorldPreview(self, spriteBatch);
        }

        private void DrawWorldPreview(UIWorldCreationPreview uiItem, SpriteBatch spriteBatch)
        {
            byte _difficulty = uiItem._difficulty;
            byte _evil = uiItem._evil;
            byte _size = uiItem._size;

            CalculatedStyle dimensions = uiItem.GetDimensions();
            Vector2 position = new Vector2(dimensions.X + 4f, dimensions.Y + 4f);
            Color color = Color.White;
            switch (_difficulty)
            {
                case 0:
                case 3:
                    spriteBatch.Draw(_BackgroundNormalTexture.Value, position, Color.White);
                    color = Color.White;
                    break;
                case 1:
                    spriteBatch.Draw(_BackgroundExpertTexture.Value, position, Color.White);
                    color = Color.DarkGray;
                    break;
                case 2:
                    spriteBatch.Draw(_BackgroundMasterTexture.Value, position, Color.White);
                    color = Color.DarkGray;
                    break;
            }

            switch (_size)
            {
                case 0:
                    spriteBatch.Draw(_SizeSmallTexture.Value, position, color);
                    break;
                case 1:
                    spriteBatch.Draw(_SizeMediumTexture.Value, position, color);
                    break;
                case 2:
                    spriteBatch.Draw(_SizeLargeTexture.Value, position, color);
                    break;
            }

            switch (_evil)
            {
                case 0:
                    spriteBatch.Draw(_EvilRandomTexture.Value, position, color);
                    break;
                case 1:
                    spriteBatch.Draw(_EvilCorruptionTexture.Value, position, color);
                    break;
                case 2:
                    spriteBatch.Draw(_EvilCrimsonTexture.Value, position, color);
                    break;
            }

            switch (_difficulty)
            {
                case 0:
                    spriteBatch.Draw(_BunnyNormalTexture.Value, position, color);
                    break;
                case 1:
                    spriteBatch.Draw(_BunnyExpertTexture.Value, position, color);
                    break;
                case 2:
                    spriteBatch.Draw(_BunnyMasterTexture.Value, position, color * 1.2f);
                    break;
                case 3:
                    spriteBatch.Draw(_BunnyCreativeTexture.Value, position, color);
                    break;
            }

            spriteBatch.Draw(_BorderTexture.Value, new Vector2(dimensions.X, dimensions.Y), Color.White);
        }
    }
}
