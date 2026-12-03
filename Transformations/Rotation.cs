using System;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab2.Transformations
{
    public static class Rotation
    {
        public static void DoRotation(Chart projectChart, double rotationX, double rotationY, double rotationAngle)
        {
            var figureSeries = projectChart.Series.Where(series => !series.Name.Contains("Axes")).ToArray();

            var angleRadians = rotationAngle * Math.PI / 180;

            foreach (var series in figureSeries)
            {
                foreach (var point in series.Points)
                {
                    var x = point.XValue;
                    var y = point.YValues[0];

                    var translatedX = x - rotationX;
                    var translatedY = y - rotationY;

                    var rotatedX = translatedX * Math.Cos(angleRadians) - translatedY * Math.Sin(angleRadians);
                    var rotatedY = translatedX * Math.Sin(angleRadians) + translatedY * Math.Cos(angleRadians);

                    point.XValue = rotatedX + rotationX;
                    point.YValues[0] = rotatedY + rotationY;
                }
            }
        }

    }
}