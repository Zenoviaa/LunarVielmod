using Microsoft.Xna.Framework;
using Stellamod.Common.LunarLightingSystem;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Helpers
{
    public static class CollisionHelper
    {
        public static bool LaserCollision(Rectangle projHitbox, Rectangle targetHitbox, Vector2 previousPosition, Vector2 position, float lineWidth)
        {
            float collisionPoint = 0;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), position, previousPosition, lineWidth, ref collisionPoint))
                return true;
            return false;
        }

        public static Vector2 SolidTileRayCast(Vector2 startPosition, Vector2 velocity, float maxBeamLength)
        {
            var domain = ModContent.GetInstance<DomainExpansionManager>();
    
            var hitPoint = startPosition;
            var normalVelocity = velocity.SafeNormalize(Vector2.Zero);
            var stepSize = 8;
            var stepVelocity = normalVelocity * stepSize;
            var maxSteps = maxBeamLength / stepSize;

            if (domain.hoveringPlatform)
            {
                for (var s = 0; s < maxSteps; s++)
                {
                    if (hitPoint.Y >= domain.hoverPlatformY)
                    {
                        hitPoint.Y = domain.hoverPlatformY;
                        return hitPoint;
                    }
                    hitPoint += stepVelocity;
                }
            }
            else
            {
                for (var s = 0; s < maxSteps; s++)
                {
                    var tc = hitPoint.ToTileCoordinates();
                    var tile = Main.tile[tc];
                    if (tile.HasTile && Main.tileSolid[tile.type])
                        return hitPoint;
                    hitPoint += stepVelocity;

                }
            }

            return hitPoint;
        }
        public static Vector2 RayCast(Vector2 startPosition, Vector2 velocity, float maxBeamLength, int numSamplePoints = 3)
        {
            // By default, the hitscan interpolation starts at the Projectile's center.
            // If the host Prism is fully charged, the interpolation starts at the Prism's center instead.
            Vector2 samplingPoint = startPosition;

            // Perform a laser scan to calculate the correct length of the beam.
            // Alternatively, if you want the beam to ignore tiles, just set it to be the max beam length with the following line.
            // return MaxBeamLength;
            float[] laserScanResults = new float[numSamplePoints];


            Vector2 direction = velocity.SafeNormalize(Vector2.Zero);
            Collision.LaserScan(samplingPoint, direction, 0 * 1f, maxBeamLength, laserScanResults);
            float averageLengthSample = 0f;
            for (int i = 0; i < laserScanResults.Length; ++i)
            {
                averageLengthSample += laserScanResults[i];
            }
            averageLengthSample /= numSamplePoints;
            return startPosition + direction * averageLengthSample;
        }
        //https://stackoverflow.com/questions/5514366/how-to-know-if-a-line-intersects-a-rectangle
        public static bool LineIntersectsRect(Point p1, Point p2, Rectangle r)
        {
            return LineIntersectsLine(p1, p2, new Point(r.X, r.Y), new Point(r.X + r.Width, r.Y)) ||
                   LineIntersectsLine(p1, p2, new Point(r.X + r.Width, r.Y), new Point(r.X + r.Width, r.Y + r.Height)) ||
                   LineIntersectsLine(p1, p2, new Point(r.X + r.Width, r.Y + r.Height), new Point(r.X, r.Y + r.Height)) ||
                   LineIntersectsLine(p1, p2, new Point(r.X, r.Y + r.Height), new Point(r.X, r.Y)) ||
                   (r.Contains(p1) && r.Contains(p2));
        }

        private static bool LineIntersectsLine(Point l1p1, Point l1p2, Point l2p1, Point l2p2)
        {
            float q = (l1p1.Y - l2p1.Y) * (l2p2.X - l2p1.X) - (l1p1.X - l2p1.X) * (l2p2.Y - l2p1.Y);
            float d = (l1p2.X - l1p1.X) * (l2p2.Y - l2p1.Y) - (l1p2.Y - l1p1.Y) * (l2p2.X - l2p1.X);

            if (d == 0)
            {
                return false;
            }

            float r = q / d;

            q = (l1p1.Y - l2p1.Y) * (l1p2.X - l1p1.X) - (l1p1.X - l2p1.X) * (l1p2.Y - l1p1.Y);
            float s = q / d;

            if (r < 0 || r > 1 || s < 0 || s > 1)
            {
                return false;
            }

            return true;
        }
    }
}
