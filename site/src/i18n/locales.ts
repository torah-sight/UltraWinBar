/** Interface languages: English, Hebrew, Russian. */
export const LOCALES = ['en', 'he', 'ru'] as const;

/** One interface language. */
export type Locale = (typeof LOCALES)[number];
