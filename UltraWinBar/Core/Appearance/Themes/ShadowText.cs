using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;

namespace UltraWinBar.Utilities
{
    /// <summary>
    /// Holds a TextBlock and draws under it a halo around its letters, in the brush of the attached Shadow property (the style of the
    /// panel's text takes it from the theme: the color opposite to the text's), so that the text does not dissolve into the glass over a
    /// desktop of its own color. The halo is the outline of the letters drawn with one thin pen, sharp (no blur): plain drawing,
    /// no bitmap effect (a layered window renders those on the processor). Plain text only.
    /// </summary>
    public sealed class ShadowText : Grid
    {
        public static readonly DependencyProperty ShadowProperty = DependencyProperty.RegisterAttached(
            "Shadow", typeof(Brush), typeof(ShadowText), new FrameworkPropertyMetadata(null));

        public static Brush GetShadow(DependencyObject element) => (Brush)element.GetValue(ShadowProperty);

        public static void SetShadow(DependencyObject element, Brush value) => element.SetValue(ShadowProperty, value);

        // The children are in by now (the markup adds them before it ends the initialization), and the halo goes under them.
        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            foreach (UIElement child in Children)
            {
                if (child is not TextBlock real) continue;
                Children.Insert(0, new Halo(real));
                break;
            }
        }

        // Fills the cell of the text and draws the outline of the TextBlock's letters in the cell's own left-to-right space.
        private sealed class Halo : FrameworkElement
        {
            // What the picture depends on: when one of them changes, the halo is drawn again.
            private static readonly DependencyProperty[] Watched =
            {
                TextBlock.TextProperty, TextBlock.FontFamilyProperty, TextBlock.FontSizeProperty, TextBlock.FontStyleProperty,
                TextBlock.FontWeightProperty, TextBlock.FontStretchProperty, TextBlock.TextAlignmentProperty, TextBlock.TextTrimmingProperty,
                FrameworkElement.ActualWidthProperty, FrameworkElement.ActualHeightProperty, UIElement.VisibilityProperty,
                FrameworkElement.FlowDirectionProperty, FrameworkElement.MarginProperty, FrameworkElement.HorizontalAlignmentProperty,
                FrameworkElement.VerticalAlignmentProperty, ShadowProperty,
            };

            private static readonly DependencyProperty SignatureProperty = DependencyProperty.Register(
                "Signature", typeof(object), typeof(Halo), new PropertyMetadata(null, (d, _) => ((UIElement)d).InvalidateVisual()));

            private readonly TextBlock real;

            public Halo(TextBlock real)
            {
                this.real = real;
                IsHitTestVisible = false;
                FlowDirection = FlowDirection.LeftToRight;
                var signature = new MultiBinding { Converter = Snapshot.Instance, Mode = BindingMode.OneWay };
                foreach (var property in Watched)
                    signature.Bindings.Add(new Binding { Source = real, Path = new PropertyPath(property), Mode = BindingMode.OneWay });
                SetBinding(SignatureProperty, signature);
            }

            // Hebrew, Arabic and the others of that side (the blocks from Hebrew to Thaana and the presentation forms).
            private static bool IsRightToLeftLetter(char c) => c is >= '֐' and <= 'ࣿ' or >= 'יִ' and <= 'ﻼ';

            // The width of a tabular digit of the text's font, as the TextBlock itself measures it (kept per font and size).
            private static readonly Dictionary<(FontFamily, FontStyle, FontWeight, FontStretch, double), double> TabularDigits = new();

            private double TabularDigitWidth()
            {
                var key = (real.FontFamily, real.FontStyle, real.FontWeight, real.FontStretch, real.FontSize);
                if (TabularDigits.TryGetValue(key, out double known)) return known;
                var probe = new TextBlock
                {
                    Text = "0", FontFamily = real.FontFamily, FontStyle = real.FontStyle, FontWeight = real.FontWeight,
                    FontStretch = real.FontStretch, FontSize = real.FontSize,
                };
                Typography.SetNumeralAlignment(probe, FontNumeralAlignment.Tabular);
                probe.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                return TabularDigits[key] = probe.DesiredSize.Width;
            }

            protected override void OnRender(DrawingContext drawingContext)
            {
                string text = real.Text;
                if (GetShadow(real) is not Brush shadow || string.IsNullOrEmpty(text) || real.Visibility != Visibility.Visible ||
                    real.ActualWidth <= 0 || real.ActualHeight <= 0 || VisualTreeHelper.GetParent(this) is not Visual host || !real.IsDescendantOf(host))
                    return;
                var box = real.TransformToVisual(this).TransformBounds(new Rect(
                    real.Padding.Left, real.Padding.Top,
                    Math.Max(1, real.ActualWidth - real.Padding.Left - real.Padding.Right), Math.Max(1, real.ActualHeight - real.Padding.Top - real.Padding.Bottom)));
                var typeface = new Typeface(real.FontFamily, real.FontStyle, real.FontWeight, real.FontStretch);
                var culture = real.Language.GetSpecificCulture();
                double dpi = VisualTreeHelper.GetDpi(real).PixelsPerDip;
                FormattedText Line(string line) => new(line, culture, real.FlowDirection, typeface, real.FontSize, Brushes.Black, dpi);
                var outline = new GeometryGroup();
                if (real.TextWrapping == TextWrapping.NoWrap)
                {
                    // Without wrapping the lines are the ones the text itself breaks (the time with its zone's name under it), each
                    // laid out on its own: the width of a line here may differ a little from the TextBlock's (its digits are tabular),
                    // and a line that did not fit the box would wrap and lose its end.
                    bool rtl = real.FlowDirection == FlowDirection.RightToLeft;
                    // The digits of the clock are tabular (all of one width); FormattedText has no such feature, so the digits are
                    // set one by one, each in a cell of the width of a tabular digit. Only in a line with no letters of a right-to-left
                    // script (a line that has them gets its order of runs from the engine, with the digits as they are).
                    bool tabular = Typography.GetNumeralAlignment(real) == FontNumeralAlignment.Tabular;
                    double cell = tabular ? TabularDigitWidth() : 0;
                    FormattedText Visual(string run) => new(run, culture, FlowDirection.LeftToRight, typeface, real.FontSize, Brushes.Black, dpi);
                    double y = box.Top;
                    foreach (string raw in text.Split('\n'))
                    {
                        string line = raw.TrimEnd('\r');
                        var lineOutline = new GeometryGroup();
                        double width = 0, height = Line(line.Length > 0 ? line : " ").Height;
                        if (tabular && cell > 0 && line.Any(char.IsDigit) && !line.Any(IsRightToLeftLetter))
                        {
                            int i = 0;
                            while (i < line.Length)
                            {
                                if (char.IsDigit(line[i]))
                                {
                                    var digit = Visual(line[i].ToString());
                                    lineOutline.Children.Add(digit.BuildGeometry(new Point(width + (cell - digit.WidthIncludingTrailingWhitespace) / 2, 0)));
                                    width += cell;
                                    i++;
                                    continue;
                                }
                                int start = i;
                                while (i < line.Length && !char.IsDigit(line[i])) i++;
                                var run = Visual(line.Substring(start, i - start));
                                lineOutline.Children.Add(run.BuildGeometry(new Point(width, 0)));
                                width += run.WidthIncludingTrailingWhitespace;
                            }
                        }
                        else
                        {
                            var formatted = Line(line);
                            bool trimmed = formatted.Width > box.Width && real.TextTrimming != TextTrimming.None;
                            if (trimmed)
                            {
                                formatted.MaxTextWidth = box.Width;
                                formatted.MaxLineCount = 1;
                                formatted.Trimming = real.TextTrimming;
                            }
                            width = trimmed ? box.Width : Math.Min(formatted.Width, box.Width);
                            // A right-to-left line with no width of its own is laid out leftwards from its origin, so the origin is its
                            // right end; one laid out in a width (a trimmed one) fills that width from its left edge.
                            lineOutline.Children.Add(formatted.BuildGeometry(new Point(rtl && !trimmed ? width : 0, 0)));
                        }
                        // In a right-to-left element Left is the start of the text, which is the right edge.
                        double x = real.TextAlignment switch
                        {
                            TextAlignment.Center => box.Left + (box.Width - width) / 2,
                            TextAlignment.Right => rtl ? box.Left : box.Right - width,
                            _ => rtl ? box.Right - width : box.Left,
                        };
                        lineOutline.Transform = new TranslateTransform(x, y);
                        outline.Children.Add(lineOutline);
                        y += height;
                    }
                }
                else
                {
                    var formatted = Line(text);
                    formatted.MaxTextWidth = box.Width;
                    formatted.Trimming = real.TextTrimming;
                    formatted.TextAlignment = real.TextAlignment;
                    outline.Children.Add(formatted.BuildGeometry(box.TopLeft));
                }
                drawingContext.DrawGeometry(null, new Pen(shadow, 1.5) { LineJoin = PenLineJoin.Round }, outline);
            }
        }

        // The array of the values itself is the signature: a new one every time, so every change of a source is a change of the value.
        private sealed class Snapshot : IMultiValueConverter
        {
            public static readonly Snapshot Instance = new();

            public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) => values.Clone();

            public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotSupportedException();
        }
    }
}
