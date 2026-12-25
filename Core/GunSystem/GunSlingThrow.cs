using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;


namespace Stellamod.Core.GunSystem;

public class GunSlingThrow : ModProjectile
{
    Player Owner => Main.player[Projectile.owner];
    public override string Texture => TextureRegistry.EmptyTexture;
    Vector2 _startPoint;
    Vector2 _endPoint;
    float Time => 90;
    ref float Timer => ref Projectile.ai[0];
    public override void OnSpawn(IEntitySource source)
    {
        base.OnSpawn(source);
        _startPoint = Projectile.Center;
        _endPoint = MoonUtils.RayCast(_startPoint, Projectile.velocity, Projectile.velocity.Length());
    }
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_startPoint);
        writer.WriteVector2(_endPoint);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _startPoint = reader.ReadVector2();
        _endPoint = reader.ReadVector2();
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Projectile.SetTrailCacheLength(16);
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.WidthAndHeight = 24;
        Projectile.timeLeft = (int)Time;
        Projectile.tileCollide = false;
        Projectile.LocalPiercingImmunityTime = 30;
        Projectile.light = 0.5f;
        Projectile.friendly = true;
    }

    public override bool ShouldUpdatePosition()
    {
        return false;
    }

    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer == 1)
        {
            Owner.AddBuff(ModContent.BuffType<Reloading>(), (int)Time);
            var throwSound = AssetReferences.Assets.Sounds.Jiitas.JiitasLightSpin.Asset;
            SoundEngine.PlaySound(throwSound, Projectile.position);
        }

        if (Main.rand.NextBool(16))
        {
            var pos = Projectile.Center + Main.rand.NextVector2Circular(32, 32);
            var vel = Main.rand.NextVector2Circular(3, 3);
            var d = Dust.NewDustPerfect(pos, DustID.GemDiamond, vel, Scale: Main.rand.NextFloat(0.5f, 1f));
            d.noGravity = true;
        }

        Projectile.Center = Vector2.Lerp(Owner.Center, _endPoint, EasingFunction.QuickOutSlowIn(Timer / Time));
        var dir = MathF.Sign((_endPoint - _startPoint).X);
        Projectile.rotation += 0.16f * dir;
        Owner.itemAnimation = 2;
        Owner.itemTime = 2;
        Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (Projectile.Center - Owner.Center).ToRotation() - MathHelper.PiOver2);
    }


    public override bool PreDraw(ref Color lightColor)
    {
        var texAsset = TextureAssets.Item[Owner.HeldItem.type];
        var drawer = SpritebatchDrawer.FromTextureGetLightingColor(texAsset, Projectile.Center);
        drawer.rotation = Projectile.rotation;
        Main.spriteBatch.Draw(drawer);

        var spin = AssetReferences.Assets.NoiseTextures.Spiin.Asset;
        var drawer2 = SpritebatchDrawer.FromTextureGetLightingColor(spin, Projectile.Center);
        drawer2.color = Color.White * EasingFunction.QuickOutSlowIn(Timer / Time) * 0.6f;
        drawer2.color.A = 0;
        drawer2.rotation = Projectile.rotation * 2;
        drawer2.scale *= 0.35f;
        Main.spriteBatch.Draw(drawer2);
        return false;
    }
    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        Owner.GetModPlayer<GunHoldPlayer>().Reload();
    }
}
