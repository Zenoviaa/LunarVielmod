using Stellamod.Core.Pixelation;
using Stellamod.Core.Rendering.RTs;
using Terraria;

namespace Stellamod.Core.Particles;

public static partial class ParticleUtils
{
    public static partial class Generic
    {
        public static void CreateFireworkStar(Vector2 position, Vector2 endPosition, float timeLeft, float outTime)
        {
            PS.FireworkStar.Spawn(new()
            {
                position = position,
                startPosition = position,
                endPosition = endPosition,
                outTime = outTime,
                timeLeft = timeLeft,
                scale = 0.54f,
                rotation = Rnd.NextFloat(0f, 6F),
                color = Color.White
            });
        }
    }
}

public class FireworkStar : ParticleUpdater<FireworkStar.Data>
{
    public struct Data : IParticleData
    {
        public Color color;
        public Vector2 position;
        public Vector2 startPosition;
        public Vector2 endPosition;
        public float timer;
        public float scale;
        public float timeLeft;
        public float outTime;
        public float rotation;
        public bool IsActive => timeLeft > 0;
    }
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 1, Texture = AssetReferences.Assets.Textures.Particle.NewYearSparkle.KEY };
    public override void LoadSafe()
    {
        base.LoadSafe();
        On_Main.DrawDust += DrawParticles;
    }
    private void DrawParticles(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        if (Main.gameMenu)
            return;
        if (_length <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(Draw, DrawLayer.OverNPCs);
    }

    public override int GetPoolSize()
    {
        return 1024;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            particle.timer++;
            var ratio = particle.timer / particle.outTime;
            var outEase = EasingFunction.OutExpo(ratio);
            particle.position = Vector2.Lerp(particle.startPosition, particle.endPosition, outEase);
            particle.rotation += 0.025f;
            //ExtraMath.Osc(-0.5f, 0.5f, speed: 0.2f, i * 3), 0.1f);
            particle.timeLeft--;
            Lighting.AddLight(particle.position, new Vector3(0.2f));
        }
    }

    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        //base.Draw(spriteBatch, screenPos);
        var pass = AssetReferences.Assets.Effects.Generic.NewYearSparkle.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using var rt = RT.Context(RenderTargets.ScreenTarget);
        spriteBatch.EndOut(out var oldParameters);

        using(RT.Clear(rt, Color.Transparent))
        {
            using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, matrix = Matrix.Identity, blendState = BlendState.Additive }))
            {
                for (var i = 0; i < _length; i++)
                {
                    ref var particle = ref _particles[i];
                    float lerpValue = Utils.GetLerpValue(0, 60, particle.timeLeft, clamped: true);
                    lerpValue = EasingFunction.OutSine(lerpValue);
                    var framing = GetParticleFrame(0);
                    var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
                    drawer.worldPosition = particle.position;
                    drawer.sourceRect = framing.frame;
                    drawer.rotation = particle.rotation;
                    drawer.CenterOrigin();
                    var color = new Color(((float)particle.timeLeft / 120F), 1f, 1f) * lerpValue;
                    drawer.color = color;
                    drawer.scale *= MathHelper.SmoothStep(0.2f, 1f, lerpValue) * particle.scale;
                    spriteBatch.Draw(drawer);
                }
            }
        }

        spriteBatch.Begin(oldParameters);
    spriteBatch.Draw(rt, Vector2.Zero, Color.White);
    }

    public override void Draw(SpriteBatch spriteBatch, ref Data particle)
    {

    }
}

