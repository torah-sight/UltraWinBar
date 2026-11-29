import {Carburetor} from '@react-carburetor/core';
import {DEFAULT_LOCALE} from '#src/i18n/defaultLocale.ts';
import type {Locale} from '#src/i18n/locales.ts';

/** Color theme of the page. */
export type Theme = 'light' | 'dark';

/** What the visitor chose; kept in localStorage. */
export interface IPrefs {
    locale: Locale;
    theme: Theme;
}

const setLocale = (draft: IPrefs, locale: Locale): void => {
    draft.locale = locale;
};

const setTheme = (draft: IPrefs, theme: Theme): void => {
    draft.theme = theme;
};

/** The language and the color theme of the page. */
export class PrefsStore extends Carburetor<IPrefs> {
    /** English and the light theme until the visitor, the address or the browser says otherwise. */
    public constructor() {
        super({locale: DEFAULT_LOCALE, theme: 'light'});
    }

    /** Changes the language. */
    public setLocale(locale: Locale): void {
        this.update(setLocale, locale);
    }

    /** Changes the color theme. */
    public setTheme(theme: Theme): void {
        this.update(setTheme, theme);
    }
}
