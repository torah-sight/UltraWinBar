import type {Locale} from '#src/i18n/locales.ts';

/** Writing direction of a language: Hebrew runs right to left. */
export const textDir = (locale: Locale): 'rtl' | 'ltr' => (locale === 'he' ? 'rtl' : 'ltr');
