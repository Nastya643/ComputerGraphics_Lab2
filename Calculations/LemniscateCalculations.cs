
using System;
using System.Collections.Generic;
using System.Drawing;

namespace Lab2.Calculations
{
    public class LemniscateCalculations
    {
        private static double _parameter;

        private static (double x, double y) GetParametricCoordinates(double t)
        {
            var denominator = 1 + Math.Sin(t) * Math.Sin(t);
            var x = (_parameter * Math.Sqrt(2) * Math.Cos(t)) / denominator;
            var y = (_parameter * Math.Sqrt(2) * Math.Sin(t) * Math.Cos(t)) / denominator;
            return (x, y);
        }

        public static double CalculateArcLength(double parameter, int pointsCount = 100)
        {
            _parameter = parameter;
            var dt = Math.PI / (2 * pointsCount);
            double length = 0;

            for (var i = 0; i < pointsCount; i++)
            {
                var t1 = i * dt;
                var t2 = (i + 1) * dt;

                var (x1, y1) = GetParametricCoordinates(t1);
                var (x2, y2) = GetParametricCoordinates(t2);

                var dx = x2 - x1;
                var dy = y2 - y1;
                length += Math.Sqrt(dx * dx + dy * dy);
            }

            return 4 * length;
        }

        public static List<PointF> CalculateInflectionPoints(double a, int pointsCount = 100)
        {
            var inflectionPoints = new List<PointF>();
            var step = 2 * Math.PI / pointsCount;
            var points = new List<PointF>();

            for (double theta = 0; theta <= 2 * Math.PI; theta += step)
            {
                var div = 1 + Math.Pow(Math.Sin(theta), 2);

                var x = (a * Math.Sqrt(2) * Math.Cos(theta)) / div;
                var y = (a * Math.Sqrt(2) * Math.Cos(theta) * Math.Sin(theta)) / div;

                points.Add(new PointF((float)x, (float)y));
            }

            for (var i = 0; i < points.Count; i++)
            {
                var p1 = points[i];
                var p2 = points[(i + 1) % points.Count];
                var p3 = points[(i + 2) % points.Count];

                double d1 = (p2.Y - p1.Y) / (p2.X - p1.X);
                double d2 = (p3.Y - p2.Y) / (p3.X - p2.X);

                if (d1 * d2 < 0)
                {
                    inflectionPoints.Add(p2);
                }
            }

            return inflectionPoints;
        }

        public static double CalculateArea()
        {
            return 2 * _parameter * _parameter;
        }

        public static double CalculateCurvatureRadius(double a, double theta)
        {
            var dx = -a * Math.Sqrt(2) * Math.Sin(theta) / (1 + Math.Pow(Math.Sin(theta), 2));
            var dy = a * Math.Sqrt(2) * Math.Cos(2 * theta) / (1 + Math.Pow(Math.Sin(theta), 2));
            var d2x = -a * Math.Sqrt(2) * Math.Cos(theta) / Math.Pow(1 + Math.Pow(Math.Sin(theta), 2), 2);
            var d2y = -2 * a * Math.Sqrt(2) * Math.Sin(2 * theta) / Math.Pow(1 + Math.Pow(Math.Sin(theta), 2), 2);

            var numerator = Math.Pow(dx * dx + dy * dy, 3.0 / 2);
            var denominator = Math.Abs(d2x * dy - dx * d2y);

            return numerator / denominator;
        }

        public static (double dx, double dy) CalculateDerivatives(double a, double theta)
        {
            var div = 1 + Math.Pow(Math.Sin(theta), 2);

            var dx = (-a * Math.Sqrt(2) * Math.Sin(theta) * div -
                      2 * a * Math.Sqrt(2) * Math.Pow(Math.Cos(theta), 2) * Math.Sin(theta)) / Math.Pow(div, 2);

            var dy =
                (a * Math.Sqrt(2) * (Math.Cos(theta) * Math.Cos(theta) - Math.Sin(theta) * Math.Sin(theta)) * div - 2 *
                    a * Math.Sqrt(2) * Math.Cos(theta) * Math.Sin(theta) * Math.Cos(theta) * Math.Sin(theta)) /
                Math.Pow(div, 2);

            return (dx, dy);
        }
    }
}
