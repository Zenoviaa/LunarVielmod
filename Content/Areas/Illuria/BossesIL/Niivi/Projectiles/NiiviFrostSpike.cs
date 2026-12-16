using Stellamod.Core.Particles;
using Stellamod.Core.Pixelation;
using System.IO;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Illuria.BossesIL.Niivi.Projectiles;

public class NiiviFrostSpike : ModProjectile,
    IDrawToRenderTarget
{

    Vector2 _scale;
    float _rot;
    float Scale
    {
        get
        {
            float inScale = MathHelper.Lerp(0f, 1f, EasingFunction.OutExpo(Timer / 60F));
            float outScale = MathHelper.Lerp(1f, 0.7f, EasingFunction.InSine(Timer / 900F));
            return inScale * outScale;
        }
    }
    ref float Timer => ref Projectile.ai[0];
    public override string Texture => AssetReferences.Assets.Textures.Illuria.NPCs.NiiviIceRupture.KEY;
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector2(_scale);
        writer.Write(_rot);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _scale = reader.ReadVector2();
        _rot = reader.ReadSingle();
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.projFrames[Type] = 10;
    }

    public override bool CanHitPlayer(Player target)
    {
        if (Timer < 30)
            return false;
        if (Scale < 0.2f)
            return false;
        return base.CanHitPlayer(target) ;
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.light = 0.7F;
        Projectile.width = 32;
        Projectile.height = 128;
        Projectile.hostile = true;
        Projectile.timeLeft = 900;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
    }
   
    public override void AI()
    {
        base.AI();
        Timer++;
        if(Timer == 1)
        {
            if (this.OwnedByLocalClient())
            {
                var scale = Main.rand.NextFloat(0.9f, 1f);
                _scale = new Vector2(scale);
                _rot = Main.rand.NextFloat(-0.3f, 0.3f);
                Projectile.netUpdate = true;
            }
        }

        if (MRand.NextBool(30))
        {
            var pos = Projectile.Bottom + MRand.NextVector2Circular(64, 64);
            pos.Y -= 128;

            PS.FaintSmokeDust.Spawn(new()
            {
                position = pos,
                velocity = Vector2.Zero,
                timeleft = 45,
                color = Color.SkyBlue * 0.14f
            });
        }

        if(Projectile.frame < Main.projFrames[Type] - 1)
        {
            Projectile.frameCounter++;
            if(Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }
        }
    }
    public override bool ShouldUpdatePosition()
    {
        return false;
    }
    public override void OnKill(int timeLeft)
    {
        base.OnKill(timeLeft);
        for(var i = 0; i < 64; i++)
        {
            var pos = Projectile.Center;
            pos += MRand.NextVector2Circular(32, 128);
            var vel = -Vector2.UnitY * 6;
            vel = vel.RotatedByRandom(1.5F);
            PS.SwirlingFlameDust.Spawn(BitDustFactory.SlowingOverTime with
            {
                position = pos,
                velocity = vel,
                innerColor = Color.White.ToVector4(),
                outerColor = Color.SkyBlue.ToVector4(),
                timeLeft = 60,
                scale = new Vector2(Main.rand.NextFloat(0.4f, 1f)),
            });
        }
    }
    void DrawSpike(SpriteBatch sb, Color lightColor)
    {

        var drawer = Projectile.Drawer;
        drawer.BottomCenterOrigin();
        drawer.worldPosition = Projectile.Bottom;
        drawer.rotation = _rot;
        drawer.scale = _scale * Scale;
        drawer.color = lightColor;
        sb.Draw(drawer);
    }
    public override bool PreDraw(ref Color lightColor)
    {
        DrawSpike(Main.spriteBatch, lightColor);
        return false;
    }

    public void DrawToRenderTargets()
    {
        void DrawSprite(SpriteBatch sb)
        {
            DrawSpike(sb, Color.Red);
        }
        OutlineRenderer.Queue(DrawSprite);
    }
}
