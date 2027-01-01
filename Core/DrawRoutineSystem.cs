using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core;

[Autoload(Side = ModSide.Client)]
public class DrawRoutineSystem : ModSystem
{
    static readonly Queue<Action> _routines = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += HandleDrawRoutines;
    }

    private void HandleDrawRoutines(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        while (_routines.TryDequeue(out var r))
        {
            r();
        }
    }

    public static void QueueCheckMonolithsAction(Action action)
    {
        _routines.Enqueue(action);
    }
}

public static class DrawRoutineExtensions
{
    extension(Main)
    {
        public static void QueueCheckMonolithsAction(Action action)
        {
            DrawRoutineSystem.QueueCheckMonolithsAction(action);
        }
    }
}
