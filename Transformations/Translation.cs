using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab2.Transformations
{
    public static class Translation
    {
        public static void DoTranslation(Chart projectChart, double translationX, double translationY)
        {
            var figureSeries = projectChart.Series.Where(series => !series.Name.Contains("Axes")).ToArray();

            foreach (var series in figureSeries)
            {
                foreach (var point in series.Points)
                {
                    point.XValue += translationX;
                    point.YValues[0] += translationY;
                }
            }
        }
    }
}