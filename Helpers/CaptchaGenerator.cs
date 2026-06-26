using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Podgotovka.Helpers
{
    internal static class CaptchaGenerator
    {
        private static readonly Random random = new Random();
        private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public static string GenerateCaptchaText(int length)
        {
            if (length <= 0)
                throw new ArgumentException("Длина должна быть больше нуля.");

            StringBuilder sb = new StringBuilder(length);
            for (int i = 0; i < length; i++)
                sb.Append(Characters[random.Next(Characters.Length)]);

            return sb.ToString();
        }

        public static string GenerateCaptcha(Canvas canvas, int length = 6)
        {
            string code = GenerateCaptchaText(length);
            DrawCaptcha(canvas, code);
            return code;
        }

        private static void DrawCaptcha(Canvas canvas, string code)
        {
            canvas.Children.Clear();
            double x = 10, y = 10;
            double fontSize = 30;

            foreach (char c in code)
            {
                var text = new TextBlock
                {
                    Text = c.ToString(),
                    FontSize = fontSize,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Black,
                    Margin = new Thickness(x, y, 0, 0)
                };
                canvas.Children.Add(text);

                var line = new Line
                {
                    X1 = x,
                    Y1 = y + fontSize * 0.2,
                    X2 = x + 20,
                    Y2 = y + fontSize * 0.8,
                    Stroke = Brushes.Red,
                    StrokeThickness = 2
                };
                canvas.Children.Add(line);

                x += 24;
            }
        }
    }
}