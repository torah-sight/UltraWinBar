import {DEFAULT_LOCALE} from '#src/i18n/defaultLocale.ts';
import type {Locale} from '#src/i18n/locales.ts';
import {isLocale} from './isLocale.ts';

/** First of the browser's language tags (`he-IL`, `ru`) that the site speaks; English when none. */
export const localeFromTags = (tags: readonly string[]): Locale => {
    for (const tag of tags) {
        const primary = tag.toLowerCase().split('-')[0];
        if (isLocale(primary)) return primary;
    }
    return DEFAULT_LOCALE;
};
