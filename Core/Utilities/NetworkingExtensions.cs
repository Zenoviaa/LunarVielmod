using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stellamod.Common.Utilities;

public static class NetworkingExtensions
{
    extension(BinaryReader reader)
    {
        public Rectangle ReadRectangle()
        {
            int x = reader.ReadInt32();
            int y = reader.ReadInt32();
            int width = reader.ReadInt32();
            int height = reader.ReadInt32();
            return new Rectangle(x, y, width, height);
        }
        public Point ReadPoint()
        {
            int x = reader.ReadInt32();
            int y = reader.ReadInt32();
            return new(x, y);
        }
    }

    extension(BinaryWriter writer)
    {
        public void Write(Rectangle rectangle)
        {
            writer.Write(rectangle.X);
            writer.Write(rectangle.Y);
            writer.Write(rectangle.Width);
            writer.Write(rectangle.Height);
        }

        public void Write(Point point)
        {
            writer.Write(point.X);
            writer.Write(point.Y);
        }
    }
}
