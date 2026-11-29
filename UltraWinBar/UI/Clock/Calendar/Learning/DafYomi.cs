using System;
using System.Text;

namespace UltraWinBar.Utilities
{
    /// <summary>A page of the Talmud: the tractate (an index into <see cref="DafYomi"/>'s list) and the number of the page.</summary>
    public sealed record DafPage(int Tractate, int Page);

    /// <summary>
    /// The Daf Yomi of the Babylonian Talmud, a page a day since 11 September 1923: the cycles of 2702 days up to 24 June
    /// 1975 (the Yerushalmi's Shekalim then had 12 pages, not 21) and of 2711 days since, the fourteenth of them from 5 January
    /// 2020 (Berachot 2). Kinnim, Tamid and Midot go on from the page where Meilah ends, as the printed Talmud numbers them.
    /// </summary>
    public static class DafYomi
    {
        private static readonly DateTime FirstCycle = new DateTime(1923, 9, 11), LongCycle = new DateTime(1975, 6, 24);

        // The first page and the number of days of each tractate, in the order of the cycle.
        private static readonly (int First, int Days)[] Pages =
        {
            (2, 63), (2, 156), (2, 104), (2, 120), (2, 21), (2, 87), (2, 55), (2, 39), (2, 34), (2, 30),
            (2, 31), (2, 28), (2, 26), (2, 121), (2, 111), (2, 90), (2, 65), (2, 48), (2, 89), (2, 81),
            (2, 118), (2, 118), (2, 175), (2, 112), (2, 23), (2, 48), (2, 75), (2, 13), (2, 119), (2, 109),
            (2, 141), (2, 60), (2, 33), (2, 33), (2, 27), (2, 21), (23, 3), (26, 8), (34, 4), (2, 72),
        };

        private const int Shekalim = 4, ShekalimBefore1975 = 12;

        // The names in English, Russian and Hebrew, in the order of the cycle.
        private static readonly string[][] Names =
        {
            new[] { "Berachot", "Брахот", "ברכות" }, new[] { "Shabbat", "Шабат", "שבת" }, new[] { "Eruvin", "Эрувин", "עירובין" },
            new[] { "Pesachim", "Песахим", "פסחים" }, new[] { "Shekalim", "Шекалим", "שקלים" }, new[] { "Yoma", "Йома", "יומא" },
            new[] { "Sukkah", "Сукка", "סוכה" }, new[] { "Beitzah", "Беца", "ביצה" }, new[] { "Rosh Hashanah", "Рош а-Шана", "ראש השנה" },
            new[] { "Taanit", "Таанит", "תענית" }, new[] { "Megillah", "Мегила", "מגילה" }, new[] { "Moed Katan", "Моэд катан", "מועד קטן" },
            new[] { "Chagigah", "Хагига", "חגיגה" }, new[] { "Yevamot", "Йевамот", "יבמות" }, new[] { "Ketubot", "Кетубот", "כתובות" },
            new[] { "Nedarim", "Недарим", "נדרים" }, new[] { "Nazir", "Назир", "נזיר" }, new[] { "Sotah", "Сота", "סוטה" },
            new[] { "Gittin", "Гитин", "גיטין" }, new[] { "Kiddushin", "Кидушин", "קידושין" }, new[] { "Bava Kamma", "Бава кама", "בבא קמא" },
            new[] { "Bava Metzia", "Бава меция", "בבא מציעא" }, new[] { "Bava Batra", "Бава батра", "בבא בתרא" }, new[] { "Sanhedrin", "Санедрин", "סנהדרין" },
            new[] { "Makkot", "Макот", "מכות" }, new[] { "Shevuot", "Шевуот", "שבועות" }, new[] { "Avodah Zarah", "Авода зара", "עבודה זרה" },
            new[] { "Horayot", "Орайот", "הוריות" }, new[] { "Zevachim", "Зевахим", "זבחים" }, new[] { "Menachot", "Менахот", "מנחות" },
            new[] { "Chullin", "Хулин", "חולין" }, new[] { "Bechorot", "Бехорот", "בכורות" }, new[] { "Arachin", "Арахин", "ערכין" },
            new[] { "Temurah", "Тмура", "תמורה" }, new[] { "Keritot", "Критот", "כריתות" }, new[] { "Meilah", "Меила", "מעילה" },
            new[] { "Kinnim", "Киним", "קינים" }, new[] { "Tamid", "Тамид", "תמיד" }, new[] { "Midot", "Мидот", "מידות" },
            new[] { "Niddah", "Нида", "נדה" },
        };

        /// <summary>The number of tractates in the cycle.</summary>
        public static int Count => Pages.Length;

        /// <summary>The days of a cycle: 2702 up to 24 June 1975, 2711 since.</summary>
        public static int CycleLength(bool beforeLongCycles) => beforeLongCycles ? 2702 : 2711;

        /// <summary>The page of the date, or null before the first cycle (11 September 1923).</summary>
        public static DafPage On(DateTime date)
        {
            date = date.Date;
            if (date < FirstCycle) return null;
            bool before = date < LongCycle;
            int day = (date - (before ? FirstCycle : LongCycle)).Days % CycleLength(before);
            for (int tractate = 0; tractate < Pages.Length; tractate++)
            {
                int days = before && tractate == Shekalim ? ShekalimBefore1975 : Pages[tractate].Days;
                if (day < days) return new DafPage(tractate, Pages[tractate].First + day);
                day -= days;
            }
            return null;
        }

        /// <summary>The name of a tractate in the language ("Shabbat", "Шабат", "שבת"; English for the others).</summary>
        public static string TractateName(int tractate, string language) =>
            Names[tractate][language == "עברית" ? 2 : language == "русский" ? 1 : 0];

        /// <summary>"Shabbat 15"; in Hebrew the page is in letters ("שבת ט״ו"). Null for none.</summary>
        public static string Describe(DafPage page, string language) => page == null ? null
            : TractateName(page.Tractate, language) + " " + (language == "עברית" ? HebrewNumber(page.Page) : page.Page.ToString(System.Globalization.CultureInfo.InvariantCulture));

        private static readonly string[] Label = { "Daf Yomi", "Даф йоми", "דף יומי" };

        public static string LabelOf(string language) => Label[language == "עברית" ? 2 : language == "русский" ? 1 : 0];

        /// <summary>A number up to 399 in Hebrew letters: "ב׳", "ט״ו", "ט״ז", "קנ״ז"; 15 and 16 are not written with the name of God.</summary>
        public static string HebrewNumber(int number)
        {
            if (number < 1 || number > 399) return number.ToString(System.Globalization.CultureInfo.InvariantCulture);
            string[] hundreds = { "", "ק", "ר", "ש" }, tens = { "", "י", "כ", "ל", "מ", "נ", "ס", "ע", "פ", "צ" },
                ones = { "", "א", "ב", "ג", "ד", "ה", "ו", "ז", "ח", "ט" };
            int rest = number % 100;
            var letters = new StringBuilder(hundreds[number / 100]);
            if (rest == 15) letters.Append("טו");
            else if (rest == 16) letters.Append("טז");
            else letters.Append(tens[rest / 10]).Append(ones[rest % 10]);
            string text = letters.ToString();
            return text.Length == 1 ? text + "׳" : text.Substring(0, text.Length - 1) + "״" + text.Substring(text.Length - 1);
        }
    }
}
