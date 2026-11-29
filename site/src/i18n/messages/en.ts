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
    nav: {features: 'Features', calendar: 'Jewish calendar', themes: 'Themes', languages: 'Languages', install: 'Download'},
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
        lead: 'Click the Hebrew date and a calendar opens at once. It is new in UltraWinBar 3.0 (alpha) and is computed by the program itself, with no outside libraries.',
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
        month: 'Kislev',
        shabbat: 'Shabbat',
        hanukkah: 'Hanukkah',
        roshChodesh: 'Rosh Chodesh',
        today: 'Today'
    },
    themes: {
        title: 'Modern Glass',
        lead: 'The only theme family, in two variants. The accent colors the whole look and applies at once; the blur behind the panels can be turned off. Custom themes are plain XAML dictionaries.',
        light: 'Modern Glass Light, the default',
        dark: 'Modern Glass, the dark variant',
        accents: 'Six accents',
        accentNames: {cyan: 'Cyan', violet: 'Violet', fuchsia: 'Fuchsia', emerald: 'Emerald', amber: 'Amber', rose: 'Rose'}
    },
    languages: {
        title: '47 languages',
        lead: 'Every label is translated, including all of the calendar. Add your own language by dropping a XAML file into the Languages folder.'
    },
    install: {
        title: 'Download',
        lead: 'The installer and a portable build are on the releases page of GitHub.',
        requirements: [
            'Windows 7 SP1, Windows 8.1, Windows 10 or Windows 11.',
            'Microsoft .NET Desktop Runtime: the installer fetches it when needed, the portable build asks on the first launch.',
            'The blur behind the panels is drawn by Windows; where it is not available, the surfaces are opaque.'
        ],
        download: 'Open the releases',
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
