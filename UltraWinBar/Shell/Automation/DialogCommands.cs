using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;

namespace UltraWinBar.Automation
{
    /// <summary>The windows a script opens and closes: the Jewish calendar, its settings and the settings of the program. UI thread only.</summary>
    internal static class DialogCommands
    {
        internal const string DateFormat = "yyyy-MM-dd";

        /// <summary>Opens the calendar (on the given civil day, "yyyy-MM-dd", when there is one) and returns the id of its window.</summary>
        internal static object OpenCalendar(string date)
        {
            DateTime? day = null;
            if (date != null)
            {
                if (!DateTime.TryParseExact(date, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                    throw new AutomationException($"\"date\" must be {DateFormat}");
                day = parsed;
            }
            FrameworkElement clock = null;
            foreach (Window window in System.Windows.Application.Current.Windows)
            {
                clock = AutomationWindows.FindElement(window, "Clock");
                if (clock != null) break;
            }
            CalendarWindow.ShowSingle(clock, toggle: false);
            CalendarWindow calendar = CalendarWindow.Current ?? throw new AutomationException("the calendar did not open");
            if (day != null) calendar.ShowDay(day.Value);
            return new { window = AutomationWindows.IdOf(calendar) };
        }

        /// <summary>Opens the settings of the calendar over the open calendar (not as a dialog: a dialog would hold the script up).</summary>
        internal static object OpenCalendarSettings()
        {
            CalendarWindow calendar = CalendarWindow.Current ?? throw new AutomationException("open the calendar first");
            var settings = new CalendarSettingsWindow { Owner = calendar };
            settings.Show();
            return new { window = AutomationWindows.IdOf(settings) };
        }

        /// <summary>Opens the settings of the program, on the tab the keys lead to (see AutomationWindows.SelectTabs).</summary>
        internal static object OpenSettings(IReadOnlyList<string> tabs)
        {
            Taskbar panel = null;
            foreach (Window window in System.Windows.Application.Current.Windows)
            {
                if (window is Taskbar found) { panel = found; break; }
            }
            PropertiesWindow settings = (panel ?? throw new AutomationException("there is no panel yet")).OpenProperties();
            AutomationWindows.SelectTabs(settings, tabs);
            return new { window = AutomationWindows.IdOf(settings) };
        }

        /// <summary>
        /// Puts a window in a rectangle of the screen (pixels): into it exactly, or with its own size and in the middle of it. The panels
        /// are the program's own and keep their places.
        /// </summary>
        internal static object Place(string id, int x, int y, int width, int height, bool center)
        {
            Window window = AutomationWindows.Find(id);
            if (window is ManagedShell.AppBar.AppBarWindow) throw new AutomationException("a panel is not moved this way");
            System.Windows.DpiScale dpi = System.Windows.Media.VisualTreeHelper.GetDpi(window);
            if (center)
            {
                window.Left = (x + (width - window.ActualWidth * dpi.DpiScaleX) / 2) / dpi.DpiScaleX;
                window.Top = (y + (height - window.ActualHeight * dpi.DpiScaleY) / 2) / dpi.DpiScaleY;
            }
            else
            {
                window.Left = x / dpi.DpiScaleX;
                window.Top = y / dpi.DpiScaleY;
                window.Width = width / dpi.DpiScaleX;
                window.Height = height / dpi.DpiScaleY;
            }
            window.UpdateLayout();
            return new { placed = true };
        }

        /// <summary>Closes a window that is not a panel (the panels are the program: they go with it).</summary>
        internal static object Close(string id)
        {
            Window window = AutomationWindows.Find(id);
            if (window is ManagedShell.AppBar.AppBarWindow) throw new AutomationException("a panel is not closed this way");
            window.Close();
            return new { closed = true };
        }
    }
}
