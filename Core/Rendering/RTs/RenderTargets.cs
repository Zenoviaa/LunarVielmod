using System;
using System.Collections.Generic;
using System.Diagnostics;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.Rendering.RTs;


[Autoload(Side = ModSide.Client)]
public class RenderTargets : ModSystem
{
    public static int TargetCounts;
    static int _oldBackBufferWidth;
    static int _oldBackBufferHeight;
    static int DialogueBoxWidth => 1800 + 64;
    static int DialogueBoxHeight => 252 + 64;
    public static readonly RenderTargetPool DialogueBoxTarget = new RenderTargetPool(RenderTargetParameters.SizeFunc(DialogueBoxWidth, DialogueBoxHeight));
    public static readonly RenderTargetPool HalfDialogueBoxTarget = new RenderTargetPool(RenderTargetParameters.SizeFunc(DialogueBoxWidth / 2, DialogueBoxHeight / 2));
    public static readonly RenderTargetPool QuarterDialogueBoxTarget = new RenderTargetPool(RenderTargetParameters.SizeFunc(DialogueBoxWidth / 4, DialogueBoxHeight / 4));



    /// <summary>
    /// A render target that matches the screen size
    /// </summary>
    public static readonly RenderTargetPool ScreenTarget = new RenderTargetPool(RenderTargetParameters.DefaultScreenTargetCreationFunc);


    /// <summary>
    /// A render target that matches the screen size with mipmaps
    /// </summary>
    public static readonly RenderTargetPool ScreenTargetMipMapped = new RenderTargetPool(() =>
    {
        var parameters = RenderTargetParameters.DefaultScreenTargetCreationFunc();
        parameters.MipMap = true;
        return parameters;
    });

    /// <summary>
    /// A render target that's pretty small
    /// </summary>
    public static readonly RenderTargetPool SpeechBubbleTarget = new RenderTargetPool(() =>
    {
        return RenderTargetParameters.DefaultScreenTarget with { Width = 256, Height = 256 };
    });

    public static readonly RenderTargetPool Target512x512 = new RenderTargetPool(() =>
    {
        return RenderTargetParameters.DefaultScreenTarget with { Width = 512, Height = 512 };
    });

    /// <summary>
    /// A render target that matches half the screen size
    /// </summary>
    public static readonly RenderTargetPool HalfScreenTarget = new RenderTargetPool(RenderTargetParameters.DownsizedFunc(2));

    /// <summary>
    /// A render target that matches a fourth the screen size
    /// </summary>
    public static readonly RenderTargetPool QuarterScreenTarget = new RenderTargetPool(RenderTargetParameters.DownsizedFunc(4));

    /// <summary>
    /// A render target that matches a either the screen size
    /// </summary>
    public static readonly RenderTargetPool EigthScreenTarget = new RenderTargetPool(RenderTargetParameters.DownsizedFunc(8));

    /// <summary>
    /// A render target that matches the tile target size
    /// </summary>
    public static readonly RenderTargetPool TileTarget = new RenderTargetPool(() =>
    {
        return RenderTargetParameters.DefaultScreenTarget with { Width = Main.instance.tileTarget.Width, Height = Main.instance.tileTarget.Height };
    });
    public static readonly RenderTargetPool WaterTargetSwap = new RenderTargetPool(() =>
    {
        return RenderTargetParameters.DefaultScreenTarget with { Width = Main.waterTarget.Width, Height = Main.waterTarget.Height * 2};
    });
    public static readonly RenderTargetPool WaterTarget = new RenderTargetPool(() =>
    {
        return RenderTargetParameters.DefaultScreenTarget with { Width = Main.waterTarget.Width, Height = Main.waterTarget.Height };
    });
    public static readonly RenderTargetPool HalfWaterTargets = new RenderTargetPool(() =>
    {
        return RenderTargetParameters.DefaultScreenTarget with { Width = Main.waterTarget.Width / 2, Height = Main.waterTarget.Height / 2 };
    });

    /// <summary>
    /// All the available pools that can be chosen from
    /// </summary>
    public static readonly List<RenderTargetPool> TargetPools = new List<RenderTargetPool> { 
        ScreenTarget, 
        HalfScreenTarget, 
        ScreenTargetMipMapped, 
        QuarterScreenTarget, 
        TileTarget,
        EigthScreenTarget,
        WaterTarget,
        HalfWaterTargets,
        SpeechBubbleTarget,
        DialogueBoxTarget,
        HalfDialogueBoxTarget,
        QuarterDialogueBoxTarget,
        Target512x512
    };

    /// <summary>
    /// Targets that are not pooled and need to live forever,
    /// </summary>
    public static readonly List<LazyRenderTarget> PersistentTargets = new List<LazyRenderTarget>();

    /// <summary>
    /// This is returned if there's somehow no available targets to use while it waits for the pool to be expanded, to prevent an error, may cause a screen flicker if this happens in some cases
    /// </summary>
    public static RenderTarget2D FailsafeTarget;

    public static LazyRenderTarget RequirePersistentTarget(Func<RenderTargetParameters> factory)
    {
        LazyRenderTarget persistentTarget = new LazyRenderTarget(factory);
        Main.QueueMainThreadAction(() =>
        {
            persistentTarget.CreateTarget();
        });
        PersistentTargets.Add(persistentTarget);
        return persistentTarget;
    }

    public override void Load()
    {
        base.Load();

        foreach(var pool in TargetPools)
        {
            pool.OnLoad();
        }
        On_Main.Draw += Draw;
        Main.QueueMainThreadAction(() =>
        {
            FailsafeTarget = new RenderTarget2D(Main.graphics.graphicsDevice, 1, 1);
        });
    }

    private void ReleaseTargets()
    {
        if (Main.dedServ)
            return;

        foreach (var targetPool in TargetPools)
        {
            targetPool.ReleaseTargets();
        }

        foreach (var persistentTarget in PersistentTargets)
        {
            persistentTarget.ReleaseTarget();
        }
    }

    private void InitializeTargets(int width, int height)
    {
        foreach (var targetPool in TargetPools)
        {
            targetPool.CreateTargets();
        }

        foreach (var persistentTarget in PersistentTargets)
        {
            persistentTarget.CreateTarget();
        }
    }

    public override void Unload()
    {
        base.Unload();
        foreach (var pool in TargetPools)
        {
            pool.OnUnload();
        }

        Main.QueueMainThreadAction(() =>
        {
            foreach (var target in PersistentTargets)
            {
                target.Target?.Dispose();
            }
            PersistentTargets.Clear();
        });

        Main.QueueMainThreadAction(() =>
        {
            FailsafeTarget?.Dispose();
        });
    }

    void ResizeTargets()
    {

        ReleaseTargets();
        InitializeTargets(_oldBackBufferWidth, _oldBackBufferHeight);
    }

    [StackTraceHidden]
    private void Draw(On_Main.orig_Draw orig, Main self, GameTime gameTime)
    {
        orig(self, gameTime);
        if(_oldBackBufferHeight  != RTSizeHelper.ScreenHeight || 
            _oldBackBufferWidth != RTSizeHelper.ScreenWidth)
        {
            _oldBackBufferWidth = RTSizeHelper.ScreenWidth;
            _oldBackBufferHeight = RTSizeHelper.ScreenHeight;
            Main.QueueMainThreadAction(ResizeTargets);
        }

        RenderTargets.TargetCounts = 0;
        if (RenderTargetHandle.InUseTargets.Count > 0)
            throw new Exception("A render target was not returned to its pool, did you forget to use it?");
    }

}
