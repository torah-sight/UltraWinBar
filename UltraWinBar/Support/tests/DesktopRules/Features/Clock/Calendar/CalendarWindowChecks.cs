using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using UltraWinBar;
using UltraWinBar.Utilities;

// The calendar window: what it says about a day and a month, the tree of yahrzeits of its settings, and the windows themselves.
internal static class CalendarWindowChecks
{
    internal static void Run(string[] args, DirectoryInfo repositoryRoot)
    {
        var english = EnglishStrings(repositoryRoot);
        CheckDetails(english);
        CheckStudyAndFasts(english);
        CheckMonth(english);
        CheckTree();
        CheckWindows(repositoryRoot, english);
    }

    private static DateTime Day(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static Dictionary<string, string> Strings(string path) => Regex.Matches(File.ReadAllText(path), "<s:String x:Key=\"([^\"]+)\">(.*?)</s:String>", RegexOptions.Singleline)
        .Cast<Match>().ToDictionary(match => match.Groups[1].Value, match => System.Net.WebUtility.HtmlDecode(match.Groups[2].Value));

    private static Dictionary<string, string> EnglishStrings(DirectoryInfo root) =>
        Strings(Path.Combine(root.FullName, "UltraWinBar", "Assets", "Languages", "Group01", "English.xaml"));

    private static readonly HebrewPlace Jerusalem = new HebrewPlace
    {
        Name = "Jerusalem", Region = "Jerusalem", Country = "Israel", CountryCode = "IL", Latitude = 31.778, Longitude = 35.235, TimeZoneId = "Asia/Jerusalem",
    };

    private static readonly HebrewPlace London = new HebrewPlace
    {
        Name = "London", Region = "England", Country = "United Kingdom", CountryCode = "GB", Latitude = 51.5074, Longitude = -0.1278, TimeZoneId = "Europe/London",
    };

    private static void CheckDetails(Dictionary<string, string> english)
    {
        Func<string, string> text = key => english.TryGetValue(key, out string value) ? value : throw new Exception($"English lacks the string {key}.");
        Check(DayDetailsBuilder.IsLandOfIsrael(Jerusalem) && DayDetailsBuilder.IsLandOfIsrael(new HebrewPlace { CountryCode = "PS" }) &&
            !DayDetailsBuilder.IsLandOfIsrael(London) && !DayDetailsBuilder.IsLandOfIsrael(null), "Israel and its neighbour in the place data are the Land of Israel; no place is not.");
        Check(DayDetailsBuilder.CultureOf("русский").Name == "ru-RU" && DayDetailsBuilder.CultureOf("עברית").Name == "he-IL" && DayDetailsBuilder.CultureOf("English").Name == "en-US" &&
            DayDetailsBuilder.CultureOf("Deutsch").Name == CultureInfo.CurrentCulture.Name, "The culture follows the language of the settings.");

        // A Shabbat in Jerusalem: its date, the portion, the times of the day with the end of the rest, and the molad of the coming month.
        var shabbat = DayDetailsBuilder.Describe(Day("2026-11-21"), Jerusalem, "English", null, text);
        Check(shabbat.HebrewDate == "11 Kislev 5787" && shabbat.Heading == "21.11.2026", $"The Hebrew date of the day: {shabbat.HebrewDate}, {shabbat.Heading}.");
        Check(shabbat.Portion == "Weekly portion: Vayetze" && shabbat.Events.Count == 0 && shabbat.Yahrzeits.Count == 0, "A Shabbat has its portion and no festival.");
        string eleven = new DateTime(2000, 1, 1, 11, 11, 0).ToString("t", new CultureInfo("en-US"));
        Check(shabbat.Molad == $"Molad of Tevet: Day 4, {eleven} and 4 chalakim", $"The molad of the coming month: {shabbat.Molad}.");
        Check(shabbat.Place.StartsWith("Place: Jerusalem, Jerusalem, Israel · Asia/Jerusalem (UTC"), $"The place and its zone: {shabbat.Place}.");
        Check(shabbat.Place.EndsWith(" · Land of Israel"), $"The place says that the festivals and portions are those of the Land of Israel: {shabbat.Place}.");
        Check(shabbat.Times.Count == 13 && shabbat.Times[2].Name == "Netz HaChama" && shabbat.Times[9].Name == "Shkiah" && shabbat.Times[10].Name == "Tzeit HaKochavim" &&
            shabbat.Times[11].Name == "Havdalah" && shabbat.Times[12].Name == "Chatzot HaLayla" && shabbat.Times.All(time => Regex.IsMatch(time.Time, @"^\d{1,2}:\d\d\s[AP]M$")), $"The times of the day: {string.Join("; ", shabbat.Times)}.");
        Check(shabbat.Times[11].Time == shabbat.Times[10].Time, "Havdalah is at nightfall.");
        Check(shabbat.Times[11].Rest && shabbat.Times.Count(time => time.Rest) == 1, "Only the havdalah is marked as a line of the day of rest.");
        // One line from the candles to nightfall, with no names of the nations' days of the week.
        Check(shabbat.Rest != null && Regex.IsMatch(shabbat.Rest, @"^\d{1,2}:\d\d\s[AP]M \(candle lighting\) – \d{1,2}:\d\d\s[AP]M \(nightfall\)$"), $"A Shabbat runs from the candles to nightfall in one line: {shabbat.Rest}.");
        Check(DayDetailsBuilder.WeekdayOf(Day("2026-11-22"), text) == "Day 1" && DayDetailsBuilder.WeekdayOf(Day("2026-11-27"), text) == "Day 6" && DayDetailsBuilder.WeekdayOf(Day("2026-11-28"), text) == "Shabbat",
            "The days of the week are numbered, the Shabbat named.");

        // A weekday has the portion of the coming Shabbat, the evening's candles and no end of rest; a Friday has the candles.
        var thursday = DayDetailsBuilder.Describe(Day("2026-11-19"), Jerusalem, "English", null, text);
        Check(thursday.Portion == "Weekly portion: Vayetze" && thursday.Rest == null && thursday.Times.Count == 12 && thursday.Times[11].Name == "Chatzot HaLayla", "A weekday: the portion, no rest, no evening line, midnight last.");
        var friday = DayDetailsBuilder.Describe(Day("2026-11-20"), Jerusalem, "English", null, text);
        Check(friday.Times.Count == 13 && friday.Times[11].Name == "Candle lighting" && friday.Times[11].Time != friday.Times[9].Time, "A Friday has the candle lighting before sunset.");
        // Hanukkah 5787 in the times: Friday 4 December the first candle before the Shabbat's, at its time; Saturday the second
        // after the havdalah; Sunday the third at nightfall; none on 12 December, its last day.
        var chanukahFriday = DayDetailsBuilder.Describe(Day("2026-12-04"), Jerusalem, "English", null, text);
        var chanukahShabbat = DayDetailsBuilder.Describe(Day("2026-12-05"), Jerusalem, "English", null, text);
        var chanukahSunday = DayDetailsBuilder.Describe(Day("2026-12-06"), Jerusalem, "English", null, text);
        var chanukahLast = DayDetailsBuilder.Describe(Day("2026-12-12"), Jerusalem, "English", null, text);
        int TimeAt(DayDetails details, string name) => details.Times.ToList().FindIndex(time => time.Name == name);
        Check(TimeAt(chanukahFriday, "Hanukkah candles: 1 + shamash") == 11 && chanukahFriday.Times[11].Chanukah && !chanukahFriday.Times[11].Rest &&
              chanukahFriday.Times[12].Name == "Candle lighting" && chanukahFriday.Times[11].Time == chanukahFriday.Times[12].Time,
            $"On a Friday of Hanukkah its candles come before the Shabbat's: {string.Join("; ", chanukahFriday.Times)}.");
        Check(TimeAt(chanukahShabbat, "Hanukkah candles: 2 + shamash") == TimeAt(chanukahShabbat, "Havdalah") + 1 &&
              TimeAt(chanukahSunday, "Hanukkah candles: 3 + shamash") == 11 && chanukahSunday.Times[11].Time == chanukahSunday.Times[10].Time &&
              chanukahSunday.Times.Last().Name == "Chatzot HaLayla" && !chanukahLast.Times.Any(time => time.Chanukah),
            $"After the Shabbat the candles follow the havdalah, on a weekday they are at nightfall: {string.Join("; ", chanukahSunday.Times)}.");

        // Festivals: the days of Pesach are one more in the diaspora than in Israel; the festival's days run from the candles to nightfall.
        var seder = DayDetailsBuilder.Describe(Day("2026-04-02"), London, "English", null, text);
        var sederIsrael = DayDetailsBuilder.Describe(Day("2026-04-02"), Jerusalem, "English", null, text);
        Check(seder.Events.Single() == "Pesach, day 1 of 8" && sederIsrael.Events.Single() == "Pesach, day 1 of 7", "Pesach has 8 days in London and 7 in Jerusalem.");
        Check(seder.Rest.StartsWith("Day 4 ") && seder.Rest.Contains(" – Shabbat ") && !sederIsrael.Rest.Contains("Day ") && !sederIsrael.Rest.Contains("Shabbat"),
            $"Days of rest in a row name their days by number, one day only its times: {seder.Rest}, Israel {sederIsrael.Rest}.");
        Check(seder.Times.Any(time => time.Name == "Candle lighting after nightfall"), "The first night of a two-day festival has the candles after nightfall.");
        // No Rosh Chodesh word without the number of days: two days read "day 1 of 2".
        var roshChodesh = DayDetailsBuilder.Describe(Day("2025-12-20"), London, "English", null, text);
        Check(roshChodesh.Events.Any(name => name == "Rosh Chodesh Tevet, day 1 of 2"), $"Rosh Chodesh of two days: {string.Join("; ", roshChodesh.Events)}.");

        // Yahrzeits: those chosen show, in the language of the settings.
        var rambam = DayDetailsBuilder.Describe(Day("2026-01-09"), null, "English", null, text);
        // 20 Tevet is also the Abir Yaakov's: the Rambam, born first, comes first.
        Check(rambam.Yahrzeits.First() == "Rambam (Maimonides)" && DayDetailsBuilder.Describe(Day("2026-01-09"), null, "русский", null, text).Yahrzeits.First() == "Рамбам (Маймонид)" &&
            !DayDetailsBuilder.Describe(Day("2026-01-09"), null, "English", new[] { "rambam" }, text).Yahrzeits.Contains("Rambam (Maimonides)"),
            $"The yahrzeit of the Rambam shows, in the language chosen, unless hidden: {string.Join("; ", rambam.Yahrzeits)}.");

        // With no place: no times, no place line, no start and end of the rest; the rest is the diaspora's.
        var bare = DayDetailsBuilder.Describe(Day("2026-11-21"), null, "English", null, text);
        Check(bare.Place == null && bare.Times.Count == 0 && bare.Rest == null && bare.Portion == "Weekly portion: Vayetze" && bare.Molad != null, "Without a place the calendar has no times.");
        // A date outside the Hebrew calendar does not break the window.
        var far = DayDetailsBuilder.Describe(new DateTime(2300, 1, 1), Jerusalem, "English", null, text);
        Check(far.HebrewDate == "" && far.Molad == null && far.Portion == null && far.Events.Count == 0, "Far out of range, the details are empty, not a failure.");
        // The other languages: the Hebrew date and the names.
        var hebrew = DayDetailsBuilder.Describe(Day("2026-11-21"), Jerusalem, "עברית", null, text);
        Check(hebrew.HebrewDate == "11 כסלו 5787" && hebrew.Portion.EndsWith("ויצא"), $"In Hebrew: {hebrew.HebrewDate}, {hebrew.Portion}.");
        Console.WriteLine("PASS: the details of a day: Hebrew date, portion, festivals with their day numbers (one more in the diaspora), start and end of the rest, times of the day, candles before or after dark, havdalah, molad, yahrzeits, and none of it when no place is chosen.");
    }

    // The Hallel and the Daf Yomi of a day, the beginning and the end of a fast among the times, the blessing of the month and of the sun.
    private static void CheckStudyAndFasts(Dictionary<string, string> english)
    {
        Func<string, string> text = key => english[key];
        string TimeOf(DayDetails details, string name) => details.Times.First(time => time.Name == name).Time;
        int IndexOf(DayDetails details, string name) => details.Times.ToList().FindIndex(time => time.Name == name);

        // The first day of Pesach: the whole Hallel and Menachot 81 (the page Hebcal gives), in the three languages with names.
        var seder = DayDetailsBuilder.Describe(Day("2026-04-02"), London, "English", null, text);
        Check(seder.Hallel == "Complete Hallel" && seder.DafYomi == "Daf Yomi: Menachot 81", $"The Hallel and the Daf Yomi of the first day of Pesach: {seder.Hallel} / {seder.DafYomi}.");
        var sederRussian = DayDetailsBuilder.Describe(Day("2026-04-02"), London, "русский", null, text);
        var sederHebrew = DayDetailsBuilder.Describe(Day("2026-04-02"), London, "עברית", null, text);
        Check(sederRussian.Hallel == "Халель полный" && sederRussian.DafYomi == "Даф йоми: Менахот 81" && sederHebrew.Hallel == "הלל שלם" && sederHebrew.DafYomi == "דף יומי: מנחות פ״א",
            $"In Russian and Hebrew: {sederRussian.Hallel} / {sederRussian.DafYomi} / {sederHebrew.Hallel} / {sederHebrew.DafYomi}.");
        // The middle days of Pesach have the half, an ordinary Shabbat none; the Daf Yomi is every day's, with no place too.
        var cholHamoed = DayDetailsBuilder.Describe(Day("2026-04-04"), null, "English", null, text);
        var ordinary = DayDetailsBuilder.Describe(Day("2026-11-28"), null, "English", null, text);
        Check(cholHamoed.Hallel == "Half Hallel" && ordinary.Hallel == null && ordinary.DafYomi == "Daf Yomi: Arachin 11" &&
              DayDetailsBuilder.Describe(Day("1923-09-10"), null, "English", null, text).DafYomi == null,
            $"Half Hallel on the middle days, none on an ordinary day, the Daf Yomi always: {cholHamoed.Hallel} / {ordinary.Hallel} / {ordinary.DafYomi}.");

        // A fast of dawn (Gedaliah, Monday 14 September 2026): it begins at dawn and ends at nightfall, each as a row of its own.
        var gedaliah = DayDetailsBuilder.Describe(Day("2026-09-14"), Jerusalem, "English", null, text);
        Check(gedaliah.Times.Count(time => time.Fast) == 2 && TimeOf(gedaliah, "Fast begins") == TimeOf(gedaliah, "Alot HaShachar") &&
              TimeOf(gedaliah, "Fast ends") == TimeOf(gedaliah, "Tzeit HaKochavim") && IndexOf(gedaliah, "Fast begins") < IndexOf(gedaliah, "Netz HaChama") &&
              IndexOf(gedaliah, "Fast ends") > IndexOf(gedaliah, "Shkiah"), $"A fast of dawn: {string.Join("; ", gedaliah.Times)}.");
        // Tisha B'Av (Thursday 23 July 2026) begins at the sunset before it, on its eve, and ends at nightfall.
        var tishaEve = DayDetailsBuilder.Describe(Day("2026-07-22"), Jerusalem, "English", null, text);
        var tisha = DayDetailsBuilder.Describe(Day("2026-07-23"), Jerusalem, "English", null, text);
        Check(tishaEve.Times.Count(time => time.Fast) == 1 && TimeOf(tishaEve, "Fast begins — Tisha B'Av") == TimeOf(tishaEve, "Shkiah") &&
              tisha.Times.Count(time => time.Fast) == 1 && TimeOf(tisha, "Fast ends") == TimeOf(tisha, "Tzeit HaKochavim"),
            $"Tisha B'Av begins on its eve at sunset and ends at nightfall: {string.Join("; ", tishaEve.Times)} / {string.Join("; ", tisha.Times)}.");
        // Yom Kippur (Monday 21 September 2026) begins with the candles of its eve.
        var kippurEve = DayDetailsBuilder.Describe(Day("2026-09-20"), Jerusalem, "English", null, text);
        var kippur = DayDetailsBuilder.Describe(Day("2026-09-21"), Jerusalem, "English", null, text);
        Check(kippurEve.Times.Count(time => time.Fast) == 1 && TimeOf(kippurEve, "Fast begins — Yom Kippur") == TimeOf(kippurEve, "Candle lighting") &&
              kippur.Times.Count(time => time.Fast) == 1 && kippur.Times.Single(time => time.Fast).Name == "Fast ends",
            $"Yom Kippur begins with the candles of its eve: {string.Join("; ", kippurEve.Times)}.");
        // The fast of the firstborn only begins (a feast ends it, not an hour); an ordinary day has no fast rows; the other languages have names.
        var firstborn = DayDetailsBuilder.Describe(Day("2026-04-01"), Jerusalem, "English", null, text);
        var russianFast = DayDetailsBuilder.Describe(Day("2026-09-14"), Jerusalem, "русский", null, text);
        var hebrewFast = DayDetailsBuilder.Describe(Day("2026-07-22"), Jerusalem, "עברית", null, text);
        Check(firstborn.Times.Count(time => time.Fast) == 1 && firstborn.Times.Single(time => time.Fast).Name == "Fast begins" &&
              !DayDetailsBuilder.Describe(Day("2026-11-21"), Jerusalem, "English", null, text).Times.Any(time => time.Fast) &&
              russianFast.Times.Any(time => time.Name == "Начало поста") && russianFast.Times.Any(time => time.Name == "Конец поста") &&
              hebrewFast.Times.Any(time => time.Name == "תחילת הצום — תשעה באב"), "The fast of the firstborn only begins; the names are in the languages that have them.");

        // The Shabbat that blesses the month, beside the Shabbat with a name of its own (Shekalim, the blessing of Adar), and the blessing of the sun.
        var month = Day("2026-02-01");
        var blessing = DayDetailsBuilder.Cell(Day("2026-04-11"), Day("2026-04-01"), Day("2026-04-02"), false, "English", null, text);
        Check(blessing.Events.Any(day => day.Name == "Mevarchim — Iyar" && day.Kind == DayKind.Minor) &&
              DayDetailsBuilder.Cell(Day("2026-04-11"), Day("2026-04-01"), Day("2026-04-02"), false, "русский", null, text).Events.Any(day => day.Name == "Мевархим — Ияр") &&
              DayDetailsBuilder.Cell(Day("2026-02-14"), month, Day("2026-04-02"), false, "English", null, text).Tooltip.Contains("Mevarchim — Adar") &&
              !DayDetailsBuilder.Cell(Day("2026-04-18"), Day("2026-04-01"), Day("2026-04-02"), false, "English", null, text).Events.Any(day => day.Name.StartsWith("Mevarchim")),
            "The Shabbat before Rosh Chodesh is a block of its cell in two words (Mevarchim and the month); Shabbat that is Rosh Chodesh is not.");
        var sun = DayDetailsBuilder.Cell(Day("2037-04-08"), Day("2037-04-01"), Day("2037-04-02"), false, "English", null, text);
        Check(sun.Events.Any(day => day.Name == "Birkat HaChama (blessing of the sun)") && sun.Tooltip.Contains("Birkat HaChama") &&
              !DayDetailsBuilder.Cell(Day("2037-04-15"), Day("2037-04-01"), Day("2037-04-02"), false, "English", null, text).Events.Any(day => day.Name.StartsWith("Birkat")),
            "The blessing of the sun is a block of its cell, on its day only.");
        Console.WriteLine("PASS: the Hallel and the Daf Yomi of a day, the beginning and end of each kind of fast, the Shabbat that blesses the month and the blessing of the sun in the cells and details.");
    }

    private static void CheckMonth(Dictionary<string, string> english)
    {
        Func<string, string> text = key => english[key];
        DateTime month = Day("2026-04-01");
        var pesach = DayDetailsBuilder.Cell(Day("2026-04-02"), month, Day("2026-04-02"), false, "English", null, text);
        Check(pesach.GregorianNumber == "2" && pesach.HebrewNumber == "15" && pesach.Marker == "Pesach, day 1 of 8" && !pesach.OutsideMonth && pesach.IsToday && pesach.IsRest && pesach.HasYahrzeit == Yahrzeits.On(Day("2026-04-02")).Count > 0,
            $"The cell of the first day of Pesach: {pesach}.");
        Check(pesach.HebrewLabel == "Nisan, 15" && pesach.GregorianLabel == "02.04.2026", $"The labels of the cell: {pesach.HebrewLabel} / {pesach.GregorianLabel}.");
        var kislev = DayDetailsBuilder.Cell(Day("2026-11-23"), Day("2026-11-01"), Day("2026-11-23"), false, "English", null, text);
        Check(kislev.HebrewLabel == "Kislev, 13" && kislev.GregorianLabel == "23.11.2026", $"The labels of the cell: {kislev.HebrewLabel} / {kislev.GregorianLabel}.");
        var russian = DayDetailsBuilder.Cell(Day("2026-11-23"), Day("2026-11-01"), Day("2026-11-23"), false, "русский", null, text);
        Check(russian.GregorianLabel == "23.11.2026" && russian.HebrewLabel.EndsWith(", 13"), $"In Russian the civil date has no month name either: {russian.GregorianLabel} / {russian.HebrewLabel}.");
        // Its lines: the dates, the festival, the change to the summer prayers, the yahrzeit, the maftir and the haftarah. The full moon of
        // that day (02:11 UTC) is a line of the tooltip too on a computer whose clock puts it on 2 April: not counted.
        Check(pesach.Tooltip.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Count(line => !line.StartsWith("Milui HaLevana")) == 9 && pesach.Tooltip.Contains("15 Nisan 5786") && pesach.Tooltip.Contains("Complete Hallel") && pesach.Tooltip.Contains("Daf Yomi: Menachot 81") &&
              pesach.Tooltip.Contains("Maftir: Numbers 28:16–25") && pesach.Tooltip.Contains("Haftarah: Joshua 3:5–7, 5:2–6:1, 6:27 · Sephardi: Joshua 5:2–6:1, 6:27") &&
              pesach.Tooltip.Contains("To summer prayers: Morid HaTal (from Musaf)") && pesach.Tooltip.Contains("Shevet HaLevi"), $"The tooltip: {pesach.Tooltip}.");
        var shabbat = DayDetailsBuilder.Cell(Day("2026-04-04"), month, Day("2026-04-02"), false, "English", null, text);
        Check(shabbat.Marker == "Chol HaMoed Pesach, day 3 of 8" && shabbat.IsRest && !shabbat.IsToday, "A Shabbat of Chol HaMoed carries the festival, not a portion.");
        var portion = DayDetailsBuilder.Cell(Day("2026-04-18"), month, Day("2026-04-02"), false, "English", null, text);
        Check(portion.Marker.Length > 0 && portion.IsRest && DayDetailsBuilder.Cell(Day("2026-04-15"), month, Day("2026-04-02"), false, "English", null, text).Marker == "", "A Shabbat carries its portion, an ordinary day nothing.");
        // The blocks of a cell: the portion of a Shabbat (not on a festival's), and the special days with their kinds.
        // 18 April 2026 is 1 Iyar: the portion stays, with Rosh Chodesh as its only day.
        Check(portion.Portion != null && portion.Events.All(day => day.Kind == DayKind.RoshChodesh) && shabbat.Portion == null && shabbat.Events.Count == 1 && shabbat.Events[0].Kind == DayKind.CholHamoed &&
              pesach.Events.Count == 1 && pesach.Events[0].Kind == DayKind.YomTov && pesach.Events[0].Name == pesach.Marker,
            $"The blocks of the cells: {portion.Portion} / {shabbat.Events.Count} / {pesach.Events.Count}.");
        // A special Shabbat has its name as a block besides its portion (28 March 2026 is Shabbat HaGadol, 14 February Shekalim, with
        // Rosh Chodesh after it on a day it falls on), in the languages with names, in the tooltip and in the details.
        var hagadol = DayDetailsBuilder.Cell(Day("2026-03-28"), month, Day("2026-04-02"), false, "English", null, text);
        var hagadolRussian = DayDetailsBuilder.Cell(Day("2026-03-28"), month, Day("2026-04-02"), false, "русский", null, text);
        var hagadolHebrew = DayDetailsBuilder.Cell(Day("2026-03-28"), month, Day("2026-04-02"), false, "עברית", null, text);
        var shekalim = DayDetailsBuilder.Cell(Day("2026-02-14"), Day("2026-02-01"), Day("2026-04-02"), false, "English", null, text);
        Check(hagadol.Portion != null && hagadol.Events.Count == 1 && hagadol.Events[0].Name == "HaGadol" && hagadol.Events[0].Kind == DayKind.Minor &&
              hagadol.Tooltip.Contains("HaGadol") && !hagadol.Tooltip.Contains("Shabbat HaGadol") && hagadolRussian.Events.Single().Name == "А-Гадоль" && hagadolHebrew.Events.Single().Name == "הגדול" &&
              shekalim.Events.Count == 2 && shekalim.Events[0].Name == "Shekalim" && shekalim.Events[1].Name == "Mevarchim — Adar" && DayDetailsBuilder.Describe(Day("2026-03-28"), null, "English", null, text).Events.Contains("Shabbat HaGadol") &&
              DayDetailsBuilder.Cell(Day("2026-03-27"), month, Day("2026-04-02"), false, "English", null, text).Events.Count == 0,
            $"A special Shabbat is a block of its cell, without the word Shabbat, in its language: {string.Join("; ", hagadol.Events.Select(day => day.Name))}.");
        // In the details (the cell asked for whole names) the names have the word Shabbat, in every language that has them.
        Check(DayDetailsBuilder.Cell(Day("2026-03-28"), month, Day("2026-04-02"), false, "English", null, text, null, fullNames: true).Events.Single().Name == "Shabbat HaGadol" &&
              DayDetailsBuilder.Cell(Day("2026-03-28"), month, Day("2026-04-02"), false, "русский", null, text, null, fullNames: true).Events.Single().Name == "Шаббат а-Гадоль" &&
              DayDetailsBuilder.Cell(Day("2026-03-28"), month, Day("2026-04-02"), false, "עברית", null, text, null, fullNames: true).Events.Single().Name == "שבת הגדול" &&
              DayDetailsBuilder.Cell(Day("2026-04-11"), Day("2026-04-01"), Day("2026-04-02"), false, "English", null, text, null, fullNames: true).Events.Any(day => day.Name == "Shabbat Mevarchim HaChodesh — Iyar") &&
              JewishCalendar.SpecialShabbatKeys.All(key => new[] { "English", "русский", "עברית" }.All(language => JewishCalendar.SpecialShabbatName(key, language).Length > JewishCalendar.SpecialShabbatName(key, language, false).Length &&
                  !JewishCalendar.SpecialShabbatName(key, language, false).Contains(' '))),
            "The details name a special Shabbat whole, with the word Shabbat; only the cell leaves it out.");
        // The fill of a cell: lighter for a Shabbat, rose for a festival (also one on a Shabbat), darker for a lesser fast; the fasts of the
        // destruction (10 Tevet, 17 Tammuz, Tisha B'Av) have the black frame of the Nine Days instead, and no fill of their own.
        DayCell ShadeOf(string iso) => DayDetailsBuilder.Cell(Day(iso), Day(iso), Day("2026-04-02"), false, "English", null, text);
        Check(ShadeOf("2026-11-21").Shade == DayShade.Shabbat && ShadeOf("2026-04-02").Shade == DayShade.YomTov && ShadeOf("2026-09-12").Shade == DayShade.YomTov &&
              ShadeOf("2026-11-19").Shade == DayShade.None && !ShadeOf("2026-11-19").MajorFast && !ShadeOf("2026-11-21").MajorFast &&
              new[] { "2026-09-14", "2026-03-02", "2026-04-01" }.All(iso => ShadeOf(iso).Shade == DayShade.Fast && !ShadeOf(iso).MajorFast) &&
              new[] { "2026-07-02", "2026-07-23", "2026-12-20" }.All(iso => ShadeOf(iso).MajorFast && ShadeOf(iso).Shade == DayShade.None),
            "A Shabbat is lighter, a festival rose, a lesser fast darker; 10 Tevet, 17 Tammuz and Tisha B'Av have the black frame.");
        var firstborn = DayDetailsBuilder.Cell(Day("2026-04-01"), month, Day("2026-04-02"), false, "English", null, text);
        Check(firstborn.Events.Count == 1 && firstborn.Events[0].Name == "Fast of the Firstborn" && firstborn.Events[0].Kind == DayKind.Fast, "The eve of Pesach carries the fast of the firstborn.");
        // The names as they are usually written (a search engine does not correct them).
        var names = Yahrzeits.All.ToDictionary(person => person.Key);
        Check(names["mittler"].English == "Mitteler Rebbe" && names["mittler"].Russian == "Мителер Ребе" && names["chasam_sofer"].English == "Chatam Sofer" &&
              names["kotzk"].English == "Kotzker Rebbe" && names["meir"].Russian == "Рабби Меир Баал а-Нес", "The names are spelled as usual.");
        // The yahrzeits of a day come eldest first: on 6 Sivan King David (born 2854) before the Baal Shem Tov (5458).
        Check(Yahrzeits.All.All(person => person.Born > 2000 && person.Born < 5800), "Every figure has a year of birth (anno mundi).");
        var sivan6 = Yahrzeits.On(Day("2026-05-22"));
        // The Imrei Emes (5626) passed on Shavuot too: after them.
        Check(sivan6.Select(person => person.Key).SequenceEqual(new[] { "david", "baal_shem_tov", "imrei_emes" }), $"6 Sivan, eldest first: {string.Join(", ", sivan6.Select(person => person.Key))}.");
        // The grid's months: civil, or Hebrew (13 Kislev 5787 is 23 November 2026; Kislev has 30 days that year).
        DateTime kislevStart = CalendarGrid.MonthStart(Day("2026-11-23"), true);
        Check(kislevStart == Day("2026-11-11") && CalendarGrid.Length(kislevStart, true) == 30 &&
              CalendarGrid.Next(kislevStart, true) == Day("2026-12-11") && CalendarGrid.Previous(kislevStart, true) == Day("2026-10-12") &&
              CalendarGrid.InMonth(Day("2026-12-10"), kislevStart, true) && !CalendarGrid.InMonth(Day("2026-12-11"), kislevStart, true) &&
              CalendarGrid.SameDay(Day("2026-11-23"), Day("2026-12-11"), true) == Day("2026-12-23"),
            $"Hebrew months of the grid: Kislev from {kislevStart:d}.");
        // Six weeks only when needed: August 2026 starts on a Saturday and has 31 days, so the 30th and 31st make a sixth week, in order.
        var august = CalendarGrid.Days(Day("2026-08-01"), false);
        Check(august.Length == 42 && august[0] == Day("2026-07-26") && august[6] == Day("2026-08-01") && august[36] == Day("2026-08-31") &&
              august.Zip(august.Skip(1)).All(pair => pair.Second == pair.First.AddDays(1)) && august.Count(day => day.Month == 8) == 31,
            $"A month that reaches a sixth week gets one: {string.Join(" ", august.Select(day => day.Day))}.");
        var november = CalendarGrid.Days(Day("2026-11-01"), false);
        Check(november.Length == 35 && november[0] == Day("2026-11-01") && november[34] == Day("2026-12-05"), "A month of five weeks shows five.");
        // Shevat 5787 begins on Shabbat (9 January 2027) and has 30 days: its 30th (7 February) is in a sixth week, after the 29th.
        DateTime shevatStart = CalendarGrid.MonthStart(Day("2027-01-09"), true);
        var shevat = CalendarGrid.Days(shevatStart, true);
        Check(shevatStart == Day("2027-01-09") && shevat.Length == 42 && shevat[6] == shevatStart && shevat[35] == Day("2027-02-07") &&
              shevat.Count(day => CalendarGrid.InMonth(day, shevatStart, true)) == 30,
            $"A Hebrew month in a sixth week keeps its days in order: {string.Join(" ", shevat.Select(day => day.Day))}.");
        Check(CalendarGrid.Days(kislevStart, true).Length == 35 && CalendarGrid.Days(kislevStart, true).Count(day => CalendarGrid.InMonth(day, kislevStart, true)) == 30,
            "A Hebrew month that fits shows all its days in five weeks.");
        Check(CalendarGrid.MonthStart(Day("2026-11-23"), false) == Day("2026-11-01") && CalendarGrid.Next(Day("2026-01-01"), false) == Day("2026-02-01") &&
              CalendarGrid.SameDay(Day("2026-01-31"), Day("2026-02-01"), false) == Day("2026-02-28") && CalendarGrid.Previous(Day("2026-01-01"), false) == Day("2025-12-01"),
            "Civil months of the grid, a shorter month ending on its last day.");
        var outside = DayDetailsBuilder.Cell(Day("2026-03-30"), month, Day("2026-04-02"), false, "English", null, text);
        Check(outside.OutsideMonth && outside.GregorianNumber == "30", "A day of another month is marked.");
        // 20 Tevet is the Rambam's and the Abir Yaakov's: with both hidden the day has no candle.
        var rambam = DayDetailsBuilder.Cell(Day("2026-01-09"), Day("2026-01-01"), Day("2026-01-01"), false, "English", null, text);
        Check(rambam.HasYahrzeit && rambam.Tooltip.Contains("Rambam") && !DayDetailsBuilder.Cell(Day("2026-01-09"), Day("2026-01-01"), Day("2026-01-01"), false, "English", new[] { "rambam", "abir_yaakov" }, text).HasYahrzeit,
            "A day with a yahrzeit is marked, unless it is hidden.");
        Check(DayDetailsBuilder.HebrewMonths(Day("2026-11-01"), "English") == "Heshvan – Kislev 5787" && DayDetailsBuilder.HebrewMonths(Day("2026-09-01"), "English") == "Elul 5786 – Tishri 5787" &&
            DayDetailsBuilder.HebrewMonths(Day("2026-03-01"), "русский") == "Адар – Нисан 5786", "The Hebrew months of a Gregorian month, with the turn of the year.");
        // All the cells of 42 days of a year: none fails, each has its numbers.
        int cells = 0;
        for (DateTime day = Day("2026-01-01"); day < Day("2027-03-01"); day = day.AddDays(1))
        {
            var cell = DayDetailsBuilder.Cell(day, new DateTime(day.Year, day.Month, 1), Day("2026-06-01"), day.Day % 2 == 0, "English", null, text);
            Check(cell.HebrewNumber.Length == 2 && cell.GregorianNumber == day.Day.ToString(), $"{day:yyyy-MM-dd}: the numbers of the cell.");
            cells++;
        }
        Console.WriteLine($"PASS: the cells of the month show both dates, the festival or portion, the day of rest and the yahrzeit, mark other months, and {cells} days in a row build without a failure.");
    }

    private static void CheckTree()
    {
        var root = YahrzeitNode.Build("English", "All", null);
        Check(root.IsChecked == true && root.Children.Count == Yahrzeits.Categories.Count && root.Children.All(group => group.IsChecked == true) &&
            root.Children.Sum(group => group.Children.Count) == Yahrzeits.All.Count && !root.UncheckedKeys().Any(), "Everything is checked when nothing is hidden.");
        int r = Yahrzeits.Categories.ToList().IndexOf("Rishonim");
        int rashi = root.Children[r].Children.FindIndex(person => person.Key == "rashi");
        int other = rashi == 0 ? 1 : 0;
        Check(root.Children[r].Text == "Rishonim" && rashi >= 0 && root.Children[r].Children[rashi].Text == "Rashi — 29 Tamuz", "A figure is shown with its name and day.");

        var partial = YahrzeitNode.Build("English", "All", new[] { "rashi" });
        var rishonim = partial.Children[r];
        Check(partial.IsChecked == null && rishonim.IsChecked == null && rishonim.Children[rashi].IsChecked == false && rishonim.Children[other].IsChecked == true && partial.Children[0].IsChecked == true &&
            partial.UncheckedKeys().SequenceEqual(new[] { "rashi" }), "Some hidden: the groups above them are partly checked, the others fully.");

        // A click on a figure, on a group, on everything; each announces the change once at the root, and the groups follow.
        int changes = 0;
        root.FigureChanged += (_, _) => changes++;
        root.Children[r].Children[rashi].IsChecked = false;
        Check(changes == 1 && root.Children[r].IsChecked == null && root.IsChecked == null && root.UncheckedKeys().SequenceEqual(new[] { "rashi" }), "Unchecking a figure.");
        root.Children[r].IsChecked = false;
        Check(changes == 2 && root.Children[r].Children.All(person => person.IsChecked == false) && root.UncheckedKeys().Count() == root.Children[r].Children.Count && root.IsChecked == null, "Unchecking a group unchecks its figures.");
        root.Children[r].IsChecked = null;
        Check(root.Children[r].IsChecked == false, "A group is never left in between by a click.");
        root.Children[r].Children[other].IsChecked = true;
        Check(root.Children[r].IsChecked == null && root.UncheckedKeys().Count() == root.Children[r].Children.Count - 1, "Checking one figure of an unchecked group leaves the group in between.");
        root.IsChecked = true;
        Check(root.UncheckedKeys().Count() == 0 && root.Children.All(group => group.IsChecked == true && group.Children.All(person => person.IsChecked == true)), "Checking everything checks every figure.");
        root.IsChecked = false;
        Check(root.UncheckedKeys().Count() == Yahrzeits.All.Count && root.IsChecked == false, "Unchecking everything unchecks every figure.");
        root.IsChecked = true;
        root.Children[0].Children[0].IsChecked = true;
        int before = changes;
        root.Children[0].Children[0].IsChecked = true;
        Check(changes == before, "Setting what already is announces nothing.");

        // The tree tells what changes of its nodes to show.
        var announced = new List<string>();
        var leaf = partial.Children[0].Children[0];
        leaf.PropertyChanged += (_, e) => announced.Add(e.PropertyName);
        partial.Children[0].IsChecked = false;
        Check(announced.Contains("IsChecked"), "A node announces that it was checked or unchecked.");
        Console.WriteLine("PASS: the tree of yahrzeits: groups follow their figures (all, none, some), a click on a group takes all or none, one change is announced once, the unchecked figures are what is saved.");
    }

    private static void CheckWindows(DirectoryInfo root, Dictionary<string, string> english)
    {
        string folder = Path.Combine(root.FullName, "UltraWinBar", "UI", "Clock", "Calendar", "Window");
        var windows = new[] { "CalendarWindow", "CalendarSettingsWindow" }.Select(name => (Name: name, Xaml: File.ReadAllText(Path.Combine(folder, name + ".xaml")), Code: File.ReadAllText(Path.Combine(folder, name + ".xaml.cs")) + (name == "CalendarWindow" ? File.ReadAllText(Path.Combine(folder, "CalendarWindow.Details.cs")) : ""))).ToArray();
        var used = new HashSet<string>();
        foreach (var (name, xaml, code) in windows)
        {
            foreach (Match handler in Regex.Matches(xaml, @"\b(?:Click|SelectionChanged|KeyDown|PreviewKeyDown)=""([A-Za-z0-9_]+)"""))
                Check(Regex.IsMatch(code, @"void\s+" + handler.Groups[1].Value + @"\s*\("), $"{name}.xaml names the handler {handler.Groups[1].Value}, which {name}.xaml.cs does not have.");
            foreach (Match key in Regex.Matches(xaml, @"\{DynamicResource ((?:calendar_|hebrew_place)[a-z_]*)\}")) used.Add(key.Groups[1].Value);
            foreach (Match key in Regex.Matches(code, @"Text\(""((?:calendar_|hebrew_place)[a-z_]*)""\)")) used.Add(key.Groups[1].Value);
            Check(xaml.Contains($"x:Class=\"UltraWinBar.{name}\"") && Regex.IsMatch(code, @"public partial class " + name + @"\s*:\s*Window"), $"{name}: the class of the window is declared both ways.");
        }
        // Above the month: the civil month at the left, the week's portion in the middle, the Hebrew months at the right; the
        // day's dates are not repeated in the details; the settings are a gear in the title bar, there is no Close button.
        string calendarXaml = windows[0].Xaml, calendarCode = windows[0].Code;
        int civil = calendarXaml.IndexOf("x:Name=\"MonthTitle\"", StringComparison.Ordinal), portion = calendarXaml.IndexOf("x:Name=\"PortionTitle\"", StringComparison.Ordinal),
            hebrew = calendarXaml.IndexOf("x:Name=\"HebrewMonthTitle\"", StringComparison.Ordinal);
        Check(civil > 0 && civil < portion && portion < hebrew && calendarCode.Contains("PortionTitle.Text = details.Portion") &&
              !calendarCode.Contains("Line(details.Heading") && !calendarCode.Contains("Line(details.HebrewDate") && !calendarCode.Contains("Line(details.Portion"),
            "The month row holds the civil month, the portion and the Hebrew months; the details do not repeat the day's dates.");
        // The month row is over the whole width and holds the chosen day's Hebrew date; the place is behind a globe.
        Check(calendarCode.Contains("MonthTitle.Text = DayDetailsBuilder.CivilDate(chosen)") && calendarCode.Contains("HebrewMonthTitle.Text = details.HebrewDate") &&
              calendarXaml.IndexOf("Grid.ColumnSpan=\"2\"", StringComparison.Ordinal) < civil &&
              calendarCode.Contains("TimesHeading(details.Place, details.Chanukah)") && calendarCode.Contains("\"\\uE774\"") && !calendarCode.Contains("Line(details.Place"),
            "The month row spans the window with the chosen day's civil and Hebrew dates, and the place of the times is in the globe's popup.");
        Check(calendarXaml.Contains("Content=\"&#xE713;\"") && !calendarXaml.Contains("Content=\"{DynamicResource calendar_close}\"") && !calendarXaml.Contains("IsCancel=\"True\""),
            "The calendar's settings are a gear in the title bar and it has no Close button below.");
        // A click on the date closes only a calendar in sight; one under other windows is brought up over them.
        Check(calendarCode.Contains("&& !IsCovered(handle))") && calendarCode.Contains("shown.Topmost = true;") && calendarCode.Contains("shown.Topmost = false;"),
            "A calendar under other windows is raised by a click on the date, not closed.");
        // A double click on the Hebrew date is a click: no system date and time settings, and its second click does not close.
        string clockCode = File.ReadAllText(Path.Combine(root.FullName, "UltraWinBar", "UI", "Clock", "Clock.xaml.cs"));
        int doubleClick = clockCode.IndexOf("private void Clock_OnMouseDoubleClick", StringComparison.Ordinal);
        Check(doubleClick > 0 && clockCode.IndexOf("IsOverHebrewDate()", doubleClick, StringComparison.Ordinal) > 0 &&
              clockCode.IndexOf("IsOverHebrewDate()", doubleClick, StringComparison.Ordinal) < clockCode.IndexOf("timedate.cpl", doubleClick, StringComparison.Ordinal) &&
              clockCode.Contains("CalendarWindow.ShowSingle(this, toggle: _pressClickCount < 2)") && calendarCode.Contains("clock != null && toggle && here"),
            "A double click on the Hebrew date shows the calendar like a click and never opens the system's date and time settings.");
        // The calendar is made ahead (hover over the clock, idle after the start, closing of one) and kept far off the screen, shown and
        // rendered; a click takes it and moves it to its place; one of another day is not shown.
        Check(calendarCode.Contains("public static void Prepare(FrameworkElement clock = null)") && calendarCode.Contains("shown = prepared ?? new CalendarWindow();") &&
              calendarCode.Contains("prepared.madeOn != DateTime.Today") && clockCode.Contains("MouseEnter += (_, _) => PrepareCalendar();") &&
              clockCode.Contains("new Action(() => CalendarWindow.Prepare(this))"),
            "The calendar is prepared before the click and a stale one (made on another day) is not shown.");
        // The place: a popup above the globe, right-aligned to it; shown on hover, hidden on leave, pinned and unpinned by clicks.
        Check(calendarCode.Contains("PlacementMode.Custom") && calendarCode.Contains("new Point(targetSize.Width - popupSize.Width, -popupSize.Height - 4)") &&
              calendarCode.Contains("globe.MouseEnter += (_, _) => popup.IsOpen = true;") && calendarCode.Contains("if (!pinned) popup.IsOpen = false;") &&
              calendarCode.Contains("popup.IsOpen = pinned;") && calendarCode.Contains("Deactivated -= away;"),
            "The place's popup stands over the globe inside the calendar, follows the pointer, and a second click hides it.");
        // The cells: the portion as an accent badge, the special days as blocks by kind, the civil date muted.
        // The candle (and the Omer's tree of the sefirot) are in a dictionary shared with the clock.
        string icons = File.ReadAllText(Path.Combine(root.FullName, "UltraWinBar", "UI", "Clock", "Calendar", "CalendarIcons.xaml"));
        Check(calendarXaml.Contains("x:Name=\"PortionBadge\"") && calendarXaml.Contains("ItemsSource=\"{Binding Events}\"") &&
              calendarXaml.Contains("<DataTrigger Binding=\"{Binding Kind}\" Value=\"YomTov\">") && calendarXaml.Contains("x:Name=\"YahrzeitCandle\"") && icons.Contains("<RadialGradientBrush"),
            "The cells show the portion, the special days and the yahrzeits as blocks, not plain text.");
        Check(icons.Contains("x:Key=\"YahrzeitCandleIcon\"") && icons.Contains("x:Shared=\"False\"") && calendarXaml.Contains("CalendarIcons.xaml") && calendarCode.Contains("FindResource(\"YahrzeitCandleIcon\")"),
            "Each yahrzeit of the day is listed after a memorial candle.");
        // The counting of the Omer: 16 Nisan is day 1, Lag BaOmer day 33, 5 Sivan day 49; Pesach's first day and Shavuot are
        // outside it. The calendar shows it as a card; the clock puts the tree of the sefirot with the day, and a candle on a yahrzeit.
        Check(JewishCalendar.OmerDay(Day("2026-04-02")) == 0 && JewishCalendar.OmerDay(Day("2026-04-03")) == 1 && JewishCalendar.OmerDay(Day("2026-05-05")) == 33 &&
              JewishCalendar.OmerDay(Day("2026-05-21")) == 49 && JewishCalendar.OmerDay(Day("2026-05-22")) == 0 && JewishCalendar.OmerDay(Day("2026-11-23")) == 0,
            "The days of the Omer run from 16 Nisan (1) to 5 Sivan (49).");
        // In a leap year (5787: Adar I and Adar II) the count still starts on 16 Nisan: 23 April 2027 to 10 June 2027.
        Check(JewishCalendar.OmerDay(Day("2027-04-22")) == 0 && JewishCalendar.OmerDay(Day("2027-04-23")) == 1 && JewishCalendar.OmerDay(Day("2027-05-07")) == 15 &&
              JewishCalendar.OmerDay(Day("2027-05-08")) == 16 && JewishCalendar.OmerDay(Day("2027-06-10")) == 49 && JewishCalendar.OmerDay(Day("2027-06-11")) == 0,
            "In a leap year the Omer runs from 16 Nisan to 5 Sivan too, with 30 Nisan day 15 and 1 Iyar day 16.");
        // Every day of the count once: 49 days in a row, numbered 1 to 49, and 49 different sefirot.
        var omerDays = Enumerable.Range(0, 60).Select(offset => JewishCalendar.OmerDay(Day("2026-03-30").AddDays(offset))).Where(day => day > 0).ToList();
        Check(omerDays.SequenceEqual(Enumerable.Range(1, 49)) &&
              Enumerable.Range(1, 49).Select(day => JewishCalendar.OmerSefira(day, "English")).Distinct().Count() == 49 &&
              JewishCalendar.OmerSefira(7, "English") == "Malchut she'b'Chesed" && JewishCalendar.OmerSefira(8, "English") == "Chesed she'b'Gevurah" &&
              JewishCalendar.OmerSefira(2, "עברית") == "גבורה שבחסד" && JewishCalendar.OmerSefira(50, "English") == "",
            "The count has each day once and each pairing of the sefirot once.");
        // The marks by the clock's weekday: a candle for a yahrzeit that is shown, the Omer's day; after sunset the next day's.
        var lag = DayDetailsBuilder.MarksOf(Day("2026-05-05"), new List<string>());
        var lagHidden = DayDetailsBuilder.MarksOf(Day("2026-05-05"), Yahrzeits.On(Day("2026-05-05")).Select(person => person.Key).ToList());
        // 11 Kislev has no yahrzeit (14 Kislev, the earlier choice, has Reuven's).
        var plain = DayDetailsBuilder.MarksOf(Day("2026-11-21"), null);
        Check(lag.Yahrzeit && lag.Omer == 33 && !lagHidden.Yahrzeit && lagHidden.Omer == 33 && !plain.Yahrzeit && plain.Omer == 0,
            "The clock's marks: a candle unless every yahrzeit of the day is hidden, the Omer's day apart from it.");
        // Jerusalem, 2 April 2026 (15 Nisan): by day no count yet; after its sunset the Hebrew day is 16 Nisan, day 1.
        HebrewDayNow noon = HebrewDayClock.Now(new DateTime(2026, 4, 2, 9, 0, 0, DateTimeKind.Utc), Jerusalem);
        HebrewDayNow evening = HebrewDayClock.Now(new DateTime(2026, 4, 2, 18, 0, 0, DateTimeKind.Utc), Jerusalem);
        Check(DayDetailsBuilder.MarksOf(noon.Day, null).Omer == 0 && evening.AfterSunset && DayDetailsBuilder.MarksOf(evening.Day, null).Omer == 1,
            $"After sunset the clock shows the count of the night that has begun: {noon.Day:d} / {evening.Day:d}.");
        // The sefira of the day within the week's; the cell carries the day and its line; the place says Israel or the diaspora.
        Check(JewishCalendar.OmerSefira(1, "English") == "Chesed she'b'Chesed" && JewishCalendar.OmerSefira(2, "English") == "Gevurah she'b'Chesed" &&
              JewishCalendar.OmerSefira(33, "English") == "Hod she'b'Hod" && JewishCalendar.OmerSefira(49, "русский") == "Малхут ше-бе-Малхут" &&
              JewishCalendar.OmerSefira(0, "English") == "",
            "The sefirot of the Omer: the day's within the week's.");
        var englishText = EnglishStrings(root);
        Func<string, string> Text = key => englishText[key];
        var lagBaomer = DayDetailsBuilder.Cell(Day("2026-05-05"), Day("2026-05-01"), Day("2026-05-05"), false, "English", new List<string>(), Text);
        Check(lagBaomer.HasOmer && lagBaomer.Omer == 33 && lagBaomer.OmerText.EndsWith("Hod she'b'Hod") &&
              !DayDetailsBuilder.Cell(Day("2026-11-23"), Day("2026-11-01"), Day("2026-11-23"), false, "English", new List<string>(), Text).HasOmer &&
              calendarXaml.Contains("Visibility=\"{Binding HasOmer, Converter={StaticResource OmerVisibility}}\"") && !calendarXaml.Contains("<Border.ToolTip>"),
            $"A cell of the Omer has its day and the tree of the sefirot by the candle's place (the cell has no popup): {lagBaomer.OmerText}.");
        Check(calendarCode.Contains("JewishCalendar.OmerDay(chosen)") && calendarCode.Contains("Text(\"calendar_omer\")") && clockCode.Contains("DayDetailsBuilder.MarksOf(hebrewDay.Day, Settings.Instance.HiddenYahrzeits)") && icons.Contains("x:Key=\"OmerIcon\""),
            "The calendar has an Omer card; the clock shows the Omer's day with the tree of the sefirot and a candle on a yahrzeit.");
        Check(calendarXaml.Contains("x:Name=\"ShadeLayer\"") && calendarXaml.Contains("Value=\"#33FFFFFF\"") && calendarXaml.Contains("Value=\"#33FB7185\"") && calendarXaml.Contains("Value=\"#33000000\"") &&
              calendarXaml.IndexOf("Binding=\"{Binding MajorFast}\"", StringComparison.Ordinal) > calendarXaml.IndexOf("Value=\"NineDays\"", StringComparison.Ordinal) &&
              calendarXaml.IndexOf("Binding=\"{Binding MajorFast}\"", StringComparison.Ordinal) < calendarXaml.IndexOf("Binding=\"{Binding IsToday}\"", StringComparison.Ordinal),
            "The cell has a layer of fill over its own, and the black frame of the big fasts comes after the Nine Days' and before today's.");
        // Hanukkah 5787: 25 Kislev is 5 December 2026 (a Shabbat), 2 Tevet (day 8) 12 December; a full Kislev of 30 days.
        Check(JewishCalendar.ChanukahCandles(Day("2026-12-04")) == 0 && JewishCalendar.ChanukahCandles(Day("2026-12-05")) == 1 &&
              JewishCalendar.ChanukahCandles(Day("2026-12-10")) == 6 && JewishCalendar.ChanukahCandles(Day("2026-12-11")) == 7 &&
              JewishCalendar.ChanukahCandles(Day("2026-12-12")) == 8 && JewishCalendar.ChanukahCandles(Day("2026-12-13")) == 0 &&
              JewishCalendar.ChanukahCandles(Day("2026-11-23")) == 0 && JewishCalendar.ChanukahCandles(Day("2027-01-10")) == 0,
            "The days of Hanukkah have 1 to 8 candles from 25 Kislev.");
        // 5790 has a Kislev of 29 days: 25 Kislev is 2 December 2029 and day 8 is 3 Tevet, 9 December.
        var short5790 = Enumerable.Range(0, 12).Select(offset => JewishCalendar.ChanukahCandles(Day("2029-11-30").AddDays(offset))).ToList();
        Check(short5790.SequenceEqual(new[] { 0, 0, 1, 2, 3, 4, 5, 6, 7, 8, 0, 0 }), $"With a short Kislev Hanukkah ends on 3 Tevet: {string.Join(",", short5790)}.");
        // The evening of a civil date: Friday 4 December 2026 has the first candle (lit before the Shabbat), the cell says so.
        var friday = DayDetailsBuilder.Cell(Day("2026-12-04"), Day("2026-12-01"), Day("2026-12-04"), false, "English", new List<string>(), Text);
        var lastDay = DayDetailsBuilder.Cell(Day("2026-12-12"), Day("2026-12-01"), Day("2026-12-04"), false, "English", new List<string>(), Text);
        Check(DayDetailsBuilder.ChanukahTonight(Day("2026-12-04")) == 1 && DayDetailsBuilder.ChanukahTonight(Day("2026-12-11")) == 8 &&
              DayDetailsBuilder.ChanukahTonight(Day("2026-12-12")) == 0 && friday.HasChanukah && friday.Chanukah == 1 && !lastDay.HasChanukah,
            "A day shows the candles of its evening: the first on the evening of 24 Kislev, none on the last day.");
        // The clock: by day and after sunset (before midnight) the same evening's candles, from the civil date.
        HebrewDayNow candleNoon = HebrewDayClock.Now(new DateTime(2026, 12, 6, 9, 0, 0, DateTimeKind.Utc), Jerusalem);
        HebrewDayNow candleEvening = HebrewDayClock.Now(new DateTime(2026, 12, 6, 18, 0, 0, DateTimeKind.Utc), Jerusalem);
        Check(DayDetailsBuilder.ChanukahTonight(candleNoon.Civil ?? candleNoon.Day) == 3 && candleEvening.AfterSunset &&
              DayDetailsBuilder.ChanukahTonight(candleEvening.Civil ?? candleEvening.Day) == 3,
            "The clock shows the candles of this evening by day and after sunset.");
        Check(clockCode.Contains("DayDetailsBuilder.ChanukahTonight(hebrewDay.Civil ?? hebrewDay.Day)") && icons.Contains("x:Key=\"ChanukiahIcon\"") &&
              calendarXaml.Contains("Visibility=\"{Binding HasChanukah, Converter={StaticResource OmerVisibility}}\"") &&
              File.ReadAllText(Path.Combine(root.FullName, "UltraWinBar", "UI", "Clock", "Clock.xaml")).Split("{DynamicResource ChanukiahIcon}").Length == 3,
            "The clock (both layouts) and the cells show a hanukkiah with the number of candles.");
        // Eclipses 1900-2300 by Meeus, against NASA's catalogue: the moment of the greatest eclipse (UTC) and the kind.
        foreach (var (when, solar, kind) in new[]
        {
            ("1900-05-28 14:53", true, EclipseKind.Total), ("1900-11-22 07:20", true, EclipseKind.Annular), ("1999-08-11 11:03", true, EclipseKind.Total),
            ("2017-08-21 18:25", true, EclipseKind.Total), ("2023-04-20 04:17", true, EclipseKind.Hybrid), ("2023-10-14 18:00", true, EclipseKind.Annular),
            ("2025-03-29 10:47", true, EclipseKind.Partial), ("2022-11-08 10:59", false, EclipseKind.Total), ("2023-10-28 20:14", false, EclipseKind.Partial),
            ("2023-05-05 17:23", false, EclipseKind.Penumbral), ("2299-06-28 13:16", true, EclipseKind.Total),
        })
        {
            DateTime moment = DateTime.ParseExact(when, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            var match = Eclipses.All.FirstOrDefault(eclipse => eclipse.Solar == solar && Math.Abs((eclipse.Utc - moment).TotalMinutes) <= 3);
            Check(match != null && match.Kind == kind, $"The eclipse of {when} UTC ({(solar ? "solar" : "lunar")}, {kind}): {(match == null ? "not found" : match.Kind + " at " + match.Utc.ToString("HH:mm", CultureInfo.InvariantCulture))}.");
        }
        // 2001-2100: NASA counts 224 eclipses of the sun and 228 of the moon (Meeus misses a few marginal penumbral ones).
        var century = Eclipses.All.Where(eclipse => eclipse.Utc.Year >= 2001 && eclipse.Utc.Year <= 2100).ToList();
        int solarCount = century.Count(eclipse => eclipse.Solar), lunarCount = century.Count(eclipse => !eclipse.Solar);
        Check(solarCount == 224 && lunarCount >= 224 && lunarCount <= 228 && Eclipses.All.First().Utc.Year == 1900 && Eclipses.All.Last().Utc.Year == 2300,
            $"Eclipses of the 21st century: {solarCount} solar, {lunarCount} lunar; 1900 to 2300 covered.");
        // A day with an eclipse by the place's clocks: the cell shows its sign, the tooltip and the details name it.
        var bloodMoon = DayDetailsBuilder.Cell(Day("2022-11-08"), Day("2022-11-01"), Day("2022-11-08"), false, "English", new List<string>(), Text, Jerusalem);
        var sunDay = DayDetailsBuilder.Cell(Day("2017-08-21"), Day("2017-08-01"), Day("2017-08-21"), false, "English", new List<string>(), Text, Jerusalem);
        Check(bloodMoon.LunarEclipse && !bloodMoon.SolarEclipse && bloodMoon.Tooltip.Contains("Likui Levana — total lunar eclipse") &&
              sunDay.SolarEclipse && sunDay.Tooltip.Contains("Likui Chama — total solar eclipse") &&
              !DayDetailsBuilder.Cell(Day("2022-11-09"), Day("2022-11-01"), Day("2022-11-08"), false, "English", new List<string>(), Text, Jerusalem).LunarEclipse,
            $"A day of an eclipse is marked in its cell and named in its tooltip: {bloodMoon.Tooltip.Replace(Environment.NewLine, " / ")}.");
        // The total eclipse of the moon of 8 November 2022 (10:59 UTC): midday in Jerusalem, before sunrise in New York.
        var newYork = new HebrewPlace { Name = "New York", Country = "United States", CountryCode = "US", Latitude = 40.7128, Longitude = -74.006, TimeZoneId = "America/New_York" };
        var seen = DayDetailsBuilder.Describe(Day("2022-11-08"), newYork, "English", null, Text).Eclipses;
        var unseen = DayDetailsBuilder.Describe(Day("2022-11-08"), Jerusalem, "English", null, Text).Eclipses;
        Check(seen.Count == 1 && seen[0].Name == "Likui Levana" && seen[0].Text.Contains("total lunar eclipse") && seen[0].Text.EndsWith("visible here") &&
              unseen.Count == 1 && unseen[0].Text.EndsWith("not visible here") && Sun.Altitude(new DateTime(2022, 11, 8, 10, 59, 0, DateTimeKind.Utc), 31.778, 35.235) > 30,
            $"An eclipse of the moon is seen where the moon is up: New York {seen.FirstOrDefault()?.Text}; Jerusalem {unseen.FirstOrDefault()?.Text}.");
        Check(icons.Contains("x:Key=\"SolarEclipseIcon\"") && icons.Contains("x:Key=\"LunarEclipseIcon\"") &&
              calendarXaml.Contains("Visibility=\"{Binding SolarEclipse, Converter={StaticResource OmerVisibility}}\"") &&
              calendarCode.Contains("foreach (EclipseLine eclipse in details.Eclipses ?? Array.Empty<EclipseLine>())"),
            "The cells and the details show the eclipses with their signs.");
        // The actual new and full moons (Meeus ch. 49) against published moments (UTC, to the minute): within two minutes.
        foreach (var (when, full) in new[]
        {
            ("2000-01-06 18:14", false), ("2000-01-21 04:40", true), ("2017-08-21 18:30", false), ("2018-01-31 13:27", true),
            ("2022-11-08 11:02", true), ("2024-04-08 18:21", false),
        })
        {
            DateTime moment = DateTime.ParseExact(when, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            var near = MoonPhases.All.Where(phase => phase.Full == full).OrderBy(phase => Math.Abs((phase.Utc - moment).TotalSeconds)).First();
            Check(Math.Abs((near.Utc - moment).TotalMinutes) <= 2, $"The {(full ? "full" : "new")} moon of {when} UTC: computed {near.Utc:yyyy-MM-dd HH:mm:ss}.");
        }
        var phasesOfCentury = MoonPhases.All.Where(phase => phase.Utc.Year >= 2001 && phase.Utc.Year <= 2100).ToList();
        int newMoons = phasesOfCentury.Count(phase => !phase.Full), fullMoons = phasesOfCentury.Count(phase => phase.Full);
        Check(newMoons >= 1236 && newMoons <= 1238 && fullMoons >= 1236 && fullMoons <= 1238 && MoonPhases.All.First().Utc.Year == 1900 && MoonPhases.All.Last().Utc.Year == 2300 &&
              MoonPhases.All.Zip(MoonPhases.All.Skip(1)).All(pair => pair.First.Full != pair.Second.Full && (pair.Second.Utc - pair.First.Utc).TotalDays > 13.5 && (pair.Second.Utc - pair.First.Utc).TotalDays < 16.0),
            $"A century has about 1237 new and 1237 full moons, alternating about a fortnight apart: {newMoons} and {fullMoons}.");
        // An eclipse of the sun is at a new moon and one of the moon's at a full moon: within the hour, for all 1900-2300.
        var apart = Eclipses.All.Select(eclipse => MoonPhases.All.Where(phase => phase.Full == !eclipse.Solar).Min(phase => Math.Abs((phase.Utc - eclipse.Utc).TotalHours))).Max();
        Check(apart < 1.0, $"Every eclipse is within an hour of its new or full moon: the widest gap is {apart:0.00} hours.");
        // The cell and the times of the day: 8 November 2022 was a full moon at 11:02 UTC (13:02 in Jerusalem, between the
        // earliest and the latest time for the afternoon prayer); 8 April 2024 a new moon at 18:21 UTC (21:21 in Jerusalem, after nightfall).
        var fullMoonDay = DayDetailsBuilder.Cell(Day("2022-11-08"), Day("2022-11-01"), Day("2022-11-08"), false, "English", new List<string>(), Text, Jerusalem);
        var newMoonDay = DayDetailsBuilder.Cell(Day("2024-04-08"), Day("2024-04-01"), Day("2024-04-08"), false, "English", new List<string>(), Text, Jerusalem);
        var plainDay = DayDetailsBuilder.Cell(Day("2022-11-09"), Day("2022-11-01"), Day("2022-11-08"), false, "English", new List<string>(), Text, Jerusalem);
        Check(fullMoonDay.FullMoon && !fullMoonDay.NewMoon && fullMoonDay.Tooltip.Contains("Milui HaLevana — ") && newMoonDay.NewMoon && !newMoonDay.FullMoon &&
              newMoonDay.Tooltip.Contains("Molad Emet — ") && !plainDay.NewMoon && !plainDay.FullMoon,
            $"A day of a new or full moon is marked in its cell and tooltip: {fullMoonDay.Tooltip.Replace(Environment.NewLine, " / ")}.");
        var fullTimes = DayDetailsBuilder.Describe(Day("2022-11-08"), Jerusalem, "English", null, Text).Times;
        int fullAt = fullTimes.ToList().FindIndex(time => time.Moon == 2);
        Check(fullAt > 0 && fullTimes[fullAt].Name == "Milui HaLevana" && fullTimes[fullAt - 1].Name == Zmanim.NameOf(Zman.MinchaGedola, "English") &&
              fullTimes[fullAt + 1].Name == Zmanim.NameOf(Zman.MinchaKetana, "English") && fullTimes.Count(time => time.Moon != 0) == 1,
            $"The full moon stands among the times of the day where it falls: {string.Join(" | ", fullTimes.Select(time => time.Name + " " + time.Time))}.");
        var newTimes = DayDetailsBuilder.Describe(Day("2024-04-08"), Jerusalem, "English", null, Text).Times;
        int newAt = newTimes.ToList().FindIndex(time => time.Moon == 1);
        Check(newAt > 0 && newTimes[newAt].Name == "Molad Emet" && newTimes[newAt + 1].Name == Zmanim.NameOf(Zman.ChatzotHaLayla, "English") &&
              newTimes.ToList().FindIndex(time => time.Name == Zmanim.NameOf(Zman.Tzeit, "English")) < newAt &&
              !DayDetailsBuilder.Describe(Day("2022-11-09"), Jerusalem, "English", null, Text).Times.Any(time => time.Moon != 0),
            $"The new moon of the evening comes after nightfall and before midnight: {string.Join(" | ", newTimes.Select(time => time.Name + " " + time.Time))}.");
        Check(icons.Contains("x:Key=\"NewMoonIcon\"") && icons.Contains("x:Key=\"FullMoonIcon\"") &&
              calendarXaml.Contains("Visibility=\"{Binding NewMoon, Converter={StaticResource OmerVisibility}}\"") &&
              calendarXaml.Contains("Visibility=\"{Binding FullMoon, Converter={StaticResource OmerVisibility}}\"") &&
              calendarCode.Contains("time.Moon == 2 ? \"FullMoonIcon\" : \"NewMoonIcon\""),
            "The cells and the times of the day show the new and full moon with their signs.");
        // The signs of the eclipses and of the new and full moon are in the bottom row, at the right of the civil date; the top
        // row (the candle, the Omer, Hanukkah) and the Hebrew month at its right have none, so they never run into each other.
        int bottomRow = calendarXaml.IndexOf("<DockPanel Grid.Row=\"2\">", StringComparison.Ordinal), bottomEnd = calendarXaml.IndexOf("</DockPanel>", bottomRow, StringComparison.Ordinal);
        int topRow = calendarXaml.IndexOf("x:Name=\"YahrzeitCandle\"", StringComparison.Ordinal), topEnd = calendarXaml.IndexOf("Text=\"{Binding HebrewLabel}\"", topRow, StringComparison.Ordinal);
        string bottomXaml = calendarXaml.Substring(bottomRow, bottomEnd - bottomRow), topXaml = calendarXaml.Substring(topRow, topEnd - topRow);
        string[] phaseIcons = { "SolarEclipseIcon", "LunarEclipseIcon", "NewMoonIcon", "FullMoonIcon" };
        Check(bottomRow > 0 && phaseIcons.All(icon => bottomXaml.Contains("{DynamicResource " + icon + "}") && !topXaml.Contains(icon)) &&
              bottomXaml.IndexOf("DockPanel.Dock=\"Right\"", StringComparison.Ordinal) < bottomXaml.IndexOf("Text=\"{Binding GregorianLabel}\"", StringComparison.Ordinal),
            "The eclipse and moon signs stand at the bottom right of a cell, beside the civil date, not in the top row.");
        // The Hebrew names of the new and full moon: in the language files in Hebrew (and Cyrillic) letters too.
        var russianStrings = Strings(Path.Combine(root.FullName, "UltraWinBar", "Assets", "Languages", "Group06", "русский.xaml"));
        var hebrewStrings = Strings(Path.Combine(root.FullName, "UltraWinBar", "Assets", "Languages", "Group06", "עברית.xaml"));
        Check(Text("calendar_moon_new") == "Molad Emet" && Text("calendar_moon_full") == "Milui HaLevana" &&
              russianStrings["calendar_moon_new"] == "Молад эмет" && russianStrings["calendar_moon_full"] == "Милуй ха-левана" &&
              hebrewStrings["calendar_moon_new"] == "מולד אמיתי" && hebrewStrings["calendar_moon_full"] == "מילוי הלבנה",
            "The new moon is the true molad and the full moon the milui halevana, in the languages' own letters.");
        // The times of the day have no brackets and no explanations: the names are the Hebrew ones as they are said, in every language file too.
        char[] roundBrackets = { '(', ')', '（', '）' };
        var bracketed = new List<string>();
        foreach (string languageFile in Directory.GetFiles(Path.Combine(root.FullName, "UltraWinBar", "Assets", "Languages"), "*.xaml", SearchOption.AllDirectories))
        {
            var fileStrings = Strings(languageFile);
            foreach (string key in new[] { "calendar_candles_after_dark", "calendar_havdalah", "calendar_moon_new", "calendar_moon_full" })
                if (fileStrings.TryGetValue(key, out string fileValue) && fileValue.IndexOfAny(roundBrackets) >= 0) bracketed.Add(Path.GetFileName(languageFile) + ":" + key);
        }
        foreach (Zman zman in Enum.GetValues<Zman>())
            foreach (string zmanLanguage in new[] { "English", "русский", "עברית" })
                if (Zmanim.NameOf(zman, zmanLanguage).IndexOfAny(roundBrackets) >= 0) bracketed.Add(zmanLanguage + ":" + zman);
        Check(bracketed.Count == 0 && Zmanim.NameOf(Zman.Alot, "English") == "Alot HaShachar" && Zmanim.NameOf(Zman.MinchaGedola, "English") == "Mincha Gedola" &&
              Zmanim.NameOf(Zman.Alot, "русский") == "Алот а-шахар" && Text("calendar_havdalah") == "Havdalah" && Text("calendar_candles_after_dark") == "Candle lighting after nightfall",
            $"The names of the times are transliterations without brackets in every language; with brackets: {string.Join(", ", bracketed)}.");
        // The changes between the summer and the winter prayers. Shemini Atzeret 5787 is 3 October 2026, Pesach 2 April 2026 (a Thursday).
        bool Changes(string date, bool israel, params PrayerChange[] expected) => JewishCalendar.PrayerChangesOn(Day(date), israel).SequenceEqual(expected);
        Check(Changes("2026-10-03", false, PrayerChange.MashivHaruach) && Changes("2026-10-03", true, PrayerChange.MashivHaruach) &&
              Changes("2026-10-02", false) && Changes("2026-10-04", false) && Changes("2026-04-01", false) && Changes("2026-04-01", true) &&
              Changes("2026-04-02", false, PrayerChange.MoridHatal),
            "Mashiv HaRuach from Shemini Atzeret, Morid HaTal from Pesach; nothing on the eve of Pesach (its Mincha still asks for rain).");
        // V'ten Bracha: from the first weekday Ma'ariv after the first day of Pesach: in Israel that of 15 Nisan's evening (told on the
        // 15th, with Morid HaTal), elsewhere that of the 16th's, and when the 16th is a Friday the Shabbat has no blessing of the years,
        // so Motzei Shabbat (2026: Friday 3 April, so Saturday 4 April; 2025: Pesach on Sunday 13 April, so Monday 14 April).
        Check(Changes("2026-04-02", true, PrayerChange.MoridHatal, PrayerChange.VetenBracha) && Changes("2026-04-03", true) && Changes("2026-04-04", true) &&
              Changes("2026-04-03", false) && Changes("2026-04-04", false, PrayerChange.VetenBracha) && Changes("2026-04-05", false) &&
              Changes("2025-04-13", true, PrayerChange.MoridHatal, PrayerChange.VetenBracha) && Changes("2025-04-14", false, PrayerChange.VetenBracha) &&
              Changes("2025-04-13", false, PrayerChange.MoridHatal) && Changes("2025-04-14", true),
            "V'ten Bracha begins at the Ma'ariv that ends the first day of Pesach in Israel and the second elsewhere, not on a Friday evening.");
        // V'ten Tal U'Matar: in Israel from the evening that begins 7 Cheshvan (7 Cheshvan 5787 is 18 October 2026).
        Check(Changes("2026-10-17", true, PrayerChange.VetenTal) && Changes("2026-10-18", true) && Changes("2026-10-17", false),
            "In Israel V'ten Tal U'Matar begins on the evening before 7 Cheshvan, not elsewhere.");
        // Outside Israel: the evening of 4 December, of 5 December in the year before a leap year (2023 and 2027), a day later after 2100;
        // 4 December 2026 is a Friday, so the first weekday Ma'ariv is Saturday's.
        var vetenTal = new[] { 2022, 2023, 2024, 2025, 2026, 2027, 2028, 2099, 2100, 2103 }.Select(year => JewishCalendar.VetenTalInDiaspora(year).ToString("MM-dd")).ToArray();
        Check(vetenTal.SequenceEqual(new[] { "12-04", "12-05", "12-04", "12-04", "12-04", "12-05", "12-04", "12-05", "12-05", "12-06" }) &&
              Changes("2025-12-04", false, PrayerChange.VetenTal) && Changes("2025-12-04", true) && Changes("2026-12-04", false) && Changes("2026-12-05", false, PrayerChange.VetenTal) &&
              Changes("2026-12-05", true) && Changes("2027-12-05", false, PrayerChange.VetenTal) && Changes("2027-12-04", false),
            $"Outside Israel V'ten Tal U'Matar begins on the evening of 4 December, of the 5th before a leap year, later when it is a Friday: {string.Join(" ", vetenTal)}.");
        var morid = DayDetailsBuilder.Cell(Day("2026-04-02"), Day("2026-04-01"), Day("2026-04-02"), false, "English", new List<string>(), Text, Jerusalem);
        var moridIsrael = DayDetailsBuilder.Cell(Day("2026-04-02"), Day("2026-04-01"), Day("2026-04-02"), true, "English", new List<string>(), Text, Jerusalem);
        var mashiv = DayDetailsBuilder.Cell(Day("2026-10-03"), Day("2026-10-01"), Day("2026-10-03"), false, "English", new List<string>(), Text, Jerusalem);
        var winterDetails = DayDetailsBuilder.Describe(Day("2026-12-05"), London, "English", null, Text).Prayer;
        var summerDetails = DayDetailsBuilder.Describe(Day("2026-04-04"), London, "English", null, Text).Prayer;
        var moridDetails = DayDetailsBuilder.Describe(Day("2026-04-02"), London, "English", null, Text).Prayer;
        var moridIsraelDetails = DayDetailsBuilder.Describe(Day("2026-04-02"), Jerusalem, "English", null, Text).Prayer;
        Check(morid.Prayer == "Morid HaTal" && !morid.PrayerWinter && morid.HasPrayer && moridIsrael.Prayer == "Morid HaTal · V'ten Bracha" && !moridIsrael.PrayerWinter &&
              mashiv.Prayer == "Mashiv HaRuach UMorid HaGeshem" && mashiv.PrayerWinter &&
              !DayDetailsBuilder.Cell(Day("2026-04-03"), Day("2026-04-01"), Day("2026-04-02"), false, "English", new List<string>(), Text, Jerusalem).HasPrayer &&
              winterDetails != null && winterDetails.Winter && winterDetails.Text == "To winter prayers: V'ten Tal U'Matar (from Ma'ariv tonight)" &&
              summerDetails != null && !summerDetails.Winter && summerDetails.Text == "To summer prayers: V'ten Bracha (from Ma'ariv tonight)" &&
              moridDetails != null && moridDetails.Text == "To summer prayers: Morid HaTal (from Musaf) — in the Ashkenazi rite outside Israel nothing is said" &&
              moridIsraelDetails != null && moridIsraelDetails.Text == "To summer prayers: Morid HaTal (from Musaf)" + Environment.NewLine + "To summer prayers: V'ten Bracha (from Ma'ariv tonight)" &&
              DayDetailsBuilder.Describe(Day("2026-12-04"), London, "English", null, Text).Prayer == null,
            $"A day of a change of prayers names it in its cell and its details: {winterDetails?.Text} / {summerDetails?.Text} / {moridDetails?.Text} / {moridIsraelDetails?.Text}.");
        Check(calendarXaml.Contains("x:Name=\"PrayerChip\"") && calendarXaml.Contains("Visibility=\"{Binding HasPrayer, Converter={StaticResource OmerVisibility}}\"") &&
              calendarXaml.Contains("<DataTrigger Binding=\"{Binding PrayerWinter}\" Value=\"False\">") && calendarCode.Contains("details.Prayer.Winter ?") &&
              calendarCode.Contains("if (day.Events.Count > 0 || details.Rest != null || details.Prayer != null)"),
            "A change of prayers is a block of its own in the cell and in the day's card: blue for the winter, orange for the summer.");
        // Candles: 40 minutes before sunset in Jerusalem and its neighbourhood (Bethlehem is 8 km away), 18 elsewhere (Tel Aviv, London).
        TimeSpan CandleBeforeSunset(HebrewPlace place)
        {
            var times = DayDetailsBuilder.Describe(Day("2026-11-20"), place, "English", null, Text).Times;
            var us = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            return DateTime.Parse(times.First(line => line.Name == "Shkiah").Time, us) - DateTime.Parse(times.First(line => line.Rest).Time, us);
        }
        Check(Zmanim.CandleLightingMinutesAt(31.778, 35.235) == 40 && Zmanim.CandleLightingMinutesAt(31.7054, 35.2024) == 40 &&
              Zmanim.CandleLightingMinutesAt(32.0853, 34.7818) == 18 && Zmanim.CandleLightingMinutesAt(51.5074, -0.1278) == 18 &&
              Math.Abs(CandleBeforeSunset(Jerusalem).TotalMinutes - 40) <= 1 && Math.Abs(CandleBeforeSunset(London).TotalMinutes - 18) <= 1,
            "Candles are lit 40 minutes before sunset in Jerusalem and nearby, 18 minutes elsewhere, in the day's times too.");
        // The present moment among the times of today (by the place's clocks): Friday 20 November 2026 in Jerusalem, UTC+2.
        var fridayTimes = DayDetailsBuilder.Describe(Day("2026-11-20"), Jerusalem, "English", null, Text).Times;
        var usCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
        IReadOnlyList<TimeLine> At(int hour, int minute) => DayDetailsBuilder.WithNow(fridayTimes, Day("2026-11-20"), Jerusalem, new DateTime(2026, 11, 20, hour, minute, 0, DateTimeKind.Utc), "Now", usCulture);
        var timesAtNoon = At(10, 0);
        int nowIndex = timesAtNoon.ToList().FindIndex(line => line.Now);
        var timesAtNight = At(1, 0);
        var timesLate = At(21, 50);
        Check(timesAtNoon.Count == fridayTimes.Count + 1 && timesAtNoon.Count(line => line.Now) == 1 && timesAtNoon[nowIndex].Name == "Now" && timesAtNoon[nowIndex].Time == "12:00 PM" &&
              timesAtNoon.Take(nowIndex).All(line => !line.At.HasValue || line.At.Value <= new DateTime(2026, 11, 20, 12, 0, 0)) &&
              timesAtNoon.Skip(nowIndex + 1).First(line => line.At.HasValue).At.Value > new DateTime(2026, 11, 20, 12, 0, 0) &&
              timesAtNight.First().Now && timesAtNight.First().Time == "3:00 AM" && timesLate.Last().Now && timesLate.Last().Time == "11:50 PM" &&
              !fridayTimes.Any(line => line.Now) && fridayTimes.All(line => line.At.HasValue),
            $"Today's times have the line of the present moment in its place: {string.Join(" | ", timesAtNoon.Select(line => line.Time + " " + line.Name))}.");
        // Not on another day or without a place; the next minute moves the line.
        Check(ReferenceEquals(DayDetailsBuilder.WithNow(fridayTimes, Day("2026-11-21"), Jerusalem, new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc), "Now", usCulture), fridayTimes) &&
              ReferenceEquals(DayDetailsBuilder.WithNow(fridayTimes, Day("2026-11-20"), null, new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc), "Now", usCulture), fridayTimes) &&
              At(10, 1).Single(line => line.Now).Time == "12:01 PM" &&
              DayDetailsBuilder.WithNow(fridayTimes, Day("2026-11-21"), Jerusalem, new DateTime(2026, 11, 20, 22, 30, 0, DateTimeKind.Utc), "Now", usCulture).Count == fridayTimes.Count + 1,
            "The line of the present moment is only on today by the place's clock (22:30 UTC is already the next day in Jerusalem), and moves with the minute.");
        Check(calendarCode.Contains("DayDetailsBuilder.WithNow(timesShown.Times, chosen, timesPlace, DateTime.UtcNow, Text(\"calendar_now\")") && calendarCode.Contains("private FrameworkElement NowLine(") &&
              calendarCode.Contains("minuteTimer.Interval = TimeSpan.FromMilliseconds(period - DateTime.UtcNow.TimeOfDay.TotalMilliseconds % period + 100)") &&
              calendarCode.Contains("Closed += (_, _) => minuteTimer.Stop();") && calendarCode.Contains("StartMinuteTimer();"),
            "The window moves the present moment's line when the minute turns, while it is in sight.");
        // The minimize button puts the window into the panels' task list; minimized it ticks every ten minutes, brought back it ticks once and goes on by the minute.
        string[] languageFiles = Directory.GetFiles(Path.Combine(root.FullName, "UltraWinBar", "Assets", "Languages"), "*.xaml", SearchOption.AllDirectories);
        var withoutMinimize = languageFiles.Where(file => !Path.GetFileName(file).StartsWith("English (") && !File.ReadAllText(file).Contains("x:Key=\"calendar_minimize\"")).Select(Path.GetFileName).ToList();
        Check(calendarXaml.Contains("Click=\"Minimize_Click\"") && calendarXaml.Contains("ToolTip=\"{DynamicResource calendar_minimize}\"") &&
              Regex.IsMatch(calendarCode, @"ShowInTaskbar = true;\s*WindowState = WindowState\.Minimized;") &&
              calendarCode.Contains("double period = WindowState == WindowState.Minimized ? 600000 : 60000;") &&
              Regex.IsMatch(calendarCode, @"StateChanged \+= \(_, _\) =>\s*\{\s*if \(WindowState != WindowState\.Minimized\)\s*\{\s*ShowInTaskbar = false;\s*RefreshToNow\(\);\s*\}\s*if \(IsVisible\) ScheduleMinute\(\);") &&
              withoutMinimize.Count == 0,
            $"The calendar has a minimize button: minimized it has a task button and ticks every ten minutes, brought back it ticks once; the tip is in every language (lacking: {string.Join(", ", withoutMinimize)}).");
        // The civil date is dd.mm.yyyy, with no name of a month, in every language.
        var civilCells = new[] { "English", "русский", "עברית", "العربية", "日本語" }
            .Select(language => DayDetailsBuilder.Cell(Day("2026-03-05"), Day("2026-03-01"), Day("2026-03-02"), false, language, null, Text)).ToArray();
        Check(DayDetailsBuilder.CivilDate(Day("2026-03-05")) == "05.03.2026" && civilCells.All(cell => cell.GregorianLabel == "05.03.2026" && cell.Tooltip.StartsWith("05.03.2026" + Environment.NewLine)) &&
              DayDetailsBuilder.Describe(Day("2026-03-05"), null, "русский", null, Text).Heading == "05.03.2026" &&
              calendarCode.Contains("MonthTitle.Text = DayDetailsBuilder.CivilDate(chosen)"),
            $"The civil date is written dd.mm.yyyy in the cell, its tooltip, the details and over the calendar: {string.Join(" ", civilCells.Select(cell => cell.GregorianLabel))}.");
        // The days of the week over the grid: 1 (Sunday) to 6 (Friday) and Shabbat, no day names of a language.
        Check(CalendarWindow.WeekdayHeaders("Shabbat").SequenceEqual(new[] { "1", "2", "3", "4", "5", "6", "Shabbat" }) &&
              calendarCode.Contains("WeekdayHeaders(Text(\"calendar_shabbat\"))") && !calendarCode.Contains("AbbreviatedDayNames"),
            "The days of the week are numbered 1 to 6, then Shabbat.");
        // A Hebrew month's days run from the right edge to the left; a window that is right to left mirrors the columns itself.
        static double DayLeft(bool rightToLeft, int day, System.Windows.FlowDirection flow)
        {
            // WPF elements are made on a thread of their own, a single-threaded apartment.
            double left = 0;
            Exception failure = null;
            var thread = new System.Threading.Thread(() =>
            {
                try
                {
                    var week = new WeekRowsPanel { FlowDirection = flow };
                    for (int i = 0; i < 7; i++) week.Children.Add(new System.Windows.Controls.Border { MinHeight = 10 });
                    WeekRowsPanel.SetRightToLeft(week, rightToLeft);
                    week.Measure(new System.Windows.Size(700, 100));
                    week.Arrange(new System.Windows.Rect(0, 0, 700, 100));
                    left = System.Windows.Controls.Primitives.LayoutInformation.GetLayoutSlot((System.Windows.FrameworkElement)week.Children[day]).X;
                }
                catch (Exception error)
                {
                    failure = error;
                }
            });
            thread.SetApartmentState(System.Threading.ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (failure != null) throw new Exception("The week panel could not be laid out: " + failure.Message, failure);
            return left;
        }
        Check(DayLeft(false, 0, System.Windows.FlowDirection.LeftToRight) == 0 && DayLeft(false, 6, System.Windows.FlowDirection.LeftToRight) == 600 &&
              DayLeft(true, 0, System.Windows.FlowDirection.LeftToRight) == 600 && DayLeft(true, 6, System.Windows.FlowDirection.LeftToRight) == 0 &&
              DayLeft(true, 0, System.Windows.FlowDirection.RightToLeft) == 0 && DayLeft(true, 6, System.Windows.FlowDirection.RightToLeft) == 600 &&
              WeekRowsPanel.Column(9, true, System.Windows.FlowDirection.LeftToRight) == 4 && WeekRowsPanel.Column(9, false, System.Windows.FlowDirection.LeftToRight) == 2 &&
              calendarCode.Contains("WeekRowsPanel.SetRightToLeft(list, hebrew)") && calendarCode.Contains("WeekdayHeader.FlowDirection = FlowDirection.RightToLeft") &&
              calendarCode.Contains("(HebrewGrid || FlowDirection == FlowDirection.RightToLeft)"),
            $"A Hebrew month's days run right to left: left edges {DayLeft(true, 0, System.Windows.FlowDirection.LeftToRight)}/{DayLeft(true, 6, System.Windows.FlowDirection.LeftToRight)} (civil {DayLeft(false, 0, System.Windows.FlowDirection.LeftToRight)}/{DayLeft(false, 6, System.Windows.FlowDirection.LeftToRight)}), the header and the arrow keys follow.");
        // The day cards lie on whole pixels, all the columns and all the weeks the same: the gaps between the cards are the same
        // everywhere, whatever the width (it changes with the details beside the grid), not 9 and 10 pixels by turns.
        static string UnevenGrid(double width, double height)
        {
            string problem = null;
            Exception failure = null;
            var thread = new System.Threading.Thread(() =>
            {
                try
                {
                    var panel = new WeekRowsPanel();
                    for (int i = 0; i < 14; i++) panel.Children.Add(new System.Windows.Controls.Border { MinHeight = 10 });
                    panel.Measure(new System.Windows.Size(width, height));
                    panel.Arrange(new System.Windows.Rect(0, 0, width, height));
                    var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(panel);
                    var slots = panel.Children.Cast<System.Windows.FrameworkElement>().Select(child => System.Windows.Controls.Primitives.LayoutInformation.GetLayoutSlot(child)).ToArray();
                    bool Whole(double value, double scale) => Math.Abs(value * scale - Math.Round(value * scale)) < 1e-6;
                    for (int i = 0; i < 7; i++)
                        if (!Whole(slots[i].X, dpi.DpiScaleX) || !Whole(slots[i].Width, dpi.DpiScaleX) || Math.Abs(slots[i].Width - slots[0].Width) > 1e-9 ||
                            Math.Abs(slots[i].X - slots[0].X - i * slots[0].Width) > 1e-6)
                            problem ??= $"{width}: column {i} at {slots[i].X} is {slots[i].Width} wide";
                    if (slots[6].X + slots[6].Width > width + 1e-6) problem ??= $"{width}: the columns reach {slots[6].X + slots[6].Width}";
                    if (!Whole(slots[7].Y, dpi.DpiScaleY) || !Whole(slots[7].Height, dpi.DpiScaleY) || Math.Abs(slots[7].Y - slots[0].Height) > 1e-6 || slots[7].Y + slots[7].Height > height + 1e-6)
                        problem ??= $"{height}: the second week at {slots[7].Y} is {slots[7].Height} high";
                }
                catch (Exception error)
                {
                    failure = error;
                }
            });
            thread.SetApartmentState(System.Threading.ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (failure != null) throw new Exception("The week panel could not be laid out: " + failure.Message, failure);
            return problem;
        }
        string uneven = new[] { (1310.3, 401.7), (1309.0, 400.0), (1187.6, 733.9), (700.0, 100.0) }.Select(size => UnevenGrid(size.Item1, size.Item2)).FirstOrDefault(found => found != null);
        string calendarCodeOfPanel = File.ReadAllText(Path.Combine(folder, "WeekRowsPanel.cs"));
        Check(uneven == null && calendarCodeOfPanel.Contains("Math.Floor(final.Width * dpi.DpiScaleX / 7 + Slack)") && calendarCodeOfPanel.Contains("VisualTreeHelper.GetDpi(this)"),
            $"The day cards lie on whole pixels, the same width and height each, so the gaps between them are equal: {uneven}.");
        // In a Hebrew month (days to the left) the left arrow goes to the next month and the right one to the previous; the tips follow.
        Check(calendarCode.Contains("private bool ArrowsSwapped => HebrewGrid && FlowDirection == FlowDirection.LeftToRight;") &&
              calendarCode.Contains("ShowOther(ArrowsSwapped ? CalendarGrid.Next(month, HebrewGrid) : CalendarGrid.Previous(month, HebrewGrid))") &&
              calendarCode.Contains("ShowOther(ArrowsSwapped ? CalendarGrid.Previous(month, HebrewGrid) : CalendarGrid.Next(month, HebrewGrid))") &&
              calendarCode.Contains("PreviousButton.SetResourceReference(ToolTipProperty, ArrowsSwapped ? \"calendar_next_month\" : \"calendar_previous_month\");"),
            "The month arrows of the Hebrew grid go the other way, with their tips.");
        // The details column is as wide as the longest plain row of the times needs, a gap and the frames, so the times stand at the
        // right edge of their card; the candles, fasts and moons are not counted (the width stays from day to day), and a scroll
        // bar's width is added when it shows.
        // The rows reach into the card's padding (so the times are at the right edge of its content, the names under its heading),
        // and the colored rows have the inset of the plain ones, so all the times end on one line.
        Check(CalendarWindow.DetailsWidth(300) == 356 && CalendarWindow.DetailsWidth(300.2) == 357 &&
              calendarCode.Contains("private const double TimesGap = 28;") && calendarCode.Contains("private const double DetailsChrome = 44, CardPadding = 20;") &&
              calendarCode.Contains("private const double RowsBleed = 8;") && calendarCode.Contains("private const double RowInset = 9;") &&
              calendarCode.Contains("timesRows = new StackPanel { Margin = new Thickness(-RowsBleed, 0, -RowsBleed, 0) };") &&
              calendarCode.Split("RowInset, 1)").Length == 4 && !calendarCode.Contains("Padding = new Thickness(8, 2, 10, 2)") &&
              calendarCode.Contains("if (time.Moon == 0) plain.Add((plainRow, when));") && calendarCode.Contains("when.Text = sample;") && calendarCode.Contains("if (need > 0) FitDetailsWidth(need);") &&
              !calendarCode.Contains("timesRows.MaxWidth") && !calendarCode.Contains("timesRows.HorizontalAlignment") &&
              // Close spacing: the cards, their headings and the rows of the times keep little room around them.
              calendarCode.Contains("Padding = new Thickness(10, 6, 10, 6),") && calendarCode.Contains("heading.Margin = new Thickness(0, 0, 0, 3);") &&
              calendarCode.Contains("MinHeight = 24,") && calendarXaml.Contains("Value=\"8,1\"") &&
              calendarXaml.Contains("x:Name=\"DetailsColumn\"") && calendarXaml.Contains("ScrollChanged=\"DetailsScroll_ScrollChanged\"") &&
              calendarCode.Contains("DetailsColumn.Width = new GridLength(DetailsColumn.Width.Value + detailsViewport - view);"),
            "The details column is as wide as the times of the day need plus a small gap, and the times are at the right edge of the card.");
        // The details are a narrower column, and the molad is two lines: what it is of, and when (the colon of a time does not split it).
        Check(CalendarWindow.MoladLines("Molad of Tevet: Day 4, 11:11 and 4 chalakim") == ("Molad of Tevet", "Day 4, 11:11 and 4 chalakim") &&
              CalendarWindow.MoladLines("Molad de Tevet : mardi, 11:11 et 4 halakim") == ("Molad de Tevet", "mardi, 11:11 et 4 halakim") &&
              CalendarWindow.MoladLines("Молад месяца Тевет: 4-й день, 11:11 и 4 халаким") == ("Молад месяца Тевет", "4-й день, 11:11 и 4 халаким") &&
              CalendarWindow.MoladLines("Tevet的新月時刻：星期四，11:11及 4 個 chalakim") == ("Tevet的新月時刻", "星期四，11:11及 4 個 chalakim") &&
              CalendarWindow.MoladLines("11:11") == ("11:11", null) && CalendarWindow.MoladLines("no colon") == ("no colon", null) &&
              calendarXaml.Contains("Width=\"390\" />") && calendarCode.Contains("private const double DefaultDetailsWidth = 390;") &&
              calendarCode.Contains("var (head, tail) = MoladLines(details.Molad);"),
            "The details column starts 390 wide (until the times fit it) and the molad is written in two lines.");
        // Two columns: the month row stays over the grid (no span), inset like the day cards; the details are a block of the day
        // list's look (its fill and hairline) the whole height beside it, and the cards in it have no frames of their own.
        int cardStart = calendarCode.IndexOf("private Panel Card(FrameworkElement heading)", StringComparison.Ordinal);
        string cardCode = calendarCode.Substring(cardStart, calendarCode.IndexOf("private TextBlock Heading(", cardStart, StringComparison.Ordinal) - cardStart);
        Check(!calendarXaml.Contains("Grid.ColumnSpan") && Regex.IsMatch(calendarXaml, @"<Border Grid\.Row=""0""\s+Grid\.RowSpan=""3""\s+Grid\.Column=""1""\s+Margin=""10,-7,0,0""\s+Background=""\{DynamicResource ModernInput\}""\s+BorderBrush=""\{DynamicResource ModernGlassBorder\}""") &&
              Regex.IsMatch(calendarXaml, @"<DockPanel Grid\.Row=""0""\s+Grid\.Column=""0""\s+Margin=""7,0,7,10""(\s+FlowDirection=""\{DynamicResource flow_direction\}"")?>") && calendarXaml.Contains("Margin=\"3,0\"") &&
              cardCode.Contains("ModernGlass") && !cardCode.Contains("BorderBrush") && !cardCode.Contains("BorderThickness"),
            "The month row is over the grid only, in line with its cards; the details are a block like the day list, and their cards have no frames.");
        // The grid switches between civil and Hebrew months; the arrows, PageUp/PageDown and the keys follow the kind shown.
        Check(calendarXaml.Contains("Click=\"GridSwitch_Click\"") && calendarCode.Contains("Settings.Instance.CalendarHebrewGrid = !Settings.Instance.CalendarHebrewGrid;") &&
              calendarCode.Contains("CalendarGrid.InMonth(cell.Date, start, hebrew)") && !calendarCode.Contains("AddMonths("),
            "The calendar's grid can show civil or Hebrew months, and moves by the kind shown.");
        // A name of the day: on hover, copy it, or look it up with Google in the system's browser (a one-color Chrome mark).
        Check(CalendarWindow.SearchAddress("Rabbi Akiva Eiger") == "https://www.google.com/search?q=Rabbi%20Akiva%20Eiger" &&
              CalendarWindow.SearchAddress("Vilna Gaon (Gra)") == "https://www.google.com/search?q=Vilna%20Gaon" &&
              CalendarWindow.SearchAddress("רש״י").StartsWith("https://www.google.com/search?q=%D7%A8") &&
              calendarCode.Contains("Clipboard.SetText(name)") && calendarCode.Contains("UseShellExecute = true") &&
              calendarXaml.Contains("x:Key=\"ChromeIcon\"") && calendarCode.Contains("zone.MouseEnter += (_, _) => actions.Visibility = Visibility.Visible;") &&
              // The buttons float over the end of the row (no room kept for them), on a raised chip, and only while the pointer is on
              // the square at the right end of the row; the Daf Yomi line has them too.
              calendarCode.Contains("zone.MouseLeave += (_, _) => actions.Visibility = Visibility.Collapsed;") && !calendarCode.Contains("row.MouseEnter") &&
              calendarCode.Contains("private const double ActionsZone = 60;") && !calendarCode.Contains("DockPanel.SetDock(actions") &&
              calendarCode.Contains("FrameworkElement line = ActionRow(row, name);") && calendarCode.Contains("ActionRow(new TextBlock { Text = details.DafYomi") &&
              calendarCode.Contains("private FrameworkElement ActionRow(FrameworkElement content, string name)") &&
              calendarCode.Contains("Margin = new Thickness(0, -6, 0, -6),"),
            "Each yahrzeit name and the Daf Yomi line can be copied or looked up with Google from buttons that float over the row on hover.");
        // After sunset the ending day (lower right half) and the begun one (upper left half) are shaded: a parallelogram.
        Check(calendarXaml.Contains("x:Name=\"EveningEndShade\"") && calendarXaml.Contains("Points=\"1,0 1,1 0,1\"") &&
              calendarXaml.Contains("x:Name=\"EveningBeginShade\"") && calendarXaml.Contains("Points=\"0,0 1,0 0,1\"") &&
              calendarCode.Contains("EveningEnds = now.Civil == cell.Date") && calendarCode.Contains("EveningBegins = now.AfterSunset && now.Day == cell.Date") &&
              calendarCode.Contains("shown.RefreshToNow();"),
            "From sunset to midnight the two days share a shade, and a calendar shown again follows the sunset.");
        // An open calendar follows the clock: each minute the times, and at a turn of the day or of the evening the grid and the details, as when just opened.
        Check(calendarCode.Contains("private void RefreshToNow()") && calendarCode.Contains("if (DateTime.Today == dayShown && now.Civil == eveningShown && now.Day == hebrewDayShown)") &&
              calendarCode.Contains("if (chosen.Date == dayShown)") && calendarCode.Contains("dayShown = DateTime.Today;") && calendarCode.Contains("hebrewDayShown = now.Day;") &&
              Regex.IsMatch(calendarCode, @"ScheduleMinute\(\);\s*RefreshToNow\(\);") && Regex.IsMatch(calendarCode, @"if \(IsVisible\)\s*\{\s*RefreshToNow\(\);") &&
              !calendarCode.Contains("RebuildIfEveningChanged"),
            "Each minute, and when the window comes forward or into sight, it follows the clock: the line of the present moment moves, and a turn of the day or of the evening makes the grid and the details again, the window that stood on today going on to the new one.");
        // The calendar fills the work area of the clock's screen and is neither resized nor maximized.
        Check(!calendarXaml.Contains("SizeToContent") && calendarXaml.Contains("ResizeMode=\"NoResize\"") && calendarXaml.Contains("ResizeBorderThickness=\"0\"") &&
              calendarCode.Contains("shown.FillWorkArea(clock);") && calendarCode.Contains("Width = area.Width;") && calendarCode.Contains("Height = area.Height;") &&
              calendarCode.Contains("CalendarGrid.Days(start, hebrew)") && !calendarCode.Contains("Enumerable.Range(0, 42)"),
            "The calendar fills the work area, cannot be resized or maximized, and shows the grid's weeks.");
        // The weeks are as high as their fullest day, within the height there is; the details are cards.
        // The weeks are all as high as the fullest; only when the month does not fit do the weeks with less in them give way.
        var roomy = WeekRowsPanel.Fit(new double[] { 70, 140, 70 }, 500);
        var tight = WeekRowsPanel.Fit(new double[] { 70, 140, 70 }, 400);
        var squeezed = WeekRowsPanel.Fit(new double[] { 70, 200, 130 }, 300);
        Check(roomy.All(row => Math.Abs(row - 500.0 / 3) < 0.01) &&
              Math.Abs(tight[0] - 130) < 0.01 && Math.Abs(tight[1] - 140) < 0.01 && Math.Abs(tight[2] - 130) < 0.01 &&
              Math.Abs(squeezed[0] - 70) < 0.01 && Math.Abs(squeezed[1] - 150) < 0.01 && Math.Abs(squeezed[2] - 97.5) < 0.01,
            $"Weeks: equal when there is room ({string.Join(",", roomy)}), the emptier ones give way first ({string.Join(",", tight)}), then all, never under the lowest ({string.Join(",", squeezed)}).");
        Check(calendarXaml.Contains("<calendar:WeekRowsPanel />") && !calendarXaml.Contains("<UniformGrid Columns=\"7\"\n") &&
              calendarCode.Contains("private Panel Card(FrameworkElement heading)") && calendarCode.Contains("card.Children.Add(Chip(special))"),
            "The month's weeks are sized by their days and the details are drawn as cards.");
        Check(calendarXaml.Contains("<DataTrigger Binding=\"{Binding IsMouseOver, RelativeSource={RelativeSource AncestorType={x:Type ListBoxItem}}}\"") &&
              calendarXaml.Contains("Value=\"{DynamicResource ModernGlassHover}\""),
            "The day under the pointer is lit clearly.");
        int cell = calendarXaml.IndexOf("<Border x:Name=\"Cell\"", StringComparison.Ordinal);
        Check(cell > 0 && calendarXaml.IndexOf("Background=\"{DynamicResource ModernGlass}\"", cell, StringComparison.Ordinal) - cell < 400 &&
              calendarXaml.IndexOf("BorderBrush=\"{DynamicResource ModernGlassBorder}\"", cell, StringComparison.Ordinal) - cell < 400,
            "Every day of the grid is a card with its own fill and border.");
        Check(calendarCode.Contains("if (time.Rest || time.Chanukah)") && calendarCode.Contains("card.Children.Add(RestLine(details.Rest, null));") &&
              calendarCode.Contains("private FrameworkElement RestLine(string text, string time, bool hanukkiah = false)") &&
              calendarCode.Contains("TimesHeading(details.Place, details.Chanukah)") && !calendarCode.Contains("GetDayName") && !File.ReadAllText(Path.Combine(root.FullName, "UltraWinBar", "UI", "Clock", "Calendar", "Days", "DayDetails.cs")).Contains("DayName("),
            "The candles, the havdalah and the start and end of a day of rest are highlighted lines with candles.");
        // A year of months before and after is made ahead in hidden lists (when idle; the two next ones when the calendar
        // is prepared); an arrow brings a list into sight, the lists out of the year are reused, and a change of the
        // settings, the day or the evening makes them again.
        Check(calendarCode.Contains("private const int MonthsAround = 12;") && calendarCode.Contains("int reach = IsVisible && !warm ? MonthsAround : 1;") &&
              calendarCode.Contains("current = made.TryGetValue(start, out var had) && had.Stamp == stamp ? had.List : Make(start, now, stamp);") &&
              calendarCode.Contains("!near.Contains(pair.Key)") && calendarCode.Contains("spare.Count > 0 ? spare.Pop() : NewMonthList()") &&
              calendarCode.Contains("DispatcherPriority.ApplicationIdle") && calendarCode.Contains("() => window.MakeAround(),") && calendarCode.Contains("settingsVersion++;"),
            "A year of months around the one shown is ready before an arrow is clicked.");
        // The details ask the cell for the whole names of a Shabbat.
        Check(calendarCode.Contains("Settings.Instance.HiddenYahrzeits, Text, place, fullNames: true);"),
            "The window of the details asks for the whole names of the special Shabbatot.");
        // It is made in steps queued at the lowest priority (a click between them is served at once and takes what is made), laid out
        // at the size of the work area (its width is NaN before: Measure refuses it), shown at a place far off the screen without
        // the focus, and made only for its two next months until it is brought on; a click moves it, and the log tells how long that took.
        Check(calendarCode.Contains("private static bool preparing;") && calendarCode.Contains("private const double OffScreen = -10000;") &&
              calendarCode.Contains("window.FillWorkArea(clock);") && calendarCode.Contains("window.Left = window.Top = OffScreen;") &&
              calendarCode.Contains("window.Measure(new Size(window.Width, window.Height));") && calendarCode.Contains("() => window.Show(),") &&
              calendarCode.Contains("new CalendarWindow { warm = true, ShowActivated = false }") && calendarCode.Contains("int reach = IsVisible && !warm ? MonthsAround : 1;") &&
              calendarCode.Contains("if (created && shown.warm)") && calendarCode.Contains("if (created && !shown.IsVisible) shown.Show();") &&
              calendarCode.Contains("if (next > 0 && !ReferenceEquals(prepared, window))") &&
              calendarCode.Contains("new Action(() => Prepare())") && calendarCode.Contains("CalendarWindow: opened in {timer.ElapsedMilliseconds} ms"),
            "The calendar is made ahead in small steps and waits off the screen; the click moves it, and the opening is timed in the log.");
        // Window.Resources holds one dictionary: a resource after it set Resources twice and the window failed to load.
        int resourcesEnd = calendarXaml.IndexOf("</Window.Resources>", StringComparison.Ordinal);
        int dictionaryEnd = calendarXaml.LastIndexOf("</ResourceDictionary>", resourcesEnd, StringComparison.Ordinal);
        Check(dictionaryEnd > 0 && calendarXaml.Substring(dictionaryEnd + "</ResourceDictionary>".Length, resourcesEnd - dictionaryEnd - "</ResourceDictionary>".Length).Trim().Length == 0,
            "Every resource of the calendar window is inside its one ResourceDictionary.");
        Check(File.ReadAllText(Path.Combine(root.FullName, "UltraWinBar", "UI", "Clock", "Clock.xaml")).Contains("x:Name=\"HebrewDateHost\" Grid.Row=\"2\" Background=\"Transparent\" Cursor=\"Hand\""),
            "The Hebrew date of the clock shows the hand cursor: it is a link to the calendar.");
        foreach (string key in new[] { "calendar_day_of", "calendar_portion", "calendar_festival_reading", "calendar_molad", "calendar_place", "calendar_candles_after_dark", "calendar_havdalah", "calendar_rest_span", "calendar_weekday", "calendar_chanukah_candles",
            "calendar_likui_chama", "calendar_likui_levana", "calendar_eclipse_solar", "calendar_eclipse_lunar", "calendar_eclipse_total", "calendar_eclipse_annular",
            "calendar_eclipse_hybrid", "calendar_eclipse_partial", "calendar_eclipse_penumbral", "calendar_eclipse_at", "calendar_eclipse_visible", "calendar_eclipse_hidden",
            "calendar_moon_new", "calendar_moon_full", "calendar_prayer_mashiv", "calendar_prayer_veten_tal", "calendar_prayer_veten_bracha", "calendar_prayer_morid_hatal",
            "calendar_prayer_to_winter", "calendar_prayer_to_summer", "calendar_prayer_from_musaf", "calendar_prayer_from_maariv", "calendar_prayer_ashkenaz_none" }) used.Add(key);
        var missing = used.Where(key => !english.ContainsKey(key)).ToArray();
        Check(missing.Length == 0, $"English lacks strings the calendar uses: {string.Join(", ", missing)}.");
        string languages = Path.Combine(root.FullName, "UltraWinBar", "Assets", "Languages");
        var calendarKeys = english.Keys.Where(key => key.StartsWith("calendar_")).ToArray();
        Check(calendarKeys.Length >= 24, $"The calendar has its strings: {calendarKeys.Length}.");
        foreach (string language in new[] { Path.Combine("Group06", "русский.xaml"), Path.Combine("Group05", "беларуская.xaml") })
        {
            var strings = Strings(Path.Combine(languages, language));
            Check(calendarKeys.All(strings.ContainsKey), $"{language} lacks: {string.Join(", ", calendarKeys.Where(key => !strings.ContainsKey(key)))}.");
            // The same numbers of placeholders in each text as in English, so a translation cannot break a format.
            foreach (string key in calendarKeys)
                Check(Regex.Matches(strings[key], @"\{\d\}").Count == Regex.Matches(english[key], @"\{\d\}").Count, $"{language}: {key} has other placeholders than the English text.");
        }

        // The clock: a click on the Hebrew date opens the calendar; the setting of the yahrzeits is kept as given.
        string clock = File.ReadAllText(Path.Combine(root.FullName, "UltraWinBar", "UI", "Clock", "Clock.xaml.cs"));
        Check(clock.Contains("CalendarWindow.ShowSingle(") && clock.Contains("\"HebrewDateHost\"") && clock.IndexOf("CalendarWindow.ShowSingle(", StringComparison.Ordinal) < clock.IndexOf("ClockClickOption.DoNothing", StringComparison.Ordinal),
            "A click on the Hebrew date opens the calendar before the clock's own action is considered.");
        var settingsType = typeof(TaskAssignmentManager).Assembly.GetType("UltraWinBar.Utilities.Settings");
        var property = settingsType.GetProperty("HiddenYahrzeits") ?? throw new Exception("Settings.HiddenYahrzeits is missing.");
        var options = new JsonSerializerOptions { IgnoreReadOnlyProperties = true, DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };
        object settings = Activator.CreateInstance(settingsType);
        Check(((List<string>)property.GetValue(settings)).Count == 0, "Nobody is hidden by default.");
        property.SetValue(settings, new List<string> { "rashi", "ramak" });
        object back = JsonSerializer.Deserialize(JsonSerializer.Serialize(settings, settingsType, options), settingsType, options);
        Check(((List<string>)property.GetValue(back)).SequenceEqual(new[] { "rashi", "ramak" }), "The hidden figures survive the settings file.");
        property.SetValue(settings, null);
        Check(((List<string>)property.GetValue(settings)).Count == 0, "No list is an empty list.");
        Console.WriteLine("PASS: both calendar windows name only handlers they have, every string they use is in English, Russian and Belarusian with the same placeholders, a click on the Hebrew date opens the calendar, and the hidden yahrzeits are kept in the settings.");
    }
}
