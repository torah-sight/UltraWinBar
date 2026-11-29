using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UltraWinBar.Automation
{
    /// <summary>
    /// A picture of a window or of an element, taken by WPF itself from the visual tree: it does not need the screen, so it works
    /// on a desktop nobody looks at. What the system draws behind a window (the blur of the glass) is not in it.
    /// </summary>
    internal static class ElementSnapshot
    {
        private static readonly Regex NamePattern = new(@"\A[A-Za-z0-9][A-Za-z0-9_.-]{0,63}\z", RegexOptions.CultureInvariant);

        /// <summary>True for a plain file name: no folder, no dots that climb out of it.</summary>
        internal static bool IsPlainName(string name) => name != null && NamePattern.IsMatch(name) && !name.Contains("..");

        /// <summary>The file for a picture named so, always inside the captures folder.</summary>
        internal static string PathFor(string name)
        {
            if (!IsPlainName(name)) throw new AutomationException("\"name\" must be a plain file name of letters, digits, . - and _");
            return Path.Combine(AutomationMode.CapturesDirectory, name + ".png");
        }

        /// <summary>The most a picture is magnified: the drawing is vector, so a larger scale is as sharp as the first.</summary>
        internal const double MaxScale = 4;

        /// <summary>A scale a script asked for, kept between 1 and the most.</summary>
        internal static double ClampScale(double scale) => double.IsNaN(scale) ? 1 : Math.Min(MaxScale, Math.Max(1, scale));

        /// <summary>
        /// Draws the element, at its own size (times the scale) and the DPI of its window, into a PNG with transparency. An element
        /// is cut out of the picture of its whole window: drawn alone, an element of a window that runs right to left came out
        /// mirrored, because the mirroring is done higher up.
        /// </summary>
        internal static object Save(FrameworkElement element, string path, double scale = 1)
        {
            scale = ClampScale(scale);
            element.UpdateLayout();
            if (!(element.ActualWidth > 0 && element.ActualHeight > 0)) throw new AutomationException("the element has no size yet");
            FrameworkElement root = Window.GetWindow(element) ?? element;
            DpiScale dpi = VisualTreeHelper.GetDpi(root);
            BitmapSource picture = Render(root, dpi, scale);
            if (!ReferenceEquals(root, element))
            {
                Rect box = element.TransformToAncestor(root).TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight));
                double fx = dpi.DpiScaleX * scale, fy = dpi.DpiScaleY * scale;
                int left = Math.Max(0, (int)Math.Floor(box.Left * fx)), top = Math.Max(0, (int)Math.Floor(box.Top * fy));
                int right = Math.Min(picture.PixelWidth, (int)Math.Ceiling(box.Right * fx)), bottom = Math.Min(picture.PixelHeight, (int)Math.Ceiling(box.Bottom * fy));
                if (right <= left || bottom <= top) throw new AutomationException("the element is outside its window");
                picture = new CroppedBitmap(picture, new Int32Rect(left, top, right - left, bottom - top));
            }
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(picture));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (FileStream stream = File.Create(path)) encoder.Save(stream);
            return new { path, width = picture.PixelWidth, height = picture.PixelHeight };
        }

        private static RenderTargetBitmap Render(FrameworkElement root, DpiScale dpi, double scale)
        {
            double width = root.ActualWidth, height = root.ActualHeight;
            int pixelWidth = (int)Math.Ceiling(width * dpi.DpiScaleX * scale), pixelHeight = (int)Math.Ceiling(height * dpi.DpiScaleY * scale);
            var bitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, dpi.PixelsPerInchX * scale, dpi.PixelsPerInchY * scale, PixelFormats.Pbgra32);
            var drawing = new DrawingVisual();
            using (DrawingContext context = drawing.RenderOpen())
            {
                // The brush takes the place of the root (0, 0, width, height), not the box of what it draws.
                var brush = new VisualBrush(root) { ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new Rect(0, 0, width, height), Stretch = Stretch.Fill };
                context.DrawRectangle(brush, null, new Rect(0, 0, width, height));
            }
            bitmap.Render(drawing);
            return bitmap;
        }
    }
}
