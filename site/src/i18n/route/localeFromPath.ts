import type {Locale} from '#src/i18n/locales.ts';
import {isLocale} from './isLocale.ts';
import {pathSegments} from './pathSegments.ts';

/** Language named by the last segment of a path (`/UltraWinBar/he/` gives he), or null. */
export const localeFromPath = (pathname: string): Locale | null => {
    const last = pathSegments(pathname).at(-1);
    return isLocale(last) ? last : null;
};
