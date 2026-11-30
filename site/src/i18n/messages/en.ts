import type {IMessages} from './types.ts';

/** English strings. */
export const EN: IMessages = {
    siteTitle: 'UltraWinBar - the Windows taskbar in glass, with a Jewish calendar',
    siteDescription:
        'UltraWinBar replaces the Windows taskbar with panels on any side of the screen, in the Modern Glass look. '
        + 'The clock carries a Jewish calendar: the Hebrew date, zmanim, readings, Daf Yomi and yahrzeits.',
    language: 'Language',
    theme: 'Color theme',
    themeLight: 'Light',
    themeDark: 'Dark',
    menu: 'Sections',
    nav: {
        features: 'Features',
        calendar: 'Jewish calendar',
        setup: 'Set up',
        themes: 'Themes',
        languages: 'Languages',
        install: 'Download'
    },
    hero: {
        eyebrow: 'Windows 7 to 11 · open source',
        title: 'Your Windows taskbar, in glass.',
        lead:
            'UltraWinBar replaces the taskbar with panels you can put on any side of the screen, in the Modern Glass look: '
            + 'slate surfaces tinted with an accent color, translucent layers and the desktop blurred behind them. '
            + 'The clock carries a Jewish calendar: the Hebrew date, a month grid and, for every day, the times of the day, '
            + 'the readings, the Daf Yomi and the yahrzeits.',
        download: 'Download',
        source: 'Source on GitHub',
        mock: 'A panel of UltraWinBar: the Start button, windows, and a clock with the Hebrew date.'
    },
    features: {
        title: 'A taskbar that stays out of the way',
        lead: 'Everything the classic taskbar does, native and fast, and what it never did.',
        items: [
            {title: 'Panels on any side', text: 'One or several panels, on any side of the screen, even on Windows 11. Resizable, with several rows, locked or unlocked, auto-hiding.'},
            {title: 'Notification area', text: 'The native tray with balloon notifications, collapsible, with drag reordering.'},
            {title: 'Task list', text: 'The native task list with UWP support, window thumbnails and drag reordering.'},
            {title: 'Pinned applications', text: 'Pin an application to a panel and to a virtual desktop; windows stay on the desktop you opened them on.'},
            {title: 'Start and quick launch', text: 'The Start button opens the modern Start menu; a quick launch toolbar sits beside it.'},
            {title: 'Many monitors', text: 'Show the panels, the tray and the clock on several monitors at once.'},
            {title: 'Input languages', text: 'A switcher for the input language and the keyboard layout.'},
            {title: 'Three time zones', text: 'A clock with up to three time zones, each with a name of its own, and an optional Hebrew date.'},
            {title: 'Fast by design', text: 'Plain brushes, no effects, gradients or animations: a theme change is instant, and the calendar opens in about ten milliseconds.'}
        ]
    },
    calendar: {
        title: 'A Jewish calendar in the clock',
        lead: 'Click the Hebrew date and a calendar opens at once. It is new in UltraWinBar 3.0 and is computed by the program itself, with no outside libraries.',
        items: [
            {title: 'The month grid', text: 'Civil or Hebrew months (the days then run from right to left), with fills and frames for Shabbat, festivals, fasts and Bein HaMetzarim.'},
            {title: 'Times of the day', text: 'Zmanim for any of 45,355 cities or typed coordinates, in the zone of the place: from Alot HaShachar to Chatzot HaLayla, candles, havdalah, fasts and a live "Now" line.'},
            {title: 'Festivals and special days', text: 'Festivals with their day numbers for Israel or the diaspora, fasts, Rosh Chodesh, Hanukkah, Purim, Birkat HaChama and the nine Shabbatot with names of their own.'},
            {title: 'Readings', text: 'The weekly portion, the maftir and the haftarah (Ashkenazi with the Sephardi one beside it), and the Hallel of the day.'},
            {title: 'Learning', text: 'The Daf Yomi, the counting of the Omer with the tree of the sefirot, and the changes between the summer and the winter prayers.'},
            {title: 'Moons and eclipses', text: 'The actual new and full moon, solar and lunar eclipses from 1900 to 2300, and the molad of the coming month.'},
            {title: 'Yahrzeits', text: 'Memorial days of 365 figures in 13 categories, each date confirmed by two sources, with a candle in the cell and a button to copy or look up a name.'},
            {title: 'Places and time zones', text: 'Three time zones, and a Hebrew day that turns at the sunset of the place, in the language of the program.'}
        ],
        month: 'Kislev'
    },
    setup: {
        title: 'Turn it on in three steps',
        lead: 'The Hebrew calendar is off until you ask for it. Everything is set in the program itself, with nothing to install or look up.'
    },
    shots: {
        screen: {
            title: 'Four panels, one for each side',
            caption: 'Panels on all four sides of the screen: windows are put on the panel you choose, and the clock and the notification area have a side of their own.'
        },
        clocks: {
            title: 'Three clocks and the Hebrew date',
            caption: 'Up to three time zones with their names, the weekday as a number and the Hebrew date. A click on the date opens the calendar.'
        },
        calendar: {
            title: 'The Jewish calendar',
            caption: 'A month of days with their Hebrew dates, festivals and the weekly portion; on the right, for the chosen day, the Daf Yomi, yahrzeits, the times of the day and the molad.'
        },
        'calendar-hanukkah': {
            title: 'A festival day',
            caption: 'The first day of Hanukkah: the candles of the day, the maftir and haftarah of the Shabbat, the complete Hallel, and the times with the candle lighting.'
        },
        'calendar-times': {
            title: 'A day with everything in it',
            caption: 'The column at the right of the calendar for a Shabbat in the Omer with an eclipse: the candle lighting, maftir and haftarah, Daf Yomi, the counting of the Omer, the eclipse, the times of the day with the new moon, and the molad.'
        },
        'calendar-cells': {
            title: 'Nine days up close',
            caption: 'Each cell has its Hebrew date, its festivals as coloured blocks, the weekly portion, a candle for a yahrzeit and the hanukkiah with the number of candles of the evening.'
        },
        'settings-checkbox': {
            title: 'The tick that turns the calendar on',
            caption: 'Tick "Show Hebrew date and numbered weekdays": the Hebrew date appears on the clock, and a click on it opens the calendar.'
        },
        'settings-date': {
            title: 'Step 1: turn on the Hebrew date',
            caption: 'Right-click a panel, choose Properties, then Notification area and Hebrew date.'
        },
        'settings-zones': {
            title: 'Step 2: the time zones and the place',
            caption: 'On the Time zones tab choose up to three zones and, with Choose..., the place of each: the Hebrew date, the change of the day and the times of the day follow it.'
        },
        'calendar-place': {
            title: 'Step 3: the place of the times of the day',
            caption: 'In the calendar press the gear (Settings...): the place of the zone, the zone the date and the times go by, and the yahrzeits to show.'
        }
    },
    gallery: {
        theme: 'Program screenshots:',
        open: 'Enlarge',
        close: 'Close',
        previous: 'Previous picture',
        next: 'Next picture'
    },
    themes: {
        title: 'Modern Glass',
        lead: 'The only theme family, in two variants. The accent colors the whole look and applies at once; the blur behind the panels can be turned off. Custom themes are plain XAML dictionaries.',
        light: 'Modern Glass Light, the default',
        dark: 'Modern Glass, the dark variant',
        accents: 'Twenty-two accents',
        accentNames: {
            cyan: 'Cyan', sky: 'Sky', blue: 'Blue', indigo: 'Indigo', violet: 'Violet', purple: 'Purple',
            fuchsia: 'Fuchsia', pink: 'Pink', rose: 'Rose', red: 'Red', orange: 'Orange', amber: 'Amber',
            yellow: 'Yellow', lime: 'Lime', green: 'Green', emerald: 'Emerald', teal: 'Teal', copper: 'Copper',
            gold: 'Gold', 'silver-dark': 'Dark silver', silver: 'Silver', 'silver-bright': 'Bright silver'
        }
    },
    languages: {
        title: '47 languages',
        lead: 'Every label is translated, including all of the calendar. Add your own language by dropping a XAML file into the Languages folder.'
    },
    install: {
        title: 'Download',
        lead: 'The installer or a portable build of the current version, straight from GitHub; the earlier versions are on the releases page.',
        requirements: [
            'Windows 7 SP1, Windows 8.1, Windows 10 or Windows 11.',
            'Microsoft .NET Desktop Runtime: the installer fetches it when needed, the portable build asks on the first launch.',
            'The blur behind the panels is drawn by Windows; where it is not available, the surfaces are opaque.'
        ],
        download: 'Download the installer',
        portable: 'Portable build (zip)',
        releases: 'All releases'
    },
    links: {
        title: 'Read more',
        lead: 'The documents are written in English, Hebrew and Russian.',
        readme: 'README',
        changelog: 'Changelog',
        calendarNotes: 'The Jewish calendar: how it works and where the data comes from',
        themeNotes: 'The Modern Glass theme'
    },
    linksMore: {structure: 'Source tree and build instructions', discord: 'Discord', issues: 'Report an issue'},
    footer: {
        license: 'Apache-2.0 license',
        basedOn: 'A fork of RetroBar, built on ManagedShell.',
        organization: 'torah-sight on GitHub'
    }
};
