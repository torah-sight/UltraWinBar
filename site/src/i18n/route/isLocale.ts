import {LOCALES, type Locale} from '#src/i18n/locales.ts';

/** Whether a string is one of the interface languages. */
export const isLocale = (value: string | null | undefined): value is Locale =>
    LOCALES.some((locale) => locale === value);
