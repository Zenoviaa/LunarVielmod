using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stellamod.Core.HookAttributes;

public static class Hooks
{
    public enum DrawLayer
    {
        UI
    }

    [AttributeUsage(AttributeTargets.Method,  AllowMultiple = false,  Inherited = false)]
    public class DrawLayerAttribute : Attribute
    {
        public DrawLayer Layer { get; }
        public DrawLayerAttribute(DrawLayer layer)
        {
            Layer = layer;
        }
    }
}
