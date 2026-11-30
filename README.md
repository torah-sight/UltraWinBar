UltraWinBar is a fork of [RetroBar](https://github.com/dremin/RetroBar), the upstream project.

# UltraWinBar

**Languages:** **English** · [עברית](README.he.md) · [Русский](README.ru.md)

[Changelog](UltraWinBar/Support/docs/CHANGELOG.md)

[Source tree and build instructions](UltraWinBar/Support/docs/STRUCTURE.md)

[Jewish calendar: what it does, how it works and where the data comes from](UltraWinBar/Support/docs/clock-calendar.md)

[Modern Glass theme](UltraWinBar/Support/docs/modern-theme.md)

[Website](https://torah-sight.github.io/UltraWinBar/en/)

[Download UltraWinBar 3.0.0: installer](https://github.com/torah-sight/UltraWinBar/releases/download/v3.0.0/UltraWinBar-3.0.0-Setup.exe) · [portable build](https://github.com/torah-sight/UltraWinBar/releases/download/v3.0.0/UltraWinBar-3.0.0-Portable.zip) · [all releases](https://github.com/torah-sight/UltraWinBar/releases)

[![Current release](https://img.shields.io/github/v/release/torah-sight/UltraWinBar)](https://github.com/torah-sight/UltraWinBar/releases/latest) ![Build status](https://github.com/torah-sight/UltraWinBar/workflows/UltraWinBar/badge.svg)  [![Discord](https://img.shields.io/badge/discord-white?logo=discord)](https://discord.gg/8bGuPmerxC)

UltraWinBar replaces the Windows taskbar with panels that you can put on any side of the screen, in the Modern Glass look: slate surfaces tinted with an accent color, translucent glass layers, and the desktop blurred behind the panels and the windows. The clock carries a Jewish calendar: the Hebrew date, a month grid, and for every day the times of the day (zmanim), the readings, the Daf Yomi and the yahrzeits.

UltraWinBar is based on the [ManagedShell](https://github.com/cairoshell/ManagedShell) library for great compatibility and performance.

## Requirements
- Windows 7 SP1, Windows 8.1, Windows 10, or Windows 11
  - Fresh installs of Windows 7 may require additional Windows updates.
  - The blur behind the panels and the windows is drawn by Windows; it can be turned off in the settings, and where it is not available the surfaces are opaque.
- Microsoft .NET Desktop Runtime - When using the UltraWinBar installer, this is automatically downloaded and installed if necessary. If you're using the portable version, you will be prompted to download on first launch.

## Features
- Replaces the default Windows taskbar with one or several panels, on any side of the screen (even on Windows 11)
- Native notification area with balloon notification support, collapsible, with drag reordering
- Native task list with UWP app support and drag reordering
- Quick launch toolbar
- Start button opens modern start menu
- Resizable panels with support for multiple rows; locked and unlocked appearances
- Ability to auto-hide the panels
- Option to display the panels, notification area, and clock on multiple monitors
- Window thumbnails
- Input language and keyboard layout switcher
- A clock with up to three time zones, each with a name of its own, and an optional Hebrew date
- The Jewish calendar, opened from the Hebrew date (see below)
- Pinned applications per panel and per virtual desktop (see below)
- Modern Glass themes with a choice of accent color, and custom theme support
- 47 languages

## Themes
- Modern Glass Light - the default: slate surfaces with the blur, dark text
- Modern Glass - the dark variant

The accent is one of twenty-two colors (cyan, sky, blue, indigo, violet, purple, fuchsia, pink, rose, red, orange, amber, yellow, lime, green, emerald, teal, copper, gold, and three silvers of different brightness), chosen in Properties under the theme and applied at once; it colors the whole look. The blur behind the panels and the windows can be turned off in Properties. The look is made for speed: plain brushes only, with no effects, gradients or animations. The classic themes of earlier versions (Windows 9x, 2000, Me, XP, Vista and the rest) are gone.

Additional themes can be installed as custom themes (see below).

## Jewish calendar
Turn on the Hebrew date next to the clock in Properties (Notification area), and choose its place (a city of the world, or coordinates) and time zone. A click on the Hebrew date opens the calendar; it opens at once, and a second click closes it.

- **The month**: a grid of civil months or of Hebrew ones (the days then run from right to left), with the festivals, fasts, Rosh Chodesh, the Shabbatot with names of their own, the weekly portions, the Omer, Hanukkah, the new and full moons and the eclipses, and the yahrzeits marked in each day's cell. Bein HaMetzarim and the fasts of the destruction have frames of their own.
- **The chosen day**: the times of the day at the place (from Alot HaShachar to Chatzot HaLayla, with the candles, the havdalah and the beginning and end of the fasts, and a "Now" line for today), the maftir and the haftarah, the Hallel, the Daf Yomi, the counting of the Omer, the changes between the summer and the winter prayers, the molad and the yahrzeits of 365 figures, chosen in the calendar's settings. The names of a yahrzeit and the Daf Yomi line can be copied or looked up with one button.
- **Places and time zones**: the clock has the computer's time zone and two more, and the calendar goes by the one it is told to, with that zone's own place; the Hebrew day turns at the sunset of the place. Festivals and readings follow the Land of Israel or the diaspora by the place's country.
- **Languages**: every label of the calendar is in all 46 languages; the names of the Shabbatot, the fasts, the books of the haftarot and the tractates are in English, Russian and Hebrew.

The times are computed by the program from the sun's coordinates, by the commonly kept opinions. Every feature has a block of its own in [the calendar's notes](UltraWinBar/Support/docs/clock-calendar.md).

## Supported languages
Arabic (العربية), Basque (euskara), Belarusian (беларуская), Bulgarian (български), Catalan (català), Chinese (Simplified) (中文(简体)), Chinese (Traditional) (中文(繁體)), Croatian (hrvatski), Czech (čeština), Danish (dansk), Dutch (Nederlands), English, English (United Kingdom), Finnish (Suomi), French (français), German (Deutsch), Greek (ελληνικά), Hebrew (עברית), Hungarian (magyar), Icelandic (íslenska), Indonesian (Indonesia), Italian (italiano), Japanese (日本語), Korean (한국어), Latvian (latviešu), Lithuanian (lietuvių), Luxembourgish (Lëtzebuergesch), Macedonian (Македонски), Malay (Melayu), Maltese (Malti), Norsk (bokmål), Persian (فارسی), Polish (polski), Portuguese (português), Romanian (română), Russian (русский), Serbian (Cyrillic) (српски), Serbian (Latin) (srpski), Slovak (slovenčina), Slovenian (slovenščina), Spanish (español), Swedish (svenska), Thai (ไทย), Turkish (Türkçe), Ukrainian (українська), Vietnamese (Tiếng Việt), Welsh (Cymraeg).

## Custom languages and themes
UltraWinBar supports custom languages and themes.

You may install custom languages or themes by creating a `Languages` or a `Themes` directory in `%localappdata%\UltraWinBar`, and placing valid `.xaml` language or theme files there. In Properties, the Advanced tab has a link that opens the custom themes folder.

Themes use the XAML `ResourceDictionary` format. When creating a new theme, [view the included Modern Glass themes](https://github.com/torah-sight/UltraWinBar/tree/master/UltraWinBar/Assets/Themes) to get started, and [the notes on the Modern Glass theme](UltraWinBar/Support/docs/modern-theme.md).

## Per-panel pinned applications and virtual desktops

Right-click a task and choose **Pin to this taskbar**. A closed pinned application
keeps one icon; a running application shows a separate task button and title for
each open window. Clicking a task activates that specific window.
Launching a pinned icon assigns the application to that panel on the current
Windows virtual desktop.

Task and pinned-icon context menus can copy the executable path or its containing
directory, including before a pinned application starts. Shortcut pins copy the
shortcut's target, not the `.lnk` path. Items are disabled when no filesystem
executable path is available.

When pinning an application running from the current temporary directory,
UltraWinBar asks for its permanent launcher (`.exe` or `.lnk`). If an existing
pin's launch file has disappeared, clicking it opens the same selection dialog;
cancelling leaves the pin unchanged, and a selection is saved for subsequent
launches. The window-matching identifier and panel position are retained.

### Opening on the current desktop

With **Try to keep opened windows on this desktop (experimental)** enabled,
pinned launchers and unmodified desktop-icon double-clicks follow this order:

- Reuse a matching window already available on the current desktop. Windows
  shown on **all desktops** count as available: activate them without moving
  them or creating another instance.
- If no matching local window exists, open a new browser window or Explorer
  folder window here, leaving windows on other desktops unchanged. Folder
  matching uses the actual folder path, not just `explorer.exe`.
- Notepad++ uses `-multiInst -nosession`: a separate instance without restoring
  the previous session.
- Other applications retain the existing window-transfer behavior.

Supported browser executables are Chrome/Chromium, Edge, Yandex Browser, Brave,
Vivaldi, Opera, Firefox, Waterfox and LibreWolf. Shortcut arguments, working
directory and the shortcut's administrator flag are retained.

This does not intercept links/documents launched from other applications or
change file/URL associations. Tray activation keeps its existing behavior.
Keyboard-modified desktop clicks are left to Windows.

Panel assignments, pinned applications, and task order are saved by virtual
desktop ID. Restarting UltraWinBar preserves these settings for already-running
windows. This does not relaunch applications or recreate windows after Windows
reboots. Existing assignments without a desktop ID remain fallback rules;
new assignments override them only on their own desktop. Existing pins are
initially associated with the desktop active when this feature is first loaded.

The desktop assignment checks run without creating any windows:
`dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj`
(build `UltraWinBar/Support/BuildTools/UltraWinBar.sln` for `net6.0-windows` first).

## Live diagnostic logging

Logs are written to `%LOCALAPPDATA%\UltraWinBar\Logs`; ordinary information,
warnings and errors remain enabled. For detailed logging without restarting,
create `%LOCALAPPDATA%\UltraWinBar\debug-logging.enabled` (contents do not matter).
Delete that file to return to ordinary logging. Changes take effect on the next
background UI timer tick, normally within one second, and are recorded in the log.
The `DebugLogging` setting independently enables detailed logging, so removing
the flag does not override a setting explicitly enabled by the user. Existing
`DebugLogMasks` still apply.

## Open-Shell Menu users

You may need to adjust some Open-Shell Menu settings for the best compatibility with UltraWinBar. We recommend the following settings:

- Controls > Windows Key opens > Open-Shell Menu
- Menu Look > Align start menu to working area
