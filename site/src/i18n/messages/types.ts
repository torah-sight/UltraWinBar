import type {Accent} from '#src/content/accents.ts';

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

/** Interface strings of one language. Every language has the same shape and the same number of items. */
export interface IMessages {
    siteTitle: string;
    siteDescription: string;
    language: string;
    theme: string;
    themeLight: string;
    themeDark: string;
    menu: string;
    nav: {features: string; calendar: string; themes: string; languages: string; install: string};
    hero: {eyebrow: string; title: string; lead: string; download: string; source: string; mock: string};
    features: ISectionText & {items: readonly IItem[]};
    calendar: ISectionText & {
        items: readonly IItem[];
        month: string;
        shabbat: string;
        hanukkah: string;
        roshChodesh: string;
        today: string;
    };
    themes: ISectionText & {light: string; dark: string; accents: string; accentNames: Record<Accent, string>};
    languages: ISectionText;
    install: ISectionText & {requirements: readonly string[]; download: string; releases: string};
    links: ISectionText & {readme: string; changelog: string; calendarNotes: string; themeNotes: string};
    linksMore: {structure: string; discord: string; issues: string};
    footer: {license: string; basedOn: string; organization: string};
}
