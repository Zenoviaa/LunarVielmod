using ReLogic.Content;
using Stellamod.Content.CommonMaterials;
using Stellamod.Core.Bases;
using Stellamod.Core.MeleeSwingSystem;
using Stellamod.Core.Palettes;
using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.Shaders;
using Stellamod.Core.StaminaSystem;
using Stellamod.Items;
using Stellamod.Visual.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.GameContent.Biomes.DunesBiome;

namespace Stellamod.Content.Areas.WondrousDarkspace.WeaponsWD;

file static class HeartbreakScytheCommon
{
    public static Vector2 HomePosition(Player Owner, float XRadius, float YRadius, Projectile Projectile, int Index)
    {
        var pos = Owner.Center;
        var ratio = Index / 2f;
        var bump = EasingFunction.QuadraticBump(ratio);
        var y = MathHelper.Lerp(-YRadius, YRadius, ratio);
        Vector2 offset = new Vector2(XRadius * bump, y);
        offset = offset.RotatedBy(Projectile.velocity.ToRotation());
        Vector2 home = Owner.Center + offset;
        home.Y += ExtraMath.Osc(-16, 16, 3, Projectile.identity);
        return home;
    }
    public static void PlayExplosionSound(Vector2 pos)
    {
        var soundStyle = AssetReferences.Assets.Sounds.Melee.Heartbreak.Asset;
        soundStyle.PitchVariance = 0.5f;
        SoundEngine.PlaySound(soundStyle, pos);
    }
    public static void PlayClawHitSound(Vector2 pos)
    {
        var soundStyle = AssetReferences.Assets.Sounds.Melee.HeartbreakClawHit.Asset;
        soundStyle.PitchVariance = 0.5f;
        SoundEngine.PlaySound(soundStyle, pos);
    }

    public static Effect PrepareHackShader(Texture2D texture)
    {
        var pass = AssetReferences.Assets.Effects.Darkspace.HeartbreakNoise.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.texelSize = texture.GetTexelSize() * 2;
        pass.Parameters.outlineColor = Color.DeepPink.ToVector4();
        pass.Parameters.noiseTexture = AssetReferences.Assets.NoiseTextures.WaterCaustics.Asset.Value;
        pass.Apply();
        return pass.Shader;
    }
    public static void HackAway(NPC target, int time)
    {
        target.AddBuff(ModContent.BuffType<HackedAway>(), time);
    }
}

public class HackedAway : ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.Buffs.HackedAway.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.debuff[Type] = true;

    }
    public override void Update(NPC npc, ref int buffIndex)
    {
        base.Update(npc, ref buffIndex);
        npc.lifeRegen -= 30;
        if (MRand.NextBool(4))
        {
            var pos = npc.RandomPositionInNPCRect();
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = new Vector2(0, -2),
                color = Color.Pink.ToVector4(),
                innerColor = Color.DarkViolet.ToVector4(),
                outerColor = Color.DarkBlue.ToVector4(),
                scale = new Vector2(0.5f),
                timeLeft = 60
            });
        }
    }

    public override void Update(Player player, ref int buffIndex)
    {
        base.Update(player, ref buffIndex);
        player.GetModPlayer<HeartbreakPlayer>().fadingTimer+=0.5F;
        if (MRand.NextBool(4))
        {
            var pos = player.Center + MRand.NextVector2Circular(32, 32);
            PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = new Vector2(0, -2),
                color = Color.Pink.ToVector4(),
                innerColor = Color.DarkViolet.ToVector4(),
                outerColor = Color.DarkBlue.ToVector4(),
                scale = new Vector2(0.5f),
                timeLeft = 60
            });
        }
    }
}

public class HeartbreakPlayer : ModPlayer
{
    public bool[] hits = new bool[3];
    public float fadingTimer;
    public bool Kaboom()
    {
        foreach(var hit in hits)
        {
            if (!hit)
                return false;
        }
        return true;
    }
    public void MakeBoom(Projectile p, NPC target)
    {
        var firer = ProjFirer.From<HeartbreakBreak>(p);
        firer.position = target.Center;
        firer.ai1 = 1;
        firer.New();
        for(var i = 0; i < hits.Length; i++)
        {
            hits[i] = false;
        }
    }
    public override void PostUpdateEquips()
    {
        base.PostUpdateEquips();
        if (fadingTimer > 0)
            fadingTimer--;
    }
}
public class HeartbreakScythe : ModItem
{
    public int ClawProjType;
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.HeartbreakScythe.KEY;

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToCoolSwingItem<
            HeartbreakSwing,
            HeartbreakBreak>(MeleeWeaponType.Scythe);
        Item.damage = 86;
        Item.StaminaDamageMultiplier = 0.9F;
        Item.useAnimation = Item.useTime = 15;
        if (Item.TryGetGlobalItem<CoolSwingGlobalItem>(out var cs))
        {
            cs.meleeSwingStaminaCost = 3;
        }
    }

    public bool IsValidToUse(Player player, Projectile proj)
    {
        if (proj.owner != player.whoAmI)
            return false;
        if (proj.type != ClawProjType)
            return false;
        if (proj.ai[2] != 0)
            return false;

        return true;
    }
    public bool ShouldClawAway(Player player)
    {
        foreach(var proj in Main.ActiveProjectiles)
        {
            if(IsValidToUse(player, proj))
                return true;
        }
        return false;

    }

    public int NextClawIndex(Player player)
    {
        foreach (var proj in Main.ActiveProjectiles)
        {
            if (IsValidToUse(player, proj))
                return proj.whoAmI;
        }
        return -1;
    }
    
    public void MakeClaw(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        var index = NextClawIndex(player);
        var proj = Main.projectile[index];
        proj.ai[2] = 1;
        proj.netUpdate = true;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        if (ClawProjType == 0)
            ClawProjType = ModContent.ProjectileType<HeartbreakDragonClaw>();
        if (ShouldClawAway(player))
        {
           
            MakeClaw(player, source, position, velocity, type, damage, knockback);
        }
        else
        {
            CoolSwingHelper.DoBasicOrStaminaSwingNoSpecialStamina(Item, player, source, position, velocity, type, damage , knockback);
        }
        
        return false;
        //return base.Shoot(player, source, position, velocity, type, damage, knockback);
    }
    public override void AddRecipes()
    {
        base.AddRecipes();
        this.RegisterBrew<KaleidoscopicInk, BlankSword>();
    }
}

[Autoload(Side = ModSide.Client)]
public class HeartbreakDragonRenderer : ModSystem
{
    public static readonly List<Action<SpriteBatch, Vector2>> Heartbreaks = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += RenderHeartbreaks;
    }

    private void RenderHeartbreaks(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;
        if (Heartbreaks.Count <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(DrawPixelatedHeartbreaks);
    }

    void DrawPixelatedHeartbreaks(SpriteBatch sb, Vector2 sp)
    {
        if (Heartbreaks.Count <= 0)
            return;
        var effect = HeartbreakScytheCommon.PrepareHackShader(TextureAssets.Projectile[ModContent.ProjectileType<HeartbreakDragonClaw>()].Value);
        using (sb.Ctx(sb.Parameters with { effect = effect }))
        {
            foreach (var proj in Heartbreaks)
            {
                proj(sb, sp);
            }
        }
    }

    public override void PreUpdateProjectiles()
    {
        base.PreUpdateProjectiles();
        Heartbreaks.Clear();
    }
}
public class HeartbreakDragonClawStrike : ModProjectile
{
    float FrameSpeed => IsQuick ? 2 : 4;
    Player Owner => Main.player[Projectile.owner];
    ref float Timer => ref Projectile.ai[0];
    bool IsQuick => Projectile.ai[1] == 1;

    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.HackClawStrike.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 6;
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.timeLeft = 120;
        Projectile.penetrate = -1;
        Projectile.ignoreWater = true;
    }
    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    void PlayStrikeSound()
    {
        HeartbreakScytheCommon.PlayClawHitSound(Projectile.Center);
    }

    void PlayStrikeEffect()
    {
        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, Projectile.Center + Projectile.velocity, TriColorPalette.Bloody, new Vector2(4, 25));
        fac.scaleRange *= 0.8F;
        fac.particleCount *= 1;
        ParticleUtils.CreateSwirlingDustBurst(fac);
    }

    void MakeHackyParticle()
    {
        var pos = Projectile.Center + MRand.NextVector2Circular(32, 32);
        PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = pos,
            color = Color.Pink.ToVector4(),
            innerColor = Color.DarkViolet.ToVector4(),
            outerColor = Color.DarkBlue.ToVector4(),
            timeLeft = 30,
            velocity = Projectile.velocity.Resize(1).RotatedByRandom(0.8F),
            scale = new Vector2(0.6F)
        });
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer == 1)
        {
            PlayStrikeEffect();
            PlayStrikeSound();
        }

        Projectile.rotation = Projectile.velocity.ToRotation();
        Projectile.frameCounter++;
        if(Projectile.frameCounter >= FrameSpeed)
        {
            Projectile.frame++;
            Projectile.frameCounter = 0;
            
        }
        if(Timer >= FrameSpeed * Main.projFrames[Type])
        {
            Projectile.Kill();
        }

        if (Timer % 24 == 0)
        {
            MakeHackyParticle();
        }
        if (Main.netMode != NetmodeID.Server)
        {
            HeartbreakDragonRenderer.Heartbreaks.Add(DrawClaw);
        }
    }

    void DrawClaw(SpriteBatch sb, Vector2 sp)
    {
        var drawer = Projectile.Drawer;
        drawer.scale *= 0.7F;
        if (IsQuick)
        {
            drawer.scale.Y *= 0.6F;
            drawer.scale.X *= 3;
        }
       
        sb.Draw(drawer);
    }

    public override bool PreDraw(ref Color lightColor)
    {

        return false;
    }
}

public class HeartbreakDragonClawAttack : ModProjectile
{
    //1. This thing needs to hover behind the player and move up and down
    //First calculate ah om position
    Vector2 _initialPosition;
    Player Owner => Main.player[Projectile.owner];
    ref float Timer => ref Projectile.ai[0];
    int Index => (int)Projectile.ai[1];
    bool IsQuickStrike => Projectile.ai[2] == 2;
    float AttackTime => 36;
    float XRadius => 128;
    float YRadius => 128;
    Vector2 HomePosition
    {
        get
        {
            return HeartbreakScytheCommon.HomePosition(Owner, XRadius, YRadius, Projectile, Index);
        }
    }
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.HackClaw.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_initialPosition);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _initialPosition = reader.ReadVector2();
    }

    public override void OnSpawn(IEntitySource source)
    {
        base.OnSpawn(source);
        _initialPosition = Projectile.Center;
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 5;
        Projectile.SetTrailCacheLength(16);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.timeLeft = 120;
        Projectile.penetrate = -1;
        Projectile.ignoreWater = true;
        Projectile.friendly = true;
        Projectile.LocalHitOnce = true;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        HeartbreakScytheCommon.HackAway(target, 30);
        var firer = ProjFirer.From<HeartbreakDragonClawStrike>(Projectile);
        firer.position = target.Center;
        firer.velocity = Projectile.velocity;
        firer.New();

        var heartbreakPlayer = Owner.GetModPlayer<HeartbreakPlayer>();
        heartbreakPlayer.hits[Index] = true;
        if(heartbreakPlayer.Kaboom())
        {
            heartbreakPlayer.MakeBoom(Projectile, target);
        }
        Owner.AddBuff(ModContent.BuffType<HackedAway>(), 15);
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    void MakeHackyParticle()
    {
        var pos = Projectile.Center + MRand.NextVector2Circular(32, 32);
        PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = pos,
            color = Color.Pink.ToVector4(),
            innerColor = Color.DarkViolet.ToVector4(),
            outerColor = Color.DarkBlue.ToVector4(),
            timeLeft = 30,
            velocity = MRand.NextVector2Circular(1, 1),
            scale = new Vector2(0.6F)
        });
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        Projectile.SetTrailCacheLength(16);
        var targetPos = _initialPosition + Projectile.velocity;
        var outPos = Vector2.Lerp(_initialPosition, targetPos, EasingFunction.OutExpo(Timer / AttackTime));
        var inPos = Vector2.Lerp(targetPos, HomePosition, EasingFunction.InOutExpo(Timer / AttackTime));
        var pos = Vector2.Lerp(outPos, inPos, Timer / AttackTime);
        Projectile.Center = pos;
        
        Projectile.rotation = Projectile.velocity.ToRotation();
        if (IsQuickStrike)
        {
            Projectile.PlayerOwner.itemAnimation = Projectile.PlayerOwner.itemTime = 2;
        }


        if (Projectile.frame < 4)
        {
            Projectile.frameCounter++;
            if(Projectile.frameCounter >= 3)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
        }
        if(Timer >= AttackTime)
        {
            if (this.OwnedByLocalClient() && !IsQuickStrike)
            {
                var firer = ProjFirer.From<HeartbreakDragonClaw>(Projectile);
                firer.ai1 = Index;
                firer.New();
            }
            Projectile.Kill();
        }

        if (Timer % 2 == 0)
        {
            MakeHackyParticle();
        }
        if (Main.netMode != NetmodeID.Server)
        {
            HeartbreakDragonRenderer.Heartbreaks.Add(DrawClaw);
        }
    }

    void DrawClaw(SpriteBatch sb, Vector2 sp)
    {
        var alpha = 1f;
        if (IsQuickStrike)
            alpha = MathHelper.Lerp(1f, 0f, Timer / AttackTime);
        DrawUtilities.DrawSpriteAfterImage(sb, Projectile, Color.White, Color.Transparent, 0.5f * alpha);
        var drawer = Projectile.Drawer;
        drawer.color *= alpha;
        sb.Draw(drawer);
    }

    public override bool PreDraw(ref Color lightColor)
    {

        return false;
    }
}
public class HeartbreakDragonClaw : ModProjectile
{
    //1. This thing needs to hover behind the player and move up and down
    //First calculate ah om position
    Player Owner => Main.player[Projectile.owner];
    ref float Timer => ref Projectile.ai[0];
    int Index => (int)Projectile.ai[1];
    bool ShouldStrike => Projectile.ai[2] != 0;
    bool IsQuickStrike => Projectile.ai[2] == 2;
    float XRadius => 128;
    float YRadius => 128;
    Vector2 HomePosition
    {
        get
        {
            return HeartbreakScytheCommon.HomePosition(Owner, XRadius, YRadius, Projectile, Index);
        }
    }
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.HackClaw.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 5;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.tileCollide = false;
        Projectile.width = 64;
        Projectile.height = 64;
        Projectile.timeLeft = 240;
        Projectile.penetrate = -1;
        Projectile.ignoreWater = true;
    }
    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    void MakeHackyParticle()
    {
        var pos = Projectile.Center + MRand.NextVector2Circular(32, 32);
        PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = pos,
            color = Color.Pink.ToVector4(),
            innerColor = Color.DarkViolet.ToVector4(),
            outerColor = Color.DarkBlue.ToVector4(),
            timeLeft = 30,
            velocity = MRand.NextVector2Circular(1, 1),
            scale = new Vector2(0.6F)
        });
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Owner.GetModPlayer<HeartbreakPlayer>().fadingTimer <= 15 && !IsQuickStrike)
        {
            var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Bloody, new Vector2(4, 8));
            ParticleUtils.CreateSwirlingDustCircle(fac);
            PixelPrimitiveCircleFactory.CreateGenericBoom(Projectile.Center, Color.Pink, Color.DarkViolet, 17, 32);
            Projectile.Kill();
        }
        if (this.OwnedByLocalClient())
        {
            Projectile.velocity = (Main.MouseWorld - Owner.Center);
            Projectile.netUpdate = true;
        }
        if (IsQuickStrike)
        {
            Projectile.PlayerOwner.itemAnimation = Projectile.PlayerOwner.itemTime = 2;
        }

        if (!IsQuickStrike)
        {
            Owner.GetModPlayer<StaminaNDashPlayer>().noRecharge = true;
        }

        if (ShouldStrike)
        {

            if ((IsQuickStrike && Timer > 24F) || (Projectile.ai[2] == 1))
            {
                PixelPrimitiveCircleFactory.CreateGenericBoom(Projectile.Center, Color.Pink, Color.DarkViolet, 17, 32);
                if (this.OwnedByLocalClient())
                {
                    var firer = ProjFirer.From<HeartbreakDragonClawAttack>(Projectile);
                    var vel = (Main.MouseWorld - Projectile.Center) * 2f;
                    var maxDist = 384;
                    if (vel.Length() >= maxDist)
                        vel = vel.Resize(maxDist);
                    firer.velocity = vel; // * 4;
                    firer.ai1 = Index;
                    firer.ai2 = Projectile.ai[2];
                    firer.New();
                }
                Projectile.Kill();
            }

        }

        var home = HomePosition;
        var amountToMove = Vector2.Distance(Projectile.Center, home) / 8F;
        Projectile.Center = Projectile.Center.MoveTowards(home, amountToMove);
        Projectile.rotation = Projectile.velocity.ToRotation();
        if (Timer % 24 == 0)
        {
            MakeHackyParticle();
        }
        if (Main.netMode != NetmodeID.Server)
        {
            HeartbreakDragonRenderer.Heartbreaks.Add(DrawClaw);
        }
    }

    void DrawClaw(SpriteBatch sb, Vector2 sp)
    {
        var drawer = Projectile.Drawer;
        drawer.scale = Vector2.Lerp(Vector2.Zero, Vector2.One, Owner.GetModPlayer<HeartbreakPlayer>().fadingTimer / 60F);
        drawer.scale *= EasingFunction.OutSine(Timer / 15F);
        if (IsQuickStrike)
            drawer.scale *= 0.5f;
        drawer.rotation -= ExtraMath.Osc(-0.2f, 0.2f, speed: 3, Projectile.identity);

        sb.Draw(drawer);
    }

    public override bool PreDraw(ref Color lightColor)
    {

        return false;
    }
}

public class HeartbreakBreak : ModProjectile
{
    float FrameSpeed => 5;
    ref float Timer => ref Projectile.ai[0];
    ref float Style => ref Projectile.ai[1];
    float ExplosionTime => 60F;
    float UnEasedExplosionRatio => Timer / ExplosionTime;
    float ExplosionRatio => EasingFunction.InSine(Timer / ExplosionTime);
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.Heartbreak.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 6;
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 256;
        Projectile.height = 256;
        Projectile.friendly = true;
        Projectile.light = 0.8F;
        Projectile.tileCollide = false;
        Projectile.LocalPiercingImmunityTime = 30;
        Projectile.timeLeft = 60;
    }

    void PlayHeartbreakSound()
    {
        HeartbreakScytheCommon.PlayExplosionSound(Projectile.Center);
    }

    void ExplosionEffect()
    {
        PlayHeartbreakSound();
        var fac = ParticleUtils.ParticleFactory.FromSmallBurst(Projectile.Center, TriColorPalette.Bloody, new Vector2(4, 25));
        fac.scaleRange *= 2.5f;
        fac.particleCount *= 6;
        ParticleUtils.CreateSwirlingDustCircle(fac);
        var fx = FXUtil.GlowCircleBoom(Projectile.Center, Color.Pink, Color.Violet, Color.Black, 30, 0.18F);
        fx.Scale *= 1.6F;
        FXUtil.ShakeCamera(Projectile.Center, 1024, 16);
        PixelPrimitiveCircleFactory.CreateGenericBoom(Projectile.Center, Color.Pink, Color.DarkRed, 14, 252);
        for(var i = 0; i < 16; i++)
        {
            var pos = Projectile.Center + MRand.NextVector2Circular(96, 96);
            var vel = (pos - Projectile.Center);
            vel *= 0.18f;
            var fx2 = FXUtil.GlowStretch(pos, vel);
            fx2.InnerColor = Color.Pink;
            fx2.OuterGlowColor = Color.DarkViolet;
            fx2.GlowColor = Color.Violet;
            fx2.VectorScale.Y *= 0.75F;
        }
    }

    void MakeClaws()
    {
        Projectile.PlayerOwner.GetModPlayer<HeartbreakPlayer>().fadingTimer = 90;
        Projectile.PlayerOwner.AddBuff(ModContent.BuffType<HackedAway>(), 15);
        if (this.OwnedByLocalClient())
        {
            for(var i = 0; i < 3; i++)
            {
                var claw = ProjFirer.From<HeartbreakDragonClaw>(Projectile);
                claw.ai1 = i;
                if(Style == 2)
                {
                    claw.ai2 = 2;
                }
                claw.New();
            }
        }

    }

    void MakeSparkle()
    {
        var pos = Projectile.Center + MRand.NextVector2Circular(100, 100);
        PS.BitDust.Spawn(BitDustFactory.SlowingOverTime with
        {
            position = pos,
            color = Color.DeepPink.ToVector4(),
            innerColor = Color.DarkViolet.ToVector4(),
            outerColor = Color.Violet.ToVector4(),
            scale = new Vector2(0.75F),
            timeLeft= 60,
        });
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if (Timer == 1)
        {
            if(Style == 0 || Style == 2)
                MakeClaws();
            if(Style == 0 || Style == 1)
                ExplosionEffect();
        }

        if (Timer % 2 == 0)
        {
            MakeSparkle();
        }

        Projectile.velocity = Vector2.Zero;
        Projectile.frameCounter++;
        if (Projectile.frameCounter >= FrameSpeed)
        {
            Projectile.frameCounter = 0;
            Projectile.frame++;
        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        HeartbreakScytheCommon.HackAway(target, 120);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        if (Style == 2)
            return false;
        var drawer = Projectile.Drawer;
        drawer.color = Color.Violet;
        drawer.color *= MathHelper.Lerp(1f, 0f, ExplosionRatio);
        drawer.scale *= MathHelper.Lerp(1f, 2f, EasingFunction.OutCirc(UnEasedExplosionRatio));
        var shader = HeartbreakScytheCommon.PrepareHackShader(TextureAssets.Projectile[Type].Value);
        var sb = Main.spriteBatch;
        using (sb.Ctx(sb.Parameters with { effect = shader }))
        {
            sb.Draw(drawer);
        }
        ;
        return false;
    }
}

public class HeartbreakSwing : ModProjectile
{
    float _hitStopTimer;
    float _oldRot;
    float _whiteTimer;
    float _traveledRotation = 0F;
    CoolSwingHandler SwingHandler
    {
        get
        {
            if (field == null)
            {
                field = new();

                field.Add(new()
                {
                    movement = new Swings.OvalMotionSwing
                    {
                        arcRadians = 16,
                        xRadius = 108,
                        yRadius = 76,
                        easingFunction = EasingFunction.Anticipation2,
                    },
                    swingTime = 69,
                });

                field.Add(new()
                {
                    movement = new Swings.OvalMotionSwing
                    {
                        arcRadians = 16,
                        xRadius = 108,
                        yRadius = 76,
                        easingFunction = EasingFunction.Anticipation2,
                    },
                    swingTime = 69,
                });

                field.Add(new()
                {
                    movement = new Swings.OvalMotionSwing
                    {
                        arcRadians = 16,
                        xRadius = 108,
                        yRadius = 76,
                        easingFunction = EasingFunction.Anticipation2,
                    },
                    swingTime = 69,
                });
                field.Add(new()
                {
                    movement = new Swings.OvalMotionSwing
                    {
                        arcRadians = 16,
                        xRadius = 108,
                        yRadius = 76,
                        easingFunction = EasingFunction.Anticipation2,
                    },
                    swingTime = 69,
                });
            }
            return field;
        }
    }
    public float strength;
    public override string Texture => AssetReferences.Assets.Textures.Darkspace.Items.HeartbreakScythe.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(8);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.DefaultToCoolSwing(SwingHandler);
        Projectile.width = 90;
        Projectile.height = 120;
        Projectile.LocalHitOnce = false;
        Projectile.LocalPiercingImmunityTime = 12;
        Projectile.light = 0.7F;
    }

    public override void AI()
    {
        base.AI();
        if (_hitStopTimer > 0)
        {
            _hitStopTimer--;
            Projectile.CoolSwingTimer--;
            return;
        }

        _traveledRotation += MathF.Abs(Projectile.rotation - _oldRot);
        _oldRot = Projectile.rotation;
        if (_traveledRotation > 0.3f)
        {
            var trail = CoolSwingHandler.TrailCacheBuffer;
            SwingHandler.CalculateTrailingPoints(Projectile, ref trail);
            _traveledRotation = 0f;
            Vector2 spawnPos = trail[0];
            spawnPos += Projectile.PlayerOwner.Center;

            PS.RoughSmoke.Spawn(new()
            {
                color = Color.DarkRed,
                timeLeft = 30,
                scale = 1f,
                position = spawnPos,
            });
            
        }

        
        if(Projectile.CoolSwingComboIndex == 2 && Projectile.CoolSwingTimer == 36)
        {
            if (this.OwnedByLocalClient())
            {
                var firer = ProjFirer.From<HeartbreakBreak>(Projectile);
                firer.position = Projectile.Center;
                firer.ai1 = 2;
                firer.New();
            }
            
            Projectile.Kill();
        }
        if(Projectile.CoolSwingTimer == 15)
        {
            var slash = AssetReferences.Assets.Sounds.Melee.SlashSlow1.Asset;
            slash.PitchVariance = 0.5f;
            slash.Volume = 0.5f;
            SoundEngine.PlaySound(slash, Projectile.Center);
        }


        var dir = Projectile.velocity.X > 0 ? 1 : -1;
        Projectile.direction = dir;
   //     Projectile.spriteDirection = dir;
        Projectile.PlayerOwner.ChangeDir(dir);
        SwingHandler.ApplyTo(Projectile, allowKill: true);

        if (_whiteTimer > 0)
            _whiteTimer--;
 
    }
    float Alpha => 0.7F;
    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);

        _whiteTimer = 30;
        _hitStopTimer = 1;
    }
    public float GetTrailWidth(float ratio)
    {
        var w = MathHelper.SmoothStep(36, 0, ratio) +
            MathF.Sin(ratio * 12.0F - Main.GlobalTimeWrappedHourly * 8.0F) * 11f * MathHelper.SmoothStep(1f, 0f, ratio);
        w *= MathHelper.Lerp(0.85f, 1f, EasingFunction.OutExpo(ratio));
        w *= MathHelper.Lerp(2, 0f, EasingFunction.InSine(SwingHandler[Projectile].EasedInterpolant));
        return w;
    }
    public float GetTrailWidth3(float ratio)
    {
        return GetTrailWidth(ratio) * 1.8F;
    }
    public Color GetTrailColor(float ratio)
    {
        var c = DrawUtilities.InterpolateColorArray(ratio, Color.Transparent, Color.Transparent, Color.Pink, Color.DeepPink, Color.Violet, Color.DarkBlue, Color.DarkBlue, Color.DarkBlue) * MathHelper.Lerp(1f, 0, EasingFunction.InQuad(ratio));


        c = Color.Lerp(c, Color.Lerp(Color.Red, Color.White, ExtraMath.Osc(0f, 1f, speed: 32)), _whiteTimer / 60F);
        return c * Alpha * 0.5f;
    }
    public float GetTrailWidthGlow(float ratio)
    {
        return GetTrailWidth(ratio) * 2f;
    }
    public Color GetTrailColor3(float ratio)
    {
        var c = DrawUtilities.InterpolateColorArray(ratio, Color.Transparent, Color.Transparent, Color.Pink, Color.DeepPink, Color.Violet, Color.DarkBlue, Color.DarkBlue, Color.DarkBlue) * MathHelper.Lerp(1f, 0, EasingFunction.InQuad(ratio));


        c = Color.Lerp(c, Color.Lerp(Color.Red, Color.White, ExtraMath.Osc(0f, 1f, speed: 32)), _whiteTimer / 60F);
        c *= 0.5f;
        c *= Alpha;
        return c;
    }
    public Color GetTrailColorGlow(float ratio)
    {
        return GetTrailColor(ratio) * 0.2f;
        //   return DrawUtilities.InterpolateColorArray(ratio, Color.Transparent, Color.White, Color.Pink, Color.DeepPink, Color.Violet, Color.DarkBlue, Color.DarkBlue, Color.DarkBlue) * MathHelper.Lerp(1f, 0, EasingFunction.InQuad(ratio));
    }
    public Color GetExtenderTrailColor(float ratio)
    {
        var c = DrawUtilities.InterpolateColorArray(ratio, Color.Transparent, Color.DarkViolet, Color.DarkViolet, Color.DarkViolet, Color.Transparent) * Alpha;


    
        return c * 0.4f;
    }
    public float GetExtenderTrailWidth(float ratio)
    {
        return GetTrailWidth(ratio) * 1.3f;
    }
    void DrawPixelatedTrail(GraphicsDevice gDevice)
    {
        var trail = CoolSwingHandler.TrailCacheBuffer;
        SwingHandler.CalculateTrailingPoints(Projectile, ref trail);
        var pass = AssetReferences.Assets.Effects.Darkspace.HeartbreakSlash.CreatePrimitivesPass();
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.outlineColor = Color.DeepPink.ToVector4();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly * -0.3f;

        var hlsl = new HlslSampler2D();
        hlsl.Sampler = SamplerState.LinearWrap;
        hlsl.Texture = AssetReferences.Assets.LaserTextures.Line.Asset.Value;
        pass.Parameters.spriteSampler = hlsl;

        var hlsl2 = new HlslSampler2D();
        hlsl2.Sampler = SamplerState.LinearWrap;
        hlsl2.Texture = AssetReferences.Assets.NoiseTextures.BloodletTrail.Asset.Value;
        pass.Parameters.noiseSampler = hlsl2;

        pass.Parameters.ColorSpectrumTexture = PaletteAssets.FromPaletteFile(PaletteAssets.HEARTBREAK).Value.ColorAtlas;
        pass.Apply();

        TrailDrawer.Draw(trail, GetTrailColor, GetTrailWidth, pass.Shader, Projectile.PlayerOwner.Center);
        TrailDrawer.Draw(trail, GetTrailColor3, GetTrailWidth3, pass.Shader, Projectile.PlayerOwner.Center);
    }
    void DrawPixelatedTrailGlow(GraphicsDevice gDevice)
    {
        var trail = CoolSwingHandler.TrailCacheBuffer;
        SwingHandler.CalculateTrailingPoints(Projectile, ref trail);
        var pass = AssetReferences.Assets.Effects.Darkspace.HeartbreakSlash.CreatePrimitivesPass();
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.outlineColor = Color.DeepPink.ToVector4();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly * -0.3f;

        var hlsl = new HlslSampler2D();
        hlsl.Sampler = SamplerState.LinearWrap;
        hlsl.Texture = AssetReferences.Assets.LaserTextures.Line.Asset.Value;
        pass.Parameters.spriteSampler = hlsl;

        var hlsl2 = new HlslSampler2D();
        hlsl2.Sampler = SamplerState.LinearWrap;
        hlsl2.Texture = AssetReferences.Assets.NoiseTextures.DirmTrail.Asset.Value;
        pass.Parameters.noiseSampler = hlsl2;

        pass.Parameters.ColorSpectrumTexture = PaletteAssets.FromPaletteFile(PaletteAssets.HEARTBREAK).Value.ColorAtlas;
        pass.Apply();

        TrailDrawer.Draw(trail, GetTrailColorGlow, GetTrailWidthGlow, pass.Shader, Projectile.PlayerOwner.Center);
    }

    void DrawFaintTrail(GraphicsDevice gDevice)
    {
        var trail = CoolSwingHandler.TrailCacheBuffer;
        SwingHandler.CalculateTrailingPoints(Projectile, ref trail, 2.24f);
        var pass = AssetReferences.Assets.Effects.Darkspace.HeartbreakSlash.CreatePrimitivesPass();
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.outlineColor = Color.DeepPink.ToVector4();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly * -0.3f;

        var hlsl = new HlslSampler2D();
        hlsl.Sampler = SamplerState.LinearWrap;
        hlsl.Texture = AssetReferences.Assets.LaserTextures.Line.Asset.Value;
        pass.Parameters.spriteSampler = hlsl;

        var hlsl2 = new HlslSampler2D();
        hlsl2.Sampler = SamplerState.LinearWrap;
        hlsl2.Texture = AssetReferences.Assets.NoiseTextures.DirmTrail.Asset.Value;
        pass.Parameters.noiseSampler = hlsl2;

        pass.Parameters.ColorSpectrumTexture = PaletteAssets.FromPaletteFile(PaletteAssets.HEARTBREAK).Value.ColorAtlas;
        pass.Apply();

        TrailDrawer.Draw(trail, GetExtenderTrailColor, GetExtenderTrailWidth, pass.Shader, Projectile.PlayerOwner.Center);
    }
    public Color GetWhiteTrailColor(float ratio)
    {
        return Color.Lerp(Color.White, Color.DarkViolet, EasingFunction.InSine(ratio)) * Alpha;
    }
    public float GetWhiteTrailWidth(float ratio)
    {
        return GetTrailWidth(ratio) * 0.5f * EasingFunction.QuadraticBump(ratio);
    }
    void DrawWhiteTrail(GraphicsDevice gDevice)
    {
        var trail = CoolSwingHandler.TrailCacheBuffer;
        SwingHandler.CalculateTrailingPoints(Projectile, ref trail, 1.5f);
        var pass = AssetReferences.Assets.Effects.Abyss.SingularTrail.CreatePrimitivesPass();
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.insideColor = Color.White.ToVector3();
        pass.Parameters.bloomColor = Color.Pink.ToVector3();
        //  pass.Parameters.time = Main.GlobalTimeWrappedHourly * 

        var hlsl = new HlslSampler();
        hlsl.Sampler = SamplerState.LinearWrap;
        hlsl.Texture = AssetReferences.Assets.LaserTextures.Beamlight.Asset.Value;
        pass.Parameters.laserSampler = hlsl;
        pass.Apply();

        TrailDrawer.Draw(trail, GetWhiteTrailColor, GetWhiteTrailWidth, pass.Shader, Projectile.PlayerOwner.Center);
    }
    public override bool PreDraw(ref Color lightColor)
    {

        for (var i = 0; i < Projectile.oldPos.Length; i++)
        {
            ref var pos = ref Projectile.oldPos[i];
            var oldCenter = pos + Projectile.Size * 0.5f;
            var drawer = Projectile.CoolSwingDrawer;
            drawer.rotation = Projectile.oldRot[i];
            drawer.worldPosition = oldCenter;
            drawer.color = Color.Lerp(Color.Violet with {  A = 0}, Color.Transparent, i / (float)Projectile.oldPos.Length) ;
            drawer.color.A = 0;
            Main.spriteBatch.Draw(drawer);
        }


        //   DrawUtilities.DrawSpriteAfterImage(Main.spriteBatch, Projectile, Color.Violet with {  A = 0 }, Color.Transparent, 1f);
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedTrail, DrawLayer.OverNPCs);
        PixelationManager.QueuePrimitivesDrawAction(DrawPixelatedTrailGlow, DrawLayer.OverNPCsAdditive);
        PixelationManager.QueuePrimitivesDrawAction(DrawFaintTrail, DrawLayer.OverNPCsAdditive);
        PixelationManager.QueuePrimitivesDrawAction(DrawWhiteTrail, DrawLayer.OverNPCs);
        Main.NewText(Projectile.spriteDirection);
        var trail = CoolSwingHandler.TrailCacheBuffer;
        var rot = new float[trail.Length];
        SwingHandler.CalculateTrailingPoints(Projectile, ref trail, ref rot);
        CoolSwingHelper.DrawExtenderHalf(Main.spriteBatch, new ExtenderDrawParametersFull(Projectile, AssetReferences.Assets.NoiseTextures.GlowSword_Scythe2.Asset, Color.Red, Color.DarkViolet,
            Projectile.direction, trail, rot));


        var d = Projectile.CoolSwingDrawer;
        Main.spriteBatch.Draw(d);
        return false;
    }

}