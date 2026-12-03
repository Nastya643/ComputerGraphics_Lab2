using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
using Lab2.Transformations;

namespace Lab2.Configure
{
    public static class ConfigureModel
    {
        public static void Paint(Chart projectChart, double a)
        {
            var gridSeries = projectChart.Series.Where(series => series.Name.Contains("Lemniscate")).ToArray();

            foreach (var series in gridSeries)
            {
                projectChart.Series.Remove(series);
            }

            var lemniscate = new Series
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2,
                Color = Color.Blue,
                Name = "Lemniscate"
            };

            var pointsCount = 100;
            var step = 2 * Math.PI / pointsCount;

            for (double theta = 0; theta < 2 * Math.PI; theta += step)
            {
                var div = 1 + Math.Pow(Math.Sin(theta), 2);

                var x = (a * Math.Sqrt(2) * Math.Cos(theta)) / div;
                var y = (a * Math.Sqrt(2) * Math.Cos(theta) * Math.Sin(theta)) / div;
                lemniscate.Points.AddXY(x, y);
            }

            projectChart.Series.Add(lemniscate);
        }
    }
}