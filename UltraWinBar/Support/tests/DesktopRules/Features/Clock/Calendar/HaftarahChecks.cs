using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using UltraWinBar.Utilities;

// The maftir and the haftarah of the Shabbatot and festivals.
internal static class HaftarahChecks
{
    internal static void Run(string[] args, System.IO.DirectoryInfo repositoryRoot)
    {
        CheckReferences();
        CheckEveryDay();
        CheckNames();
    }

    private static DateTime Gregorian(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    // Rows as Hebcal's leyning gives them (the Torah reading's maftir, the Ashkenazi haftarah, the Sephardi one where it differs), in the
    // diaspora and in Israel: one of every kind of day, and one of every special reading its rules name; a day without a row has none.
    private static void CheckReferences()
    {
        var references = new (string Date, bool Israel, string Maftir, string Haftarah, string Sephardic)[]
        {
            ("2026-01-03", false, "Genesis 50:23-26", "I Kings 2:1-12", null),
            ("2026-01-10", false, "Exodus 5:22-6:1", "Isaiah 27:6-28:13, 29:22-23", "Jeremiah 1:1-2:3"),
            ("2026-02-07", false, "Exodus 20:19-23", "Isaiah 6:1-7:6, 9:5-6", "Isaiah 6:1-13"),
            ("2026-11-21", false, "Genesis 32:1-3", "Hosea 12:13-14:10", "Hosea 11:7-12:12"),
            ("2026-02-14", false, "Exodus 30:11-16", "II Kings 12:1-17", "II Kings 11:17-12:17"),  // Shabbat Shekalim
            ("2026-02-28", false, "Deuteronomy 25:17-19", "I Samuel 15:2-34", "I Samuel 15:1-34"),  // Shabbat Zachor
            ("2026-03-07", false, "Numbers 19:1-22", "Ezekiel 36:16-38", "Ezekiel 36:16-36"),  // Shabbat Parah
            ("2026-03-14", false, "Exodus 12:1-20", "Ezekiel 45:16-46:18", "Ezekiel 45:18-46:15"),  // Shabbat HaChodesh
            ("2026-03-28", false, "Leviticus 8:33-36", "Malachi 3:4-24", null),  // Shabbat HaGadol
            ("2026-04-02", false, "Numbers 28:16-25", "Joshua 3:5-7, 5:2-6:1, 6:27", "Joshua 5:2-6:1, 6:27"),
            ("2026-04-03", false, "Numbers 28:16-25", "II Kings 23:1-9, 23:21-25", null),
            ("2026-04-04", false, "Numbers 28:19-25", "Ezekiel 37:1-14", null),
            ("2026-04-08", false, "Numbers 28:19-25", "II Samuel 22:1-51", null),
            ("2026-04-09", false, "Numbers 28:19-25", "Isaiah 10:32-12:6", null),
            ("2026-04-11", false, "Leviticus 11:45-47", "II Samuel 6:1-7:17", "II Samuel 6:1-19"),
            ("2026-04-18", false, "Numbers 28:9-15", "Isaiah 66:1-24", null),  // Shabbat Rosh Chodesh
            ("2026-04-25", false, "Leviticus 20:25-27", "Amos 9:7-15", "Ezekiel 20:2-20"),
            ("2026-05-16", false, "Numbers 4:17-20", "I Samuel 20:18-42", null),  // Shabbat Machar Chodesh
            ("2026-05-22", false, "Numbers 28:26-31", "Ezekiel 1:1-28, 3:12", null),
            ("2026-05-23", false, "Numbers 28:26-31", "Habakkuk 3:1-19", "Habakkuk 2:20-3:19"),
            ("2026-07-04", false, "Numbers 29:35-30:1", "Jeremiah 1:1-2:3", null),  // Pinchas occurring after 17 Tammuz
            ("2026-07-11", false, "Numbers 36:11-13", "Jeremiah 2:4-28, 3:4", "Jeremiah 2:4-28, 4:1-2"),
            ("2026-07-18", false, "Deuteronomy 3:20-22", "Isaiah 1:1-27", null),
            ("2026-07-23", false, null, "Jeremiah 8:13-9:23", null),
            ("2026-07-25", false, "Deuteronomy 7:9-11", "Isaiah 40:1-26", null),
            ("2026-08-22", false, "Deuteronomy 25:17-19", "Isaiah 54:1-10", null),
            ("2026-09-12", false, "Numbers 29:1-6", "I Samuel 1:1-2:10", null),
            ("2026-09-13", false, "Numbers 29:1-6", "Jeremiah 31:2-20", null),
            ("2026-09-19", false, "Deuteronomy 32:48-52", "Hosea 14:2-10; Joel 2:15-27", "Hosea 14:2-10; Micah 7:18-20"),  // Shabbat Shuva (with Ha'azinu)
            ("2026-09-21", false, "Numbers 29:7-11", "Isaiah 57:14-58:14", null),
            ("2026-09-26", false, "Numbers 29:12-16", "Zechariah 14:1-21", null),
            ("2026-09-27", false, "Numbers 29:12-16", "I Kings 8:2-21", null),
            ("2026-10-03", false, "Numbers 29:35-30:1", "I Kings 8:54-66", null),
            ("2026-10-04", false, "Numbers 29:35-30:1", "Joshua 1:1-18", null),
            ("2026-10-10", false, "Genesis 6:5-8", "I Samuel 20:18-42", null),  // Shabbat Machar Chodesh
            ("2026-12-05", false, "Numbers 7:1-17", "Zechariah 2:14-4:7", null),  // Chanukah Day 1 (on Shabbat)
            ("2026-12-12", false, "Numbers 7:54-8:4", "I Kings 7:40-50", null),  // Chanukah Day 8 (on Shabbat)
            ("2026-04-02", true, "Numbers 28:16-25", "Joshua 3:5-7, 5:2-6:1, 6:27", "Joshua 5:2-6:1, 6:27"),
            ("2026-04-03", true, null, null, null),
            ("2026-04-04", true, "Numbers 28:19-25", "Ezekiel 37:1-14", null),
            ("2026-04-08", true, "Numbers 28:19-25", "II Samuel 22:1-51", null),
            ("2026-04-09", true, null, null, null),
            ("2026-04-11", true, "Leviticus 11:45-47", "II Samuel 6:1-7:17", "II Samuel 6:1-19"),
            ("2026-05-22", true, "Numbers 28:26-31", "Ezekiel 1:1-28, 3:12", null),
            ("2026-05-23", true, "Numbers 7:87-89", "Judges 13:2-25", null),
            ("2026-09-27", true, null, null, null),
            ("2026-10-03", true, "Numbers 29:35-30:1", "Joshua 1:1-18", null),
            ("2026-10-04", true, null, null, null),
            ("2000-01-08", false, "Numbers 28:9-15", "Isaiah 66:1-24", null),  // Shabbat Rosh Chodesh
            ("2000-01-08", true, "Numbers 28:9-15", "Isaiah 66:1-24", null),  // Shabbat Rosh Chodesh
            ("2000-02-05", false, "Exodus 24:15-18", "I Samuel 20:18-42", null),  // Shabbat Machar Chodesh
            ("2000-02-05", true, "Exodus 24:15-18", "I Samuel 20:18-42", null),  // Shabbat Machar Chodesh
            ("2000-03-04", false, "Exodus 30:11-16", "II Kings 12:1-17", "II Kings 11:17-12:17"),  // Shabbat Shekalim
            ("2000-03-04", true, "Exodus 30:11-16", "II Kings 12:1-17", "II Kings 11:17-12:17"),  // Shabbat Shekalim
            ("2000-03-18", false, "Deuteronomy 25:17-19", "I Samuel 15:2-34", "I Samuel 15:1-34"),  // Shabbat Zachor
            ("2000-03-18", true, "Deuteronomy 25:17-19", "I Samuel 15:2-34", "I Samuel 15:1-34"),  // Shabbat Zachor
            ("2000-03-25", false, "Numbers 19:1-22", "Ezekiel 36:16-38", "Ezekiel 36:16-36"),  // Shabbat Parah
            ("2000-03-25", true, "Numbers 19:1-22", "Ezekiel 36:16-38", "Ezekiel 36:16-36"),  // Shabbat Parah
            ("2000-04-01", false, "Exodus 12:1-20", "Ezekiel 45:16-46:18", "Ezekiel 45:18-46:15"),  // Shabbat HaChodesh
            ("2000-04-01", true, "Exodus 12:1-20", "Ezekiel 45:16-46:18", "Ezekiel 45:18-46:15"),  // Shabbat HaChodesh
            ("2000-04-15", false, "Leviticus 15:31-33", "Malachi 3:4-24", null),  // Shabbat HaGadol
            ("2000-04-15", true, "Leviticus 15:31-33", "Malachi 3:4-24", null),  // Shabbat HaGadol
            ("2000-07-22", false, "Numbers 29:35-30:1", "Jeremiah 1:1-2:3", null),  // Pinchas occurring after 17 Tammuz
            ("2000-07-22", true, "Numbers 29:35-30:1", "Jeremiah 1:1-2:3", null),  // Pinchas occurring after 17 Tammuz
            ("2000-10-07", false, "Deuteronomy 32:48-52", "Hosea 14:2-10; Joel 2:15-27", "Hosea 14:2-10; Micah 7:18-20"),  // Shabbat Shuva (with Ha'azinu)
            ("2000-10-07", true, "Deuteronomy 32:48-52", "Hosea 14:2-10; Joel 2:15-27", "Hosea 14:2-10; Micah 7:18-20"),  // Shabbat Shuva (with Ha'azinu)
            ("2000-12-23", false, "Numbers 7:18-23", "Zechariah 2:14-4:7", null),  // Chanukah Day 2 (on Shabbat)
            ("2000-12-23", true, "Numbers 7:18-23", "Zechariah 2:14-4:7", null),  // Chanukah Day 2 (on Shabbat)
            ("2001-02-24", false, "Exodus 30:11-16", "II Kings 12:1-17", "II Kings 11:17-12:17"),  // Shabbat Shekalim (on Rosh Chodesh)
            ("2001-02-24", true, "Exodus 30:11-16", "II Kings 12:1-17", "II Kings 11:17-12:17"),  // Shabbat Shekalim (on Rosh Chodesh)
            ("2001-07-21", false, "Numbers 28:9-15", "Jeremiah 2:4-28, 3:4", "Jeremiah 2:4-28, 4:1-2; Isaiah 66:1, 66:23"),  // Matot-Masei on Shabbat Rosh Chodesh
            ("2001-07-21", true, "Numbers 28:9-15", "Jeremiah 2:4-28, 3:4", "Jeremiah 2:4-28, 4:1-2; Isaiah 66:1, 66:23"),  // Matot-Masei on Shabbat Rosh Chodesh
            ("2001-09-22", false, "Deuteronomy 31:28-30", "Hosea 14:2-10; Micah 7:18-20", null),  // Shabbat Shuva (with Vayeilech)
            ("2001-09-22", true, "Deuteronomy 31:28-30", "Hosea 14:2-10; Micah 7:18-20", null),  // Shabbat Shuva (with Vayeilech)
            ("2001-12-15", false, "Numbers 7:42-47", "Zechariah 2:14-4:7", null),  // Shabbat Rosh Chodesh Chanukah
            ("2001-12-15", true, "Numbers 7:42-47", "Zechariah 2:14-4:7", null),  // Shabbat Rosh Chodesh Chanukah
            ("2005-05-07", false, "Leviticus 20:25-27", "Amos 9:7-15", "Ezekiel 20:2-20"),  // Kedoshim following Special Shabbat
            ("2005-05-07", true, "Leviticus 20:25-27", "Amos 9:7-15", "Ezekiel 20:2-20"),  // Kedoshim following Special Shabbat
            ("2005-08-06", false, "Numbers 28:9-15", "Jeremiah 2:4-28, 3:4", "Jeremiah 2:4-28, 4:1-2; Isaiah 66:1, 66:23"),  // Masei on Shabbat Rosh Chodesh
            ("2005-08-06", true, "Numbers 28:9-15", "Jeremiah 2:4-28, 3:4", "Jeremiah 2:4-28, 4:1-2; Isaiah 66:1, 66:23"),  // Masei on Shabbat Rosh Chodesh
            ("2012-03-24", false, "Exodus 12:1-20", "Ezekiel 45:16-46:18", "Ezekiel 45:18-46:15"),  // Shabbat HaChodesh (on Rosh Chodesh)
            ("2012-03-24", true, "Exodus 12:1-20", "Ezekiel 45:16-46:18", "Ezekiel 45:18-46:15"),  // Shabbat HaChodesh (on Rosh Chodesh)
            ("2012-09-01", false, "Deuteronomy 25:17-19", "Isaiah 54:1-10, 54:11-55:5", null),  // Ki Teitzei with 3rd Haftarah of Consolation
            ("2012-09-01", true, "Deuteronomy 25:17-19", "Isaiah 54:1-10, 54:11-55:5", null),  // Ki Teitzei with 3rd Haftarah of Consolation
        };
        foreach (var (date, israel, maftir, haftarah, sephardic) in references)
        {
            SynagogueReading reading = Haftarot.On(Gregorian(date), israel);
            if (maftir == null && haftarah == null ? reading != null : reading == null || reading.Maftir != maftir || reading.Haftarah != haftarah || reading.Sephardic != sephardic)
                throw new Exception($"{date} ({(israel ? "Israel" : "diaspora")}): the reading is {(reading == null ? "none" : $"{reading.Maftir} / {reading.Haftarah} / {reading.Sephardic}")}, not {maftir} / {haftarah} / {sephardic}.");
        }
        // Days with no reading: an ordinary day, a weekday of the middle days, Rosh Chodesh on a weekday, Purim, a weekday of Hanukkah, a day before the range.
        foreach (string date in new[] { "2026-11-29", "2026-04-05", "2026-11-10", "2026-03-03", "2026-12-08" })
            if (Haftarot.On(Gregorian(date), false) != null) throw new Exception($"{date} has a reading.");
        if (Haftarot.On(Gregorian("1500-01-02"), false) != null || Haftarot.On(DateTime.MinValue, true) != null) throw new Exception("A reading outside the Hebrew calendar's range.");
        Console.WriteLine($"PASS: the maftir and haftarah of {references.Length} days are as Hebcal's leyning gives them, in the diaspora and in Israel.");
    }

    // Over three centuries: every Shabbat and every festival has a maftir and a haftarah (Tisha B'Av a haftarah only), no other day has, and
    // the Shabbatot with names read what their names say.
    private static void CheckEveryDay()
    {
        var haftarot = new Dictionary<string, string>
        {
            ["ShabbatChazon"] = "Isaiah 1:1-27", ["ShabbatNachamu"] = "Isaiah 40:1-26", ["ShabbatHagadol"] = "Malachi 3:4-24",
        };
        var maftirs = new Dictionary<string, string>
        {
            ["ShabbatShekalim"] = "Exodus 30:11-16", ["ShabbatZachor"] = "Deuteronomy 25:17-19", ["ShabbatParah"] = "Numbers 19:1-22", ["ShabbatHachodesh"] = "Exodus 12:1-20",
        };
        long days = 0;
        foreach (bool israel in new[] { false, true })
        {
            for (DateTime day = new DateTime(1900, 1, 1); day < new DateTime(2200, 1, 1); day = day.AddDays(1))
            {
                days++;
                SynagogueReading reading = Haftarot.On(day, israel);
                var special = JewishCalendar.Days(day, israel);
                bool shabbat = day.DayOfWeek == DayOfWeek.Saturday, tisha = special.Any(item => item.Key == "TishaBeav"), festival = special.Any(item => item.Kind == DayKind.YomTov);
                string where = $"{day:yyyy-MM-dd} ({(israel ? "Israel" : "diaspora")})";
                if (shabbat || festival)
                {
                    if (reading == null || string.IsNullOrEmpty(reading.Haftarah) || string.IsNullOrEmpty(reading.Maftir)) throw new Exception($"{where} has no maftir or haftarah.");
                }
                else if (tisha)
                {
                    if (reading == null || reading.Maftir != null || reading.Haftarah != "Jeremiah 8:13-9:23") throw new Exception($"{where}: Tisha B'Av has the wrong reading.");
                }
                else if (reading != null)
                {
                    throw new Exception($"{where} has a reading: {reading.Haftarah}.");
                }
                if (!shabbat) continue;
                string key = JewishCalendar.SpecialShabbat(day, israel);
                if (key == null) continue;
                if (haftarot.TryGetValue(key, out string haftarah) && !reading.Haftarah.StartsWith(haftarah))
                    throw new Exception($"{where}: {key} reads {reading.Haftarah}, not {haftarah}.");
                if (maftirs.TryGetValue(key, out string maftir) && reading.Maftir != maftir) throw new Exception($"{where}: {key} has the maftir {reading.Maftir}, not {maftir}.");
                if (key == "ShabbatShuva" && !reading.Haftarah.StartsWith("Hosea 14:2-10")) throw new Exception($"{where}: Shabbat Shuva reads {reading.Haftarah}.");
            }
        }
        Console.WriteLine($"PASS: {days} days from 1900 to 2199: a maftir and haftarah on every Shabbat and festival, on no other day; the named Shabbatot read their own.");
    }

    // The references in the three languages, and the lines of the details.
    private static void CheckNames()
    {
        string[] languages = { "English", "русский", "עברית" };
        if (Haftarot.Localize("Isaiah 54:1-10", "English") != "Isaiah 54:1–10" || Haftarot.Localize("Isaiah 54:1-10", "русский") != "Йешаягу 54:1–10" ||
            Haftarot.Localize("Isaiah 54:1-10", "עברית") != "ישעיהו נ״ד:א׳–י׳" || Haftarot.Localize("I Samuel 20:18-42", "русский") != "Шмуэль I 20:18–42" ||
            Haftarot.Localize("I Samuel 20:18-42", "עברית") != "שמואל א׳ כ׳:י״ח–מ״ב" || Haftarot.Localize("Hosea 14:2-10; Micah 7:18-20", "русский") != "Ошеа 14:2–10; Миха 7:18–20")
            throw new Exception("A reference is written wrong in a language.");
        SynagogueReading shemot = Haftarot.On(Gregorian("2026-01-10"), false), vayechi = Haftarot.On(Gregorian("2026-01-03"), false);
        if (Haftarot.MaftirLine(vayechi, "English") != "Maftir: Genesis 50:23–26" || Haftarot.HaftarahLine(vayechi, "English") != "Haftarah: I Kings 2:1–12" ||
            Haftarot.HaftarahLine(shemot, "English") != "Haftarah: Isaiah 27:6–28:13, 29:22–23 · Sephardi: Jeremiah 1:1–2:3" ||
            Haftarot.HaftarahLine(shemot, "русский") != "Гафтара: Йешаягу 27:6–28:13, 29:22–23 · сефарды: Ирмеягу 1:1–2:3" || Haftarot.MaftirLine(vayechi, "русский") != "Мафтир: Берешит 50:23–26" ||
            Haftarot.HaftarahLine(shemot, "עברית") != "הפטרה: ישעיהו כ״ז:ו׳–כ״ח:י״ג, כ״ט:כ״ב–כ״ג · ספרדים: ירמיהו א׳:א׳–ב׳:ג׳" || Haftarot.MaftirLine(vayechi, "עברית") != "מפטיר: בראשית נ׳:כ״ג–כ״ו" ||
            Haftarot.MaftirLine(null, "English") != null || Haftarot.HaftarahLine(null, "English") != null)
            throw new Exception("The lines of the maftir and the haftarah are written wrong.");
        // No book is left in English in the other languages (the Roman numerals of the books apart), over every reading of two years in Israel and abroad.
        var references = new HashSet<string>();
        foreach (bool israel in new[] { false, true })
            for (DateTime day = Gregorian("2025-09-20"); day < Gregorian("2027-10-10"); day = day.AddDays(1))
            {
                SynagogueReading reading = Haftarot.On(day, israel);
                if (reading == null) continue;
                foreach (string reference in new[] { reading.Maftir, reading.Haftarah, reading.Sephardic }.Where(text => text != null)) references.Add(reference);
            }
        foreach (string reference in references)
            foreach (string language in languages.Skip(1))
                if (Regex.IsMatch(Regex.Replace(Haftarot.Localize(reference, language), "(?<![A-Za-z])I{1,2}(?![A-Za-z])", ""), "[A-Za-z]")) throw new Exception($"{reference} is not all in {language}: {Haftarot.Localize(reference, language)}.");
        if (Haftarot.BookKeys.Count != 22) throw new Exception("The books are not 22.");
        Console.WriteLine($"PASS: {references.Count} references of two years are written in the three languages, with no book left in English, and the lines of the details are as expected.");
    }
}
