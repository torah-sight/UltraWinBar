using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using UltraWinBar.Utilities;

namespace UltraWinBar
{
    /// <summary>
    /// The Jewish calendar, opened by a click on the Hebrew date of the clock: a month of days with their Hebrew dates and
    /// what is special about them, and for the chosen day its festivals, weekly portion, yahrzeits, molad and the times of
    /// the day at the place chosen in the settings.
    /// </summary>
    public partial class CalendarWindow : Window
    {
        private static CalendarWindow shown;

        // For the automation mode: the calendar that is open, and a way to bring it to a given day.
        internal static CalendarWindow Current => shown;

        internal void ShowDay(DateTime day) => ShowMonth(day, day);

        // The first day of the month in the grid: a civil month, or a Hebrew one (CalendarGrid).
        private DateTime month = CalendarGrid.MonthStart(DateTime.Today, Settings.Instance.CalendarHebrewGrid);

        private static bool HebrewGrid => Settings.Instance.CalendarHebrewGrid;

        // The moment the window was built for: the computer's day, the Hebrew day of the place and the evening (the civil day after
        // whose sunset it was). When any of them turns, the window is made again, as if it had just been opened.
        private DateTime? eveningShown;
        private DateTime dayShown = DateTime.Today;
        private DateTime hebrewDayShown;

        // Each minute, and when the window comes forward: a turn of the day or of the evening (sunset) makes the grid and the details
        // again, and a window that stood on today goes on to the new today; a day the user chose elsewhere stays. Otherwise only the
        // line of the present moment moves among the times.
        private void RefreshToNow()
        {
            HebrewDayNow now = HebrewDayClock.Now(DateTime.UtcNow, ClockZones.CalendarPlace());
            if (DateTime.Today == dayShown && now.Civil == eveningShown && now.Day == hebrewDayShown)
            {
                FillTimes();
                return;
            }
            if (chosen.Date == dayShown)
            {
                chosen = DateTime.Today;
                month = CalendarGrid.MonthStart(chosen, HebrewGrid);
            }
            Rebuild();
        }

        private DateTime chosen = DateTime.Today;
        private bool rebuilding;

        /// <summary>
        /// Opens the calendar, or brings the open one forward: there is only one. It stands in the corner of the clock
        /// it was opened from, on the side of the panel that faces the desktop.
        /// </summary>
        // True when a visible window of another program lies over the calendar (higher in the z-order and overlapping).
        internal static bool IsCovered(IntPtr handle)
        {
            if (!ManagedShell.Interop.NativeMethods.GetWindowRect(handle, out var mine)) return false;
            uint own = (uint)Environment.ProcessId;
            for (IntPtr above = ManagedShell.Interop.NativeMethods.GetWindow(handle, ManagedShell.Interop.NativeMethods.GetWindow_Cmd.GW_HWNDPREV);
                 above != IntPtr.Zero;
                 above = ManagedShell.Interop.NativeMethods.GetWindow(above, ManagedShell.Interop.NativeMethods.GetWindow_Cmd.GW_HWNDPREV))
            {
                if (!ManagedShell.Interop.NativeMethods.IsWindowVisible(above) || ManagedShell.Interop.NativeMethods.IsIconic(above)) continue;
                ManagedShell.Interop.NativeMethods.GetWindowThreadProcessId(above, out uint process);
                if (process == own) continue;
                if (ManagedShell.Interop.NativeMethods.DwmGetWindowAttribute(above, ManagedShell.Interop.NativeMethods.DWMWINDOWATTRIBUTE.DWMWA_CLOAKED, out uint cloaked, sizeof(uint)) == 0 && cloaked != 0) continue;
                if (!ManagedShell.Interop.NativeMethods.GetWindowRect(above, out var other)) continue;
                if (other.Left < mine.Right && other.Right > mine.Left && other.Top < mine.Bottom && other.Bottom > mine.Top) return true;
            }
            return false;
        }

        // A calendar made ahead, so a click only has to bring it onto the screen: on a hover over the clock (once when the program is
        // idle after its start, and again as soon as one is closed) a window is made, laid out and shown far off the screen, where
        // nobody sees it, with its first render done; the click moves it to its place. A window made on the click took about
        // 200 ms in the log, one made ahead but not yet shown about 600 ms: neither is instant.
        private static CalendarWindow prepared;
        private static bool preparing;
        private static WeakReference<FrameworkElement> lastClock;
        private const double OffScreen = -10000;

        // Made ahead and waiting off the screen: only the months next to the one in sight are made, until it is brought onto it.
        private bool warm;

        private readonly DateTime madeOn = DateTime.Today;

        /// <summary>
        /// Makes the calendar ahead, in steps each of which is queued at the lowest priority: a click or a key that comes between
        /// them is served at once, not after the whole of the work; a click that comes before the end takes what is made so far.
        /// The clock is where the click will come from (the size of the calendar is the work area of its screen).
        /// </summary>
        public static void Prepare(FrameworkElement clock = null)
        {
            if (clock != null) lastClock = new WeakReference<FrameworkElement>(clock);
            else lastClock?.TryGetTarget(out clock);
            if (shown != null || preparing || (prepared != null && prepared.madeOn == DateTime.Today)) return;
            prepared?.Close();
            prepared = null;
            preparing = true;
            CalendarWindow window = null;
            var steps = new Action[]
            {
                () => prepared = window = new CalendarWindow { warm = true, ShowActivated = false },
                // The months before and after it too, so neither the click nor the first arrow has to make them.
                () => window.MakeAround(),
                () => window.MakeAround(),
                // Its size as on the click (the work area: its width is not set before, and Measure refuses a NaN), its place far
                // off the screen, its cells laid out.
                () =>
                {
                    window.FillWorkArea(clock);
                    window.Left = window.Top = OffScreen;
                    window.Measure(new Size(window.Width, window.Height));
                    window.Arrange(new Rect(0, 0, window.Width, window.Height));
                },
                // Shown there (its handle, the theme's title bar and blur, its first render), without taking the focus.
                () => window.Show(),
            };
            int next = 0;
            void Run()
            {
                // A click took the window, or it was closed, between the steps: the rest is not needed.
                if (next > 0 && !ReferenceEquals(prepared, window))
                {
                    preparing = false;
                    return;
                }
                // The click came before the first step: the window is opened from scratch, and the one made ahead would be a second.
                if (next == 0 && shown != null)
                {
                    preparing = false;
                    return;
                }
                // A step takes 100 to 600 ms of the UI thread: the running lights round the date would stand still. It waits for the pointer to leave.
                if (Controls.MarqueeFrame.AnyRunning)
                {
                    var wait = new System.Windows.Threading.DispatcherTimer(System.Windows.Threading.DispatcherPriority.Background, Application.Current.Dispatcher) { Interval = TimeSpan.FromMilliseconds(300) };
                    wait.Tick += (_, _) => { wait.Stop(); Run(); };
                    wait.Start();
                    return;
                }
                try
                {
                    steps[next++]();
                }
                catch (Exception error)
                {
                    ManagedShell.Common.Logging.ShellLogger.Debug($"CalendarWindow: not prepared: {error.Message}");
                    if (ReferenceEquals(prepared, window)) prepared = null;
                    window?.Close();
                    preparing = false;
                    return;
                }
                if (next < steps.Length) Application.Current.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(Run));
                else preparing = false;
            }
            Run();
        }

        public static void ShowSingle(FrameworkElement clock = null, bool toggle = true)
        {
            if (shown != null)
            {
                IntPtr handle = new WindowInteropHelper(shown).Handle;
                bool here = VirtualDesktopContext.Instance?.IsWindowOnCurrentDesktop(handle) ?? true;
                // A second click on the date closes the calendar that is open and in sight on this desktop; one under
                // other windows is brought up over them instead.
                if (clock != null && toggle && here && shown.IsVisible && shown.WindowState != WindowState.Minimized && !IsCovered(handle))
                {
                    shown.Close();
                    return;
                }

                // One open on another desktop comes to this one: the user is never taken to it. When it cannot be moved,
                // it is closed and opened anew here.
                if (!here && VirtualDesktopContext.Instance?.BringWindowToCurrentDesktop(handle) != true)
                {
                    shown.Close();
                }
            }

            bool created = shown == null;
            var timer = System.Diagnostics.Stopwatch.StartNew();
            bool madeAhead = false;
            if (created)
            {
                if (prepared != null)
                {
                    // One of another day, or on a desktop the user has left and cannot be brought from, is not used.
                    IntPtr made = new WindowInteropHelper(prepared).Handle;
                    var desktops = VirtualDesktopContext.Instance;
                    bool elsewhere = made != IntPtr.Zero && desktops != null && !desktops.IsWindowOnCurrentDesktop(made) && desktops.BringWindowToCurrentDesktop(made) != true;
                    if (prepared.madeOn != DateTime.Today || elsewhere)
                    {
                        prepared.Close();
                        prepared = null;
                    }
                }
                madeAhead = prepared != null;
                shown = prepared ?? new CalendarWindow();
                prepared = null;
                shown.Closed += (_, _) =>
                {
                    shown = null;
                    // The next one is made ahead at once, not only when the pointer comes to the clock again.
                    if (Settings.Instance.ShowHebrewDate) Application.Current?.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => Prepare()));
                };
            }
            shown.RefreshToNow();
            shown.FillWorkArea(clock);
            if (created && shown.warm)
            {
                // It is on the screen now (the move is all that the click costs): the whole year around is made when idle.
                shown.warm = false;
                shown.ShowActivated = true;
                shown.Dispatcher.BeginInvoke(new Action(shown.MakeAround), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            }
            if (created && !shown.IsVisible) shown.Show();
            if (shown.WindowState == WindowState.Minimized) shown.WindowState = WindowState.Normal;
            // Up over the other windows even when Windows refuses the activation (a click on the panel).
            shown.Topmost = true;
            shown.Topmost = false;
            shown.Activate();
            if (created) ManagedShell.Common.Logging.ShellLogger.Info($"CalendarWindow: opened in {timer.ElapsedMilliseconds} ms ({(madeAhead ? "made ahead" : "made on the click")})");
        }

        // The calendar fills the work area of the clock's screen (the screen less the panels); it is neither resized
        // nor maximized.
        private void FillWorkArea(FrameworkElement clock)
        {
            Rect area = SystemParameters.WorkArea; // no clock: the main screen's
            if (clock != null && PresentationSource.FromVisual(clock) != null) area = WorkAreaOf(clock);
            MinWidth = MinHeight = 0;
            Left = area.Left;
            Top = area.Top;
            Width = area.Width;
            Height = area.Height;
        }

        private static Rect WorkAreaOf(FrameworkElement clock)
        {
            DpiScale dpi = VisualTreeHelper.GetDpi(clock);
            Point topLeft = clock.PointToScreen(new Point(0, 0));
            System.Drawing.Rectangle workPixels = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((int)topLeft.X, (int)topLeft.Y)).WorkingArea;
            return new Rect(workPixels.Left / dpi.DpiScaleX, workPixels.Top / dpi.DpiScaleY, workPixels.Width / dpi.DpiScaleX, workPixels.Height / dpi.DpiScaleY);
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        // A window kept out of the task list has no button to come back from: it has one while it is minimized.
        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            ShowInTaskbar = true;
            WindowState = WindowState.Minimized;
        }

        public CalendarWindow()
        {
            InitializeComponent();
            ModernTheme.Track(this);
            WeakSubscriptions.SubscribeSettings(Settings_PropertyChanged);
            Closed += (_, _) => WeakSubscriptions.UnsubscribeSettings(Settings_PropertyChanged);
            StartMinuteTimer();
            Rebuild();
        }

        internal static string[] WeekdayHeaders(string shabbat) => new[] { "1", "2", "3", "4", "5", "6", shabbat };

        private static string Text(string key) => Application.Current.TryFindResource(key) as string ?? key;

        private static string AppLanguage => Settings.Instance.Language;

        private void Settings_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Settings.HebrewPlace) || e.PropertyName == nameof(Settings.HiddenYahrzeits) || e.PropertyName == nameof(Settings.Language) ||
                e.PropertyName == nameof(Settings.CalendarZone) || e.PropertyName == nameof(Settings.SecondTimeZone) || e.PropertyName == nameof(Settings.ThirdTimeZone) ||
                e.PropertyName == nameof(Settings.SecondPlace) || e.PropertyName == nameof(Settings.ThirdPlace))
                Rebuild();
        }

        // The grid of the month shown, and the months of a year before and after it made ahead in hidden lists of their
        // own, so the arrows only bring a list into sight: making a month's cells (their templates and layout) is what
        // takes the time. As the months go by, the lists that fall out of the year are filled with the ones that come in.
        private const int MonthsAround = 12;
        private ListBox current;
        private readonly Dictionary<DateTime, (ListBox List, string Stamp)> made = new();
        private readonly Stack<ListBox> spare = new();
        private int settingsVersion;

        // What a made month depends on besides its start: the kind of grid, the day, the evening and the settings shown.
        private string Stamp(HebrewDayNow now) => string.Join("|", HebrewGrid, DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
            now.Civil?.ToString("yyyyMMdd", CultureInfo.InvariantCulture), settingsVersion);

        // A hidden list like the one of the window, in the same place.
        private ListBox NewMonthList()
        {
            var list = new ListBox
            {
                SelectionMode = MonthList.SelectionMode,
                Style = MonthList.Style,
                ItemsPanel = MonthList.ItemsPanel,
                ItemContainerStyle = MonthList.ItemContainerStyle,
                ItemTemplate = MonthList.ItemTemplate,
                Visibility = Visibility.Hidden,
                IsHitTestVisible = false,
                Focusable = false,
            };
            ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
            ScrollViewer.SetVerticalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
            list.SelectionChanged += MonthList_SelectionChanged;
            list.PreviewKeyDown += MonthList_PreviewKeyDown;
            ((Panel)MonthList.Parent).Children.Add(list);
            return list;
        }

        // The cells of a month into a list. From sunset to midnight the Hebrew day has turned already: the civil day that
        // is still on and the one whose Hebrew date has begun share a shade (two half cells that make a parallelogram).
        // Five weeks, six only for a month that reaches into a sixth.
        private void Fill(ListBox list, DateTime start, HebrewDayNow now)
        {
            HebrewPlace place = ClockZones.CalendarPlace();
            bool israel = DayDetailsBuilder.IsLandOfIsrael(place);
            bool hebrew = HebrewGrid;
            bool was = rebuilding;
            rebuilding = true;
            try
            {
                WeekRowsPanel.SetRightToLeft(list, hebrew);
                list.ItemsSource = CalendarGrid.Days(start, hebrew)
                    .Select(day => DayDetailsBuilder.Cell(day, start, DateTime.Today, israel, AppLanguage, Settings.Instance.HiddenYahrzeits, Text, place))
                    .Select(cell => cell with
                    {
                        OutsideMonth = !CalendarGrid.InMonth(cell.Date, start, hebrew),
                        EveningEnds = now.Civil == cell.Date,
                        EveningBegins = now.AfterSunset && now.Day == cell.Date,
                    }).ToList();
            }
            finally
            {
                rebuilding = was;
            }
        }

        // The month into the list it had, or a free one; it is then made for the stamp.
        private ListBox Make(DateTime start, HebrewDayNow now, string stamp)
        {
            ListBox list = made.TryGetValue(start, out var had) ? had.List : spare.Count > 0 ? spare.Pop() : NewMonthList();
            Fill(list, start, now);
            made[start] = (list, stamp);
            return list;
        }

        // A list no month needs: emptied, kept for the next.
        private void Free(ListBox list)
        {
            list.ItemsSource = null;
            spare.Push(list);
        }

        // The month with its cells and the details of the chosen day, from the settings as they are now; the months
        // around it are made again when the program is idle.
        private void Rebuild()
        {
            if (current == null)
            {
                current = MonthList;
                // Shown, the calendar makes the whole year around; before that only the months next to it.
                IsVisibleChanged += (_, _) =>
                {
                    if (IsVisible) Dispatcher.BeginInvoke(new Action(MakeAround), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                };
            }
            settingsVersion++;
            WeekdayHeader.Children.Clear();
            // A Hebrew month runs from the right edge to the left, as the grid under it does; a civil one follows the window.
            if (HebrewGrid) WeekdayHeader.FlowDirection = FlowDirection.RightToLeft;
            else WeekdayHeader.ClearValue(FlowDirectionProperty);
            // The days of the week as the Jewish count has them: 1 (Sunday) to 6 (Friday), then Shabbat; no names of a language.
            foreach (string name in WeekdayHeaders(Text("calendar_shabbat")))
                WeekdayHeader.Children.Add(new TextBlock { Text = name, TextAlignment = TextAlignment.Center, FontSize = 14, FontWeight = FontWeights.Bold, Opacity = 0.85, Margin = new Thickness(0, 0, 0, 4) });
            GridSwitch.Content = Text(HebrewGrid ? "calendar_grid_civil" : "calendar_grid_hebrew");
            // The arrows' tips say what they do (the left one goes on in a Hebrew month).
            PreviousButton.SetResourceReference(ToolTipProperty, ArrowsSwapped ? "calendar_next_month" : "calendar_previous_month");
            NextButton.SetResourceReference(ToolTipProperty, ArrowsSwapped ? "calendar_previous_month" : "calendar_next_month");
            HebrewDayNow now = HebrewDayClock.Now(DateTime.UtcNow, ClockZones.CalendarPlace());
            eveningShown = now.Civil;
            dayShown = DateTime.Today;
            hebrewDayShown = now.Day;
            // The list in sight keeps showing the month (the kind of grid may have changed what that is).
            foreach (var pair in made.Where(pair => pair.Value.List == current).ToList()) made.Remove(pair.Key);
            if (made.TryGetValue(month, out var other)) Free(other.List);
            made[month] = (current, null);
            current = Make(month, now, Stamp(now));
            Present();
        }

        // The list of the month in sight on the chosen day, with its details; the others hidden, made ahead when idle.
        private void Present()
        {
            rebuilding = true;
            try
            {
                foreach (ListBox list in made.Values.Select(entry => entry.List).Concat(spare))
                {
                    bool mine = list == current;
                    list.Visibility = mine ? Visibility.Visible : Visibility.Hidden;
                    list.IsHitTestVisible = list.Focusable = mine;
                }
                var cells = current.Items.OfType<DayCell>().ToList();
                current.SelectedItem = cells.FirstOrDefault(cell => cell.Date == chosen.Date) ?? cells.First(cell => cell.Date == month);
            }
            finally
            {
                rebuilding = false;
            }
            ShowDetails();
            Dispatcher.BeginInvoke(new Action(MakeAround), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        }

        // The months around the one in sight, nearest first: the next, the previous, the one after the next and so on.
        // A calendar not shown yet makes only the two next to it: hidden lists are laid out when it is shown.
        private IEnumerable<DateTime> MonthsNear()
        {
            int reach = IsVisible && !warm ? MonthsAround : 1;
            DateTime next = month, previous = month;
            for (int i = 0; i < reach; i++)
            {
                yield return next = CalendarGrid.Next(next, HebrewGrid);
                yield return previous = CalendarGrid.Previous(previous, HebrewGrid);
            }
        }

        // One month around the one in sight, when the program is idle, then the next: those out of the year free their lists.
        private void MakeAround()
        {
            HebrewDayNow now = HebrewDayClock.Now(DateTime.UtcNow, ClockZones.CalendarPlace());
            string stamp = Stamp(now);
            var near = MonthsNear().ToList();
            foreach (var pair in made.Where(pair => pair.Value.List != current && !near.Contains(pair.Key)).ToList())
            {
                made.Remove(pair.Key);
                Free(pair.Value.List);
            }
            foreach (DateTime start in near)
            {
                if (made.TryGetValue(start, out var had) && had.Stamp == stamp) continue;
                Make(start, now, stamp);
                Dispatcher.BeginInvoke(new Action(MakeAround), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                return;
            }
        }

        private void ShowMonth(DateTime anyDay, DateTime day)
        {
            DateTime start = CalendarGrid.MonthStart(anyDay, HebrewGrid);
            chosen = day.Date;
            if (start != month)
            {
                // A month made ahead is only brought into sight; another is made into a free list.
                HebrewDayNow now = HebrewDayClock.Now(DateTime.UtcNow, ClockZones.CalendarPlace());
                string stamp = Stamp(now);
                current = made.TryGetValue(start, out var had) && had.Stamp == stamp ? had.List : Make(start, now, stamp);
                month = start;
            }
            Present();
        }

        // The days of a Hebrew month run to the left, so in a window that runs to the right its left arrow goes on (a right to left window
        // has its arrows mirrored already).
        private bool ArrowsSwapped => HebrewGrid && FlowDirection == FlowDirection.LeftToRight;

        private void Previous_Click(object sender, RoutedEventArgs e) => ShowOther(ArrowsSwapped ? CalendarGrid.Next(month, HebrewGrid) : CalendarGrid.Previous(month, HebrewGrid));

        private void Next_Click(object sender, RoutedEventArgs e) => ShowOther(ArrowsSwapped ? CalendarGrid.Previous(month, HebrewGrid) : CalendarGrid.Next(month, HebrewGrid));

        // Another month, on the chosen day's number there.
        private void ShowOther(DateTime start) => ShowMonth(start, CalendarGrid.SameDay(chosen, start, HebrewGrid));

        // The grid goes from civil months to Hebrew ones and back; it stays on the chosen day.
        private void GridSwitch_Click(object sender, RoutedEventArgs e)
        {
            Settings.Instance.CalendarHebrewGrid = !Settings.Instance.CalendarHebrewGrid;
            month = CalendarGrid.MonthStart(chosen, HebrewGrid);
            Rebuild();
        }

        private void Today_Click(object sender, RoutedEventArgs e) => ShowMonth(DateTime.Today, DateTime.Today);

        private void MonthList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (rebuilding || sender != current || current.SelectedItem is not DayCell cell) return;
            chosen = cell.Date;
            ShowDetails();
        }

        // The arrow keys go by the days of the week: left and right a day, up and down a week; the days run to the left in a
        // Hebrew month and in a right to left window.
        private void MonthList_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            int step = e.Key == Key.Up ? -7 : e.Key == Key.Down ? 7 : e.Key == Key.Left ? -1 : e.Key == Key.Right ? 1 : 0;
            if (step == 0) return;
            if ((HebrewGrid || FlowDirection == FlowDirection.RightToLeft) && (e.Key == Key.Left || e.Key == Key.Right)) step = -step;
            e.Handled = true;
            DateTime day = chosen.AddDays(step);
            if (CalendarGrid.InMonth(day, month, HebrewGrid))
            {
                current.SelectedItem = current.Items.OfType<DayCell>().First(cell => cell.Date == day.Date);
                (current.ItemContainerGenerator.ContainerFromItem(current.SelectedItem) as ListBoxItem)?.Focus();
            }
            else
            {
                ShowMonth(day, day);
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) Close();
            else if (e.Key == Key.PageUp) ShowOther(CalendarGrid.Previous(month, HebrewGrid));
            else if (e.Key == Key.PageDown) ShowOther(CalendarGrid.Next(month, HebrewGrid));
            else return;
            e.Handled = true;
        }

        private void Settings_Click(object sender, RoutedEventArgs e) => new CalendarSettingsWindow { Owner = this }.ShowDialog();
    }
}
