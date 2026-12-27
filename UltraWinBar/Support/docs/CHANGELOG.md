# Changelog

**Languages:** **English** · [עברית](CHANGELOG.he.md) · [Русский](CHANGELOG.ru.md)

The changelog is kept in three languages from 3.0.0-alpha-1; the earlier releases are in [CHANGELOG-archive.md](CHANGELOG-archive.md) (English only).

## 3.0.3 (2026-12-27)

A fix of the Start menu of Open-Shell.

### Fixed

- A submenu of Open-Shell's Start menu (such as the one beside "Shut down") blinked, so that its items were hard to choose: the panel took it for the menu itself, made it transparent and waited to show it at the menu's place. Now it is left where Open-Shell puts it, and a large submenu is no longer moved there either.

## 3.0.2 (2026-12-13)

The open calendar follows the clock, and it can be minimized.

### Added

- A minimize button in the title bar of the calendar: the window goes into the panels' task list (it has a button there only while it is minimized) and comes back from it.
- A minimized calendar ticks every tenth minute instead of every minute; brought back, it ticks once at once and goes on by the minute.

### Fixed

- An open calendar did not follow the time: only the line of the present moment moved among the times of the day. Now each minute it is checked, and when the day or the evening (sunset) turns, the grid, its marks of today and of the evening, the times of the day and the Hebrew date are made again, as if the window had just been opened. A window that stood on today goes on to the new today; a day chosen elsewhere stays.
- The close cross and the minimize dash of the calendar's title bar stand at the height of the settings gear (they are drawn now, not typed with a font's glyph, which sat lower).

## 3.0.1 (2026-12-07)

A fix of the tray.

### Fixed

- The windows of the network, the volume and the battery opened from the tray lie flush to the panel: they opened 74 px off it when Explorer's hidden taskbar was thicker than the panel.

### Changed

- The log of a click on a tray icon names the icon's window, ID, callback message, version, GUID and place, so that an icon whose menu does not open can be told apart.

## 3.0.0 (2026-11-30)

The first public release of 3.0, after 2.5.0. The major number is for the Jewish calendar, which has grown from a month of days into a calendar of its own, built into the clock and drawn in a new look, Modern Glass. The two alphas below (builds of the repository, never published) describe every part in detail; this entry says what 3.0.0 is as a whole.

### What is new since 2.5.0

- The Jewish calendar: a click on the Hebrew date of the clock opens a calendar of its own at once. It shows a month of days (by civil months or by Hebrew ones) and, for the chosen day, its festivals and fasts, the weekly portion and the haftarah, the times of the day (zmanim) at the chosen place, the Omer, Hanukkah, Daf Yomi, the Hallel, the changes between the summer and the winter prayers, the new and full moon and the eclipses, and 365 yahrzeits of 13 categories. Everything is computed by the program itself, with no outside libraries; each feature has a block of its own in [clock-calendar.md](clock-calendar.md).
- Modern Glass, the only family of themes now, light and dark: matte glass with the desktop blurred behind the panels and the windows, 22 accents (a copper, a gold and three silvers among them), a slider for the transparency of the glass of the panels (85 percent by default), a thin outline round the text of the panel, a new Start mark. The default accent is rose.
- The clock: three time zones, each with a name of its own; the Hebrew date with the weekday, the candle of a yahrzeit, the count of the Omer and the candles of Hanukkah; running lights round the Hebrew date under the pointer; on a vertical panel each zone in a frame of its own.
- The calendar and the clock speak the language of the program: 47 languages, the calendar's labels in all of them.
- A website, https://torah-sight.github.io/UltraWinBar/, in English, Hebrew and Russian, with pictures of the program, and an automation mode (`--automation NAME`) that a script can drive to take them.
- The documents in English, Hebrew and Russian, the repository at `torah-sight/UltraWinBar` (the old address redirects; the check for updates and the installer use the new one).

### Notes

- The installer and the portable build need the Microsoft .NET Desktop Runtime, as before: the installer fetches it when it is missing, the portable build asks on the first launch.
- An accent already chosen is kept; a new installation starts in rose, with the glass of the panels 85 percent transparent.

## 3.0.0-alpha-2 (2026-11-30)

The second alpha of 3.0: the glass of the panels can be thinned with a slider, the Start button and the accents are finer, the program has a website with pictures of itself and a mode that a script can drive, and the repository has a new home.

### Added

- A slider in the settings, "Taskbar glass transparency", under the choice of the theme and the accent (0 to 90 percent, 85 by default): it sets how much of the blurred desktop shows through the glass of the panels; the windows keep their own fill. It is for Modern Glass on Windows 10 or later and waits for the "blur behind" tick.
- Twenty-two accents instead of six: sky, blue, indigo, purple, pink, red, orange, yellow, lime, green and teal join the Tailwind colors, in the order of the spectrum, then a copper, a gold and three silvers of different brightness (dark silver, silver, bright silver); each is named in all 47 languages. The surfaces under a silver are tinted with a darker step of it so that the text stays readable, and on the light variant a silver takes a deeper step that keeps the order of brightness.
- The website of the program, https://torah-sight.github.io/UltraWinBar/, in English, Hebrew and Russian, with pictures of the program by section (a viewer; the pictures follow the language of the page and a theme of their own).
- An automation mode (`--automation NAME`): a copy of the program with its own data that a script drives through a named pipe on a desktop of its own and takes pictures of its windows; the scripts that make the pictures of the website are in `Support/screenshots` (see `STRUCTURE.md`).

### Changed

- The Start button is a mark of four rounded panes of the accent, smaller, with room around it; the frames of the clock's zones are a thin half-transparent line with a soft glow.
- The text on the panel (the task labels and the clock) has a thin sharp outline opposite to its color all around the letters (dark around the light text of Modern Glass, light around the dark text of Modern Glass Light), so that it does not dissolve into the glass over a desktop of its own color; it is drawn under the text, with no blur and no bitmap effect.
- The list of the accents shows a swatch of each color before its name; the glass of the panels is 85 percent transparent by default.
- The clock is in the language of the program: the names of the time zones and the word "Day" (Russian, Hebrew).
- The default accent of Modern Glass is rose (it was cyan): a new installation, and a settings file with an unknown accent, start in it; an accent already chosen is kept.
- The repository is now `torah-sight/UltraWinBar` (the old address redirects): the check for updates, the installer, the link in the settings and the README name the new one.
- The documents are written in English, Hebrew and Russian with polydoc, from units under `root-docs/`; the Jewish calendar's features are described in blocks of their own, so each can be translated and kept up to date alone (see `STRUCTURE.md`).

### Fixed

- A click on a control of an unlocked panel (the date of the clock, which opens the calendar, a button) no longer starts a drag of the panel, and no drag outlives its press: soon after the start the handler of a press could run after the button was let go, and the hook it put in never saw the release, so the pointer, with the resize arrows, dragged the panel until the next click. A drag of the panel, of its clock or tray, or of a toolbar button now exists only while the primary button is held (looked at when it would start, after the hook is in and at every move), and the strip that resizes the panel is measured on the rectangle of the window, not on its Left and Top.
- The running lights round the Hebrew date start at once when the pointer comes to it: their timer was of the lowest priority and waited behind the input and the queue of the start, and the calendar made ahead (steps of 100 to 600 ms of the UI thread) froze them. The timer is now of render priority, the calendar waits until the pointer leaves the date, and a step of the lights that comes late is said in the log.
- The clock of a vertical panel no longer leaves an empty strip of glass under the date: it had a bottom margin of 22.5 pixels of its own, and now the frames' own margin is all there is.

## 3.0.0-alpha-1 (2026-11-29)

The first alpha of 3.0. The major number is for the Jewish calendar, which has grown from a month of days into a calendar of its own, drawn in the Modern Glass look (the only theme family now). This entry describes the calendar as a whole; the steps that led to it are in 2.5.2-alpha in the archive. Every feature of the calendar has a block of its own in [clock-calendar.md](clock-calendar.md).

### Added

#### Jewish calendar: the window

- Opened by a click, or a double click, on the Hebrew date of the clock (on a vertical panel the whole Hebrew block). It opens at once: a calendar is made ahead when the pointer comes to the clock, once when the program is idle after its start and again as soon as one is closed, in small steps at the lowest priority (a click between them is served at once), laid out at the size of the work area of the clock's screen and shown far off the screen with its first render done; the click only moves it to its place (5-13 ms in the log, against 200-600 ms when the window was made on the click or shown late). One of another day, or on a desktop the user has left and cannot be brought from, is made anew.
- One calendar only. A second click on the date closes the one in sight; one under other windows is brought up over them; one on another virtual desktop is brought to this one (the program never switches desktops to follow a window).
- It has a title bar of its own in the look of the theme (a bar of the accent, the title, the settings gear, the close cross; Escape closes too), fills the work area of the clock's screen and can be neither resized nor maximized.
- The area is two columns. At the left, over the grid, the month row: the arrows, the civil date of the chosen day, its week's portion, its Hebrew date, the switch of the grid and Today. At the right the details of the day, the whole height of the window, on a surface of the same fill and hairline as the grid's (the cards in it have no frames of their own, so there are fewer borders, not more). The row's buttons stand in line with the cards' edges.
- The grid shows five weeks, six only for a month that reaches into a sixth, the days always in order; the weeks are all as high as the fullest day, and only when the month does not fit on the screen do the weeks with less in them give way. The day cards lie on whole pixels, all columns and weeks the same, so the gaps between them are equal whatever the width. A button beside Today switches the grid between civil months and Hebrew ones (1 Kislev to the end of Kislev); the arrows, PageUp and PageDown and the arrow keys follow the kind shown, and the choice is kept. In a Hebrew month the days run from the right edge to the left and the arrows work the other way, tips included.
- The weekdays over the grid are numbered 1 (Sunday) to 6 (Friday), then Shabbat: no day names of a language, anywhere.
- A year of months before and after the one shown is made ahead in hidden grids, nearest first, one at a time when the program is idle and the calendar is on the screen (only the two next ones while it waits for the click), so an arrow only brings one into sight; as the months go by, the grids that leave the year are reused for the ones that enter it.

#### Jewish calendar: the cell of a day

- The Hebrew date at the top right ("Kislev, 13"), the civil date at the bottom left (dd.mm.yyyy, with no name of a month, in every language), between them the week's portion as a solid accent badge and the special days as blocks coloured by kind: festival, Chol HaMoed, fast, minor day, Rosh Chodesh. The names of a Shabbat leave out the word Shabbat inside the cell ("HaGadol", "Mevarchim - Tevet"); the details name it whole.
- A Shabbat has a lighter fill, a festival a rose one, the lesser fasts (Gedaliah, Esther, the firstborn) a darker one. The fasts of the destruction (10 Tevet, 17 Tammuz, Tisha B'Av) have a black frame; Bein HaMetzarim (the Three Weeks, 17 Tammuz to Tisha B'Av) has a black frame and the Nine Days a darker and thicker one. Today has a thick accent frame and the accent's soft fill, and the day under the pointer is lit.
- A memorial candle with its flame and glow at the top left marks a yahrzeit; during the Omer the tree of the sefirot and the day of the count; during Hanukkah a hanukkiah with the candles of its evening; at the bottom right, beside the civil date, the signs of an eclipse, of the new moon and of the full moon, so they never run into the Hebrew month.
- A change between the summer and the winter prayers is a block, blue for the winter, orange for the summer.
- From the sunset of the place to midnight the day that is ending (its lower right half) and the day whose Hebrew date has begun (its upper left half) share a diagonal shade, a parallelogram across the two cells.
- No popup: what a cell holds is in the details of the day.

#### Jewish calendar: the details of the chosen day

- Cards, closely spaced: the day's special days (blocks, and one line from the candles to nightfall, "16:16 (candle lighting) - 17:14 (nightfall)"; days of rest in a row are named by number), the maftir and the haftarah, the Hallel and the Daf Yomi, the counting of the Omer (the tree, the day, from the seventh the weeks and days, the day's sefira within the week's), an eclipse, the yahrzeits, the times of the day and the molad (in two lines: of which month, and when).
- The names of the yahrzeits and the Daf Yomi line have two buttons that float over the end of the row, on a raised chip, while the pointer is on the square at its right end: copy the text, and look it up with Google in the system's browser. They take no room, so the rows do not grow or move when they come.
- The column is as wide as the plain rows of the times need, a gap and the frames, the same on every day, and the times stand at the right edge of their card; the candles, the fasts and the moons wrap their names instead of widening it.
- The place of the times is in a popup under a globe by their heading (shown on hover, pinned and unpinned by a click).

#### Jewish calendar: the times of the day (zmanim)

- Computed by the program from the sun's coordinates, at the place and by the clock of its time zone; the opinions are the commonly kept ones: the hours are those of the Gra, dawn is the sun 16.1 degrees below the horizon, the earliest tallit and tefillin 11.5, nightfall 8.5, Rabbeinu Tam 72 minutes after sunset, candles 18 minutes before sunset (40 in Jerusalem and within 10 km of it), midnight halfway from sunset to the next sunrise.
- The list: Alot HaShachar, Misheyakir, Netz HaChama, Sof Zman Shema and Tefila (GRA), Chatzot HaYom, Mincha Gedola and Ketana, Plag HaMincha, Shkiah, Tzeit HaKochavim, Chatzot HaLayla: the Hebrew names as they are said, with no explanation and no brackets (also Havdalah, Molad Emet and Milui HaLevana in all 46 languages).
- Highlighted lines: the candles and the havdalah of a day of rest, the candles of Hanukkah ("Hanukkah candles: 3 + shamash") at their time, the beginning and the end of each fast (Yom Kippur's and Tisha B'Av's the evening before), the actual new and full moon where they fall among the times, and for today a line "Now" that moves with the minute.
- By place and zone: the clock has the computer's zone and a second and a third; the calendar goes by the one it is told to, with that zone's own place (a city of the 45 355 of the place data, or typed coordinates, with their zone).

#### Jewish calendar: days, readings and learning

- Festivals with their day numbers (one day less in the Land of Israel, by the place's country), fasts moved off Shabbat, Rosh Chodesh, Hanukkah, Purim, the fast of the firstborn, the modern days from the years of their laws, Birkat HaChama (every 28 years), Shabbat Mevarchim HaChodesh and the nine Shabbatot with names of their own (Shekalim, Zachor, Parah, HaChodesh, HaGadol, Shuva, Chazon, Nachamu, Shirah, dates checked against an independent calendar over four centuries).
- The weekly portion of a Shabbat, in Israel or the diaspora, by 14 schedules; the maftir and the haftarah of every Shabbat and festival: the Ashkenazi haftarah with the Sephardi one beside it where it differs, by the rules of the special Shabbatot, Hanukkah, Rosh Chodesh, the three of rebuke and the seven of consolation and the festivals' own readings; the books are named in English, Russian and Hebrew. Checked against Hebcal for 4514 Shabbatot of 2000 to 2045 and every festival of them, in both places, with no difference.
- The Daf Yomi (Bavli, from 1923: cycles of 2702 days, since 1975 of 2711), checked against Hebcal for 5845 days; the Hallel of the morning prayer (whole, half, none); the changes between the summer and the winter prayers (Mashiv HaRuach, V'ten Tal U'Matar, V'ten Bracha, Morid HaTal) in Israel and the diaspora, with the rule of the first weekday Ma'ariv.
- The actual new and full moon (Molad Emet, Milui HaLevana) and the eclipses (Likui Chama, Likui Levana) of 1900 to 2300 by Meeus' method, within a minute or two of the published moments; the molad of the coming month.
- The Hebrew day turns at the sunset of the place (from sunset to midnight "02[01]"), at midnight with no place.

#### Jewish calendar: yahrzeits

- 365 figures in 13 categories (biblical, sages, geonim, Rishonim, Acharonim, Kabbalists, Chassidic masters, Chabad Rebbes, Breslov, Lithuanian, Sephardic, Yemenite, recent generations), each day confirmed by two or more sources and, where the day of death is documented, by the Hebrew calendar (a test); the eldest first, every figure with his year of birth. The calendar's settings have a tree with a check box for everyone, for each category and for each figure.

#### Jewish calendar: the settings and the languages

- The calendar's settings choose the zone the calendar goes by (its place, date, change of the day and times) and the yahrzeits shown; the Hebrew months have their names in every language (CLDR data, Belarusian translated here).
- Every label of the calendar is in all 46 languages; the names of the Shabbatot, the fasts, the books of the haftarot and the tractates are in English, Russian and Hebrew, the other languages have the English names.

### Changed

- A theme change puts the new theme together off to the side (its file and the brushes it derives, the accent's layers and the panel's fills, as one layer) and merges it in one step, the previous one going after it, instead of removing the old theme, leaving the base alone for a moment and putting about seventy keys into the application's resources one by one: the windows no longer show the plain system look for an instant while the theme changes, and they are walked twice instead of six times. The base is read once; the Properties window restyles in the same turn. The log tells how long each step took, and a busy UI thread is named when it is free again.

### Fixed

- The calendar made ahead was thrown away every time: its width was not set, and measuring it with NaN failed ("not prepared" in the log, 103 times in two days), so a click always made one anew.
- The gaps between the day cards no longer change by a pixel as the day is chosen (the width of the grid followed the details; each card was cut to the pixel by itself).
- The rows of the yahrzeits no longer grow and move when their buttons come.

## Earlier releases

2.5.2-alpha and the releases before it are in [CHANGELOG-archive.md](CHANGELOG-archive.md), in English.
