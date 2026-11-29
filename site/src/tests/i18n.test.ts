import {describe, expect, it} from '@rstest/core';
import {LOCALES} from '#src/i18n/locales.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {localeFromPath} from '#src/i18n/route/localeFromPath.ts';
import {localeFromTags} from '#src/i18n/route/localeFromTags.ts';
import {localePath} from '#src/i18n/route/localePath.ts';
import {textDir} from '#src/i18n/textDir.ts';

/** Every string of a messages object, in a stable order, with the path that leads to it. */
const strings = (value: unknown, path = ''): [string, string][] => {
    if (typeof value === 'string') return [[path, value]];
    if (Array.isArray(value)) return value.flatMap((item, index) => strings(item, `${path}[${index}]`));
    if (typeof value === 'object' && value !== null) {
        return Object.entries(value).flatMap(([key, item]) => strings(item, path === '' ? key : `${path}.${key}`));
    }
    return [];
};

const pathOf = ([path]: [string, string]): string => path;

const paths = (locale: (typeof LOCALES)[number]): string[] => strings(MESSAGES[locale]).map(pathOf);

describe('messages', () => {
    it('have the same strings at the same paths in every language', () => {
        for (const locale of LOCALES) expect(paths(locale)).toEqual(paths('en'));
    });

    it('have no empty string in any language', () => {
        for (const locale of LOCALES) {
            const empty = strings(MESSAGES[locale]).filter(([, text]) => text.trim() === '');
            expect(empty).toEqual([]);
        }
    });

    it('keep the translated languages apart from English', () => {
        for (const locale of ['he', 'ru'] as const) {
            expect(MESSAGES[locale].hero.title).not.toBe(MESSAGES.en.hero.title);
            expect(MESSAGES[locale].calendar.month).not.toBe(MESSAGES.en.calendar.month);
        }
    });
});

describe('writing direction', () => {
    it('runs right to left only in Hebrew', () => {
        expect(LOCALES.filter((locale) => textDir(locale) === 'rtl')).toEqual(['he']);
    });
});

describe('the address of a language', () => {
    it('names the language by its last segment', () => {
        expect(localeFromPath('/UltraWinBar/he/')).toBe('he');
        expect(localeFromPath('/UltraWinBar/ru/index.html')).toBe('ru');
        expect(localeFromPath('/UltraWinBar/')).toBeNull();
        expect(localeFromPath('/')).toBeNull();
    });

    it('is replaced when the language changes and appended when there is none', () => {
        expect(localePath('/UltraWinBar/', 'he')).toBe('/UltraWinBar/he/');
        expect(localePath('/UltraWinBar/he/', 'ru')).toBe('/UltraWinBar/ru/');
        expect(localePath('/', 'en')).toBe('/en/');
    });
});

describe('the language of the browser', () => {
    it('takes the first tag the site speaks, whatever the region', () => {
        expect(localeFromTags(['fr-FR', 'he-IL', 'en'])).toBe('he');
        expect(localeFromTags(['RU'])).toBe('ru');
    });

    it('falls back to English', () => {
        expect(localeFromTags([])).toBe('en');
        expect(localeFromTags(['de', 'ja-JP'])).toBe('en');
    });
});
