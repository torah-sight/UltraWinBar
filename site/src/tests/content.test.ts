import {describe, expect, it} from '@rstest/core';
import {ACCENTS} from '#src/content/accents.ts';
import {docUrl} from '#src/content/docUrl.ts';
import {LANGUAGE_NAMES} from '#src/content/languages.ts';
import {LOCALES} from '#src/i18n/locales.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';

describe('the languages of the program', () => {
    it('are the 47 of the README, each once', () => {
        expect(LANGUAGE_NAMES).toHaveLength(47);
        expect(new Set(LANGUAGE_NAMES).size).toBe(LANGUAGE_NAMES.length);
    });
});

describe('the accents', () => {
    it('are the spectrum, a copper, a gold and then three silvers, the dimmest first', () => {
        expect(ACCENTS).toHaveLength(22);
        expect(new Set(ACCENTS).size).toBe(ACCENTS.length);
        expect(ACCENTS.slice(-3)).toEqual(['silver-dark', 'silver', 'silver-bright']);
    });

    it('are named in every language', () => {
        for (const locale of LOCALES) {
            expect(Object.keys(MESSAGES[locale].themes.accentNames)).toEqual([...ACCENTS]);
        }
    });
});

describe('the documents', () => {
    it('are linked in the language of the page', () => {
        expect(docUrl('README', 'en')).toMatch(/\/blob\/master\/README\.md$/);
        expect(docUrl('CHANGELOG', 'he')).toMatch(/\/UltraWinBar\/Support\/docs\/CHANGELOG\.he\.md$/);
        expect(docUrl('clock-calendar', 'ru')).toMatch(/\/UltraWinBar\/Support\/docs\/clock-calendar\.ru\.md$/);
    });
});
