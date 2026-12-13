# Jewish calendar

**Languages:** **English** · [עברית](clock-calendar.he.md) · [Русский](clock-calendar.ru.md)

The clock of UltraWinBar can carry the Hebrew date, and a click on it opens the Jewish calendar. This document describes what the calendar does, one feature to a block, and then how it is made and where its data comes from. Every block stands on its own, so a feature can be changed, translated and kept up to date without touching the others. [Back to the README](../../../README.md).

## Opening and closing

A click, or a double click, on the Hebrew date of the clock opens the calendar (on a vertical panel, on the whole Hebrew block). It opens at once: the window is made ahead (see "Preparing the window").

There is one calendar only. A second click on the date closes the one in sight; one under other windows is brought up over them; one on another virtual desktop is brought to this one (the program never switches desktops to follow a window). Escape closes the calendar too.

## The window

The window has a title bar of its own in the look of the theme (a bar of the accent, the title, the settings gear, the minimize dash, the close cross). It fills the work area of the clock's screen and can be neither resized nor maximized; it can be minimized into the panels' task list, where it has a button only while it is minimized.

The open window follows the clock: each minute the line of the present moment moves among the times, and when the day or the evening (sunset) turns, the grid and the details are made again, as if the window had just been opened (a window that stood on today goes on to the new today; a day chosen elsewhere stays). A minimized window waits for every tenth minute, and when it is brought back it catches up at once.

The area is two columns. At the left, over the grid, the month row: the arrows, the civil date of the chosen day, its week's portion, its Hebrew date, the switch of the grid and the Today button. At the right the details of the day, the whole height of the window, on a surface of the same fill and hairline as the grid's (the cards in it have no frames of their own, so there are fewer borders, not more). The row's buttons stand in line with the cards' edges.

## The month grid

The grid shows five weeks, six only for a month that reaches into a sixth, the days always in order; the weeks are all as high as the fullest day, and only when the month does not fit on the screen do the weeks with less in them give way. The day cards lie on whole pixels, all columns and weeks the same, so the gaps between them are equal whatever the width.

A button beside Today switches the grid between civil months and Hebrew ones (1 Kislev to the end of Kislev). The arrows, PageUp and PageDown and the arrow keys follow the kind shown, and the choice is kept. In a Hebrew month the days run from the right edge to the left and the arrows work the other way, tips included.

The weekdays over the grid are numbered 1 (Sunday) to 6 (Friday), then Shabbat: no day names of a language, anywhere.

## The cell of a day

At the top right the Hebrew date ("Kislev, 13"), at the bottom left the civil date (dd.mm.yyyy, with no name of a month, in every language), between them the week's portion as a solid accent badge and the special days as blocks coloured by kind: festival, Chol HaMoed, fast, minor day, Rosh Chodesh.

The names of a Shabbat leave out the word Shabbat inside the cell ("HaGadol", "Mevarchim - Tevet"); the details name it whole. A change between the summer and the winter prayers is a block too, blue for the winter, orange for the summer.

A cell has no popup: what it holds is in the details of the day.

## Fills and frames of the cells

A Shabbat has a lighter fill, a festival a rose one, the lesser fasts (Gedaliah, Esther, the firstborn) a darker one. The fasts of the destruction (10 Tevet, 17 Tammuz, Tisha B'Av) have a black frame; Bein HaMetzarim (the Three Weeks, 17 Tammuz to Tisha B'Av) has a black frame and the Nine Days a darker and thicker one.

Today has a thick accent frame and the accent's soft fill, and the day under the pointer is lit.

## Signs in the cell

A memorial candle with its flame and glow at the top left marks a yahrzeit. During the Omer the cell shows the tree of the sefirot and the day of the count; during Hanukkah a hanukkiah with the candles of its evening.

At the bottom right, beside the civil date, stand the signs of an eclipse, of the new moon and of the full moon, so they never run into the Hebrew month.

## The turn of the day in the grid

From the sunset of the place to midnight, the day that is ending (its lower right half) and the day whose Hebrew date has begun (its upper left half) share a diagonal shade, a parallelogram across the two cells.

## The details of a day

The column at the right holds cards, closely spaced:

- the day's special days: blocks, and one line from the candles to nightfall ("16:16 (candle lighting) - 17:14 (nightfall)"); days of rest in a row are named by number;
- the maftir and the haftarah, the Hallel and the Daf Yomi;
- the counting of the Omer: the tree, the day, from the seventh the weeks and days, the day's sefira within the week's;
- an eclipse, when there is one that day;
- the yahrzeits of the day;
- the times of the day, and the molad in two lines (of which month, and when).

The column is as wide as the plain rows of the times need, a gap and the frames, the same on every day, and the times stand at the right edge of their card; the candles, the fasts and the moons wrap their names instead of widening it.

## Copy and search buttons

The names of the yahrzeits and the Daf Yomi line have two buttons that float over the end of the row, on a raised chip, while the pointer is on the square at its right end: copy the text, and look it up with Google in the system's browser. They take no room, so the rows do not grow or move when they come.

## Times of the day (zmanim)

The times are computed by the program from the sun's coordinates, at the place and by the clock of its time zone. The opinions are the commonly kept ones: the hours are those of the Gra, dawn is the sun 16.1 degrees below the horizon, the earliest tallit and tefillin 11.5, nightfall 8.5, Rabbeinu Tam 72 minutes after sunset, candles 18 minutes before sunset (40 in Jerusalem and within 10 km of it), midnight halfway from sunset to the next sunrise.

The place of the times is in a popup under a globe by their heading (shown on hover, pinned and unpinned by a click).

## The list of times

Alot HaShachar, Misheyakir, Netz HaChama, Sof Zman Shema and Tefila (GRA), Chatzot HaYom, Mincha Gedola and Ketana, Plag HaMincha, Shkiah, Tzeit HaKochavim, Chatzot HaLayla: the Hebrew names as they are said, with no explanation and no brackets (also Havdalah, Molad Emet and Milui HaLevana, in all 46 languages).

Highlighted lines: the candles and the havdalah of a day of rest; the candles of Hanukkah ("Hanukkah candles: 3 + shamash") at their time; the beginning and the end of each fast (Yom Kippur's and Tisha B'Av's the evening before); the actual new and full moon where they fall among the times; and for today a line "Now" that moves with the minute.

## The place of the Hebrew date

The settings keep a place for the Hebrew date: a city of the world with 10 000 inhabitants or more, found by its English name (typing a start of its words, in any order, accents ignored; the region and the country count too, "paris texas"), or coordinates typed in with their country, and the time zone of the place. A city brings its own zone and typed-in coordinates the zone of the nearest city of the country; the user may change it, and it is never taken from the computer.

The cities (45 355 in 220 countries, with 334 time zones; GeoNames, CC BY 4.0) are part of the program. The place also decides whether the festivals and readings follow the Land of Israel or the diaspora, by its country.

## Typed coordinates

Coordinates are read in almost any form: a dot or a comma in the fraction; a comma, a semicolon, a colon, a slash or a space between the numbers, in any mixture; brackets and words around them; N, S, E, W (and С, Ю, В, З) and "lat", "lon", "широта", "долгота"; degrees, minutes and seconds.

Which number is the latitude is found from the text when it says so, from the sizes when only one order is possible (a latitude is up to 90 degrees), and from the country otherwise: the order that lands nearer to the cities of the country wins, and a point far from the country is flagged.

## Time zones

The clock has three time zones: the computer's own, a second and a third, chosen in the general settings. Each shows its time under the clock's own, with "+1" or "-1" when it is already the next or still the previous day there, and, with its check box set, its name: the one given in the settings (for example "Heart" for "Jerusalem"), else its place's. The rules of a zone (summer time and the laws that change it) are the ones Windows has, read again every few hours and whenever the computer's time changes. A zone this computer does not know is not offered. On a vertical panel a zone's name goes under its time.

The calendar goes by one of the three, the one it is told to: its clock decides the date, where the Hebrew day turns and the times of the day shown; the place gives only the coordinates and the country. The second and the third zone have a place of their own, asked for in the settings.

## The turn of the Hebrew day

With a place chosen, the Hebrew day changes at the sunset of the place: from sunset to midnight the date reads "02[01]" (the new day, and the day that is still on in brackets) and the weekday "Day-2[1]"; after midnight only the new one. With no place the Hebrew date changes at midnight of the computer's clock.

## Festivals, fasts and special days

The calendar knows the festivals with their day numbers (one day less in the Land of Israel, by the place's country), the fasts (moved off Shabbat), Rosh Chodesh, Hanukkah, Purim, the fast of the firstborn, the modern days (Yom HaShoah, Yom HaZikaron, Yom HaAtzmaut, Yom Yerushalayim) from the years of their laws, Birkat HaChama (every 28 years, on the Wednesday of Shmuel's cycle; 1900-2300) and Shabbat Mevarchim HaChodesh.

The beginning and the end of each fast are among the times of the day: from Alot HaShachar, from the sunset before, or from the candles of the evening before Yom Kippur. Bein HaMetzarim has frames of its own in the grid.

## Shabbatot with names of their own

Shekalim, Zachor, Parah, HaChodesh, HaGadol, Shuva, Chazon, Nachamu and Shirah, and Shabbat Mevarchim HaChodesh (named with the month it blesses: "Mevarchim - Tevet"). Their dates are checked against an independent calendar over four centuries. In the cell the name leaves out the word Shabbat; the details name it whole.

## The weekly portion

The portion of a Shabbat, in Israel or the diaspora, by 14 schedules (the kinds of the year). In the grid it is a solid accent badge, readable on the selected, accent-tinted day too; over the grid, in the month row, the portion of the chosen day's week is named.

## The maftir and the haftarah

For every Shabbat and festival: the Ashkenazi haftarah with the Sephardi one beside it where it differs, by the rules of the special Shabbatot, Hanukkah, Rosh Chodesh, the three of rebuke and the seven of consolation, and the festivals' own readings. The books are named in English, Russian and Hebrew. Checked against Hebcal for 4514 Shabbatot of 2000 to 2045 and every festival of them, in both places, with no difference.

## Daf Yomi

The Daf Yomi of the Bavli, from 1923: cycles of 2702 days, since 1975 of 2711; checked against Hebcal for 5845 days. A line in the details of the day, with the copy and search buttons.

## The Hallel

The Hallel of the morning prayer for each day: whole, half, or none.

## The change between summer and winter prayers

Mashiv HaRuach, V'ten Tal U'Matar, V'ten Bracha and Morid HaTal, in Israel and in the diaspora, with the rule of the first weekday Ma'ariv. A change is a block in the cell (blue for the winter, orange for the summer) and a line in the details; a day may have several.

## The new and full moon, the eclipses

The actual new and full moon (Molad Emet, Milui HaLevana) and the eclipses of the sun and of the moon (Likui Chama, Likui Levana) of 1900 to 2300, by Meeus' method, within a minute or two of the published moments; the time is the place's own. Their signs stand at the bottom right of the cell, a card in the details tells of an eclipse, and the moons stand among the times of the day.

## The molad

The molad of the coming month, from the arithmetic of the calendar (29 days 12 hours 793 chalakim a month), in the details of the day in two lines: of which month, and when.

## The counting of the Omer

During the Omer the cell of a day shows the tree of the sefirot and the day of the count, and so does the tray, beside the weekday. The details have a card of their own: the tree, the day, from the seventh the weeks and days, and the day's sefira within the week's.

## Hanukkah

From the evening of 24 Kislev a hanukkiah with the candles of the evening (without the shamash) is shown in the cell, in the tray and in the details; the candles of Hanukkah are a highlighted line among the times of the day ("Hanukkah candles: 3 + shamash").

## Yahrzeits

365 figures in 13 categories (biblical, sages, geonim, Rishonim, Acharonim, Kabbalists, Chassidic masters, Chabad Rebbes, Breslov, Lithuanian, Sephardic, Yemenite, recent generations), each day confirmed by two or more sources and, where the day of death is documented, by the Hebrew calendar (a test); the eldest first, every figure with his year of birth.

A yahrzeit is a memorial candle at the top left of the cell, a candle by the weekday in the tray, and a list in the details above the times of the day, a candle at the start of each line. The names have the copy and search buttons. The calendar's settings have a tree with a check box for everyone, for each category and for each figure.

## The tray

Beside the weekday of the clock: a candle when the Hebrew day has a yahrzeit that is shown; during the Omer the tree of the sefirot with the day of the count; during Hanukkah a hanukkiah with the candles of the evening. The pointer over the Hebrew date lights a frame of running lights around it; it costs almost nothing, as nothing is drawn and no timer runs until the pointer is over the date, and with animations off in Windows, or in a remote session, the lights stand still.

## The calendar's settings

The gear in the title bar opens the settings of the calendar: the zone the calendar goes by (its place, date, change of the day and times) and the yahrzeits shown (the tree). The place of the Hebrew date and the three time zones are in the general settings, under Notification area (Hebrew date and Time zones).

## Languages

Every label of the calendar is in all 46 languages. The Hebrew months have their names in every language (CLDR data; the Belarusian ones are translated here, and Roman numerals tell the two Adars apart). The names of the Shabbatot, the fasts, the books of the haftarot and the tractates are in English, Russian and Hebrew; the other languages have the English names. The civil date is dd.mm.yyyy everywhere, and the weekdays over the grid are numbers.

## How it is made

The code is in `../../UI/Clock/Calendar/`; the tests are in `../tests/DesktopRules/Features/Clock/Calendar/`. The Land of Israel is the country codes IL and PS of the place data: the festivals last a day less there. Names are in English, Russian and Hebrew; other languages get English. The Hebrew date itself is counted by .NET.

### Dates and month names

Calendar arithmetic uses .NET `System.Globalization.HebrewCalendar`. The Hebrew date follows the local civil date (midnight), not astronomical sunset, unless a place is chosen (see the turn of the Hebrew day). The ordinary date and time keep the user's Windows formats and clock overrides. Only the separate weekday line uses `Day-1` through `Day-6`, then `Shabbat`.

Month labels in `../../Assets/Resources/Calendar/HebrewMonths.json` are extracted from Unicode CLDR's `cldr-cal-hebrew-full/main/<locale>/ca-hebrew.json`, `months.format.wide`. The data includes a project-local Belarusian Cyrillic translation because CLDR's Belarusian entries inherit Latin fallback names. Roman numerals distinguish the two Adars. The associated Unicode license is distributed in `../../Assets/Resources/Calendar/Unicode-LICENSE.txt`.

Sources:

- https://learn.microsoft.com/dotnet/api/system.globalization.hebrewcalendar
- https://github.com/unicode-org/cldr-json/tree/main/cldr-json/cldr-cal-hebrew-full

### Place data

The settings keep a place for the Hebrew date (`Settings.HebrewPlace`): a city of the place data, or coordinates typed in with their country, and the IANA time zone chosen with it (`HebrewPlace.TimeZoneId`). The place and its zone are chosen by the user only. With a place chosen the Hebrew day turns at its sunset (`HebrewDayClock`, in `UI/Clock/Calendar/Days/HebrewDay.cs`): from sunset to midnight of the place the date reads `02[01]` and the weekday `Day-2[1]`, after midnight `02`; with no place it changes at midnight of the computer's clock.

The place data, `../../Assets/Resources/Places/places.tsv.gz`, holds the 45 355 cities of the world with at least 10 000 inhabitants: English name, region, country, latitude, longitude, population and time zone. It comes from GeoNames (CC BY 4.0, see `../../Assets/Resources/Places/GeoNames-NOTICE.txt`) by way of a normalized SQLite database, `CompactPlacesExporter` of the AstroPort project writing the text (format `places v2`). `PlaceDatabase` reads it once from the embedded resource.

`CoordinateParser` reads typed coordinates (decimal marks, separators, N/S/E/W and С/Ю/В/З, labels, degrees-minutes-seconds) and finds which number is the latitude: from the text, from the sizes, or from the country, whichever of the two orders lands nearer to the cities of the country.

### Time zone arithmetic

`ZoneClock` (`UI/Clock/Place/ZoneClock.cs`) reads time zones by IANA id through .NET's `TimeZoneInfo`, so the rules are the ones Windows has: it brings them up to date with its updates, and a zone applies its changes (summer time, a country moving its clocks) on the date asked about. The program forgets what it read (`ZoneClock.Refresh`) when the computer's time changes and every six hours, so a changed rule is taken up without a restart. A zone that this computer does not know is not offered and shows nothing.

The clock has three time zones (`ClockZones`): the computer's own, `Settings.SecondTimeZone` and `Settings.ThirdTimeZone`; each shows its time under the clock's own and, with its check box set (`ShowMainZoneName`, `ShowSecondZoneName`, `ShowThirdZoneName`), its name: the one given in the settings (`MainZoneLabel`, `SecondZoneLabel`, `ThirdZoneLabel`, e.g. "Heart" for "Jerusalem"), else its place's. `Settings.CalendarZone` (0, 1 or 2) is the zone the calendar goes by: its clock decides the date, where the Hebrew day turns and the times of the day are shown; the place gives only the coordinates and the country.

### The engine: days, readings, yahrzeits

- `Days/TorahReading.cs`: the weekly portion of a Shabbat, in Israel or the diaspora. The portions are read one after the other from the Shabbat after Simchat Torah; which are read together and which Shabbatot a festival takes follows from the kind of the year (leap or not, the weekday of Rosh Hashana, the length: 14 kinds), written down as 14 schedules.
- `Days/JewishDays.cs`: festivals and their days, fasts (moved off Shabbat), Rosh Chodesh, Hanukkah, Purim, and the modern days (Yom HaShoah, Yom HaZikaron, Yom HaAtzmaut, Yom Yerushalayim, by the law of Israel), in Israel or the diaspora.
- `Days/Molad.cs`: the molad of any month, by the arithmetic of the calendar (29 days 12 hours 793 chalakim a month).
- `Days/HebrewDay.cs`: the Hebrew day of a moment, with the day change at sunset; `Days/DayDetails.cs`: what the calendar window says about a day and a month.
- `Learning/DafYomi.cs` and `Learning/Haftarot.cs`: the Daf Yomi of the Bavli (cycles of 2702 days, since 1975 of 2711) and the maftir and haftarah of every Shabbat and festival, Ashkenazi with the Sephardi one where it differs.

### The list of yahrzeits

`Days/Yahrzeits.cs`: 365 figures in 13 categories, from the biblical figures, the sages of the Mishnah and Talmud, the Geonim and the Rishonim to the recent generations, with their traditional days. The list is compiled for this program; the days of those who lived after 1582 were checked against documented dates of death (see `YahrzeitChecks`), the older ones are the days the sources give (Shulchan Aruch OC 580, the Iggeret of Rav Sherira Gaon, the Sefer HaKabbalah, the chronicles), each confirmed by a second source.

A death in Adar I (month 6) is kept in Adar I of a leap year and in Adar of a common year; a death on 30 Cheshvan or 30 Kislev is kept on the 1st of the next month in a year without that day. When the list grows, go through it era by era, not only by community.

### The engine: the sun and the times

- `Zmanim/Sun.cs`: the moment the sun is at a given angle, from the solar coordinates (Meeus' series), UTC, for the solar day of the place: no time zone is needed to ask for "that day".
- `Zmanim/Zmanim.cs`: the halachic times of a day at a place with fixed opinions (hours of the Gra and of the Magen Avraham with 72 minutes, dawn 16.1 degrees, earliest tallit 11.5 degrees, nightfall 8.5 degrees, Rabbeinu Tam 72 minutes after sunset, candles 18 minutes before sunset), the Hebrew day that begins at sunset, and the evening of a day of rest (candle lighting before sunset or after nightfall, havdalah). The window shows the Gra's hours, nightfall at 8.5 degrees and the candles: the commonly kept, more lenient opinions.
- `Zmanim/MoonPhases.cs` and `Zmanim/Eclipses.cs`: the actual new and full moon and the eclipses of 1900 to 2300, by Meeus' method.

### The engine: the window

- `Window/CalendarWindow.xaml` and `CalendarWindow.xaml.cs`: the window a click on the Hebrew date opens; `CalendarWindow.Details.cs`: the cards of the details of a day; `Window/CalendarSettingsWindow.xaml`: its settings (place, second time zone, the tree of yahrzeits, `Window/YahrzeitNode.cs`).
- `Window/WeekRowsPanel.cs`: the panel of the grid: seven equal columns and weeks on whole device pixels, so the gaps between the day cards are equal whatever the width.
- `Days/CalendarGrid.cs`: the months the grid can show, a civil one (1 January to 31 January) or a Hebrew one (1 Kislev to the end of Kislev), named by the date of the first day.

A year of months before and after the one shown is made ahead in hidden grids, nearest first, one at a time when the program is idle and the calendar is on the screen (only the two next ones while it waits for the click), so an arrow only brings one into sight; as the months go by, the grids that leave the year are reused for the ones that enter it.

### Preparing the window

The window is made ahead (`CalendarWindow.Prepare`, called on a hover over the clock, once when the program is idle and after a closing): in steps at the lowest priority a window is made, laid out at the size of the work area of the clock's screen and shown at (-10000, -10000) without the focus, with only the two next months made; a click takes it, `FillWorkArea` moves it to its place and the rest of the year is made when idle. A click between the steps is served at once; a window of another day, or on a desktop the user has left and cannot be brought from, is made anew. The log says how long the opening took (5-13 ms).

A window made on the click took about 200 ms and one made ahead but not yet shown about 600 ms: the cost is in the window's handle, its first layout and its first render, which the off-screen show pays beforehand.

### Tests

Regression tests (`../tests/DesktopRules/Features/Clock/Calendar/`) cover known date conversions, leap and ordinary Adar, every month in all bundled locales, weekday labels and Belarusian translation coverage, and the sources of the engine and the window.

### Where it comes from, and the licenses

Everything is written for this project from public rules and formulas: the rules of the Hebrew calendar, the series of Jean Meeus' "Astronomical Algorithms", the schedules of Torah readings (facts of the calendar), the laws about the modern days. The widespread libraries Hebcal (GPL-2.0) and KosherJava Zmanim and its .NET ports (LGPL-2.1) are not used, linked, copied or ported: their licenses do not fit a program under Apache-2.0 that is handed out as a whole.

The expected values in the tests were taken from programs run as black boxes, only their printed numbers kept: pyluach (MIT) for Torah portions, festivals, fasts, Rosh Chodesh and the molad, astral (Apache-2.0) for the moments of the sun, and the printed references of Hebcal for the maftir and haftarah and for the Daf Yomi (the books, chapters and verses are facts of the Torah; no code or table of Hebcal is part of the program). Neither is part of the program or of its build. The solar fixtures drop the 21 of 200 values on which astral and this code name the day differently (astral takes the UTC date of the event, this code the solar date of the place).
