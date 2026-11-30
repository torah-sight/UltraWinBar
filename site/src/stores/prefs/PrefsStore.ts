import {Carburetor} from '@react-carburetor/core';
import {DEFAULT_LOCALE} from '#src/i18n/defaultLocale.ts';
import type {Locale} from '#src/i18n/locales.ts';

/** Color theme of the page. */
export type Theme = 'light' | 'dark';

/** What the visitor chose; kept in localStorage. */
export interface IPrefs {
    locale: Locale;
    /** The color theme of the page itself. */
    theme: Theme;
    /** The color theme of the program in its pictures; it is chosen apart from the theme of the page. */
    shotTheme: Theme;
    /** The theme of the pictures in the viewer, chosen inside it; null while they follow the theme of the page. */
    lightboxTheme: Theme | null;
}

const setLocale = (draft: IPrefs, locale: Locale): void => {
    draft.locale = locale;
};

const setTheme = (draft: IPrefs, theme: Theme): void => {
    draft.theme = theme;
    draft.lightboxTheme = null;
};

const setShotTheme = (draft: IPrefs, theme: Theme): void => {
    draft.shotTheme = theme;
};

const setLightboxTheme = (draft: IPrefs, theme: Theme): void => {
    draft.lightboxTheme = theme;
};

/** The language, the color theme of the page and the color theme of the pictures of the program. */
export class PrefsStore extends Carburetor<IPrefs> {
    /** English and the light theme (page and pictures) until the visitor, the address or the browser says otherwise. */
    public constructor() {
        super({locale: DEFAULT_LOCALE, theme: 'light', shotTheme: 'light', lightboxTheme: null});
    }

    /** Changes the color theme of the pictures of the program. */
    public setShotTheme(theme: Theme): void {
        this.update(setShotTheme, theme);
    }

    /** Chooses the theme of the pictures inside the viewer; the switch of the page's theme forgets the choice. */
    public setLightboxTheme(theme: Theme): void {
        this.update(setLightboxTheme, theme);
    }

    /** Changes the language. */
    public setLocale(locale: Locale): void {
        this.update(setLocale, locale);
    }

    /** Changes the color theme of the page; the pictures in the viewer follow it again. */
    public setTheme(theme: Theme): void {
        this.update(setTheme, theme);
    }
}
