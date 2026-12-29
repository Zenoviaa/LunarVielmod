using Stellamod.Core.Bases;
using Stellamod.Core.Effects.Trails;
using Stellamod.Core.Particles;
using Stellamod.Core.SwingSystem;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Tundra.Abyss.WeaponsAB;

public class HolmbergScythe : BaseSwingItemV2
{
    public override void SetDefaults2()
    {
        base.SetDefaults2();
        Item.damage = 40;

        Item.shoot = ModContent.ProjectileType<HolmbergScytheSlash>();
        staminaProjectileShoot = ModContent.ProjectileType<HolmbergScytheProj>();
        meleeWeaponType = MeleeWeaponType.Scythe;
    }
    public override void ShootSwing(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        if (player.IsGrounded())
        {
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<HolmbergScytheHook>(), damage, knockback, player.whoAmI);
        }
        else
        {
            base.ShootSwing(player, source, position, velocity, type, damage, knockback);
        }
        //
    }
}

public class HolmbergScytheHook : ModProjectile
{
    float MaxTravelDistance => 512;
    float TravelSpeed => 21;
    Vector2 _startPosition;
    enum AIState : byte
    {
        HookOut,
        HookIn
    }
    ref float Timer => ref Projectile.ai[0];
    AIState State
    {
        get => (AIState)Projectile.ai[1];
        set => Projectile.ai[1] = (float)value;
    }
    ref float TravelTime => ref Projectile.ai[2];
    Vector2 EndPosition => _startPosition + Projectile.velocity;
    Player Owner => Projectile.PlayerOwner;
    public override string Texture => AssetReferences.Content.Areas.Tundra.Abyss.WeaponsAB.HolmbergScythe.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_startPosition);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _startPosition = reader.ReadVector2();
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(32);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.tileCollide = false;
        Projectile.timeLeft = 360;
        Projectile.ignoreWater = true;
        Projectile.LocalHitOnce = true;
    }

    public override void AI()
    {
        base.AI();
        switch (State)
        {
            case AIState.HookOut:
                AI_HookOut();
                break;
            case AIState.HookIn:
                AI_HookIn();
                break;
        }

        if (Timer % 3 == 0)
        {
            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center + Rnd.NextVector2Circular(24, 24), Projectile.Center + Projectile.velocity, TriColorPalette.Moonly, new Vector2(1, 4));
            fac.particleCount = 1;
            ParticleUtils.CreateSwirlingDustCircle(fac);
        }

    }


    void SwitchState(AIState state)
    {
        if (this.OwnedByLocalClient())
        {
            Timer = 0;
            State = state;
            Projectile.netUpdate = true;
        }
    }

    void AI_HookOut()
    {
        //Throw out the scythe
        //So first calculate how fast we need to travel
        Timer++;
        if (Timer == 1 && this.OwnedByLocalClient())
        {
            _startPosition = Projectile.Center;
            Projectile.velocity = (Main.MouseWorld - Projectile.Center);
            if (Projectile.velocity.Length() > MaxTravelDistance)
                Projectile.velocity = Projectile.velocity.Resize(MaxTravelDistance);
            TravelTime = Projectile.velocity.Length() / TravelSpeed;
            Projectile.netUpdate = true;

        }

        var t = TravelTime * 0.5f;
        var ratio = Timer / t;
        var ease = EasingFunction.OutSine(ratio);
        Projectile.Center = Vector2.Lerp(_startPosition, EndPosition, ease);
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        if (Timer >= t)
        {
            SwitchState(AIState.HookIn);
        }
    }

    void AI_HookIn()
    {
        Timer++;

        var player = Projectile.PlayerOwner;
        var ratio = Timer / TravelTime;
        var ease = EasingFunction.InQuad(ratio);
        player.moveToPosition = Vector2.Lerp(_startPosition, EndPosition, ease);
        if (ratio >= 1f)
        {
            Slash();

        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        if (this.OwnedByLocalClient())
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Projectile.velocity,
                ModContent.ProjectileType<BaseHitEffect>(), 0, 0f, Projectile.owner, 0f, 0f);
        }
    }

    void Slash()
    {

        var player = Projectile.PlayerOwner;
        player.moveToPosition = null;
        player.velocity = new Vector2(0, -8);

        Projectile.Kill();
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
        //    return base.ShouldUpdatePosition();
    }

    void DrawChain()
    {
        var distance = Vector2.Distance(Projectile.Center, Projectile.PlayerOwner.Center);
        var steps = distance / 12F;
        for (var s = 0; s < steps; s++)
        {
            var r = s / steps;
            var pos = Vector2.Lerp(Projectile.PlayerOwner.Center, Projectile.Center, r);
            var drawer = SpritebatchDrawer.FromTextureGetLightingColor
                (AssetReferences.Assets.Textures.Abyss.Items.HolmbergScythe_Chain.Asset, pos);
            drawer.rotation = Projectile.velocity.ToRotation();
            Main.spriteBatch.Draw(drawer);
        }
    }
    void DrawScythe()
    {
        DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.SkyBlue with { A = 0 }, Color.Transparent, 0.14f);
        var drawer = Projectile.Drawer;
        Main.spriteBatch.Draw(drawer);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        DrawChain();
        DrawScythe();
        return false;
        //return base.PreDraw(ref lightColor);
    }

}
public class HolmbergScytheSlash : BaseSwingProjectileV2
{
    public override void DefineCombo()
    {
        base.DefineCombo();
        SoundStyle swingSound1 = AssetRegistry.Sounds.Melee.ScytheWindSlash1;
        swingSound1.PitchVariance = 0.25f;

        SoundStyle swingSound2 = AssetRegistry.Sounds.Melee.ScytheWindSlash2;
        swingSound2.PitchVariance = 0.25f;

        SoundStyle swingSound3 = AssetRegistry.Sounds.Melee.ScytheBigSlash;
        swingSound3.PitchVariance = 0.5f;

        Add(new OvalSwing
        {
            Duration = 32,
            XSwingRadius = 64,
            YSwingRadius = 64,
            SwingDegrees = 540,
            Easing = EasingFunction.SwordSwingAnticipationLarge,
            Sound = swingSound1,
        });

        Add(new OvalSwing
        {
            Duration = 32,
            XSwingRadius = 80,
            YSwingRadius = 80,
            SwingDegrees = 540,
            Easing = EasingFunction.SwordSwingAnticipationLarge,
            Sound = swingSound2,
        });

        Add(new OvalSwing
        {
            Duration = 42,
            XSwingRadius = 90,
            YSwingRadius = 90,
            SwingDegrees = 540,
            Easing = EasingFunction.SwordSwingAnticipationLarge,
            Sound = swingSound3,
        }); 
        
        hitStopTime = 4 * EXTRA_UPDATE_COUNT;
        var trailer = BuildBladeSlashesTrailer();
        Trailer = trailer;

        useAfterImage = true;
        hitStopTime = EXTRA_UPDATE_COUNT * 4;
    }
    public SlashTrailer BuildBladeSlashesTrailer()
    {
        float GetTrailWidth(float interpolant)
        {
            if (EasedInterpolant < 0.2f)
                return 0;
            float w = ComboIndex > 1 ? 0.35f : 1f;
            return MathHelper.SmoothStep(0, 64, interpolant) * MathHelper.SmoothStep(1f, 0f, EasingFunction.InQuad(Interpolant));
        }
        Color GetTrailColor(float interpolant)
        {
            return Color.Gold;
        }
        SlashEffect slashEffect = new SlashEffect();
        slashEffect.BaseColor = Color.DarkGray;
        slashEffect.HighlightColor = Color.Goldenrod;
        slashEffect.RimHighlightColor = Color.LightGoldenrodYellow;
        slashEffect.WindColor = Color.DarkGoldenrod;
        slashEffect.BlendState = BlendState.Additive;

        SlashTrailer bladeSlashes = new SlashTrailer();
        bladeSlashes.Shader = slashEffect;
        bladeSlashes.TrailWidthFunction = GetTrailWidth;
        bladeSlashes.TrailColorFunction = GetTrailColor;
        return bladeSlashes;
    }
    public override void AI()
    {
        base.AI();
        glowColor = Color.Lerp(Color.Transparent, Color.LightGoldenrodYellow, EasingFunction.QuadraticBump(Interpolant));
        growScale = MathHelper.Lerp(0f, 0.15f, EasingFunction.QuadraticBump(Interpolant));
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);

    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        base.ModifyHitNPC(target, ref modifiers);
        if (ComboIndex == ComboCount - 1)
        {
            modifiers.FinalDamage *= 2;
        }
        SoundStyle spearHit = SoundRegistry.SpearHit1;
        spearHit.PitchVariance = 0.5f;
        SoundEngine.PlaySound(spearHit, Projectile.position);

        SoundStyle scytheHit;

        int rand = Main.rand.Next(0, 3);
        switch (rand)
        {
            default:
            case 0:
                scytheHit = AssetRegistry.Sounds.Melee.ScytheHit1;
                break;
            case 1:
                scytheHit = AssetRegistry.Sounds.Melee.ScytheHit2;
                break;
        }

        scytheHit.PitchVariance = 0.5f;
        SoundEngine.PlaySound(scytheHit, Projectile.position);
    }
}






public class HolmbergScytheProj : ModProjectile
{
    Vector2 StartVelocity;
    public override void SetStaticDefaults()
    {
        Projectile.SetTrailCacheLength(16);
    }
    public override void SetDefaults()
    {
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = 2;
        Projectile.width = 25;
        Projectile.height = 25;
        Projectile.timeLeft = 700;
        Projectile.alpha = 255;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
    }
    public override void AI()
    {
        if (StartVelocity == Vector2.Zero)
            StartVelocity = Projectile.velocity;
        Projectile.rotation -= 0.2f;
        Projectile.ai[1]++;
        if (Projectile.ai[1] == 2)
        {


            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f + 3.14f;
            Projectile.velocity = -Projectile.velocity;
        }
        if (Projectile.ai[1] == 5 || Projectile.ai[1] == 10)
        {
            var EntitySource = Projectile.GetSource_FromThis();
            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.NewProjectile(EntitySource, Projectile.Center.X, Projectile.Center.Y, StartVelocity.X, StartVelocity.Y,
                        ModContent.ProjectileType<HolmbergScytheMirageProjBlue>(), Projectile.damage * 2, 1, Projectile.owner, 0, 0);

                SoundEngine.PlaySound(new SoundStyle("Stellamod/Assets/Sounds/Scything2"), Projectile.position);
                int Sound = Main.rand.Next(1, 3);
                if (Sound == 1)
                {
                    SoundEngine.PlaySound(new SoundStyle("Stellamod/Assets/Sounds/Scything3"), Projectile.position);
                }
                else
                {
                    SoundEngine.PlaySound(new SoundStyle("Stellamod/Assets/Sounds/Scything1"), Projectile.position);
                }
                Projectile.NewProjectile(EntitySource, Projectile.Center.X, Projectile.Center.Y, StartVelocity.X, StartVelocity.Y,
                    ModContent.ProjectileType<HolmbergScytheMirageProj>(), Projectile.damage, 1, Projectile.owner, 0, 0);
            }

        }
        if (Projectile.ai[1] >= 0 && Projectile.ai[1] <= 20)
        {
            Projectile.velocity *= .86f;

        }
        if (Projectile.ai[1] == 20)
        {
            Projectile.velocity = -Projectile.velocity;
        }
        if (Projectile.ai[1] >= 21 && Projectile.ai[1] <= 60)
        {
            Projectile.velocity /= .90f;

        }
        if (Projectile.ai[1] == 60)
        {
            Projectile.tileCollide = true;
        }
    }

    public override void OnKill(int timeLeft)
    {
        for (int i = 0; i < 20; i++)
        {
            int num1 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SilverCoin, 0f, -2f, 0, default(Color), .8f);
            Main.dust[num1].noGravity = true;
            Main.dust[num1].position.X += Main.rand.Next(-50, 51) * .05f - 1.5f;
            Main.dust[num1].position.Y += Main.rand.Next(-50, 51) * .05f - 1.5f;
            if (Main.dust[num1].position != Projectile.Center)
                Main.dust[num1].velocity = Projectile.DirectionTo(Main.dust[num1].position) * 6f;
            int num = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SilverCoin, 0f, -2f, 0, default(Color), .8f);
            Main.dust[num].noGravity = true;
            Main.dust[num].position.X += Main.rand.Next(-50, 51) * .05f - 1.5f;
            Main.dust[num].position.Y += Main.rand.Next(-50, 51) * .05f - 1.5f;
            if (Main.dust[num].position != Projectile.Center)
                Main.dust[num].velocity = Projectile.DirectionTo(Main.dust[num].position) * 6f;
        }

    }

    public override bool PreDraw(ref Color lightColor)
    {
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

        // Redraw the projectile with the color not influenced by light
        Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
        for (int k = 0; k < Projectile.oldPos.Length; k++)
        {
            Vector2 drawPos = (Projectile.oldPos[k] - Main.screenPosition) + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
            Color color = Projectile.GetAlpha(Color.Gold) * (float)(((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length) / 2);
            Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
        }
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        return true;
    }
}



public class HolmbergScytheMirageProjBlue : ModProjectile
{
    public override void SetStaticDefaults()
    {
        // DisplayName.SetDefault("Gladiator Spear");
        ProjectileID.Sets.TrailingMode[Type] = 1;
        ProjectileID.Sets.TrailCacheLength[Type] = 10;
    }

    public override void SetDefaults()
    {
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = 1;
        Projectile.width = 25;
        Projectile.height = 25;
        Projectile.timeLeft = 700;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
    }

    public override void AI()
    {
        Projectile.rotation -= 0.2f;
        if (Projectile.alpha >= 10)
        {
            Projectile.alpha -= 10;
        }

        Projectile.ai[1]++;
        if (Projectile.ai[1] == 1)
        {
            Projectile.alpha = 255;
            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.position.X = Main.rand.NextFloat(Projectile.position.X - 120, Projectile.position.X + 120);
                Projectile.position.Y = Main.rand.NextFloat(Projectile.position.Y - 120, Projectile.position.Y + 120);
                Projectile.netUpdate = true;
            }
        }

        if (Projectile.ai[1] == 2)
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f + 3.14f;
            Projectile.velocity = -Projectile.velocity;
        }
        if (Projectile.ai[1] >= 0 && Projectile.ai[1] <= 20)
        {
            Projectile.velocity *= .86f;

        }
        if (Projectile.ai[1] == 60)
        {
            Projectile.tileCollide = true;
        }
        if (Projectile.ai[1] == 20)
        {
            Projectile.velocity = -Projectile.velocity;
        }
        if (Projectile.ai[1] >= 21 && Projectile.ai[1] <= 60)
        {
            Projectile.velocity /= .90f;

        }
        NPC targetNPC = NPCHelper.FindClosestNPC(Projectile.position, 512);
        if (targetNPC != null)
        {
            Projectile.velocity = ProjectileHelper.SimpleHomingVelocity(Projectile, targetNPC.Center, 3);


        }
    }

    public override void OnKill(int timeLeft)
    {
        for (int i = 0; i < 20; i++)
        {
            int num1 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Gold, 0f, -2f, 0, default(Color), .8f);
            Main.dust[num1].noGravity = true;
            Main.dust[num1].position.X += Main.rand.Next(-50, 51) * .05f - 1.5f;
            Main.dust[num1].position.Y += Main.rand.Next(-50, 51) * .05f - 1.5f;
            if (Main.dust[num1].position != Projectile.Center)
                Main.dust[num1].velocity = Projectile.DirectionTo(Main.dust[num1].position) * 6f;
            int num = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Gold, 0f, -2f, 0, default(Color), .8f);
            Main.dust[num].noGravity = true;
            Main.dust[num].position.X += Main.rand.Next(-50, 51) * .05f - 1.5f;
            Main.dust[num].position.Y += Main.rand.Next(-50, 51) * .05f - 1.5f;
            if (Main.dust[num].position != Projectile.Center)
                Main.dust[num].velocity = Projectile.DirectionTo(Main.dust[num].position) * 6f;
        }
        float boomSize = Main.rand.NextFloat(0.025f, 0.08f);
        FXUtil.GlowCircleBoom(Projectile.Center,
            innerColor: Color.White,
            glowColor: Color.LightBlue,
            outerGlowColor: Color.Blue, duration: 25, baseSize: boomSize);

        SoundStyle slashSound = new SoundStyle("Stellamod/Assets/Sounds/AssassinsKnifeHit");
        slashSound.PitchVariance = 0.3f;
        SoundEngine.PlaySound(slashSound, Projectile.position);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        Vector2 drawOrigin = new Vector2(TextureAssets.Projectile[Projectile.type].Value.Width * 0.5f, Projectile.height * 0.5f);
        for (int k = 0; k < Projectile.oldPos.Length; k++)
        {
            Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
            Color color = Projectile.GetAlpha(Color.Lerp(new Color(189, 79, 242), new Color(79, 165, 242), 1f / Projectile.oldPos.Length * k) * (1f - 1f / Projectile.oldPos.Length * k));
            Main.spriteBatch.Draw(TextureAssets.Projectile[Projectile.type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0f);
        }
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        return true;
    }
}

public class HolmbergScytheMirageProj : ModProjectile
{
    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailingMode[Type] = 1;
        ProjectileID.Sets.TrailCacheLength[Type] = 10;
    }

    public override void SetDefaults()
    {
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = 1;
        Projectile.width = 24;
        Projectile.height = 24;
        Projectile.timeLeft = 700;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;
    }

    public override void AI()
    {
        Projectile.rotation -= 0.2f;
        if (Projectile.alpha >= 10)
        {
            Projectile.alpha -= 10;
        }

        Projectile.ai[1]++;
        if (Projectile.ai[1] == 1)
        {
            Projectile.alpha = 255;
            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.position.X = Main.rand.NextFloat(Projectile.position.X - 120, Projectile.position.X + 120);
                Projectile.position.Y = Main.rand.NextFloat(Projectile.position.Y - 120, Projectile.position.Y + 120);
                Projectile.netUpdate = true;
            }

        }
        if (Projectile.ai[1] == 2)
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f + 3.14f;
            Projectile.velocity = -Projectile.velocity;
        }
        if (Projectile.ai[1] >= 0 && Projectile.ai[1] <= 20)
        {
            Projectile.velocity *= .86f;

        }
        if (Projectile.ai[1] == 60)
        {
            Projectile.tileCollide = true;
        }
        if (Projectile.ai[1] == 20)
        {
            Projectile.velocity = -Projectile.velocity;
        }
        if (Projectile.ai[1] >= 21 && Projectile.ai[1] <= 60)
        {
            Projectile.velocity /= .92f;

        }

        NPC targetNPC = NPCHelper.FindClosestNPC(Projectile.position, 512);
        if (targetNPC != null)
        {
            Projectile.velocity = ProjectileHelper.SimpleHomingVelocity(Projectile, targetNPC.Center, 3);


        }


        Lighting.AddLight(Projectile.Center, Color.PaleGoldenrod.ToVector3() * 1.75f * Main.essScale);

    }
    public override void OnKill(int timeLeft)
    {
        for (int i = 0; i < 20; i++)
        {
            int num1 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Gold, 0f, -2f, 0, default(Color), .8f);
            Main.dust[num1].noGravity = true;
            Main.dust[num1].position.X += Main.rand.Next(-50, 51) * .05f - 1.5f;
            Main.dust[num1].position.Y += Main.rand.Next(-50, 51) * .05f - 1.5f;
            if (Main.dust[num1].position != Projectile.Center)
                Main.dust[num1].velocity = Projectile.DirectionTo(Main.dust[num1].position) * 6f;
            int num = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Gold, 0f, -2f, 0, default(Color), .8f);
            Main.dust[num].noGravity = true;
            Main.dust[num].position.X += Main.rand.Next(-50, 51) * .05f - 1.5f;
            Main.dust[num].position.Y += Main.rand.Next(-50, 51) * .05f - 1.5f;
            if (Main.dust[num].position != Projectile.Center)
                Main.dust[num].velocity = Projectile.DirectionTo(Main.dust[num].position) * 6f;
        }
        float boomSize = Main.rand.NextFloat(0.025f, 0.08f);
        var part = FXUtil.GlowCircleBoom(Projectile.Center,
            innerColor: Color.White,
            glowColor: Color.LightBlue,
            outerGlowColor: Color.Blue, duration: 25, baseSize: boomSize);
        part.Scale *= 3;


        var particle = FXUtil.GlowCircleLongBoom(Projectile.Center,
            innerColor: Color.White,
            glowColor: Color.LightBlue,
            outerGlowColor: Color.DarkBlue,
            baseSize: Main.rand.NextFloat(0.1f, 0.2f),
            duration: Main.rand.NextFloat(15, 25));
        SoundStyle slashSound = new SoundStyle("Stellamod/Assets/Sounds/AssassinsKnifeHit");
        slashSound.PitchVariance = 0.3f;
        SoundEngine.PlaySound(slashSound, Projectile.position);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        Vector2 drawOrigin = new Vector2(TextureAssets.Projectile[Projectile.type].Value.Width * 0.5f, Projectile.height * 0.5f);
        for (int k = 0; k < Projectile.oldPos.Length; k++)
        {
            Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
            Color color = Projectile.GetAlpha(Color.Lerp(new Color(81, 26, 255), new Color(26, 255, 255), 1f / Projectile.oldPos.Length * k) * (1f - 1f / Projectile.oldPos.Length * k));
            Main.spriteBatch.Draw(TextureAssets.Projectile[Projectile.type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0f);
        }
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        return true;
    }

    public override void PostDraw(Color lightColor)
    {


    }
}
