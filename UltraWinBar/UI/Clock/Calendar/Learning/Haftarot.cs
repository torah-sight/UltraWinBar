using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace UltraWinBar.Utilities
{
    /// <summary>
    /// What is read after the Torah on a Shabbat or a festival: the maftir (the last verses of the Torah reading, read again, or
    /// the special one of the day) and the haftarah (a passage of the Prophets). The references are in English book names
    /// ("Isaiah 54:1-10"; see <see cref="Haftarot.Localize"/>); Sephardic is the haftarah of the Sephardi custom when it differs.
    /// </summary>
    public sealed record SynagogueReading(string Maftir, string Haftarah, string Sephardic);

    /// <summary>
    /// The maftir and the haftarah of every Shabbat and festival, in the Ashkenazi custom with the Sephardi one beside it where
    /// it differs. The portions' own readings are public facts of the tradition, written down in <see cref="Portions"/>; what
    /// takes their place is the rules: the four special Shabbatot, Hanukkah, Shabbat Shuva, HaGadol, Rosh Chodesh and the
    /// day before it, the three of rebuke, and the festivals' own readings. The tests check them against the calendar's fixed
    /// points and against the readings of a few years.
    /// </summary>
    public static class Haftarot
    {
        private static readonly HebrewCalendar Calendar = new HebrewCalendar();

        // The numbers of the portions that the rules name (see TorahReadings).
        private const int AchreiMot = 28, Kedoshim = 29, Pinchas = 40, Matot = 41, Masei = 42, Devarim = 43, Vaetchanan = 44, Reeh = 46,
            KiTeitzei = 48, Nitzavim = 50, Vayeilech = 51, Haazinu = 52;

        private const int Tishrei = 1, Nisan = 8, Sivan = 10, Tammuz = 11, Av = 12;

        private static SynagogueReading R(string maftir, string haftarah, string sephardic = null) => new SynagogueReading(maftir, haftarah, sephardic);

        // By the number of the portion.
        private static readonly SynagogueReading[] Portions =
        {
            /*  0 Bereshit */ R("Genesis 6:5-8", "Isaiah 42:5-43:10", "Isaiah 42:5-21"),
            /*  1 Noach */ R("Genesis 11:29-32", "Isaiah 54:1-55:5", "Isaiah 54:1-10"),
            /*  2 Lech-Lecha */ R("Genesis 17:24-27", "Isaiah 40:27-41:16"),
            /*  3 Vayera */ R("Genesis 22:20-24", "II Kings 4:1-37", "II Kings 4:1-23"),
            /*  4 Chayei Sara */ R("Genesis 25:16-18", "I Kings 1:1-31"),
            /*  5 Toldot */ R("Genesis 28:7-9", "Malachi 1:1-2:7"),
            /*  6 Vayetzei */ R("Genesis 32:1-3", "Hosea 12:13-14:10", "Hosea 11:7-12:12"),
            /*  7 Vayishlach */ R("Genesis 36:40-43", "Obadiah 1:1-21"),
            /*  8 Vayeshev */ R("Genesis 40:20-23", "Amos 2:6-3:8"),
            /*  9 Miketz */ R("Genesis 44:14-17", "I Kings 3:15-4:1"),
            /* 10 Vayigash */ R("Genesis 47:25-27", "Ezekiel 37:15-28"),
            /* 11 Vayechi */ R("Genesis 50:23-26", "I Kings 2:1-12"),
            /* 12 Shemot */ R("Exodus 5:22-6:1", "Isaiah 27:6-28:13, 29:22-23", "Jeremiah 1:1-2:3"),
            /* 13 Vaera */ R("Exodus 9:33-35", "Ezekiel 28:25-29:21"),
            /* 14 Bo */ R("Exodus 13:14-16", "Jeremiah 46:13-28"),
            /* 15 Beshalach */ R("Exodus 17:14-16", "Judges 4:4-5:31", "Judges 5:1-31"),
            /* 16 Yitro */ R("Exodus 20:19-23", "Isaiah 6:1-7:6, 9:5-6", "Isaiah 6:1-13"),
            /* 17 Mishpatim */ R("Exodus 24:15-18", "Jeremiah 34:8-22, 33:25-26"),
            /* 18 Terumah */ R("Exodus 27:17-19", "I Kings 5:26-6:13"),
            /* 19 Tetzaveh */ R("Exodus 30:8-10", "Ezekiel 43:10-27"),
            /* 20 Ki Tisa */ R("Exodus 34:33-35", "I Kings 18:1-39", "I Kings 18:20-39"),
            /* 21 Vayakhel */ R("Exodus 38:18-20", "I Kings 7:40-50", "I Kings 7:13-26"),
            /* 22 Pekudei */ R("Exodus 40:34-38", "I Kings 7:51-8:21", "I Kings 7:40-50"),
            /* 23 Vayikra */ R("Leviticus 5:24-26", "Isaiah 43:21-44:23"),
            /* 24 Tzav */ R("Leviticus 8:33-36", "Jeremiah 7:21-8:3, 9:22-23"),
            /* 25 Shmini */ R("Leviticus 11:45-47", "II Samuel 6:1-7:17", "II Samuel 6:1-19"),
            /* 26 Tazria */ R("Leviticus 13:57-59", "II Kings 4:42-5:19"),
            /* 27 Metzora */ R("Leviticus 15:31-33", "II Kings 7:3-20"),
            /* 28 Achrei Mot */ R("Leviticus 18:28-30", "Amos 9:7-15", "Ezekiel 22:1-16"),
            /* 29 Kedoshim */ R("Leviticus 20:25-27", "Ezekiel 22:1-19", "Ezekiel 20:2-20"),
            /* 30 Emor */ R("Leviticus 24:21-23", "Ezekiel 44:15-31"),
            /* 31 Behar */ R("Leviticus 25:55-26:2", "Jeremiah 32:6-27"),
            /* 32 Bechukotai */ R("Leviticus 27:32-34", "Jeremiah 16:19-17:14"),
            /* 33 Bamidbar */ R("Numbers 4:17-20", "Hosea 2:1-22"),
            /* 34 Nasso */ R("Numbers 7:87-89", "Judges 13:2-25"),
            /* 35 Behaalotecha */ R("Numbers 12:14-16", "Zechariah 2:14-4:7"),
            /* 36 Shlach */ R("Numbers 15:37-41", "Joshua 2:1-24"),
            /* 37 Korach */ R("Numbers 18:30-32", "I Samuel 11:14-12:22"),
            /* 38 Chukat */ R("Numbers 21:34-22:1", "Judges 11:1-33"),
            /* 39 Balak */ R("Numbers 25:7-9", "Micah 5:6-6:8"),
            /* 40 Pinchas */ R("Numbers 29:35-30:1", "I Kings 18:46-19:21"),
            /* 41 Matot */ R("Numbers 32:39-42", "Jeremiah 1:1-2:3"),
            /* 42 Masei */ R("Numbers 36:11-13", "Jeremiah 2:4-28, 3:4", "Jeremiah 2:4-28, 4:1-2"),
            /* 43 Devarim */ R("Deuteronomy 3:20-22", "Isaiah 1:1-27"),
            /* 44 Vaetchanan */ R("Deuteronomy 7:9-11", "Isaiah 40:1-26"),
            /* 45 Eikev */ R("Deuteronomy 11:22-25", "Isaiah 49:14-51:3"),
            /* 46 Reeh */ R("Deuteronomy 16:13-17", "Isaiah 54:11-55:5"),
            /* 47 Shoftim */ R("Deuteronomy 21:7-9", "Isaiah 51:12-52:12"),
            /* 48 Ki Teitzei */ R("Deuteronomy 25:17-19", "Isaiah 54:1-10"),
            /* 49 Ki Tavo */ R("Deuteronomy 29:6-8", "Isaiah 60:1-22"),
            /* 50 Nitzavim */ R("Deuteronomy 30:15-20", "Isaiah 61:10-63:9"),
            /* 51 Vayeilech */ R("Deuteronomy 31:28-30", "Hosea 14:2-10; Micah 7:18-20"),
            /* 52 Haazinu */ R("Deuteronomy 32:48-52", "II Samuel 22:1-51"),
        };

        // Two portions read together: the maftir is the second's; the haftarah is the second's, but for these.
        private static readonly Dictionary<(int, int), SynagogueReading> Doubles = new Dictionary<(int, int), SynagogueReading>
        {
            [(26, 27)] = R("Leviticus 15:31-33", "II Kings 7:3-20"),
            [(28, 29)] = R("Leviticus 20:25-27", "Amos 9:7-15", "Ezekiel 20:2-20"),
            [(31, 32)] = R("Leviticus 27:32-34", "Jeremiah 16:19-17:14"),
            [(38, 39)] = R("Numbers 25:7-9", "Micah 5:6-6:8"),
            [(41, 42)] = R("Numbers 36:11-13", "Jeremiah 2:4-28, 3:4", "Jeremiah 2:4-28, 4:1-2"),
            [(50, 51)] = R("Deuteronomy 31:28-30", "Isaiah 61:10-63:9"),
        };

        // The four special Shabbatot: their own maftir and haftarah take the place of the portion's.
        private static readonly Dictionary<string, SynagogueReading> Special = new Dictionary<string, SynagogueReading>
        {
            ["ShabbatShekalim"] = R("Exodus 30:11-16", "II Kings 12:1-17", "II Kings 11:17-12:17"),
            ["ShabbatZachor"] = R("Deuteronomy 25:17-19", "I Samuel 15:2-34", "I Samuel 15:1-34"),
            ["ShabbatParah"] = R("Numbers 19:1-22", "Ezekiel 36:16-38", "Ezekiel 36:16-36"),
            ["ShabbatHachodesh"] = R("Exodus 12:1-20", "Ezekiel 45:16-46:18", "Ezekiel 45:18-46:15"),
        };

        // The maftir of the day of Hanukkah (the offering of the prince of that day), by its number.
        private static readonly string[] HanukkahMaftir =
        {
            "Numbers 7:1-17", "Numbers 7:18-23", "Numbers 7:24-29", "Numbers 7:30-35", "Numbers 7:36-41", "Numbers 7:42-47", "Numbers 7:48-53", "Numbers 7:54-8:4",
        };

        // The festivals' own readings by Hebrew date (month as in JewishCalendar.MonthNumber): where they are read ('b' both, 'd'
        // the diaspora, 'i' Israel), and whether only when the day is a Shabbat (the middle days; a Shabbat never falls on the
        // 18th of Tishrei or the 16th, 18th and 20th of Nisan).
        private static readonly (int Month, int Day, char Place, bool ShabbatOnly, SynagogueReading Reading)[] Festivals =
        {
            (Tishrei, 1, 'b', false, R("Numbers 29:1-6", "I Samuel 1:1-2:10")),
            (Tishrei, 2, 'b', false, R("Numbers 29:1-6", "Jeremiah 31:2-20")),
            (Tishrei, 10, 'b', false, R("Numbers 29:7-11", "Isaiah 57:14-58:14")),
            (Tishrei, 15, 'b', false, R("Numbers 29:12-16", "Zechariah 14:1-21")),
            (Tishrei, 16, 'd', false, R("Numbers 29:12-16", "I Kings 8:2-21")),
            (Tishrei, 17, 'd', true, R("Numbers 29:17-22", "Ezekiel 38:18-39:16")),
            (Tishrei, 17, 'i', true, R("Numbers 29:20-25", "Ezekiel 38:18-39:16")),
            (Tishrei, 19, 'd', true, R("Numbers 29:23-28", "Ezekiel 38:18-39:16")),
            (Tishrei, 19, 'i', true, R("Numbers 29:26-31", "Ezekiel 38:18-39:16")),
            (Tishrei, 20, 'd', true, R("Numbers 29:26-31", "Ezekiel 38:18-39:16")),
            (Tishrei, 20, 'i', true, R("Numbers 29:29-34", "Ezekiel 38:18-39:16")),
            (Tishrei, 22, 'd', false, R("Numbers 29:35-30:1", "I Kings 8:54-66")),
            (Tishrei, 22, 'i', false, R("Numbers 29:35-30:1", "Joshua 1:1-18")),
            (Tishrei, 23, 'd', false, R("Numbers 29:35-30:1", "Joshua 1:1-18")),
            (Nisan, 15, 'b', false, R("Numbers 28:16-25", "Joshua 3:5-7, 5:2-6:1, 6:27", "Joshua 5:2-6:1, 6:27")),
            (Nisan, 16, 'd', false, R("Numbers 28:16-25", "II Kings 23:1-9, 23:21-25")),
            (Nisan, 17, 'b', true, R("Numbers 28:19-25", "Ezekiel 37:1-14")),
            (Nisan, 19, 'b', true, R("Numbers 28:19-25", "Ezekiel 37:1-14")),
            (Nisan, 21, 'b', false, R("Numbers 28:19-25", "II Samuel 22:1-51")),
            (Nisan, 22, 'd', false, R("Numbers 28:19-25", "Isaiah 10:32-12:6")),
            (Sivan, 6, 'b', false, R("Numbers 28:26-31", "Ezekiel 1:1-28, 3:12")),
            (Sivan, 7, 'd', false, R("Numbers 28:26-31", "Habakkuk 3:1-19", "Habakkuk 2:20-3:19")),
        };

        /// <summary>
        /// The maftir and haftarah read on the date, in Israel or in the diaspora: on a Shabbat, a festival's day (Tisha B'Av
        /// too, with a haftarah only) and a Shabbat of the middle days; null on any other day and outside the range of the Hebrew
        /// calendar.
        /// </summary>
        public static SynagogueReading On(DateTime date, bool israel)
        {
            date = date.Date;
            if (date < Calendar.MinSupportedDateTime.AddYears(2) || date > Calendar.MaxSupportedDateTime.AddYears(-2)) return null;
            TorahReading torah = date.DayOfWeek == DayOfWeek.Saturday ? TorahReadings.ForShabbat(date, israel) : null;
            return torah != null ? OfShabbat(date, israel, torah) : OfFestival(date, israel);
        }

        private static SynagogueReading PortionsOf(TorahReading torah) =>
            torah.IsDouble && Doubles.TryGetValue((torah.First, torah.Second), out SynagogueReading both) ? both : Portions[torah.IsDouble ? torah.Second : torah.First];

        private static bool HasRoshChodesh(DateTime date, bool israel) => JewishCalendar.Days(date, israel).Any(item => item.Key == "RoshChodesh");

        // A Shabbat with a portion of its own. What displaces the portion's haftarah, from the strongest: the four special
        // Shabbatot, Hanukkah, Shabbat Shuva, HaGadol, Rosh Chodesh, the day before it (unless the three of rebuke or the seven of
        // consolation are read). The portion that follows a displaced one takes its haftarah (Kedoshim, Ki Teitzei).
        private static SynagogueReading OfShabbat(DateTime date, bool israel, TorahReading torah)
        {
            SynagogueReading plain = PortionsOf(torah);
            string maftir = plain.Maftir, haftarah = plain.Haftarah, sephardic = plain.Sephardic;
            int first = torah.First;
            bool single = !torah.IsDouble;

            if (first == Kedoshim && single)
            {
                // Achrei Mot, read before it (festivals may lie between), lost its haftarah to a special Shabbat.
                DateTime back = date.AddDays(-7);
                while (TorahReadings.ForShabbat(back, israel) == null && (date - back).Days < 28) back = back.AddDays(-7);
                TorahReading earlier = TorahReadings.ForShabbat(back, israel);
                if (earlier != null && !earlier.IsDouble && earlier.First == AchreiMot && OfShabbat(back, israel, earlier).Haftarah != Portions[AchreiMot].Haftarah)
                    haftarah = Portions[AchreiMot].Haftarah;
            }
            if (first == KiTeitzei && single)
            {
                // Re'eh, two weeks before, lost the third haftarah of consolation: it is read with the fifth.
                TorahReading earlier = TorahReadings.ForShabbat(date.AddDays(-14), israel);
                if (earlier != null && !earlier.IsDouble && earlier.First == Reeh && OfShabbat(date.AddDays(-14), israel, earlier).Haftarah != Portions[Reeh].Haftarah)
                    haftarah = Portions[KiTeitzei].Haftarah + ", 54:11-55:5";
            }

            string key = JewishCalendar.SpecialShabbat(date, israel);
            if (key != null && Special.TryGetValue(key, out SynagogueReading four)) return four;
            JewishDay hanukkah = JewishCalendar.Days(date, israel).FirstOrDefault(item => item.Key == "Hanukkah");
            if (hanukkah != null) return R(HanukkahMaftir[hanukkah.Number - 1], hanukkah.Number == 8 ? "I Kings 7:40-50" : "Zechariah 2:14-4:7");
            if (key == "ShabbatShuva")
                return first == Haazinu ? R(maftir, "Hosea 14:2-10; Joel 2:15-27", "Hosea 14:2-10; Micah 7:18-20") : R(maftir, "Hosea 14:2-10; Micah 7:18-20");

            // The first of the three of rebuke is Pinchas when it is read after the 17th of Tammuz.
            int month = JewishCalendar.MonthNumber(date), day = Calendar.GetDayOfMonth(date);
            if (first == Pinchas && (month == Tammuz && day > 17 || month == Av))
            {
                haftarah = "Jeremiah 1:1-2:3";
                sephardic = null;
            }
            if (key == "ShabbatHagadol") return R(maftir, "Malachi 3:4-24");
            if (HasRoshChodesh(date, israel))
                return (first == Masei && single) || torah.Second == Masei
                    ? R("Numbers 28:9-15", haftarah, (sephardic ?? haftarah) + "; Isaiah 66:1, 66:23")
                    : R("Numbers 28:9-15", "Isaiah 66:1-24");
            if (HasRoshChodesh(date.AddDays(1), israel))
            {
                bool consolation = first >= Vaetchanan && first <= Nitzavim || first == Devarim || first == Matot || first == Masei || torah.Second == Masei;
                if (!consolation) return R(maftir, "I Samuel 20:18-42");
            }
            return R(maftir, haftarah, sephardic);
        }

        // A day without a portion: the readings of a festival (and of a Shabbat of its middle days), Tisha B'Av's haftarah.
        private static SynagogueReading OfFestival(DateTime date, bool israel)
        {
            if (JewishCalendar.Days(date, israel).Any(item => item.Key == "TishaBeav")) return R(null, "Jeremiah 8:13-9:23");
            int month = JewishCalendar.MonthNumber(date), day = Calendar.GetDayOfMonth(date);
            bool shabbat = date.DayOfWeek == DayOfWeek.Saturday;
            char place = israel ? 'i' : 'd';
            foreach (var festival in Festivals)
                if (festival.Month == month && festival.Day == day && (festival.Place == 'b' || festival.Place == place) && (!festival.ShabbatOnly || shabbat))
                    return festival.Reading;
            return null;
        }

        private static readonly string[] Labels = { "Maftir", "Haftarah", "Sephardi" };
        private static readonly string[] LabelsRussian = { "Мафтир", "Гафтара", "сефарды" };
        private static readonly string[] LabelsHebrew = { "מפטיר", "הפטרה", "ספרדים" };

        private static string[] LabelsIn(string language) => language == "עברית" ? LabelsHebrew : language == "русский" ? LabelsRussian : Labels;

        /// <summary>"Maftir: Genesis 50:23–26"; null when the day has none.</summary>
        public static string MaftirLine(SynagogueReading reading, string language) =>
            reading?.Maftir == null ? null : LabelsIn(language)[0] + ": " + Localize(reading.Maftir, language);

        /// <summary>"Haftarah: I Kings 2:1–12", with "· Sephardi: ..." when the Sephardi custom reads another; null when the day has none.</summary>
        public static string HaftarahLine(SynagogueReading reading, string language)
        {
            if (reading?.Haftarah == null) return null;
            string[] labels = LabelsIn(language);
            string line = labels[1] + ": " + Localize(reading.Haftarah, language);
            return reading.Sephardic == null ? line : line + " · " + labels[2] + ": " + Localize(reading.Sephardic, language);
        }

        // The names of the books in the three languages: English, Russian, Hebrew.
        private static readonly Dictionary<string, string[]> Books = new Dictionary<string, string[]>
        {
            ["Genesis"] = new[] { "Genesis", "Берешит", "בראשית" },
            ["Exodus"] = new[] { "Exodus", "Шмот", "שמות" },
            ["Leviticus"] = new[] { "Leviticus", "Ваикра", "ויקרא" },
            ["Numbers"] = new[] { "Numbers", "Бемидбар", "במדבר" },
            ["Deuteronomy"] = new[] { "Deuteronomy", "Дварим", "דברים" },
            ["Joshua"] = new[] { "Joshua", "Йегошуа", "יהושע" },
            ["Judges"] = new[] { "Judges", "Шофтим", "שופטים" },
            ["I Samuel"] = new[] { "I Samuel", "Шмуэль I", "שמואל א׳" },
            ["II Samuel"] = new[] { "II Samuel", "Шмуэль II", "שמואל ב׳" },
            ["I Kings"] = new[] { "I Kings", "Мелахим I", "מלכים א׳" },
            ["II Kings"] = new[] { "II Kings", "Мелахим II", "מלכים ב׳" },
            ["Isaiah"] = new[] { "Isaiah", "Йешаягу", "ישעיהו" },
            ["Jeremiah"] = new[] { "Jeremiah", "Ирмеягу", "ירמיהו" },
            ["Ezekiel"] = new[] { "Ezekiel", "Йехезкель", "יחזקאל" },
            ["Hosea"] = new[] { "Hosea", "Ошеа", "הושע" },
            ["Joel"] = new[] { "Joel", "Йоэль", "יואל" },
            ["Amos"] = new[] { "Amos", "Амос", "עמוס" },
            ["Obadiah"] = new[] { "Obadiah", "Овадья", "עובדיה" },
            ["Micah"] = new[] { "Micah", "Миха", "מיכה" },
            ["Habakkuk"] = new[] { "Habakkuk", "Хавакук", "חבקוק" },
            ["Zechariah"] = new[] { "Zechariah", "Зехарья", "זכריה" },
            ["Malachi"] = new[] { "Malachi", "Малахи", "מלאכי" },
        };

        public static IReadOnlyCollection<string> BookKeys => Books.Keys;

        private static readonly Regex BookName = new Regex(@"(?:I{1,2} )?[A-Z][a-z]+(?= \d)", RegexOptions.Compiled);
        private static readonly Regex Number = new Regex(@"\d+", RegexOptions.Compiled);

        /// <summary>
        /// A reference with the names of its books in the language and a dash for the hyphen: "Isaiah 54:1-10" is "Йешаягу
        /// 54:1–10"; in Hebrew the chapters and verses are in letters ("ישעיהו נ״ד:א׳–י׳").
        /// </summary>
        public static string Localize(string reference, string language)
        {
            if (reference == null) return null;
            int column = language == "עברית" ? 2 : language == "русский" ? 1 : 0;
            string text = BookName.Replace(reference, match => Books.TryGetValue(match.Value, out string[] names) ? names[column] : match.Value).Replace('-', '–');
            return column == 2 ? Number.Replace(text, match => DafYomi.HebrewNumber(int.Parse(match.Value, CultureInfo.InvariantCulture))) : text;
        }
    }
}
