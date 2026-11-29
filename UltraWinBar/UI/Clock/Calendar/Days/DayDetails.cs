using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UltraWinBar.Utilities
{
    /// <summary>
    /// A line of the times of a day: what it is and when ("Netz HaChama", "06:02"). Rest marks the lighting of the candles or
    /// the havdalah of a day of rest, Chanukah the lighting of the candles of Hanukkah, Moon the moment of an actual new moon (1)
    /// or full moon (2), Now the present moment (see <see cref="DayDetailsBuilder.WithNow"/>); At is the moment by the place's
    /// clocks, null when there is none (the sun does not reach the angle); Fast marks the beginning or the end of a fast.
    /// </summary>
    public sealed record TimeLine(string Name, string Time, bool Rest = false, bool Chanukah = false, int Moon = 0, bool Now = false, DateTime? At = null, bool Fast = false);

    /// <summary>What the calendar says about a day, ready to show: every text is in the language of the settings.</summary>
    public sealed record DayDetails(string Heading, string HebrewDate, string Portion, IReadOnlyList<string> Events,
        IReadOnlyList<string> Yahrzeits, string Molad, string Place, IReadOnlyList<TimeLine> Times, string Rest, int Chanukah = 0,
        IReadOnlyList<EclipseLine> Eclipses = null, PrayerLine Prayer = null, string Hallel = null, string DafYomi = null,
        string Maftir = null, string Haftarah = null);

    /// <summary>A change between the summer and the winter prayers, in a sentence, and whether it is to the winter ones.</summary>
    public sealed record PrayerLine(string Text, bool Winter);

    /// <summary>An eclipse of the day: its Hebrew name, what it is, and when it is greatest (and whether the place sees it).</summary>
    public sealed record EclipseLine(bool Solar, string Name, string Text);

    /// <summary>The fill of a day's cell besides the common one: lighter for a Shabbat, rose for a festival, darker for a lesser fast.</summary>
    public enum DayShade { None, Shabbat, YomTov, Fast }

    /// <summary>A day of the month grid: its numbers, the one thing worth showing in the cell, and what it says when pointed at.</summary>
    public sealed record DayCell(DateTime Date, string GregorianNumber, string HebrewNumber, string Marker, bool OutsideMonth,
        bool IsToday, bool IsRest, bool HasYahrzeit, string Tooltip, string HebrewLabel = "", string GregorianLabel = "",
        string Portion = null, IReadOnlyList<CellEvent> Events = null, bool EveningEnds = false, bool EveningBegins = false,
        int Omer = 0, string OmerText = null, int Chanukah = 0, bool SolarEclipse = false, bool LunarEclipse = false,
        bool NewMoon = false, bool FullMoon = false, string Prayer = null, bool PrayerWinter = false, Mourning Mourning = Mourning.None,
        DayShade Shade = DayShade.None, bool MajorFast = false)
    {
        public bool HasPrayer => Prayer != null;
        public bool HasOmer => Omer > 0;
        public bool HasChanukah => Chanukah > 0;
    }

    /// <summary>A festival, fast, minor day or Rosh Chodesh in a cell, with its kind (the color of its block).</summary>
    public sealed record CellEvent(string Name, DayKind Kind);

    /// <summary>
    /// Puts together what the calendar window shows: from the date, the place (or none) and the settings it makes the texts of
    /// the grid cell and of the details of a day. The words around the names come from <c>text</c>, the strings of the program.
    /// </summary>
    public static class DayDetailsBuilder
    {
        /// <summary>The country codes of the place data that are the Land of Israel, where the festivals last a day less.</summary>
        public static bool IsLandOfIsrael(HebrewPlace place) => place != null && (place.CountryCode == "IL" || place.CountryCode == "PS");

        /// <summary>
        /// The marks by the clock's weekday for a Hebrew day: whether it has a yahrzeit that is shown (not hidden), and its day
        /// of the Omer (0 outside it).
        /// </summary>
        public static (bool Yahrzeit, int Omer) MarksOf(DateTime hebrewDay, ICollection<string> hidden) =>
            (Yahrzeits.On(hebrewDay, hidden).Count > 0, JewishCalendar.OmerDay(hebrewDay));

        /// <summary>
        /// The candles of Hanukkah lit on the evening of a civil date, besides the shamash (0 when none): the evening of
        /// 24 Kislev has 1, so a Friday has its candles before the Shabbat comes in.
        /// </summary>
        public static int ChanukahTonight(DateTime civilDate) => JewishCalendar.ChanukahCandles(civilDate.Date.AddDays(1));

        /// <summary>The day of the Omer as a line: "Day 23 of the Omer — Netzach she'b'Tiferet"; null outside it.</summary>
        public static string OmerLine(int day, string language, Func<string, string> text) =>
            day > 0 ? string.Format(text("calendar_omer_day"), day) + " — " + JewishCalendar.OmerSefira(day, language) : null;

        /// <summary>A civil date as dd.mm.yyyy, with no name of a month, the same in every language ("23.11.2026").</summary>
        public static string CivilDate(DateTime date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

        public static CultureInfo CultureOf(string language)
        {
            try
            {
                return language == "русский" ? new CultureInfo("ru-RU") : language == "עברית" ? new CultureInfo("he-IL")
                    : language == "English" ? new CultureInfo("en-US") : CultureInfo.CurrentCulture;
            }
            catch (CultureNotFoundException)
            {
                return CultureInfo.CurrentCulture;
            }
        }

        // A day of the Hebrew calendar as the name of the day with its number in the festival ("Hanukkah, day 3 of 8").
        private static string EventName(JewishDay day, string language, Func<string, string> text) =>
            day.Count > 1 ? string.Format(text("calendar_day_of"), day.Name(language), day.Number, day.Count) : day.Name(language);

        // An eclipse as "Likui Levana — total lunar eclipse".
        private static string EclipseName(Eclipse eclipse, Func<string, string> text) =>
            text(eclipse.Solar ? "calendar_likui_chama" : "calendar_likui_levana") + " — " +
            string.Format(text(eclipse.Solar ? "calendar_eclipse_solar" : "calendar_eclipse_lunar"),
                text("calendar_eclipse_" + eclipse.Kind.ToString().ToLowerInvariant()));

        // A moment as the clocks of the place show it (the computer's without a place).
        private static DateTime LocalOf(DateTime utc, HebrewPlace place) =>
            place != null ? OnClock(utc, place).Value : TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), TimeZoneInfo.Local);

        // The eclipses and the actual new and full moons of a date by the clocks of the place.
        private static IReadOnlyList<Eclipse> EclipsesOn(DateTime date, HebrewPlace place) => Eclipses.On(date, utc => LocalOf(utc, place));

        private static IReadOnlyList<LunarPhase> PhasesOn(DateTime date, HebrewPlace place) => MoonPhases.On(date, utc => LocalOf(utc, place));

        // The changes of the prayers of the date: their names, the sentences about them ("To summer prayers: Morid HaTal (from
        // Musaf)", a line each) and the season; the changes of one day are of one season (Pesach in Israel: Morid HaTal and V'ten Bracha).
        private static (string Name, string Sentence, bool Winter)? PrayerOf(DateTime date, bool israel, Func<string, string> text)
        {
            var changes = JewishCalendar.PrayerChangesOn(date, israel);
            if (changes.Count == 0) return null;
            var names = new List<string>();
            var sentences = new List<string>();
            bool winter = false;
            foreach (PrayerChange change in changes)
            {
                string key, when;
                (key, when, winter) = change switch
                {
                    PrayerChange.MashivHaruach => ("calendar_prayer_mashiv", "calendar_prayer_from_musaf", true),
                    PrayerChange.VetenTal => ("calendar_prayer_veten_tal", "calendar_prayer_from_maariv", true),
                    PrayerChange.VetenBracha => ("calendar_prayer_veten_bracha", "calendar_prayer_from_maariv", false),
                    _ => ("calendar_prayer_morid_hatal", "calendar_prayer_from_musaf", false),
                };
                string name = text(key);
                string sentence = string.Format(text(winter ? "calendar_prayer_to_winter" : "calendar_prayer_to_summer"), name, text(when));
                // Outside Israel the Ashkenazi rite does not say Morid HaTal (the Sephardi one does).
                if (change == PrayerChange.MoridHatal && !israel) sentence += " — " + text("calendar_prayer_ashkenaz_none");
                names.Add(name);
                sentences.Add(sentence);
            }
            return (string.Join(" · ", names), string.Join(Environment.NewLine, sentences), winter);
        }

        // The names of the days that are not among JewishCalendar.Days: the Shabbat with a name of its own (HaGadol, Zachor...), the
        // Shabbat that blesses the coming month, the blessing of the sun.
        // Full, the Shabbat has the word Shabbat in its name (the details); not full, it has not (inside the cell of a Shabbat).
        private static List<string> NamedDays(DateTime date, bool israel, string language, bool full)
        {
            var names = new List<string>();
            string key = JewishCalendar.SpecialShabbat(date, israel);
            if (key != null) names.Add(JewishCalendar.SpecialShabbatName(key, language, full));
            JewishDay blessed = JewishCalendar.Mevarchim(date);
            if (blessed != null) names.Add(JewishCalendar.MevarchimName(blessed, language, full));
            if (JewishCalendar.BirkatHachama(date)) names.Add(JewishCalendar.BirkatHachamaName(language));
            return names;
        }

        // The Hallel of the day as a line ("Complete Hallel"), and its Daf Yomi ("Daf Yomi: Shabbat 15"); null when there is none.
        private static string HallelLine(DateTime date, bool israel, string language) => JewishCalendar.HallelName(JewishCalendar.HallelOn(date, israel), language);

        // The maftir and the haftarah of a Shabbat or a festival as two lines ("Maftir: Genesis 50:23–26"); null for a day without.
        private static (string Maftir, string Haftarah) ReadingLines(DateTime date, bool israel, string language)
        {
            SynagogueReading reading = Haftarot.On(date, israel);
            return (Haftarot.MaftirLine(reading, language), Haftarot.HaftarahLine(reading, language));
        }

        private static string DafLine(DateTime date, string language)
        {
            string page = DafYomi.Describe(DafYomi.On(date), language);
            return page == null ? null : DafYomi.LabelOf(language) + ": " + page;
        }

        // The beginning and the end of a fast, as the rows of the times with their moments (by the place's clocks): most fasts
        // begin at dawn, Tisha B'Av at the sunset before it and Yom Kippur with the candles before it; all end at nightfall
        // (the fast of the firstborn is broken at a feast, with no hour of its own).
        private static List<(string Name, DateTime At)> FastRows(DateTime date, bool israel, string language, IReadOnlyDictionary<Zman, DateTime?> day, HebrewPlace place)
        {
            var rows = new List<(string Name, DateTime At)>();
            void Row(bool begins, string fast, DateTime? utc)
            {
                DateTime? at = OnClock(utc, place);
                if (at.HasValue) rows.Add((JewishCalendar.FastEdgeName(begins, language) + (fast == null ? "" : " — " + fast), at.Value));
            }
            foreach (JewishDay today in JewishCalendar.Days(date, israel))
            {
                if (today.Kind != DayKind.Fast && today.Key != "YomKippur") continue;
                if (today.Kind == DayKind.Fast && today.Key != "TishaBeav") Row(true, null, day[Zman.Alot]);
                if (today.Key != "FastOfFirstborn") Row(false, null, day[Zman.Tzeit]);
            }
            foreach (JewishDay tomorrow in JewishCalendar.Days(date.AddDays(1), israel))
            {
                if (tomorrow.Key == "TishaBeav") Row(true, tomorrow.Name(language), day[Zman.Sunset]);
                if (tomorrow.Key == "YomKippur") Row(true, tomorrow.Name(language), day[Zman.CandleLighting]);
            }
            return rows;
        }

        // A phase as "New moon (astronomical)" and the time of it.
        private static string PhaseName(LunarPhase phase, Func<string, string> text) => text(phase.Full ? "calendar_moon_full" : "calendar_moon_new");

        /// <summary>
        /// The cell of a day. The names of its Shabbat (HaGadol, Mevarchim) are short, as inside the cell of a Shabbat; with
        /// <paramref name="fullNames"/> they are whole, as in the details.
        /// </summary>
        public static DayCell Cell(DateTime date, DateTime month, DateTime today, bool israel, string language, ICollection<string> hidden,
            Func<string, string> text, HebrewPlace place = null, bool fullNames = false)
        {
            var events = JewishCalendar.Days(date.Date, israel);
            var people = Yahrzeits.On(date, hidden);
            TorahReading reading = date.DayOfWeek == DayOfWeek.Saturday ? TorahReadings.ForShabbat(date, israel) : null;
            string marker = events.Count > 0 ? EventName(events.OrderBy(day => day.Kind == DayKind.RoshChodesh ? 1 : 0).First(), language, text)
                : reading != null ? reading.Name(language) : "";
            var lines = events.Select(day => EventName(day, language, text)).ToList();
            // The days with a name of their own (a Shabbat like HaGadol or Zachor, Mevarchim, the blessing of the sun): after the portion, before the festivals.
            var named = NamedDays(date, israel, language, fullNames);
            lines.InsertRange(0, named);
            if (reading != null) lines.Insert(0, string.Format(text("calendar_portion"), reading.Name(language)));
            lines.AddRange(people.Select(person => person.Name(language)));
            var eclipses = EclipsesOn(date, place);
            lines.AddRange(eclipses.Select(eclipse => EclipseName(eclipse, text)));
            var prayer = PrayerOf(date, israel, text);
            if (prayer != null) lines.Add(prayer.Value.Sentence);
            var phases = PhasesOn(date, place);
            lines.AddRange(phases.Select(phase => PhaseName(phase, text) + " — " + LocalOf(phase.Utc, place).ToString("t", CultureOf(language))));
            // Bein HaMetzarim: its frame in the cell, its name in the tooltip.
            Mourning mourning = JewishCalendar.MourningOf(date);
            if (mourning != Mourning.None) lines.Add(JewishCalendar.MourningName(mourning, language));
            var (maftir, haftarah) = ReadingLines(date, israel, language);
            if (maftir != null) lines.Add(maftir);
            if (haftarah != null) lines.Add(haftarah);
            string hallel = HallelLine(date, israel, language), daf = DafLine(date, language);
            if (hallel != null) lines.Add(hallel);
            if (daf != null) lines.Add(daf);
            string hebrew = HebrewClockFormatter.FormatDate(date, language);
            string tooltip = string.Join(Environment.NewLine, new[] { CivilDate(date), hebrew }.Concat(lines));
            int omer = JewishCalendar.OmerDay(date);
            string number = hebrew.Length >= 2 ? hebrew.Substring(0, 2) : "";
            var blocks = events.OrderBy(day => day.Kind == DayKind.RoshChodesh ? 1 : 0).Select(day => new CellEvent(EventName(day, language, text), day.Kind)).ToList();
            blocks.InsertRange(0, named.Select(name => new CellEvent(name, DayKind.Minor)));
            // The cell shows the Hebrew date at its top right ("Kislev, 13") and the civil date at its bottom left ("23.11.2026").
            string civil = CivilDate(date);
            // 10 Tevet, 17 Tammuz and Tisha B'Av (the fasts of the destruction) have a black frame; the other fasts a darker fill.
            bool majorFast = events.Any(day => day.Key == "FastOfTevet" || day.Key == "FastOfTammuz" || day.Key == "TishaBeav");
            DayShade shade = events.Any(day => day.Kind == DayKind.YomTov) ? DayShade.YomTov
                : date.DayOfWeek == DayOfWeek.Saturday ? DayShade.Shabbat
                : !majorFast && events.Any(day => day.Kind == DayKind.Fast) ? DayShade.Fast : DayShade.None;
            return new DayCell(date.Date, date.Day.ToString(CultureInfo.InvariantCulture), number, marker,
                date.Month != month.Month, date.Date == today.Date, Zmanim.IsRestDay(date, israel), people.Count > 0, tooltip,
                HebrewClockFormatter.FormatMonthDay(date, language), civil,
                // The portion of a Shabbat, unless a festival's day is read instead; the days, festivals first.
                reading != null && !events.Any(day => day.Kind == DayKind.YomTov || day.Kind == DayKind.CholHamoed) ? reading.Name(language) : null,
                blocks,
                Omer: omer, OmerText: OmerLine(omer, language, text), Chanukah: ChanukahTonight(date),
                SolarEclipse: eclipses.Any(eclipse => eclipse.Solar), LunarEclipse: eclipses.Any(eclipse => !eclipse.Solar),
                NewMoon: phases.Any(phase => !phase.Full), FullMoon: phases.Any(phase => phase.Full),
                Prayer: prayer?.Name, PrayerWinter: prayer?.Winter ?? false, Mourning: mourning, Shade: shade, MajorFast: majorFast);
        }

        // The time as the clocks of the place show it: in its zone, or the computer's when none was chosen.
        private static DateTime? OnClock(DateTime? utc, HebrewPlace place)
        {
            if (!utc.HasValue) return null;
            return ZoneClock.Now(place.TimeZoneId, utc.Value) ?? TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc), TimeZoneInfo.Local);
        }

        private static string Short(DateTime? moment, CultureInfo culture) => moment.HasValue ? moment.Value.ToString("t", culture) : "—";

        /// <summary>
        /// The times of a day with the line of the present moment put where it falls among them, when the day is today by the
        /// clocks of the place; the times as they are for another day or no place. The line is named <paramref name="name"/>
        /// and shows the time to the minute.
        /// </summary>
        public static IReadOnlyList<TimeLine> WithNow(IReadOnlyList<TimeLine> times, DateTime date, HebrewPlace place, DateTime utcNow, string name, CultureInfo culture)
        {
            if (place == null) return times;
            DateTime now = LocalOf(utcNow, place);
            if (now.Date != date.Date) return times;
            var result = times.ToList();
            int index = result.FindIndex(line => line.At.HasValue && line.At.Value > now);
            result.Insert(index < 0 ? result.Count : index, new TimeLine(name, now.ToString("t", culture), Now: true, At: now));
            return result;
        }

        /// <summary>The day of the week by its number, "Day 4", and the Shabbat by its name: no names of the nations' days.</summary>
        public static string WeekdayOf(DateTime date, Func<string, string> text) => date.DayOfWeek == DayOfWeek.Saturday
            ? text("calendar_shabbat") : string.Format(text("calendar_weekday"), (int)date.DayOfWeek + 1);

        private static string WithDay(DateTime? moment, CultureInfo culture, Func<string, string> text) => moment.HasValue
            ? WeekdayOf(moment.Value, text) + " " + moment.Value.ToString("t", culture) : "—";

        public static DayDetails Describe(DateTime date, HebrewPlace place, string language, ICollection<string> hidden, Func<string, string> text)
        {
            date = date.Date;
            bool israel = IsLandOfIsrael(place);
            CultureInfo culture = CultureOf(language);
            var events = JewishCalendar.Days(date, israel).Select(day => EventName(day, language, text)).ToList();
            events.InsertRange(0, NamedDays(date, israel, language, true));

            // The portion of the Shabbat of the week; on the Shabbat itself it may be a festival's reading instead.
            DateTime shabbat = date;
            while (shabbat.DayOfWeek != DayOfWeek.Saturday) shabbat = shabbat.AddDays(1);
            TorahReading reading = TorahReadings.ForShabbat(shabbat, israel);
            string portion = reading != null ? string.Format(text("calendar_portion"), reading.Name(language))
                : date.DayOfWeek == DayOfWeek.Saturday && shabbat.Year > 1600 && shabbat.Year < 2200 ? text("calendar_festival_reading") : null;

            Molad molad = null;
            try { molad = Molads.Next(date); }
            catch (ArgumentOutOfRangeException) { }
            string moladText = molad == null ? null : string.Format(text("calendar_molad"), molad.MonthName(language),
                WeekdayOf(molad.MeanTime, text), molad.MeanTime.ToString("t", culture), molad.Parts);

            string placeText = null, rest = null;
            var times = new List<TimeLine>();
            if (place != null)
            {
                string zone = string.IsNullOrEmpty(place.TimeZoneId) ? null : ZoneClock.Describe(place.TimeZoneId, DateTime.UtcNow);
                // The festivals, Rosh Chodesh and portions go by the Land of Israel or the diaspora, by the place's country.
                placeText = string.Format(text("calendar_place"), (zone == null ? place.Display : place.Display + " · " + zone) + " · " + text(israel ? "calendar_israel" : "calendar_diaspora"));
                int candleMinutes = Zmanim.CandleLightingMinutesAt(place.Latitude, place.Longitude);
                var day = Zmanim.Of(date, place.Latitude, place.Longitude, candleMinutes);
                // The moments of the lines, to put the new or full moon among them where it falls.
                var moments = new List<DateTime?>();
                void Add(TimeLine line, DateTime? moment)
                {
                    times.Add(line with { At = moment });
                    moments.Add(moment);
                }
                foreach (Zman zman in new[]
                {
                    Zman.Alot, Zman.Misheyakir, Zman.Sunrise, Zman.ShemaGra, Zman.TefillaGra, Zman.Chatzot, Zman.MinchaGedola, Zman.MinchaKetana,
                    Zman.PlagHaMincha, Zman.Sunset, Zman.Tzeit,
                })
                    Add(new TimeLine(Zmanim.NameOf(zman, language), Short(OnClock(day[zman], place), culture)), OnClock(day[zman], place));
                // Hanukkah: on a Friday before the Shabbat candles, otherwise at nightfall (after the havdalah).
                RestEvent evening = Zmanim.EveningOf(date, israel);
                int candles = ChanukahTonight(date);
                TimeLine chanukah = candles == 0 ? null : new TimeLine(string.Format(text("calendar_chanukah_candles"), candles),
                    Short(OnClock(day[evening == RestEvent.CandleLighting ? Zman.CandleLighting : Zman.Tzeit], place), culture), Chanukah: true);
                DateTime? chanukahAt = OnClock(day[evening == RestEvent.CandleLighting ? Zman.CandleLighting : Zman.Tzeit], place);
                if (chanukah != null && evening == RestEvent.CandleLighting) Add(chanukah, chanukahAt);
                switch (evening)
                {
                    case RestEvent.CandleLighting:
                        Add(new TimeLine(Zmanim.NameOf(Zman.CandleLighting, language), Short(OnClock(day[Zman.CandleLighting], place), culture), true), OnClock(day[Zman.CandleLighting], place));
                        break;
                    case RestEvent.CandleLightingAfterNightfall:
                        Add(new TimeLine(text("calendar_candles_after_dark"), Short(OnClock(day[Zman.Tzeit], place), culture), true), OnClock(day[Zman.Tzeit], place));
                        break;
                    case RestEvent.Havdalah:
                        Add(new TimeLine(text("calendar_havdalah"), Short(OnClock(day[Zman.Tzeit], place), culture), true), OnClock(day[Zman.Tzeit], place));
                        break;
                }
                if (chanukah != null && evening != RestEvent.CandleLighting) Add(chanukah, chanukahAt);
                // Midnight last: after the evening's candles or havdalah.
                Add(new TimeLine(Zmanim.NameOf(Zman.ChatzotHaLayla, language), Short(OnClock(day[Zman.ChatzotHaLayla], place), culture)), OnClock(day[Zman.ChatzotHaLayla], place));
                // The actual new or full moon of the day, before the first time that is later than it.
                foreach (LunarPhase phase in PhasesOn(date, place))
                {
                    DateTime at = LocalOf(phase.Utc, place);
                    int index = moments.FindIndex(moment => moment.HasValue && moment.Value > at);
                    if (index < 0) index = times.Count;
                    times.Insert(index, new TimeLine(PhaseName(phase, text), at.ToString("t", culture), Moon: phase.Full ? 2 : 1, At: at));
                    moments.Insert(index, at);
                }

                // The beginning and end of a fast, each before the first time that is later than it.
                foreach (var (fastName, fastAt) in FastRows(date, israel, language, day, place))
                {
                    int index = times.FindIndex(line => line.At.HasValue && line.At.Value > fastAt);
                    times.Insert(index < 0 ? times.Count : index, new TimeLine(fastName, fastAt.ToString("t", culture), At: fastAt, Fast: true));
                }

                // A day of rest begins at the candle lighting before it and ends at nightfall of the last day of a run of them.
                if (Zmanim.IsRestDay(date, israel))
                {
                    DateTime first = date, last = date;
                    while (Zmanim.IsRestDay(first.AddDays(-1), israel)) first = first.AddDays(-1);
                    while (Zmanim.IsRestDay(last.AddDays(1), israel)) last = last.AddDays(1);
                    var before = Zmanim.Of(first.AddDays(-1), place.Latitude, place.Longitude, candleMinutes);
                    var after = Zmanim.Of(last, place.Latitude, place.Longitude);
                    // One line; the days only when the rest lasts more than one day.
                    DateTime? lit = OnClock(before[Zman.CandleLighting], place), dark = OnClock(after[Zman.Tzeit], place);
                    rest = first == last ? string.Format(text("calendar_rest_span"), Short(lit, culture), Short(dark, culture))
                        : string.Format(text("calendar_rest_span"), WithDay(lit, culture, text), WithDay(dark, culture, text));
                }
            }

            // An eclipse: what it is, when it is greatest by the place's clocks; for the moon's, whether it is up there then.
            var eclipseLines = EclipsesOn(date, place).Select(eclipse =>
            {
                DateTime local = LocalOf(eclipse.Utc, place);
                string line = string.Format(text(eclipse.Solar ? "calendar_eclipse_solar" : "calendar_eclipse_lunar"),
                    text("calendar_eclipse_" + eclipse.Kind.ToString().ToLowerInvariant())) + " · " + string.Format(text("calendar_eclipse_at"), local.ToString("t", culture));
                if (!eclipse.Solar && place != null)
                    line += " · " + text(Eclipses.MoonUp(eclipse, place.Latitude, place.Longitude) ? "calendar_eclipse_visible" : "calendar_eclipse_hidden");
                return new EclipseLine(eclipse.Solar, text(eclipse.Solar ? "calendar_likui_chama" : "calendar_likui_levana"), line);
            }).ToArray();

            var readings = ReadingLines(date, israel, language);
            return new DayDetails(CivilDate(date), HebrewClockFormatter.FormatDate(date, language), portion, events,
                Yahrzeits.On(date, hidden).Select(person => person.Name(language)).ToArray(), moladText, placeText, times, rest, ChanukahTonight(date),
                eclipseLines, PrayerOf(date, israel, text) is { } change ? new PrayerLine(change.Sentence, change.Winter) : null,
                HallelLine(date, israel, language), DafLine(date, language), readings.Maftir, readings.Haftarah);
        }

        /// <summary>
        /// The two months of the Hebrew calendar a Gregorian month spans, with the year: "Cheshvan – Kislev 5787", or with both
        /// years when the month spans the turn of the year ("Elul 5786 – Tishrei 5787").
        /// </summary>
        public static string HebrewMonths(DateTime month, string language)
        {
            var calendar = new HebrewCalendar();
            DateTime first = new DateTime(month.Year, month.Month, 1), last = first.AddMonths(1).AddDays(-1);
            string Name(DateTime day) => HebrewClockFormatter.MonthName(JewishCalendar.MonthNumber(day), calendar.IsLeapYear(calendar.GetYear(day)), language);
            int yearFirst = calendar.GetYear(first), yearLast = calendar.GetYear(last);
            string a = Name(first), b = Name(last);
            if (yearFirst != yearLast) return $"{a} {yearFirst} – {b} {yearLast}";
            return a == b ? $"{a} {yearFirst}" : $"{a} – {b} {yearFirst}";
        }
    }
}
