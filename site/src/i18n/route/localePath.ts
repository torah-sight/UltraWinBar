import type {Locale} from '#src/i18n/locales.ts';
import {localeFromPath} from './localeFromPath.ts';
import {pathSegments} from './pathSegments.ts';

/** Path of the page of a language: the language segment is replaced, or appended when there is none. */
export const localePath = (pathname: string, locale: Locale): string => {
    const segments = pathSegments(pathname);
    if (localeFromPath(pathname) !== null) segments.pop();
    return `/${[...segments, locale].join('/')}/`;
};
