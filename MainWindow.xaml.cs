using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Lab2.Calculations;
using Lab2.Configure;
using Lab2.Transformations;

namespace Lab2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        private List<PointF> _inflectionPoints;
        private double _parameter;

        private DispatcherTimer _parameterTimer;
        private bool _isAnimating = false;
        private double _currentParameter;
        private double _minParameter;
        private double _maxParameter;
        private double _animationStep = 0.1;
        private bool _isGoingToMax = true;

        public MainWindow()
        {
            InitializeComponent();
            ConfigureChart.Configure(ProjectChart, ProjectChartArea);
            ConfigureModel.Paint(ProjectChart, 10);
            _parameter = 10;
            UpdateCalculations();
        }

        private void OnTransformationTypeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(TransformationTypeListBox.SelectedItem is ListBoxItem selectedItem)) return;
            var transformationType = selectedItem.Content.ToString();

            ChangePanel.Visibility = Visibility.Collapsed;
            EuclideanPanel.Visibility = Visibility.Collapsed;
            AnimationPanel.Visibility = Visibility.Collapsed;

            switch (transformationType)
            {
                case "Зміна параметру і розміру":
                    ChangePanel.Visibility = Visibility.Visible;
                    break;
                case "Евклідові":
                    EuclideanPanel.Visibility = Visibility.Visible;
                    break;
                case "Анімація":
                    AnimationPanel.Visibility = Visibility.Visible;
                    break;
            }
        }


        private void ChangeParameterButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(ParameterTextBox.Text, out double parameter))
            {
                MessageBox.Show("Неправильний формат для параметра Параметр. Введіть число.", "Помилка вводу",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ChangeParameter(parameter);
        }

        private void ChangeParameter(double parameter)
        {
            ConfigureModel.Paint(ProjectChart, parameter);
            _parameter = parameter;
            UpdateCalculations();

            var marker = ProjectChart.Series.FirstOrDefault(series => series.Name.Contains("PointMarker"));
            ProjectChart.Series.Remove(marker);
            var normalSeries = ProjectChart.Series.FirstOrDefault(series => series.Name.Contains("Normal"));
            ProjectChart.Series.Remove(normalSeries);
            var tangentSeries = ProjectChart.Series.FirstOrDefault(series => series.Name.Contains("Tangent"));
            ProjectChart.Series.Remove(tangentSeries);
        }

        private void ChangeDisplayButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(MinimumTextBox.Text, out double min))
                {
                    MessageBox.Show("Неправильний формат для Мінімум. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(MaximumTextBox.Text, out double max))
                {
                    MessageBox.Show("Неправильний формат для Максимум. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (min >= max)
                {
                    MessageBox.Show("Мінімум  повинен бути меншим за Максимум.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ProjectChartArea.AxisX.Minimum = min;
                ProjectChartArea.AxisX.Maximum = max;
                ProjectChartArea.AxisX.Interval = (max - min) / 10;

                ProjectChartArea.AxisY.Minimum = min;
                ProjectChartArea.AxisY.Maximum = max;
                ProjectChartArea.AxisY.Interval = (max - min) / 10;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ClearButton_OnClick(object sender, RoutedEventArgs e)
        {
            ProjectChart.Series.Clear();
            ConfigureChart.Configure(ProjectChart, ProjectChartArea);
            ConfigureModel.Paint(ProjectChart, 10);
            _parameter = 10;
            UpdateCalculations();
        }

        private void TranslationButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(TranslationXTextBox.Text, out double translationX))
                {
                    MessageBox.Show("Неправильний формат для параметра Зсув X. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(TranslationYTextBox.Text, out double translationY))
                {
                    MessageBox.Show("Неправильний формат для параметра Зсув Y. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Translation.DoTranslation(ProjectChart, translationX, translationY);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RotationButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(RotationXTextBox.Text, out double rotationX))
                {
                    MessageBox.Show("Неправильний формат для параметра Центр X. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(RotationYTextBox.Text, out double rotationY))
                {
                    MessageBox.Show("Неправильний формат для параметра Центр Y. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(RotationAngleTextBox.Text, out double rotationAngle))
                {
                    MessageBox.Show("Неправильний формат для параметра Кут. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Rotation.DoRotation(ProjectChart, rotationX, rotationY, rotationAngle);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void StartAnimButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(MinParameterTextBox.Text, out _minParameter) ||
                !double.TryParse(MaxParameterTextBox.Text, out _maxParameter))
            {
                MessageBox.Show("Неправильний формат для мінімуму або максимуму.", "Помилка вводу",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _currentParameter = _parameter;

            if (_currentParameter > _maxParameter)
            {
                _isGoingToMax = false;
            }
            else if (_currentParameter < _minParameter)
            {
                _isGoingToMax = true;
            }

            _parameterTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(50)
            };
            _parameterTimer.Tick += (s, args) =>
            {
                if (_isGoingToMax)
                {
                    _currentParameter += _animationStep;

                    if (_currentParameter >= _maxParameter)
                    {
                        _currentParameter = _maxParameter;
                        _isGoingToMax = false;
                    }
                }
                else
                {
                    _currentParameter -= _animationStep;

                    if (_currentParameter <= _minParameter)
                    {
                        _currentParameter = _minParameter;
                        _isGoingToMax = true;
                    }
                }

                ChangeParameter(_currentParameter);
            };

            _parameterTimer.Start();
            _isAnimating = true;
        }

        private void StopAnimButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (_parameterTimer == null || !_isAnimating) return;
            _parameterTimer.Stop();
            _isAnimating = false;
        }

        private void PointSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            var index = (int)e.NewValue;
            var marker = ProjectChart.Series.FirstOrDefault(series => series.Name.Contains("PointMarker"));
            ProjectChart.Series.Remove(marker);

            var lemniscate = ProjectChart.Series.First(series => series.Name.Contains("Lemniscate"));

            var point = lemniscate.Points[index];

            currentPointText.Text = $"Point {index}: X = {point.XValue:F2}, Y = {point.YValues[0]:F2}";

            var markerSeries = new Series
            {
                ChartType = SeriesChartType.Point,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 10,
                MarkerColor = Color.Red,
                Name = "PointMarker"
            };
            markerSeries.Points.Clear();
            markerSeries.Points.AddXY(point.XValue, point.YValues[0]);

            ProjectChart.Series.Add(markerSeries);

            var theta = index * (2 * Math.PI / 100);
            var curvatureRadius = LemniscateCalculations.CalculateCurvatureRadius(_parameter, theta);
            curvatureRadiusText.Text = $"Curvature Radius at θ = {theta:F2}: {curvatureRadius:F2}";

            if (ShowTangentCheckBox.IsChecked == true)
            {
                DrawTangent(_parameter, theta);
            }

            if (ShowNormalCheckBox.IsChecked == true)
            {
                DrawNormal(_parameter, theta);
            }
        }

        private void DrawTangent(double a, double theta)
        {
            var (dx, dy) = LemniscateCalculations.CalculateDerivatives(a, theta);

            var tangentSeries = ProjectChart.Series.FirstOrDefault(series => series.Name.Contains("Tangent"));
            ProjectChart.Series.Remove(tangentSeries);

            var marker = ProjectChart.Series.FirstOrDefault(series => series.Name.Contains("PointMarker"));

            if (marker == null) return;
            var x = marker.Points[0].XValue;
            var y = marker.Points[0].YValues[0];

            var magnitude = Math.Sqrt(dx * dx + dy * dy);
            if (magnitude == 0)
            {
                return;
            }

            dx /= magnitude;
            dy /= magnitude;

            var tangentLength = _parameter / 2;

            var x1 = x - dx * tangentLength;
            var y1 = y - dy * tangentLength;
            var x2 = x + dx * tangentLength;
            var y2 = y + dy * tangentLength;

            if (double.IsNaN(x1) || double.IsNaN(y1) || double.IsNaN(x2) || double.IsNaN(y2) ||
                double.IsInfinity(x1) || double.IsInfinity(y1) || double.IsInfinity(x2) || double.IsInfinity(y2))
            {
                return;
            }

            var tangent = new Series
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2,
                Color = Color.Red,
                Name = "Tangent"
            };

            tangent.Points.AddXY(x1, y1);
            tangent.Points.AddXY(x2, y2);

            ProjectChart.Series.Add(tangent);
        }

        private void DrawNormal(double a, double theta)
        {
            var (dx, dy) = LemniscateCalculations.CalculateDerivatives(a, theta);

            var normalSeries = ProjectChart.Series.FirstOrDefault(series => series.Name.Contains("Normal"));
            ProjectChart.Series.Remove(normalSeries);

            var marker = ProjectChart.Series.FirstOrDefault(series => series.Name.Contains("PointMarker"));

            if (marker == null) return;
            var x = marker.Points[0].XValue;
            var y = marker.Points[0].YValues[0];

            var magnitude = Math.Sqrt(dx * dx + dy * dy);
            if (magnitude == 0)
            {
                return;
            }

            dx /= magnitude;
            dy /= magnitude;

            var nx = -dy;
            var ny = dx;

            var normalLength = _parameter / 2;

            var x1 = x - nx * normalLength;
            var y1 = y - ny * normalLength;
            var x2 = x + nx * normalLength;
            var y2 = y + ny * normalLength;

            if (double.IsNaN(x1) || double.IsNaN(y1) || double.IsNaN(x2) || double.IsNaN(y2) ||
                double.IsInfinity(x1) || double.IsInfinity(y1) || double.IsInfinity(x2) || double.IsInfinity(y2))
            {
                return;
            }

            var normal = new Series
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2,
                Color = Color.Green,
                Name = "Normal"
            };

            normal.Points.AddXY(x1, y1);
            normal.Points.AddXY(x2, y2);

            ProjectChart.Series.Add(normal);
        }


        private void OnShowTangentChanged(object sender, RoutedEventArgs e)
        {
            if (ShowTangentCheckBox.IsChecked != false) return;
            var tangentSeries = ProjectChart.Series.Where(series => series.Name.Contains("Tangent")).ToArray();
            foreach (var series in tangentSeries)
            {
                ProjectChart.Series.Remove(series);
            }
        }

        private void OnShowNormalChanged(object sender, RoutedEventArgs e)
        {
            if (ShowNormalCheckBox.IsChecked != false) return;
            var tangentSeries = ProjectChart.Series.Where(series => series.Name.Contains("Normal")).ToArray();
            foreach (var series in tangentSeries)
            {
                ProjectChart.Series.Remove(series);
            }
        }

        private void UpdateCalculations()
        {
            parameterTextBox.Text = $"Current parameter: {_parameter:F1}";
            var arcLength = LemniscateCalculations.CalculateArcLength(_parameter);
            arcLengthText.Text = $"Arc Length: {arcLength:F2}";

            _inflectionPoints = LemniscateCalculations.CalculateInflectionPoints(_parameter);
            inflectionPointsText.Text = $"Inflection Points: {_inflectionPoints.Count}";
            DisplayInflectionPoints();

            var area = LemniscateCalculations.CalculateArea();
            areaText.Text = $"Area: {area:F2}";
        }

        private void DisplayInflectionPoints()
        {
            var inflectionSeries = ProjectChart.Series.FirstOrDefault(series => series.Name == "InflectionPoints");
            if (inflectionSeries != null)
            {
                ProjectChart.Series.Remove(inflectionSeries);
            }

            var inflectionSeriesNew = new Series
            {
                ChartType = SeriesChartType.Point,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 10,
                MarkerColor = Color.DeepPink,
                Name = "InflectionPoints"
            };

            foreach (var point in _inflectionPoints)
            {
                inflectionSeriesNew.Points.AddXY(point.X, point.Y);
            }

            ProjectChart.Series.Add(inflectionSeriesNew);
        }
    }
}