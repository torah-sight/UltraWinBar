using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace UltraWinBar.Utilities
{
    /// <summary>
    /// The days of a month grid: seven equal columns and weeks of one height, that of the fullest day. Only when the month
    /// does not fit (the window would be higher than the screen) are the weeks with less in them made lower, down to what
    /// they need; if that is not enough, all of them in proportion, never under the lowest. Space left over is shared out.
    /// </summary>
    public sealed class WeekRowsPanel : Panel
    {
        /// <summary>The days of a week run from the right edge to the left (a Hebrew month), whatever the window's direction.</summary>
        public static readonly DependencyProperty RightToLeftProperty = DependencyProperty.RegisterAttached(
            "RightToLeft", typeof(bool), typeof(WeekRowsPanel),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsArrange));

        public static bool GetRightToLeft(DependencyObject element) => (bool)element.GetValue(RightToLeftProperty);

        public static void SetRightToLeft(DependencyObject element, bool value) => element.SetValue(RightToLeftProperty, value);

        // The column of a day: a window that is right to left mirrors the columns by itself, so only a left to right one is reversed.
        internal static int Column(int index, bool rightToLeft, FlowDirection flow) =>
            rightToLeft && flow == FlowDirection.LeftToRight ? 6 - index % 7 : index % 7;

        private double[] rows = Array.Empty<double>();

        protected override Size MeasureOverride(Size available)
        {
            // The width the days will be arranged in (whole pixels, see ArrangeOverride), so their text wraps as it will be shown.
            double scaleX = VisualTreeHelper.GetDpi(this).DpiScaleX;
            double column = double.IsInfinity(available.Width) ? 150 : Math.Floor(available.Width * scaleX / 7 + Slack) / scaleX;
            rows = new double[(InternalChildren.Count + 6) / 7];
            for (int i = 0; i < InternalChildren.Count; i++)
            {
                UIElement child = InternalChildren[i];
                child.Measure(new Size(column, double.PositiveInfinity));
                rows[i / 7] = Math.Max(rows[i / 7], child.DesiredSize.Height);
            }
            double uniform = 0;
            foreach (double row in rows) uniform = Math.Max(uniform, row);
            double total = uniform * rows.Length;
            return new Size(double.IsInfinity(available.Width) ? column * 7 : available.Width,
                double.IsInfinity(available.Height) ? total : Math.Min(total, available.Height));
        }

        // Slack for the floating point error of a size that is a whole number of pixels (99.99999999 is 100).
        private const double Slack = 1e-6;

        /// <summary>
        /// The columns are all the same width and the weeks start and end on whole device pixels, so the gaps between the day cards
        /// are the same everywhere: a column of 186.43 pixels, each card cut to the pixel by itself, made them 9 or 10 pixels by
        /// turns, and a change of the width (the details beside the grid) moved the wider ones about. The pixels that are left
        /// over go to the two sides (the columns) and to the bottom (the weeks).
        /// </summary>
        protected override Size ArrangeOverride(Size final)
        {
            double[] heights = Fit(rows, final.Height);
            DpiScale dpi = VisualTreeHelper.GetDpi(this);
            double columnPixels = Math.Floor(final.Width * dpi.DpiScaleX / 7 + Slack);
            double column = columnPixels / dpi.DpiScaleX;
            double left = Math.Floor((final.Width * dpi.DpiScaleX - columnPixels * 7) / 2) / dpi.DpiScaleX;
            double top = 0;
            bool rightToLeft = GetRightToLeft(this);
            for (int i = 0; i < InternalChildren.Count; i++)
            {
                if (i > 0 && i % 7 == 0) top += Math.Floor(heights[i / 7 - 1] * dpi.DpiScaleY + Slack) / dpi.DpiScaleY;
                InternalChildren[i].Arrange(new Rect(left + column * Column(i, rightToLeft, FlowDirection), top, column, Math.Floor(heights[i / 7] * dpi.DpiScaleY + Slack) / dpi.DpiScaleY));
            }
            return final;
        }

        /// <summary>
        /// The heights of the weeks in the height there is: all as high as the fullest; extra shared out evenly; a shortfall
        /// taken first from the weeks with less in them (down to what they need), then from all in proportion.
        /// </summary>
        internal static double[] Fit(double[] wanted, double height)
        {
            int count = wanted.Length;
            if (count == 0) return Array.Empty<double>();
            double uniform = 0, lowest = double.MaxValue;
            foreach (double row in wanted) { uniform = Math.Max(uniform, row); lowest = Math.Min(lowest, row); }
            var result = new double[count];
            for (int i = 0; i < count; i++) result[i] = uniform;
            if (double.IsNaN(height) || double.IsInfinity(height)) return result;

            double total = uniform * count;
            if (total <= height)
            {
                for (int i = 0; i < count; i++) result[i] += (height - total) / count;
                return result;
            }
            double excess = total - height, slack = 0;
            for (int i = 0; i < count; i++) slack += uniform - wanted[i];
            if (slack > 0)
            {
                double take = Math.Min(excess, slack);
                for (int i = 0; i < count; i++) result[i] -= (uniform - wanted[i]) * take / slack;
                excess -= take;
            }
            if (excess > 0)
            {
                double now = 0;
                foreach (double row in result) now += row;
                double scale = (now - excess) / now;
                for (int i = 0; i < count; i++) result[i] = Math.Max(Math.Min(lowest, result[i]), result[i] * scale);
            }
            return result;
        }
    }
}
