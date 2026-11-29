import {describe, expect, it} from '@rstest/core';
import {ACCENTS} from '#src/content/accents.ts';
import {docUrl} from '#src/content/docUrl.ts';
import {KISLEV} from '#src/content/kislev.ts';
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
    it('are named in every language', () => {
        for (const locale of LOCALES) {
            expect(Object.keys(MESSAGES[locale].themes.accentNames)).toEqual([...ACCENTS]);
        }
    });
});

describe('the sample month', () => {
    it('fills five weeks of seven days: thirty days between the blanks', () => {
        expect(KISLEV).toHaveLength(35);
        expect(KISLEV.filter((cell) => cell.kind !== 'blank')).toHaveLength(30);
    });

    it('shades the Shabbatot of Kislev 5787 (the 25th is dressed as Hanukkah), 7 days apart', () => {
        const shabbat = KISLEV.filter((cell) => cell.kind === 'shabbat').map((cell) => Number(cell.hebrew));
        expect(shabbat).toEqual([4, 11, 18]);
    });

    it('begins Hanukkah on the 25th and ends the month on Rosh Chodesh', () => {
        const minor = KISLEV.filter((cell) => cell.kind === 'minor').map((cell) => Number(cell.hebrew));
        expect(minor).toEqual([25, 26, 27, 28, 29]);
        expect(KISLEV.findLast((cell) => cell.kind !== 'blank')?.kind).toBe('chodesh');
    });
});

describe('the documents', () => {
    it('are linked in the language of the page', () => {
        expect(docUrl('README', 'en')).toMatch(/\/blob\/master\/README\.md$/);
        expect(docUrl('CHANGELOG', 'he')).toMatch(/\/UltraWinBar\/Support\/docs\/CHANGELOG\.he\.md$/);
        expect(docUrl('clock-calendar', 'ru')).toMatch(/\/UltraWinBar\/Support\/docs\/clock-calendar\.ru\.md$/);
    });
});
