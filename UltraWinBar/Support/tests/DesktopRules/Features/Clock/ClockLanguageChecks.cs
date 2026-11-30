using System;
using System.IO;
using System.Linq;
using UltraWinBar.Utilities;

// The clock in the language of the program: the numbered day ("День-2[1]"), the names of the places of the time zones ("Иерусалим"),
// and the look of the frame of a zone on a vertical panel (a hairline and a soft glow, not a thick frame).
internal static class ClockLanguageChecks
{
    internal static void Run(string[] args, DirectoryInfo repositoryRoot)
    {
        string project = Path.Combine(repositoryRoot.FullName, "UltraWinBar");
        CheckDayNames();
        CheckMonthNames(project);
        CheckZoneNames();
        CheckSources(project);
        Console.WriteLine("PASS: the clock names its day and its zones in the language of the program (Russian and Hebrew have a name for every zone the program offers), and a zone frame is a hairline with a soft glow.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void CheckDayNames()
    {
        Check(HebrewClockFormatter.DayName(DayOfWeek.Monday, DayOfWeek.Sunday) == "Day-2[1]" && HebrewClockFormatter.DayName(DayOfWeek.Saturday, DayOfWeek.Friday) == "Shabbat[6]",
            "In English the label of the day is what it was: Day-2[1], Shabbat[6].");
        Check(HebrewClockFormatter.LocalizedDayName(DayOfWeek.Monday, DayOfWeek.Sunday, "День {0}", "Шаббат") == "День-2[1]" &&
              HebrewClockFormatter.LocalizedDayName(DayOfWeek.Saturday, DayOfWeek.Friday, "День {0}", "Шаббат") == "Шаббат[6]" &&
              HebrewClockFormatter.LocalizedDayName(DayOfWeek.Sunday, DayOfWeek.Saturday, "День {0}", "Шаббат") == "День-1[Шаббат]" &&
              HebrewClockFormatter.LocalizedDayName(DayOfWeek.Monday, null, "День {0}", "Шаббат") == "День-2",
            "In Russian the label of the day is День-2[1], Шаббат[6], День-1[Шаббат].");
        Check(HebrewClockFormatter.LocalizedDayName(DayOfWeek.Tuesday, null, "יום {0}", "שבת") == "יום-3" &&
              HebrewClockFormatter.LocalizedDayName(DayOfWeek.Tuesday, null, "第{0}天", "安息日") == "第3天",
            "The words of a language are used as they are written, a space between them becoming a hyphen.");
        Check(HebrewClockFormatter.LocalizedDayName(DayOfWeek.Tuesday, null, "Day", null) == "Day-3" && HebrewClockFormatter.LocalizedDayName(DayOfWeek.Saturday, null, null, "") == "Shabbat",
            "A language without its words, or with a pattern that has no number in it, falls back to the English words.");
    }

    // The names of the Hebrew months begin with a capital letter, in every language that has capitals.
    private static void CheckMonthNames(string project)
    {
        foreach (string language in HebrewClockFormatter.SupportedLanguages)
        {
            for (int month = 1; month <= 13; month++)
            {
                foreach (bool leap in new[] { false, true })
                {
                    string name = HebrewClockFormatter.MonthName(month, leap, language);
                    Check(!string.IsNullOrEmpty(name) && !char.IsLower(name[0]), $"{language}: the month {month} is named '{name}', which does not begin with a capital letter.");
                }
            }
        }
        string days = File.ReadAllText(Path.Combine(project, "UI", "Clock", "Calendar", "Days", "JewishDays.cs"));
        Check(days.Contains("Пост 10 Тевета") && days.Contains("Пост 17 Таммуза"), "The months in the names of the fasts begin with a capital letter, in Russian too.");
    }

    private static void CheckZoneNames()
    {
        Check(ZoneNames.Of("Asia/Jerusalem", "русский") == "Иерусалим" && ZoneNames.Of("America/New_York", "русский") == "Нью-Йорк" && ZoneNames.Of("Europe/Moscow", "русский") == "Москва",
            "In Russian the clock names the zones by their places: Иерусалим, Нью-Йорк, Москва.");
        Check(ZoneNames.Of("Asia/Jerusalem", "עברית") == "ירושלים" && ZoneNames.Of("America/New_York", "עברית") == "ניו יורק" && ZoneNames.Of("Europe/Moscow", "עברית") == "מוסקווה",
            "In Hebrew the clock names the zones by their places.");
        Check(ZoneNames.Of("Asia/Jerusalem", "English") == null && ZoneNames.Of("Asia/Jerusalem", "Deutsch") == null && ZoneNames.Of("Nowhere/Land", "русский") == null && ZoneNames.Of("", "русский") == null,
            "A language without the names, an unknown zone and no zone have no name here: the place is shown as the identifier spells it.");
        Check(ZoneNames.Of("Asia/Jerusalem", "System", new System.Globalization.CultureInfo("ru-RU")) == "Иерусалим" && ZoneNames.Of("Asia/Jerusalem", "System", new System.Globalization.CultureInfo("en-US")) == null,
            "With the language of Windows chosen, its culture picks the names.");
        // Every zone the program offers (the ones of its place data) has a name in both languages: no zone is left half in Latin letters.
        var zones = PlaceDatabase.Shared.TimeZones.ToList();
        foreach (string language in new[] { "русский", "עברית" })
        {
            var missing = zones.Where(id => string.IsNullOrWhiteSpace(ZoneNames.Of(id, language))).ToList();
            Check(missing.Count == 0, $"{language}: no name for {missing.Count} zone(s), the first {missing.FirstOrDefault()}.");
        }
    }

    private static void CheckSources(string project)
    {
        string clockCode = File.ReadAllText(Path.Combine(project, "UI", "Clock", "Clock.xaml.cs"));
        string zones = File.ReadAllText(Path.Combine(project, "UI", "Clock", "Zones", "ClockZones.cs"));
        Check(clockCode.Contains("LocalizedDayName(") && !clockCode.Contains("HebrewClockFormatter.DayName("),
            "The clock labels its day with the words of the language of the program.");
        Check(zones.Contains("ZoneNames.Of(IdOf(zone), Settings.Instance.Language)"), "The clock names a zone in the language of the program first.");
        Check(File.ReadAllText(Path.Combine(project, "UltraWinBar.csproj")).Contains("UltraWinBar.Resources.ZoneNames.json"), "The names of the zones are a resource of the program.");

        string system = File.ReadAllText(Path.Combine(project, "Assets", "Themes", "Core", "System.xaml")).Replace("\r\n", "\n");
        int frame = system.IndexOf("x:Key=\"ClockZoneFrame\"", StringComparison.Ordinal);
        int end = frame < 0 ? -1 : system.IndexOf("</Style>", frame, StringComparison.Ordinal);
        string style = frame < 0 ? "" : system.Substring(frame, end - frame);
        Check(style.Contains("ModernAccentGlow2") && style.Contains("ModernAccentGlow3") && style.Contains("BorderThickness=\"1\"") && !style.Contains("BorderThickness\" Value=\"2\""),
            "A zone frame on a vertical panel is a hairline with two rings of glow of the accent, not a frame two pixels thick.");
        Check(style.Contains("Opacity=\"0.5\"") && style.Contains("<ContentPresenter Margin=\"1,2\" />"),
            "The layers of a zone frame are half transparent and the text is not inside them.");
        Check(!File.ReadAllText(Path.Combine(project, "UI", "Clock", "Clock.xaml")).Contains("<Border"), "The frames of the zones are content controls with the glow, not plain borders.");
    }
}
