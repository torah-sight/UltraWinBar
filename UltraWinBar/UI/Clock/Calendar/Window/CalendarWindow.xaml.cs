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

        // The first day of the month in the grid: a civil month, or a Hebrew one (CalendarGrid).
        private DateTime month = CalendarGrid.MonthStart(DateTime.Today, Settings.Instance.CalendarHebrewGrid);

        private static bool HebrewGrid => Settings.Instance.CalendarHebrewGrid;

        // The evening the grid was built for (the civil day after whose sunset it was), to build it again when that changed.
        private DateTime? eveningShown;

        private void RebuildIfEveningChanged()
        {
            if (HebrewDayClock.Now(DateTime.UtcNow, ClockZones.CalendarPlace()).Civil != eveningShown) Rebuild();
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
            if (!created) shown.RebuildIfEveningChanged();
            else if (shown.eveningShown != HebrewDayClock.Now(DateTime.UtcNow, ClockZones.CalendarPlace()).Civil) shown.Rebuild();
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

        private void ShowDetails()
        {
            HebrewPlace place = ClockZones.CalendarPlace();
            DayDetails details = DayDetailsBuilder.Describe(chosen, place, AppLanguage, Settings.Instance.HiddenYahrzeits, Text);
            Details.Children.Clear();
            detailsBase = 0;
            // The chosen day's dates are in its cell (and its tooltip); its week's portion is above the month.
            // The chosen day over the month: its civil date at the left, its Hebrew date at the right, its week's portion between.
            MonthTitle.Text = DayDetailsBuilder.CivilDate(chosen);
            HebrewMonthTitle.Text = details.HebrewDate;
            PortionTitle.Text = details.Portion ?? "";
            // The details as cards: the day (its special days as colored blocks, the start and end of the rest), the
            // yahrzeits, the times of the day, the molad.
            var day = DayDetailsBuilder.Cell(chosen, chosen, DateTime.Today, DayDetailsBuilder.IsLandOfIsrael(place), AppLanguage, Settings.Instance.HiddenYahrzeits, Text, place, fullNames: true);
            if (day.Events.Count > 0 || details.Rest != null || details.Prayer != null)
            {
                Panel card = Card(null);
                foreach (CellEvent special in day.Events) card.Children.Add(Chip(special));
                // A change between the summer and the winter prayers: a block of its own, blue for the winter, orange for the summer.
                if (details.Prayer != null)
                    card.Children.Add(Chip(details.Prayer.Text, details.Prayer.Winter ? Color.FromArgb(0x2E, 0x60, 0xA5, 0xFA) : Color.FromArgb(0x2E, 0xFB, 0x92, 0x3C),
                        details.Prayer.Winter ? Color.FromArgb(0xB3, 0x60, 0xA5, 0xFA) : Color.FromArgb(0xB3, 0xFB, 0x92, 0x3C), FontWeights.SemiBold));
                // The day of rest: when it begins and ends, one highlighted line with candles.
                if (details.Rest != null) card.Children.Add(RestLine(details.Rest, null));
            }
            // The maftir and the haftarah of a Shabbat or a festival, a card of their own.
            if (details.Maftir != null || details.Haftarah != null)
            {
                Panel card = Card(null);
                if (details.Maftir != null) Line(card, details.Maftir, bold: true);
                if (details.Haftarah != null) Line(card, details.Haftarah, bold: details.Maftir == null, top: details.Maftir != null ? 1 : 0);
            }
            // The Hallel of the morning prayer and the Daf Yomi of the day, a card of their own.
            if (details.Hallel != null || details.DafYomi != null)
            {
                Panel card = Card(null);
                if (details.Hallel != null) Line(card, details.Hallel, bold: true);
                // The Daf Yomi has the same buttons as a name: copy the line, look it up.
                if (details.DafYomi != null) card.Children.Add(ActionRow(new TextBlock { Text = details.DafYomi, TextWrapping = TextWrapping.Wrap, Opacity = 0.85 }, details.DafYomi));
            }
            // The counting of the Omer, a card of its own: the day, and from the seventh the weeks and days.
            int omer = JewishCalendar.OmerDay(chosen);
            if (omer > 0)
            {
                // The heading after the tree of the sefirot; the day, its weeks and days, and its sefira.
                var heading = new StackPanel { Orientation = Orientation.Horizontal };
                heading.Children.Add(new Viewbox { Height = 22, Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center, Child = new ContentControl { Focusable = false, Content = FindResource("OmerIcon") } });
                heading.Children.Add(Heading(Text("calendar_omer")));
                Panel card = Card(heading);
                Line(card, string.Format(Text("calendar_omer_day"), omer), bold: true);
                if (omer >= 7) Line(card, string.Format(Text("calendar_omer_weeks"), omer / 7, omer % 7), opacity: 0.85);
                Line(card, JewishCalendar.OmerSefira(omer, AppLanguage), opacity: 0.85);
            }
            // An eclipse, a card of its own: its Hebrew name after its sign, then what it is and when.
            foreach (EclipseLine eclipse in details.Eclipses ?? Array.Empty<EclipseLine>())
            {
                var heading = new StackPanel { Orientation = Orientation.Horizontal };
                heading.Children.Add(new Viewbox { Height = 22, Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center,
                    Child = new ContentControl { Focusable = false, Content = FindResource(eclipse.Solar ? "SolarEclipseIcon" : "LunarEclipseIcon") } });
                heading.Children.Add(Heading(eclipse.Name));
                Line(Card(heading), eclipse.Text, opacity: 0.85);
            }
            if (details.Yahrzeits.Count > 0)
            {
                Panel card = Card(Heading(Text("calendar_yahrzeits")));
                // Each name after a memorial candle; the eldest first (the list comes in order of birth).
                foreach (string name in details.Yahrzeits)
                {
                    var row = new DockPanel();
                    var candle = (FrameworkElement)FindResource("YahrzeitCandleIcon");
                    candle.LayoutTransform = new ScaleTransform(0.8, 0.8);
                    candle.Margin = new Thickness(0, 0, 6, 0);
                    candle.VerticalAlignment = VerticalAlignment.Center;
                    DockPanel.SetDock(candle, Dock.Left);
                    row.Children.Add(candle);
                    row.Children.Add(new TextBlock { Text = name, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
                    // The name takes the whole row; the buttons float over its end while the pointer is on the row.
                    FrameworkElement line = ActionRow(row, name);
                    line.Margin = new Thickness(0, 1, 0, 0);
                    card.Children.Add(line);
                }
            }
            {
                Panel card = Card(TimesHeading(details.Place, details.Chanukah));
                if (details.Place == null)
                {
                    timesRows = null;
                    detailsViewport = 0;
                    DetailsColumn.Width = new GridLength(DefaultDetailsWidth);
                    Line(card, Text("calendar_no_place"), opacity: 0.8);
                }
                else
                {
                    // The rows in a panel of their own, made again as the minute turns (see FillTimes).
                    timesRows = new StackPanel { Margin = new Thickness(-RowsBleed, 0, -RowsBleed, 0) };
                    card.Children.Add(timesRows);
                    timesShown = details;
                    timesPlace = place;
                    FillTimes(force: true);
                }
            }
            // The molad in two lines: what it is of, and when.
            if (details.Molad != null)
            {
                Panel card = Card(null);
                var (head, tail) = MoladLines(details.Molad);
                Line(card, head, opacity: 0.8);
                if (tail != null) Line(card, tail, opacity: 0.8);
            }
        }

        /// <summary>
        /// The text of a molad ("Molad of Tevet: Day 4, 11:11 and 4 chalakim") as two lines, at its first colon that is not in a time:
        /// "Molad of Tevet" and "Day 4, 11:11 and 4 chalakim"; the whole text and null when it has no such colon.
        /// </summary>
        internal static (string Head, string Tail) MoladLines(string molad)
        {
            for (int i = 0; i < molad.Length; i++)
            {
                if (molad[i] != ':' && molad[i] != '：' || i + 1 < molad.Length && char.IsDigit(molad[i + 1])) continue;
                string head = molad.Substring(0, i).Trim(), tail = molad.Substring(i + 1).Trim();
                if (head.Length > 0 && tail.Length > 0) return (head, tail);
            }
            return (molad, null);
        }

        // The rows of the times of the chosen day, and their details and place; for today by the place's clock the line of the
        // present moment stands among them where it falls.
        private Panel timesRows;
        private DayDetails timesShown;
        private HebrewPlace timesPlace;

        private bool nowShown;

        // The rows made again; without force only when the line of the present moment is or was among them (another day's rows stay).
        private void FillTimes(bool force = false)
        {
            if (timesRows == null) return;
            var lines = DayDetailsBuilder.WithNow(timesShown.Times, chosen, timesPlace, DateTime.UtcNow, Text("calendar_now"), DayDetailsBuilder.CultureOf(AppLanguage));
            bool now = lines.Any(line => line.Now);
            if (!force && !now && !nowShown) return;
            nowShown = now;
            timesRows.Children.Clear();
            var plain = new List<(FrameworkElement Row, TextBlock When)>();
            foreach (TimeLine time in lines)
            {
                if (time.Now)
                {
                    timesRows.Children.Add(NowLine(time.Name, time.Time));
                    continue;
                }
                // The candles and the havdalah of a day of rest, and the candles of Hanukkah, stand out among the times.
                if (time.Rest || time.Chanukah)
                {
                    timesRows.Children.Add(RestLine(time.Name, time.Time, time.Chanukah));
                    continue;
                }
                if (time.Fast)
                {
                    timesRows.Children.Add(FastLine(time.Name, time.Time));
                    continue;
                }
                // The whole row lights up under the pointer (the style takes the colors of the theme).
                var row = new DockPanel();
                var when = new TextBlock { Text = time.Time, Margin = new Thickness(12, 0, 0, 0), FontWeight = FontWeights.SemiBold, FlowDirection = FlowDirection.LeftToRight };
                DockPanel.SetDock(when, Dock.Right);
                row.Children.Add(when);
                // The actual new or full moon after its sign.
                if (time.Moon != 0)
                {
                    var moon = new Viewbox { Height = 16, Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center,
                        Child = new ContentControl { Focusable = false, Content = FindResource(time.Moon == 2 ? "FullMoonIcon" : "NewMoonIcon") } };
                    DockPanel.SetDock(moon, Dock.Left);
                    row.Children.Add(moon);
                }
                row.Children.Add(new TextBlock { Text = time.Name, TextWrapping = TextWrapping.Wrap });
                var plainRow = new Border { Style = (Style)FindResource("DetailRow"), Child = row };
                timesRows.Children.Add(plainRow);
                if (time.Moon == 0) plain.Add((plainRow, when));
            }
            // The column is as wide as the longest of the plain rows needs, a gap and the frames: the times stand at the right
            // edge of the card. The candles, the fasts and the moons are not counted, and a time is measured as the widest the
            // culture writes (11:11 and 23:11), so the width does not change from day to day (the grid beside it would move); their
            // names wrap.
            var timeCulture = DayDetailsBuilder.CultureOf(AppLanguage);
            string[] widest = { new DateTime(2000, 1, 1, 11, 11, 0).ToString("t", timeCulture), new DateTime(2000, 1, 1, 23, 11, 0).ToString("t", timeCulture) };
            double need = 0;
            foreach (var (item, when) in plain)
            {
                string actual = when.Text;
                foreach (string sample in widest)
                {
                    when.Text = sample;
                    item.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                    need = Math.Max(need, item.DesiredSize.Width);
                }
                when.Text = actual;
            }
            if (need > 0) FitDetailsWidth(need);
        }

        // The space kept between the longest name among the times and the times.
        private const double TimesGap = 28;

        // What the details column holds besides the rows: the block's margin (10) and frame (2), the margin of the view (12), the
        // padding of a card (20).
        private const double DetailsChrome = 44, CardPadding = 20;

        // The rows of the times reach this far into the padding of their card on both sides: their names stand where the card's
        // heading does, the times at the right edge of the card's content, and the lights of the rows come nearly to the card's edges.
        private const double RowsBleed = 8;

        // The inset of the text from the right edge of a row: the padding (8) and the frame (1) of a plain row; the colored rows
        // have the same, so all the times end on one line.
        private const double RowInset = 9;

        private const double DefaultDetailsWidth = 390;

        /// <summary>The width of the details column for rows that need <paramref name="rowsNeed"/>: the rows, a gap and the frames.</summary>
        internal static double DetailsWidth(double rowsNeed) => Math.Ceiling(rowsNeed + TimesGap + DetailsChrome - 2 * RowsBleed);

        // The width of the view that the rows need, and the width the column was last fitted to (0: to be fitted again).
        private double detailsViewport, detailsBase;

        private void FitDetailsWidth(double rowsNeed)
        {
            detailsViewport = rowsNeed + TimesGap + CardPadding - 2 * RowsBleed;
            double width = DetailsWidth(rowsNeed);
            if (Math.Abs(width - detailsBase) <= 0.5) return;
            detailsBase = width;
            DetailsColumn.Width = new GridLength(width);
        }

        // A scroll bar takes its width from the view: the column grows by it, so the rows keep their room.
        private void DetailsScroll_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            double view = DetailsScroll.ViewportWidth;
            if (detailsViewport <= 0 || view <= 0 || view >= detailsViewport - 0.5) return;
            DetailsColumn.Width = new GridLength(DetailsColumn.Width.Value + detailsViewport - view);
        }

        // The beginning or end of a fast: a line in the colors of the fasts' blocks, the time at the right in bold.
        private static FrameworkElement FastLine(string name, string time)
        {
            var (back, edge) = ChipColors(DayKind.Fast);
            var row = new DockPanel();
            var when = new TextBlock { Text = time, Margin = new Thickness(12, 0, 0, 0), FontWeight = FontWeights.Bold, FlowDirection = FlowDirection.LeftToRight, VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(when, Dock.Right);
            row.Children.Add(when);
            row.Children.Add(new TextBlock { Text = name, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
            return new Border
            {
                Child = row,
                Margin = new Thickness(0, 1, 0, 1),
                Padding = new Thickness(6, 1, RowInset, 1),
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(3, 0, 0, 0),
                Background = new SolidColorBrush(back),
                BorderBrush = new SolidColorBrush(edge),
            };
        }

        // The present moment among the times: a dot of the accent and the name between two lines of it, the time at the right.
        private FrameworkElement NowLine(string name, string time)
        {
            Brush accent = (Brush)(TryFindResource("ModernAccent") ?? SystemColors.HighlightBrush);
            var row = new DockPanel();
            var dot = new System.Windows.Shapes.Ellipse { Width = 8, Height = 8, Fill = accent, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(dot, Dock.Left);
            row.Children.Add(dot);
            var when = new TextBlock { Text = time, Margin = new Thickness(12, 0, 0, 0), FontWeight = FontWeights.Bold, FlowDirection = FlowDirection.LeftToRight };
            DockPanel.SetDock(when, Dock.Right);
            row.Children.Add(when);
            row.Children.Add(new TextBlock { Text = name, FontWeight = FontWeights.Bold, TextTrimming = TextTrimming.CharacterEllipsis });
            return new Border { Child = row, Margin = new Thickness(0, 1, 0, 1), Padding = new Thickness(8, 1, RowInset, 1), BorderThickness = new Thickness(0, 1, 0, 1), BorderBrush = accent };
        }

        // The line of the present moment moves on when the minute changes: a timer to the next change of it, while the window is in sight.
        private readonly System.Windows.Threading.DispatcherTimer minuteTimer = new(System.Windows.Threading.DispatcherPriority.Background);

        private void StartMinuteTimer()
        {
            minuteTimer.Tick += (_, _) =>
            {
                ScheduleMinute();
                FillTimes();
            };
            IsVisibleChanged += (_, _) =>
            {
                if (IsVisible)
                {
                    FillTimes();
                    ScheduleMinute();
                }
                else
                {
                    minuteTimer.Stop();
                }
            };
            Closed += (_, _) => minuteTimer.Stop();
        }

        // The minute turns at the same moment everywhere (zones differ by whole minutes), a little after it is safe.
        private void ScheduleMinute()
        {
            minuteTimer.Stop();
            minuteTimer.Interval = TimeSpan.FromMilliseconds(60000 - DateTime.UtcNow.TimeOfDay.TotalMilliseconds % 60000 + 100);
            minuteTimer.Start();
        }

        // A line of the day of rest: the accent's soft fill with its edge, two candles (or a hanukkiah), the text in bold and the
        // time at the right.
        private FrameworkElement RestLine(string text, string time, bool hanukkiah = false)
        {
            var row = new DockPanel();
            var candles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            if (hanukkiah) candles.Children.Add(new Viewbox { Height = 18, Child = new ContentControl { Focusable = false, Content = FindResource("ChanukiahIcon") } });
            for (int i = 0; i < (hanukkiah ? 0 : 2); i++)
            {
                var candle = (FrameworkElement)FindResource("YahrzeitCandleIcon");
                candle.LayoutTransform = new ScaleTransform(0.7, 0.7);
                candles.Children.Add(candle);
            }
            DockPanel.SetDock(candles, Dock.Left);
            row.Children.Add(candles);
            if (time != null)
            {
                var when = new TextBlock { Text = time, Margin = new Thickness(12, 0, 0, 0), FontWeight = FontWeights.Bold, FlowDirection = FlowDirection.LeftToRight, VerticalAlignment = VerticalAlignment.Center };
                DockPanel.SetDock(when, Dock.Right);
                row.Children.Add(when);
            }
            row.Children.Add(new TextBlock { Text = text, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
            return new Border
            {
                Child = row,
                Margin = new Thickness(0, 1, 0, 1),
                Padding = new Thickness(6, 1, RowInset, 1),
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(3, 0, 0, 0),
                Background = (Brush)(TryFindResource("ModernAccentSoft") ?? Brushes.Transparent),
                BorderBrush = (Brush)(TryFindResource("ModernAccent") ?? SystemColors.HighlightBrush),
            };
        }

        // A card of the details: a glass fill with rounded corners and no frame (the block around the cards has the frame),
        // an optional heading, and the panel its lines go into.
        private Panel Card(FrameworkElement heading)
        {
            var body = new StackPanel();
            if (heading != null)
            {
                heading.Margin = new Thickness(0, 0, 0, 3);
                body.Children.Add(heading);
            }
            Details.Children.Add(new Border
            {
                Child = body,
                Margin = new Thickness(0, 0, 0, 6),
                Padding = new Thickness(10, 6, 10, 6),
                CornerRadius = new CornerRadius(8),
                Background = (Brush)(TryFindResource("ModernGlass") ?? Brushes.Transparent),
            });
            return body;
        }

        private TextBlock Heading(string text) => new TextBlock
        {
            Text = text,
            FontWeight = FontWeights.SemiBold,
            Foreground = (Brush)(TryFindResource("ModernTextStrong") ?? SystemColors.WindowTextBrush),
            VerticalAlignment = VerticalAlignment.Center,
        };

        // A special day as the cells show it: a block with a colored edge by its kind.
        internal static (Color Back, Color Edge) ChipColors(DayKind kind) => kind switch
        {
            DayKind.YomTov => (Color.FromArgb(0x38, 0xFB, 0x71, 0x85), Color.FromArgb(0xCC, 0xFB, 0x71, 0x85)),
            DayKind.CholHamoed => (Color.FromArgb(0x26, 0xFB, 0x71, 0x85), Color.FromArgb(0x99, 0xFB, 0x71, 0x85)),
            DayKind.Fast => (Color.FromArgb(0x26, 0x94, 0xA3, 0xB8), Color.FromArgb(0x99, 0x94, 0xA3, 0xB8)),
            DayKind.Minor => (Color.FromArgb(0x2E, 0xFB, 0xBF, 0x24), Color.FromArgb(0xB3, 0xFB, 0xBF, 0x24)),
            _ => (Color.FromArgb(0x2E, 0x38, 0xBD, 0xF8), Color.FromArgb(0x99, 0x38, 0xBD, 0xF8)),
        };

        private static Border Chip(CellEvent special)
        {
            var (back, edge) = ChipColors(special.Kind);
            return Chip(special.Name, back, edge, special.Kind == DayKind.YomTov ? FontWeights.Bold : FontWeights.SemiBold);
        }

        private static Border Chip(string text, Color back, Color edge, FontWeight weight)
        {
            return new Border
            {
                Margin = new Thickness(0, 0, 0, 2),
                Padding = new Thickness(8, 2, 8, 2),
                CornerRadius = new CornerRadius(4),
                BorderThickness = new Thickness(3, 0, 0, 0),
                Background = new SolidColorBrush(back),
                BorderBrush = new SolidColorBrush(edge),
                Child = new TextBlock
                {
                    Text = text,
                    TextWrapping = TextWrapping.Wrap,
                    FontWeight = weight,
                },
            };
        }

        // A line of the details with the buttons of NameActions floating over its end: the content takes the whole row.
        private FrameworkElement ActionRow(FrameworkElement content, string name)
        {
            var row = new Grid();
            row.Children.Add(content);
            row.Children.Add(NameActions(name));
            return row;
        }

        // The width of the square at the right end of a row where the pointer brings up the buttons.
        private const double ActionsZone = 60;

        // Two buttons at the right of a name, floating over the end of its row while the pointer is on the square at the right
        // end of the row (not on the rest of it; they take no room when they are not shown): copy the name, and look it up with
        // Google in the browser of the system. They stand on a raised chip, so the text under them does not show through.
        private FrameworkElement NameActions(string name)
        {
            var copy = new Button { Style = (Style)FindResource("RowIconButton"), Content = new TextBlock { Text = "\uE8C8", FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = 13 }, ToolTip = Text("calendar_copy_name") };
            copy.Click += (_, _) => CopyName(name);
            var search = new Button { Style = (Style)FindResource("RowIconButton"), Content = FindResource("ChromeIcon"), ToolTip = Text("calendar_search_name") };
            search.Click += (_, _) => SearchName(name);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            buttons.Children.Add(copy);
            buttons.Children.Add(search);
            var actions = new Border
            {
                Child = buttons,
                Padding = new Thickness(2),
                CornerRadius = new CornerRadius(6),
                Background = (Brush)(TryFindResource("ModernRaised") ?? SystemColors.ControlBrush),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                // Taller than a line of text: the margin takes the excess away, so the row does not grow when the buttons come.
                Margin = new Thickness(0, -6, 0, -6),
                Visibility = Visibility.Collapsed,
            };
            var zone = new Border { Width = ActionsZone, HorizontalAlignment = HorizontalAlignment.Right, Background = Brushes.Transparent, Child = actions };
            zone.MouseEnter += (_, _) => actions.Visibility = Visibility.Visible;
            zone.MouseLeave += (_, _) => actions.Visibility = Visibility.Collapsed;
            return zone;
        }

        // The name without what is in brackets ("Vilna Gaon (Gra)" is looked up as "Vilna Gaon").
        internal static string SearchAddress(string name) =>
            "https://www.google.com/search?q=" + Uri.EscapeDataString(System.Text.RegularExpressions.Regex.Replace(name, @"\s*\([^)]*\)", "").Trim());

        private static void CopyName(string name)
        {
            // The clipboard may be held by another program for a moment.
            for (int attempt = 0; attempt < 3; attempt++)
            {
                try { Clipboard.SetText(name); return; }
                catch (System.Runtime.InteropServices.COMException) { System.Threading.Thread.Sleep(30); }
            }
        }

        private static void SearchName(string name)
        {
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(SearchAddress(name)) { UseShellExecute = true })?.Dispose(); }
            catch (Exception error) { ManagedShell.Common.Logging.ShellLogger.Warning($"CalendarWindow: the browser did not open: {error.Message}"); }
        }

        // "Times of the day", with a globe at the right whose popup tells the place they are for. The popup stands above the
        // globe, right-aligned to it (so over the calendar, not beyond its edge); it shows while the pointer is on the globe,
        // and a click pins it until the next click.
        private FrameworkElement TimesHeading(string place, int candles)
        {
            var heading = new DockPanel();
            // During Hanukkah the candles of the evening by the heading: a hanukkiah and their number.
            if (candles > 0)
            {
                var chanukah = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
                chanukah.Children.Add(new Viewbox { Height = 20, Margin = new Thickness(0, 0, 4, 0), Child = new ContentControl { Focusable = false, Content = FindResource("ChanukiahIcon") } });
                chanukah.Children.Add(new TextBlock { Text = candles.ToString(CultureInfo.InvariantCulture), FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center });
                DockPanel.SetDock(chanukah, Dock.Right);
                heading.Children.Add(chanukah);
            }
            if (place != null)
            {
                var text = new TextBlock { Text = place, TextWrapping = TextWrapping.Wrap, MaxWidth = 360, Margin = new Thickness(10, 6, 10, 6) };
                var popup = new System.Windows.Controls.Primitives.Popup
                {
                    StaysOpen = true,
                    AllowsTransparency = true,
                    Placement = System.Windows.Controls.Primitives.PlacementMode.Custom,
                    Child = new Border
                    {
                        Child = text,
                        CornerRadius = new CornerRadius(6),
                        BorderThickness = new Thickness(1),
                        Background = (Brush)(TryFindResource("ModernBase") ?? SystemColors.WindowBrush),
                        BorderBrush = (Brush)(TryFindResource("ModernGlassBorderStrong") ?? SystemColors.ActiveBorderBrush),
                    },
                };
                popup.CustomPopupPlacementCallback = (popupSize, targetSize, offset) => new[]
                {
                    new System.Windows.Controls.Primitives.CustomPopupPlacement(new Point(targetSize.Width - popupSize.Width, -popupSize.Height - 4),
                        System.Windows.Controls.Primitives.PopupPrimaryAxis.Horizontal),
                };
                var globe = new Button
                {
                    Content = "\uE774",
                    FontFamily = new FontFamily("Segoe MDL2 Assets"),
                    Padding = new Thickness(6, 2, 6, 2),
                    MinHeight = 24,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                popup.PlacementTarget = globe;
                bool pinned = false;
                globe.MouseEnter += (_, _) => popup.IsOpen = true;
                globe.MouseLeave += (_, _) => { if (!pinned) popup.IsOpen = false; };
                globe.Click += (_, _) =>
                {
                    pinned = !pinned;
                    popup.IsOpen = pinned;
                };
                EventHandler away = (_, _) => { pinned = false; popup.IsOpen = false; };
                Deactivated += away;
                globe.Unloaded += (_, _) => { Deactivated -= away; popup.IsOpen = false; };
                DockPanel.SetDock(globe, Dock.Right);
                heading.Children.Add(globe);
                heading.Children.Add(popup);
            }
            heading.Children.Add(Heading(Text("calendar_times")));
            return heading;
        }

        private static void Line(Panel target, string text, bool bold = false, double size = 0, double top = 0, double opacity = 1, FlowDirection? flow = null)
        {
            var block = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, top, 0, 0), Opacity = opacity };
            if (bold) block.FontWeight = FontWeights.SemiBold;
            if (size > 0) block.FontSize = size;
            if (flow.HasValue) block.FlowDirection = flow.Value;
            target.Children.Add(block);
        }
    }
}
