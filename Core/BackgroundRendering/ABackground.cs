using Terraria.ModLoader;

namespace Stellamod.Core.BackgroundRendering;

public abstract class ABackground : ModType
{
    public sealed override void SetupContent()
    {
        base.SetupContent();
        SetStaticDefaults();
    }

    protected sealed override void Register()
    {
        ModTypeLookup<ABackground>.Register(this);
    }

    public virtual void OnEnterWorld() { }
    public virtual void Update() { }
    public abstract void Draw(SpriteBatch spriteBatch, in BackgroundDrawing draw);
    public virtual bool IsCaveLayer() => false;
    public abstract bool IsActive();
}
