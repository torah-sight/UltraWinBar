import type {Accent} from '#src/content/accents.ts';
import type {ShotId} from '#src/content/shots/shotIds.ts';

/** A titled paragraph: a feature, a step, a calendar capability. */
export interface IItem {
    title: string;
    text: string;
}

/** A title and a lead paragraph that open a section. */
export interface ISectionText {
    title: string;
    lead: string;
}

/** The words that go with one picture: its title and what the picture shows or what to do. */
export interface IShotText {
    title: string;
    caption: string;
}

/** The words of the picture viewer. */
export interface IGalleryText {
    /** The name of the switch of the color theme of the program in the pictures. */
    theme: string;
    open: string;
    close: string;
    previous: string;
    next: string;
}

/** Interface strings of one language. Every language has the same shape and the same number of items. */
export interface IMessages {
    siteTitle: string;
    siteDescription: string;
    language: string;
    theme: string;
    themeLight: string;
    themeDark: string;
    menu: string;
    nav: {features: string; calendar: string; setup: string; themes: string; languages: string; install: string};
    hero: {eyebrow: string; title: string; lead: string; download: string; source: string; mock: string};
    features: ISectionText & {items: readonly IItem[]};
    calendar: ISectionText & {
        items: readonly IItem[];
        month: string;
    };
    setup: ISectionText;
    shots: Record<ShotId, IShotText>;
    gallery: IGalleryText;
    themes: ISectionText & {light: string; dark: string; accents: string; accentNames: Record<Accent, string>};
    languages: ISectionText;
    install: ISectionText & {requirements: readonly string[]; download: string; portable: string; releases: string};
    links: ISectionText & {readme: string; changelog: string; calendarNotes: string; themeNotes: string};
    linksMore: {structure: string; discord: string; issues: string};
    footer: {license: string; basedOn: string; organization: string};
}
