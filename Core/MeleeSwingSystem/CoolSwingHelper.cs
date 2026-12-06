using ReLogic.Content;
using Stellamod.Core.Shaders;
using Stellamod.Core.StaminaSystem;
using Stellamod.Core.SwingSystem;
using Terraria;
using Terraria.DataStructures;
using static Terraria.GameContent.Biomes.DunesBiome;


namespace Stellamod.Core.MeleeSwingSystem;

public readonly record struct ExtenderDrawParametersFull(Projectile Projectile, Asset<Texture2D> ExtenderTexture, Color InnerColor, Color OuterColor, int SwingDirection, Vector2[] TrailCache, float[] RotationCache);
public readonly record struct ExtenderDrawParameters(Projectile Projectile, Asset<Texture2D> ExtenderTexture, Color InnerColor, Color OuterColor, int SwingDirection); 
public static class CoolSwingHelper
{
    public static void DrawExtenderHalf(SpriteBatch spriteBatch, ExtenderDrawParametersFull drawParameters)
    {
        SwordBeamShader swordBeamShader = SwordBeamShader.Instance;
        swordBeamShader.InnerColor = drawParameters.InnerColor;
        swordBeamShader.OuterColor = drawParameters.OuterColor;

        SpriteEffects spriteEffects = SpriteEffects.None;
        if (drawParameters.SwingDirection == 1)
        {
            spriteEffects = SpriteEffects.FlipHorizontally;
        }


        Texture2D texture = drawParameters.ExtenderTexture.Value;
        Vector2 offset = (drawParameters.Projectile.rotation + MathHelper.ToRadians(-45)).ToRotationVector2() * drawParameters.Projectile.height / 2;
        Vector2 origin = texture.Size() / 2f;
        Vector2 drawPos = drawParameters.Projectile.Center - Main.screenPosition + new Vector2(0f, drawParameters.Projectile.gfxOffY);
        float rotationOffset = MathHelper.ToRadians(45);
        drawPos += offset;

        var lightColor = Lighting.GetColor(drawParameters.Projectile.Center.ToTileCoordinates());
        Color drawColor = Color.White.MultiplyRGB(lightColor) * 0.2f;

        float drawScale = 1.15f * 0.5F;
        using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = swordBeamShader.Effect }))
        {
            var afterImageCache = drawParameters.TrailCache;
            var swingRotationCache = drawParameters.RotationCache;
            for (int a = 0; a < afterImageCache.Length; a++)
            {
                float interpolant = a;
                interpolant /= afterImageCache.Length;
                interpolant = 1f - interpolant;
                Color drawColor2 = drawParameters.OuterColor;
                drawColor2 *= EasingFunction.InOutSine(interpolant);
                Vector2 position = afterImageCache[a];
                float drawRotation = swingRotationCache[a];

                Vector2 offset2 = (drawRotation + MathHelper.ToRadians(-45)).ToRotationVector2() * drawParameters.Projectile.height / 2;
                position += offset2;
                spriteBatch.Draw(texture,
                  position - Main.screenPosition + new Vector2(0f, drawParameters.Projectile.gfxOffY),
                    null, drawColor2, drawRotation + rotationOffset, origin, drawScale, spriteEffects, 0); // drawing the sword itself
            }

            spriteBatch.Draw(texture,
               drawPos,
                  null, drawColor, drawParameters.Projectile.rotation + rotationOffset, origin, drawScale, spriteEffects, 0);

            spriteBatch.Draw(texture,
               drawPos,
                  null, drawColor, drawParameters.Projectile.rotation + rotationOffset, origin, drawScale, spriteEffects, 0);
        }



    }


    public static void DrawExtender(SpriteBatch spriteBatch, ExtenderDrawParametersFull drawParameters)
    {
        SwordBeamShader swordBeamShader = SwordBeamShader.Instance;
        swordBeamShader.InnerColor = drawParameters.InnerColor;
        swordBeamShader.OuterColor = drawParameters.OuterColor;

        SpriteEffects spriteEffects = SpriteEffects.None;
        if (drawParameters.SwingDirection == 1)
        {
            spriteEffects = SpriteEffects.FlipHorizontally;
        }


        Texture2D texture = drawParameters.ExtenderTexture.Value;
        Vector2 offset = (drawParameters.Projectile.rotation + MathHelper.ToRadians(-45)).ToRotationVector2() * drawParameters.Projectile.height / 2;
        Vector2 origin = texture.Size() / 2f;
        Vector2 drawPos = drawParameters.Projectile.Center - Main.screenPosition + new Vector2(0f, drawParameters.Projectile.gfxOffY);
        float rotationOffset = MathHelper.ToRadians(45);
        drawPos += offset;

        var lightColor = Lighting.GetColor(drawParameters.Projectile.Center.ToTileCoordinates());
        Color drawColor = Color.White.MultiplyRGB(lightColor) * 0.2f;

        float drawScale = 1.15f;
        using(spriteBatch.Ctx(spriteBatch.Parameters with { effect = swordBeamShader.Effect }))
        {
            var afterImageCache = drawParameters.TrailCache;
            var swingRotationCache = drawParameters.RotationCache;
            for (int a = 0; a < afterImageCache.Length; a++)
            {
                float interpolant = a;
                interpolant /= afterImageCache.Length;
                interpolant = 1f - interpolant;
                Color drawColor2 = drawParameters.OuterColor;
                drawColor2 *= EasingFunction.InOutSine(interpolant);
                Vector2 position = afterImageCache[a];
                float drawRotation = swingRotationCache[a];

                Vector2 offset2 = (drawRotation + MathHelper.ToRadians(-45)).ToRotationVector2() * drawParameters.Projectile.height / 2;
                position += offset2;
                spriteBatch.Draw(texture,
                  position - Main.screenPosition + new Vector2(0f, drawParameters.Projectile.gfxOffY),
                    null, drawColor2, drawRotation + rotationOffset, origin, drawScale, spriteEffects, 0); // drawing the sword itself
            }


            spriteBatch.Draw(texture,
               drawPos,
                  null, drawColor, drawParameters.Projectile.rotation + rotationOffset, origin, drawScale, spriteEffects, 0);
        }
       


    }


    public static void DrawExtender(SpriteBatch spriteBatch, ExtenderDrawParameters drawParameters)
    {
        SwordBeamShader swordBeamShader = SwordBeamShader.Instance;
        swordBeamShader.InnerColor = drawParameters.InnerColor;
        swordBeamShader.OuterColor = drawParameters.OuterColor;

        SpriteEffects spriteEffects = SpriteEffects.None;
        if (drawParameters.SwingDirection == 1)
        {
            spriteEffects = SpriteEffects.FlipHorizontally;
        }


        Texture2D texture = drawParameters.ExtenderTexture.Value;
        Vector2 offset = (drawParameters.Projectile.rotation + MathHelper.ToRadians(-45)).ToRotationVector2() * drawParameters.Projectile.height / 2;
        Vector2 origin = texture.Size() / 2f;
        Vector2 drawPos = drawParameters.Projectile.Center - Main.screenPosition + new Vector2(0f, drawParameters.Projectile.gfxOffY);
        float rotationOffset = MathHelper.ToRadians(45);
        drawPos += offset;

        var lightColor = Lighting.GetColor(drawParameters.Projectile.Center.ToTileCoordinates());
        Color drawColor = Color.White.MultiplyRGB(lightColor) * 0.2f;

        float drawScale = 1.15f;
        spriteBatch.Restart(blendState: BlendState.AlphaBlend, effect: swordBeamShader.Effect);


        var afterImageCache = drawParameters.Projectile.oldPos;
        var swingRotationCache = drawParameters.Projectile.oldRot;
        for (int a = 0; a < afterImageCache.Length; a++)
        {
            float interpolant = a;
            interpolant /= afterImageCache.Length;
            interpolant = 1f - interpolant;
            Color drawColor2 = drawParameters.OuterColor;
            drawColor2 *= EasingFunction.InOutSine(interpolant);
            Vector2 position = afterImageCache[a];
            float drawRotation = swingRotationCache[a];

            Vector2 offset2 = (drawRotation + MathHelper.ToRadians(-45)).ToRotationVector2() * drawParameters.Projectile.height / 2;
            position += offset2;
            spriteBatch.Draw(texture,
              position - Main.screenPosition + new Vector2(0f, drawParameters.Projectile.gfxOffY),
                null, drawColor2, drawRotation + rotationOffset, origin, drawScale, spriteEffects, 0); // drawing the sword itself
        }


        spriteBatch.Draw(texture,
           drawPos,
              null, drawColor, drawParameters.Projectile.rotation + rotationOffset, origin, drawScale, spriteEffects, 0);
    }
    

    /// <summary>
    /// Performs a cool swing!
    /// </summary>
    /// <param name="player"></param>
    /// <param name="source"></param>
    /// <param name="position"></param>
    /// <param name="velocity"></param>
    /// <param name="type"></param>
    /// <param name="damage"></param>
    /// <param name="knockback"></param>
    public static void DoACoolSwing(
        Player player,
        EntitySource_ItemUse_WithAmmo source,
        Vector2 position,
        Vector2 velocity,
        int type,
        int damage,
        float knockback)
    {
        SwingPlayerV2 comboPlayer = player.GetModPlayer<SwingPlayerV2>();
        int combo = comboPlayer.ComboCounter;
        int dir = comboPlayer.ComboDirection;
        Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback,
            player.whoAmI, ai1: dir, ai2: combo);
        comboPlayer.IncreaseCombo();
    }
    public static void DoAStaminaSwing(
        Player player,
        EntitySource_ItemUse_WithAmmo source,
        Vector2 position,
        Vector2 velocity,
        int type,
        int damage,
        float knockback)
    {
        StaminaNDashPlayer dashPlayer = player.GetModPlayer<StaminaNDashPlayer>();
        SwingPlayerV2 comboPlayer = player.GetModPlayer<SwingPlayerV2>();
        int combo = comboPlayer.StaminaComboCounter;
        int dir = comboPlayer.ComboDirection;


        Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback,
            player.whoAmI, ai1: dir, ai2: combo);
        comboPlayer.IncreaseCombo();


    }
    public static void DoAStaminaAttack(
        Player player,
        EntitySource_ItemUse_WithAmmo source,
        Vector2 position,
        Vector2 velocity,
        int type,
        int damage,
        float knockback)
    {

        Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback,
            player.whoAmI);


    }


    public static void DoBasicOrStaminaSwing(Item item, Player player,
        EntitySource_ItemUse_WithAmmo source,
        Vector2 position,
        Vector2 velocity,
        int type,
        int damage,
        float knockback)
    {
        if (player.altFunctionUse == 2)
        {
            if(item.TryGetGlobalItem(out CoolSwingGlobalItem cs))
            {
                player.GetModPlayer<StaminaNDashPlayer>().Consume(cs.meleeSwingStaminaCost);
                player.GetModPlayer<StaminaNDashPlayer>().StaminaEffects(player);
                DoAStaminaSwing(player, source, position, velocity, item.StaminaShoot, (int)(damage * item.StaminaDamageMultiplier), knockback);
                PixelPrimitiveCircleFactory.CreateGenericInBoom(player.Center, Color.White, Color.White, 24, 128);
            }

        }
        else
        {
            DoACoolSwing(player, source, position, velocity, type, damage, knockback);
        }
    }
    public static void DoBasicOrStaminaSwingNoSpecialStamina(Item item, Player player,
        EntitySource_ItemUse_WithAmmo source,
        Vector2 position,
        Vector2 velocity,
        int type,
        int damage,
        float knockback)
    {
        if (player.altFunctionUse == 2)
        {
            if (item.TryGetGlobalItem(out CoolSwingGlobalItem cs))
            {
                player.GetModPlayer<StaminaNDashPlayer>().Consume(cs.meleeSwingStaminaCost);
                player.GetModPlayer<StaminaNDashPlayer>().StaminaEffects(player);
                DoAStaminaAttack(player, source, position, velocity, item.StaminaShoot, (int)(damage * item.StaminaDamageMultiplier), knockback);
                PixelPrimitiveCircleFactory.CreateGenericInBoom(player.Center, Color.White, Color.White, 24, 128);
            }

        }
        else
        {
            DoACoolSwing(player, source, position, velocity, type, damage, knockback);
        }
    }
}
