using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;

namespace RadarApp
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private double currentAngle = 0;

        private const double CenterX = 180;
        private const double CenterY = 180;
        private const double RadarRadius = 150;

        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(30);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            currentAngle = (currentAngle + 3) % 360;

            DrawRadar();
        }

        private void DrawRadar()
        {
            MyCanvas.Children.Clear();

            DrawCircle(RadarRadius, Brushes.Transparent, CreateGridBrush(50));
            DrawCircle(RadarRadius * 0.66, Brushes.Transparent, CreateGridBrush(50));
            DrawCircle(RadarRadius * 0.33, Brushes.Transparent, CreateGridBrush(80));
            DrawCircle(4, Brushes.LightGreen, Brushes.LightGreen);

            DrawRadarLine(CenterX, CenterY - RadarRadius, CenterX, CenterY + RadarRadius, CreateGridBrush(40));
            DrawRadarLine(CenterX - RadarRadius, CenterY, CenterX + RadarRadius, CenterY, CreateGridBrush(40));

            for (double angle = 0; angle < 360; angle += 30)
            {
                double rad = angle * Math.PI / 180;

                double x1 = CenterX + (RadarRadius - 8) * Math.Cos(rad);
                double y1 = CenterY + (RadarRadius - 8) * Math.Sin(rad);
                double x2 = CenterX + RadarRadius * Math.Cos(rad);
                double y2 = CenterY + RadarRadius * Math.Sin(rad);

                DrawRadarLine(x1, y1, x2, y2, CreateGridBrush(150));
            }

            int sectorWidth = 45;
            for (int i = 0; i < sectorWidth; i++)
            {
                double angle = currentAngle - i;
                double rad = angle * Math.PI / 180;

                double targetX = CenterX + RadarRadius * Math.Cos(rad);
                double targetY = CenterY + RadarRadius * Math.Sin(rad);

                byte alpha = (byte)(255 * (sectorWidth - i) / sectorWidth);
                SolidColorBrush sectorBrush = new SolidColorBrush(Color.FromArgb(alpha, 0, 255, 120));

                double thickness = (i == 0) ? 2.5 : 1.2;
                DrawRadarLine(CenterX, CenterY, targetX, targetY, sectorBrush, thickness);
            }
        }

        private void DrawCircle(double radius, Brush fill, Brush stroke)
        {
            Ellipse ellipse = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Fill = fill,
                Stroke = stroke,
                StrokeThickness = 1.5
            };

            Canvas.SetLeft(ellipse, CenterX - radius);
            Canvas.SetTop(ellipse, CenterY - radius);
            MyCanvas.Children.Add(ellipse);
        }

        private void DrawRadarLine(double x1, double y1, double x2, double y2, Brush stroke, double thickness = 1)
        {
            Line line = new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = stroke,
                StrokeThickness = thickness
            };
            MyCanvas.Children.Add(line);
        }

        private Brush CreateGridBrush(byte brightness)
        {
            return new SolidColorBrush(Color.FromRgb(0, brightness, (byte)(brightness / 2)));
        }
    }
}