using ReLogic.Content;
using Stellamod.Core.Pixelation;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.Particles;

/// <summary>
/// Does not swap particles when they die. So you'll need to iterate the entire array
/// </summary>
/// <typeparam name="ParticleStructType"></typeparam>
[Autoload(false)]
public abstract class NoSwapParticleUpdater<ParticleStructType> :
    IParticleUpdater,
    ILoadable
    where ParticleStructType : struct, IParticleData
{

    protected int _length;
    protected ParticleStructType _dummyParticle;
    protected readonly ParticleStructType[] _particles;
    protected Asset<Texture2D> _particleTextureAsset;
    public NoSwapParticleUpdater()
    {
        _particles = new ParticleStructType[GetPoolSize()];
        elapsedString = string.Empty;
    }

    float _activeDelay;
    public string elapsedString;

    public virtual void LoadSafe()
    {

    }
    public virtual void UnloadSafe()
    {

    }
    public void Load(Mod mod)
    {
        Main.QueueMainThreadAction(() =>
        {
            _particleTextureAsset = ModContent.Request<Texture2D>(FrameData.Texture);
            LoadSafe();
        });

    }
    public void Unload()
    {
        Main.QueueMainThreadAction(() =>
        {
            //idk if i have to null out the particle asset
            _particleTextureAsset?.Dispose();
            _particleTextureAsset = null;
            UnloadSafe();
        });
    }

    public virtual ParticleFrameData FrameData
    {
        get
        {
            return ParticleFrameData.Create(this.GetType(), 1);
        }
    }

    public virtual (Texture2D texture, Rectangle frame) GetParticleFrame(in int frameIndex)
    {
        //This function can be changed to use an atlas later
        var frameData = FrameData;
        int frameHeight = _particleTextureAsset.Height() / frameData.FrameCount;
        Rectangle frame = new Rectangle(0, frameIndex * frameHeight, _particleTextureAsset.Width(), frameHeight);
        return (_particleTextureAsset.Value, frame);
    }

    public virtual DrawLayer PixelationDrawLayer => DrawLayer.OverNPCsAdditive;
    public virtual int GetPoolSize() => 200;
    public void Update()
    {
        //var watch = Stopwatch.StartNew();
        _activeDelay--;
        UpdateParticles();
        //watch.Stop();
        //elapsedString = $"~{(float)watch.ElapsedTicks / 10000f}ms ::: Particle Count: {_length}";
    }

    protected virtual void UpdateParticles() { }

    public ref ParticleStructType Spawn(in ParticleStructType particleData)
    {
        //If too many particles just return a reference to one that's not being used or drawn to the screen
        //That way we don't interrupt anything that's happening
        if ( Main.netMode == NetmodeID.Server)
            return ref _dummyParticle;

        for (var i = 0; i < _particles.Length; i++)
        {
            ref var particle = ref _particles[i];
            if (!particle.IsActive)
            {
                particle = particleData;
                OnSpawn(ref particle, i);
                _activeDelay = GetActiveDelay();
                return ref particle;
            }
        }
        return ref _dummyParticle;
    }
    public virtual float GetActiveDelay() => 120;

    public bool IsActive()
    {
        return _activeDelay > 0;

    }

    public virtual void OnSpawn(ref ParticleStructType particle, in int index) { }
    public virtual void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        for (int i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            Draw(spriteBatch, ref particle);
        }
    }

    public virtual void Draw(SpriteBatch spriteBatch, ref ParticleStructType particle) { }

}
