using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using ManagedShell.AppBar;
using ManagedShell.Interop;

namespace UltraWinBar.Automation
{
    /// <summary>One window of the program, as a script sees it. Places are in pixels of the screen.</summary>
    internal sealed record WindowInfo(string Id, string Kind, string Title, string Edge, int Left, int Top, int Width, int Height, double Dpi, bool Visible);

    /// <summary>The windows of the program and the elements inside them that a script can name. UI thread only.</summary>
    internal static class AutomationWindows
    {
        /// <summary>The id of a window: its handle, in hexadecimal.</summary>
        internal static string IdOf(Window window) => "0x" + new WindowInteropHelper(window).Handle.ToInt64().ToString("X", CultureInfo.InvariantCulture);

        /// <summary>Every window that exists as a window of the system (one not yet made has no id to name it by).</summary>
        internal static IReadOnlyList<WindowInfo> List()
        {
            var windows = new List<WindowInfo>();
            foreach (Window window in System.Windows.Application.Current.Windows)
            {
                IntPtr handle = new WindowInteropHelper(window).Handle;
                if (handle == IntPtr.Zero || !NativeMethods.GetWindowRect(handle, out NativeMethods.Rect rect)) continue;
                windows.Add(new WindowInfo(
                    IdOf(window), window.GetType().Name, window.Title ?? "",
                    window is AppBarWindow bar ? bar.AppBarEdge.ToString() : null,
                    rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top,
                    VisualTreeHelper.GetDpi(window).PixelsPerInchX, window.IsVisible));
            }
            return windows;
        }

        /// <summary>The window with this id.</summary>
        internal static Window Find(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new AutomationException("the command has no \"window\"");
            foreach (Window window in System.Windows.Application.Current.Windows)
            {
                if (string.Equals(IdOf(window), id, StringComparison.OrdinalIgnoreCase)) return window;
            }
            throw new AutomationException("no window " + id);
        }

        /// <summary>The window, or the element of it named by its type or its Name; the first one in sight.</summary>
        internal static FrameworkElement Target(string id, string element)
        {
            Window window = Find(id);
            if (string.IsNullOrEmpty(element)) return window;
            return FindElement(window, element) ?? throw new AutomationException($"no element {element} in window {id}");
        }

        /// <summary>
        /// Opens tabs one inside another: each key is the resource name of a tab's header ("notification_area", then
        /// "zones_tab"); the tab is looked for under the tab control the previous one belongs to, where its content is.
        /// </summary>
        internal static void SelectTabs(Window window, IEnumerable<string> keys)
        {
            DependencyObject scope = window;
            foreach (string key in keys)
            {
                string header = window.TryFindResource(key) as string ?? throw new AutomationException("no text named " + key);
                TabItem tab = FindTab(scope, header) ?? throw new AutomationException($"no tab \"{header}\" ({key})");
                tab.IsSelected = true;
                window.UpdateLayout();
                scope = ItemsControl.ItemsControlFromItemContainer(tab) ?? scope;
            }
        }

        private static TabItem FindTab(DependencyObject root, string header)
        {
            var queue = new Queue<DependencyObject>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                DependencyObject node = queue.Dequeue();
                if (node is TabItem tab && tab.Header as string == header) return tab;
                for (int i = 0, count = VisualTreeHelper.GetChildrenCount(node); i < count; i++) queue.Enqueue(VisualTreeHelper.GetChild(node, i));
            }
            return null;
        }

        /// <summary>The first element under the root, in breadth-first order, whose type or Name is this and that has a size.</summary>
        internal static FrameworkElement FindElement(DependencyObject root, string name)
        {
            var queue = new Queue<DependencyObject>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                DependencyObject node = queue.Dequeue();
                if (node is FrameworkElement element && node != root && (element.GetType().Name == name || element.Name == name) &&
                    element.IsVisible && element.ActualWidth > 0 && element.ActualHeight > 0)
                {
                    return element;
                }
                for (int i = 0, count = VisualTreeHelper.GetChildrenCount(node); i < count; i++) queue.Enqueue(VisualTreeHelper.GetChild(node, i));
            }
            return null;
        }
    }
}
