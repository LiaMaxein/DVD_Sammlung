using System.Windows;
using System.Windows.Controls;

namespace DVD_Sammlung
{
    public class WatermarkTextHelper
    {
        public static readonly DependencyProperty WatermarkProperty =
            DependencyProperty.RegisterAttached(
                "Watermark",
                typeof(string),
                typeof(WatermarkTextHelper),
                new PropertyMetadata(string.Empty, OnWatermarkChanged));

        public static string GetWatermark(DependencyObject obj)
        {
            return (string)obj.GetValue(WatermarkProperty);
        }

        public static void SetWatermark(DependencyObject obj, string value)
        {
            obj.SetValue(WatermarkProperty, value);
        }

        private static void OnWatermarkChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                textBox.TextChanged -= TextBox_TextChanged;
                textBox.GotFocus -= TextBox_GotFocus;
                textBox.LostFocus -= TextBox_LostFocus;

                if (!string.IsNullOrEmpty(e.NewValue as string))
                {
                    textBox.TextChanged += TextBox_TextChanged;
                    textBox.GotFocus += TextBox_GotFocus;
                    textBox.LostFocus += TextBox_LostFocus;
                    UpdateWatermark(textBox);
                }
            }
        }

        private static void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateWatermark((TextBox)sender);
        }

        private static void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            UpdateWatermark((TextBox)sender);
        }

        private static void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            UpdateWatermark((TextBox)sender);
        }

        private static void UpdateWatermark(TextBox textBox)
        {
            var watermark = GetWatermark(textBox);
            if (string.IsNullOrEmpty(textBox.Text) && !textBox.IsFocused)
            {
                textBox.SetValue(TextBox.TextProperty, watermark);
                textBox.Foreground = System.Windows.SystemColors.GrayTextBrush;
            }
            else if (textBox.Text == watermark && textBox.IsFocused)
            {
                textBox.Clear();
                textBox.Foreground = System.Windows.SystemColors.ControlTextBrush;
            }
            else if (textBox.Text != watermark)
            {
                textBox.Foreground = System.Windows.SystemColors.ControlTextBrush;
            }
        }
    }
}