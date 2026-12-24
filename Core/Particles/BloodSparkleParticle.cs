using Stellamod.Core.Pixelation;
using Stellamod.Core.ZTileSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace Stellamod.Core.Particles;

/*
 *  public class BloodSparkleParticle : LegacyParticle
    {
        public int FrameWidth = 55;
        public int FrameHeight = 54;
        public int MaxHorizontalFrameCount = 11;
        public int MaxVerticalFrameCount = 7;
        public int FrameCounter = 0;
        public int TicksPerFrame = 2;
        public override void OnSpawn()
        {
            Rotation += Main.rand.NextFloat(-MathHelper.TwoPi, MathHelper.TwoPi);
            Frame = new Rectangle(0, 0, FrameWidth, FrameHeight);
            Scale = Main.rand.NextFloat(0.75f, 1.0f) * 0.3f;
        }

        public override void Update()
        {
            Velocity *= 0.98f;
            Rotation += 0.01f;
            Scale *= 0.997f;

            FrameCounter++;
            if (FrameCounter >= TicksPerFrame)
            {
                if (Frame.X < FrameWidth * MaxHorizontalFrameCount)
                {
                    Frame.X += FrameWidth;

                }

                if (Frame.X >= Frame.Width * MaxHorizontalFrameCount)
                {
                    Frame.Y += FrameHeight;
                }

                if (Frame.Y >= Frame.Height * MaxVerticalFrameCount)
                {
                    active = false;
                }
                FrameCounter = 0;
            }

            fadeIn++;
            if (fadeIn > 60)
                active = false;
        }
    }
 */
public class BloodSparkleParticle : ParticleUpdater<BloodSparkleParticle.Data>
{
    public struct Data : IParticleData
    {
        public Rectangle frame;
        public Vector2 position;
        public Vector2 velocity;
        public float rotation;
        public float scale;
        public float frameCounter;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }

    public int FrameWidth = 55;
    public int FrameHeight = 54;
    public int MaxHorizontalFrameCount = 11;
    public int MaxVerticalFrameCount = 7;
    public int TicksPerFrame = 2;
    public override DrawLayer PixelatingLayer => DrawLayer.OverNPCsAdditive;
    public override ParticleFrameData FrameData => base.FrameData 
        with 
    {
        FrameCount = 1, 
        Texture = AssetReferences.Assets.Textures.Particle.BloodSparkleParticle.KEY
    };
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.rotation += Rnd.NextFloat(-MathHelper.TwoPi, MathHelper.TwoPi);
        particle.frame = new Rectangle(0, 0, FrameWidth, FrameHeight);
        particle.scale = Rnd.NextFloat(0.75f, 1.0f) * 0.3f;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for(var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.position += particle.velocity;
            particle.velocity *= 0.98f;
            particle.rotation += 0.01f;
            particle.scale *= 0.997f;

            particle.frameCounter++;
            if (particle.frameCounter >= TicksPerFrame)
            {
                if (particle.frame.X < FrameWidth * MaxHorizontalFrameCount)
                {
                    particle.frame.X += FrameWidth;

                }

                if (particle.frame.X >= particle.frame.Width * MaxHorizontalFrameCount)
                {
                    particle.frame.Y += FrameHeight;
                }

                if (particle.frame.Y >= particle.frame.Height * MaxVerticalFrameCount)
                {
                    particle.timeLeft = 0;
                }
                particle.frameCounter = 0;
            }

            particle.timeLeft--;
         
         
        }
    }

    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {
        base.Draw(spriteBatch, ref particle);
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.Particle.BloodSparkleParticle.Asset);
        drawer.sourceRect = particle.frame;
        drawer.CenterOrigin();
        drawer.color = Color.White;
        drawer.rotation = particle.rotation;
        drawer.scale = new Vector2(particle.scale);
        spriteBatch.Draw(drawer);
    }

    public override int GetPoolSize()
    {
        return 128;
    }
}

public static partial class ParticleUtils
{
    public static partial class ElementalMagic
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CreateBloodSparkle(Vector2 position, Vector2 velocity)
        {
            PS.BloodSparkle.Spawn(new()
            {
                position = position,
                velocity = velocity,
                timeLeft = 60
            });
        }
    }
}