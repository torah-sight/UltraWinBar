using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using UltraWinBar.Automation;

// The automation mode: a copy of the program that a script drives, on a desktop of its own, to take pictures of the panels and the calendar.
// What matters most is what it must never do to the user: take over the real settings, run on the real desktop, move the work area.
internal static class AutomationChecks
{
    internal static void Run(string[] args, DirectoryInfo repositoryRoot)
    {
        CheckCommandLine();
        CheckDataDirectory();
        CheckPictureNames();
        CheckCommands();
        CheckSessionSafety(Path.Combine(repositoryRoot.FullName, "UltraWinBar"));
        CheckPicturesOfElements(Path.Combine(repositoryRoot.FullName, "UltraWinBar"));
        CheckCalendarKeepsItsColumns(Path.Combine(repositoryRoot.FullName, "UltraWinBar"));
        Console.WriteLine("PASS: the automation mode is gated by its flag, keeps to its own data, never runs on the user's desktop and never writes the work area.");
    }

    private static void CheckCommandLine()
    {
        var off = AutomationMode.Parse(Array.Empty<string>(), null, "Default");
        if (off.On || off.Refusal != null) throw new Exception("Without the flag the run is a normal one: no automation, no refusal.");
        var on = AutomationMode.Parse(new[] { "--x", "--automation", "shots_1-a" }, @"C:\scratch", "UltraWinBar-automation");
        if (!on.On || on.Name != "shots_1-a" || on.Refusal != null) throw new Exception("The flag with a plain name, a moved data folder and a desktop of its own turns the mode on.");

        foreach (string bad in new[] { null, "", "../x", "a b", "a/b", "a\\b", new string('x', 33), "\u05E9" })
        {
            var refused = AutomationMode.Parse(bad == null ? new[] { "--automation" } : new[] { "--automation", bad }, @"C:\scratch", "Hidden");
            if (refused.On || refused.Refusal == null) throw new Exception($"A name like '{bad}' must be refused.");
        }
        foreach (string missing in new[] { null, "", "  " })
        {
            var refused = AutomationMode.Parse(new[] { "--automation", "a" }, missing, "Hidden");
            if (refused.On || refused.Refusal == null || !refused.Refusal.Contains("ULTRAWINBAR_DATA_DIR"))
                throw new Exception("Without a moved data folder the copy would write the user's settings: it must be refused.");
        }
        foreach (string interactive in new[] { "Default", "default", "DEFAULT" })
        {
            var refused = AutomationMode.Parse(new[] { "--automation", "a" }, @"C:\scratch", interactive);
            if (refused.On || refused.Refusal == null) throw new Exception("On the desktop the user works on the copy would take the real screen's edges: it must be refused.");
        }
    }

    // The data folder can be moved: settings, logs and marks follow it; without the variable nothing changes for a normal run.
    private static void CheckDataDirectory()
    {
        string before = Environment.GetEnvironmentVariable("ULTRAWINBAR_DATA_DIR");
        string normal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UltraWinBar", "Logs");
        try
        {
            Environment.SetEnvironmentVariable("ULTRAWINBAR_DATA_DIR", null);
            if ("Logs".InLocalAppData() != normal) throw new Exception("Without the variable the data folder is UltraWinBar in the local data of the user.");
            string moved = Path.Combine(Path.GetTempPath(), "UltraWinBar-data-check");
            Environment.SetEnvironmentVariable("ULTRAWINBAR_DATA_DIR", moved);
            if ("Logs".InLocalAppData() != Path.Combine(moved, "Logs") || "UltraWinBar.settings.json".InLocalAppData() != Path.Combine(moved, "UltraWinBar.settings.json"))
                throw new Exception("With the variable the settings and the logs live in the folder it names.");
            if (ManagementExtensions.DataDirectory() != moved) throw new Exception("DataDirectory is the folder the variable names.");
        }
        finally { Environment.SetEnvironmentVariable("ULTRAWINBAR_DATA_DIR", before); }
    }

    // A script names a picture, not a path: nothing can be written outside the captures folder.
    private static void CheckPictureNames()
    {
        foreach (string good in new[] { "clock", "calendar-2026.11", "A_1", "panel.left" })
            if (!ElementSnapshot.IsPlainName(good)) throw new Exception($"'{good}' is a plain picture name.");
        foreach (string bad in new[] { null, "", ".hidden", "a..b", "../x", "a/b", "a\\b", "C:x", "a b", new string('x', 65) })
            if (ElementSnapshot.IsPlainName(bad)) throw new Exception($"'{bad}' must not be taken for a picture name.");
        if (ElementSnapshot.ClampScale(0.2) != 1 || ElementSnapshot.ClampScale(99) != ElementSnapshot.MaxScale || ElementSnapshot.ClampScale(double.NaN) != 1 || ElementSnapshot.ClampScale(2.5) != 2.5)
            throw new Exception("A scale is kept between 1 and the most.");
        string path = ElementSnapshot.PathFor("clock");
        if (Path.GetFileName(path) != "clock.png" || Path.GetFileName(Path.GetDirectoryName(path)) != "captures")
            throw new Exception("A picture goes to <data>/captures/<name>.png.");
        try { ElementSnapshot.PathFor("../escape"); throw new Exception("A name that climbs out of the captures folder must be refused."); }
        catch (AutomationException) { }
    }

    // The protocol: one JSON object in, one JSON object out; a bad command answers with an error and never throws.
    private static void CheckCommands()
    {
        using (JsonDocument ping = Ask("{\"cmd\":\"ping\"}"))
        {
            if (!ping.RootElement.GetProperty("ok").GetBoolean() || ping.RootElement.GetProperty("result").GetProperty("pid").GetInt32() != Environment.ProcessId)
                throw new Exception("ping answers with the process id.");
        }
        foreach ((string line, string expected) in new[]
        {
            ("{\"cmd\":\"nope\"}", "unknown command"),
            ("{}", "cmd"),
            ("not json", ""),
            ("{\"cmd\":\"capture\",\"name\":\"../x\"}", "plain file name"),
            ("{\"cmd\":\"capture\"}", "plain file name"),
            ("{\"cmd\":\"place\",\"window\":\"0x1\"}", "rect"),
            ("{\"cmd\":\"place\",\"window\":\"0x1\",\"rect\":[1,2,0,5]}", "rect"),
        })
        {
            using JsonDocument reply = Ask(line);
            if (reply.RootElement.GetProperty("ok").GetBoolean() || !reply.RootElement.GetProperty("error").GetString().Contains(expected))
                throw new Exception($"The command {line} must be answered with an error that says '{expected}'.");
        }
        try { DialogCommands.OpenCalendar("31-12-2026"); throw new Exception("A date that is not yyyy-MM-dd must be refused."); }
        catch (AutomationException) { }
    }

    private static JsonDocument Ask(string line) => JsonDocument.Parse(AutomationCommands.HandleAsync(line).GetAwaiter().GetResult());

    // Regression: an element drawn alone in a window that runs right to left (Hebrew) came out mirrored, its text reversed. It is cut out of
    // the picture of its whole window, where the mirroring is done.
    private static void CheckPicturesOfElements(string project)
    {
        string snapshot = File.ReadAllText(Path.Combine(project, "Shell", "Automation", "ElementSnapshot.cs"));
        int save = snapshot.IndexOf("internal static object Save(", StringComparison.Ordinal);
        if (save < 0 || snapshot.IndexOf("Window.GetWindow(element)", save, StringComparison.Ordinal) < 0 ||
            snapshot.IndexOf("new CroppedBitmap(", save, StringComparison.Ordinal) < 0 ||
            snapshot.IndexOf("new VisualBrush(element)", StringComparison.Ordinal) >= 0)
            throw new Exception("A picture of an element must be cut out of the picture of its window, not drawn from the element alone.");
    }

    // Regression: in Hebrew the whole calendar window mirrored, and the times of the day went to the left of the month. The two columns
    // keep their places (the month on the left, the times on the right) and each takes the direction of the language for its content.
    private static void CheckCalendarKeepsItsColumns(string project)
    {
        string xaml = File.ReadAllText(Path.Combine(project, "UI", "Clock", "Calendar", "Window", "CalendarWindow.xaml")).Replace("\r\n", "\n");
        int body = xaml.IndexOf("</Window.Resources>", StringComparison.Ordinal);
        int area = body < 0 ? -1 : xaml.IndexOf("<Grid Grid.Row=\"1\"", body, StringComparison.Ordinal);
        int columns = area < 0 ? -1 : xaml.IndexOf("<Grid.ColumnDefinitions>", area, StringComparison.Ordinal);
        if (area < 0 || columns < 0 || !xaml.Substring(area, columns - area).Contains("FlowDirection=\"LeftToRight\""))
            throw new Exception("The area under the title bar of the calendar must be left to right, so the times of the day stay on the right in Hebrew.");
        foreach (string part in new[] { "x:Name=\"WeekdayHeader\"", "<DockPanel Grid.Row=\"0\"", "<Border Grid.Row=\"0\"\n                Grid.RowSpan=\"3\"" })
        {
            int at = xaml.IndexOf(part, area, StringComparison.Ordinal);
            int end = at < 0 ? -1 : xaml.IndexOf('>', at);
            if (at < 0 || !xaml.Substring(at, end - at).Contains("FlowDirection=\"{DynamicResource flow_direction}\""))
                throw new Exception($"{part} in the calendar window must take the direction of the language back for its content.");
        }
    }

    // The work area belongs to the whole session: a copy on another desktop that wrote it would shrink the user's windows.
    // Every place that writes it has to ask the automation mode first, and no new place may appear without that.
    private static void CheckSessionSafety(string project)
    {
        string workArea = File.ReadAllText(Path.Combine(project, "Core", "Desktop", "WorkArea", "WorkAreaManager.cs"));
        int apply = workArea.IndexOf("public static void Apply(", StringComparison.Ordinal);
        int guard = workArea.IndexOf("AutomationMode.IsOn) return;", apply, StringComparison.Ordinal);
        int write = workArea.IndexOf("SPI.SETWORKAREA", apply, StringComparison.Ordinal);
        if (apply < 0 || guard < 0 || write < 0 || guard > write) throw new Exception("WorkAreaManager.Apply must return in the automation mode before it writes the work area.");

        string appBar = File.ReadAllText(Path.Combine(project, "Support", "vendor", "ManagedShell", "src", "ManagedShell.AppBar", "AppBarManager.cs"));
        foreach (string method in new[] { "public void SetWorkArea(", "public static void ResetWorkArea(" })
        {
            int at = appBar.IndexOf(method, StringComparison.Ordinal);
            int check = appBar.IndexOf("if (WorkAreaWritesDisabled) return;", at, StringComparison.Ordinal);
            int set = appBar.IndexOf("SPI.SETWORKAREA", at, StringComparison.Ordinal);
            if (at < 0 || check < 0 || set < 0 || check > set) throw new Exception($"AppBarManager {method} must return when work-area writes are disabled, before it writes.");
        }
        if (!File.ReadAllText(Path.Combine(project, "Shell", "Automation", "AutomationMode.cs")).Contains("AppBarManager.WorkAreaWritesDisabled = true;"))
            throw new Exception("Entering the automation mode must disable the work-area writes of the shell library.");

        // A write is a call of SystemParametersInfo with SETWORKAREA; reading the change message (SETTINGCHANGE) is not one.
        var workAreaCall = new System.Text.RegularExpressions.Regex(@"SystemParametersInfo\(\s*\(int\)\s*(NativeMethods\.)?SPI\.SETWORKAREA");
        var writers = Directory.EnumerateFiles(project, "*.cs", SearchOption.AllDirectories)
            .Where(file => !file.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar) &&
                           !file.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar) &&
                           !file.Contains(Path.Combine("Support", "tests")) && workAreaCall.IsMatch(File.ReadAllText(file)))
            .Select(file => Path.GetFileName(file)).OrderBy(name => name).ToArray();
        if (!writers.SequenceEqual(new[] { "AppBarManager.cs", "WorkAreaManager.cs" }))
            throw new Exception("Only AppBarManager and WorkAreaManager may write the work area, and both ask the automation mode first: " + string.Join(", ", writers));

        string program = File.ReadAllText(Path.Combine(project, "Shell", "Program.cs"));
        int enter = program.IndexOf("AutomationMode.Enter(args)", StringComparison.Ordinal);
        int single = program.IndexOf("if (!SingleInstanceCheck())", StringComparison.Ordinal);
        int timeline = program.IndexOf("StartupTimeline.Mark(\"Main entered\")", StringComparison.Ordinal);
        if (enter < 0 || single < 0 || timeline < 0 || enter > timeline || enter > single)
            throw new Exception("Main must enter or refuse the automation mode first, before anything of the program starts.");
        if (!program.Contains("new System.Threading.Mutex(true, Automation.AutomationMode.MutexName, out bool ok)"))
            throw new Exception("The single-instance mutex of a copy must be its own, so it lives beside the user's program.");
        int watchdog = program.IndexOf("internal static Process StartWorkAreaWatchdog(", StringComparison.Ordinal);
        if (watchdog < 0 || program.IndexOf("AutomationMode.IsOn", watchdog, StringComparison.Ordinal) < 0 ||
            program.IndexOf("AutomationMode.IsOn", watchdog, StringComparison.Ordinal) > program.IndexOf("new ProcessStartInfo", watchdog, StringComparison.Ordinal))
            throw new Exception("A copy has no watchdog: it never changes the work area, so there is nothing to give back.");

        if (!File.ReadAllText(Path.Combine(project, "Shell", "Automation", "AutomationServer.cs")).Contains("PipeOptions.CurrentUserOnly"))
            throw new Exception("The control pipe must be open to the user the program runs as, and to nobody else.");
    }
}
