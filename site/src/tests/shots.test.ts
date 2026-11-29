import {describe, expect, it} from '@rstest/core';
import {SHOT_IDS} from '#src/content/shots/shotIds.ts';
import {SHOT_IMAGES} from '#src/content/shots/shotImages.ts';
import {LOCALES} from '#src/i18n/locales.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {lightboxToken} from '#src/stores/lightbox/lightboxToken.ts';
import {createAppScope} from '#src/stores/scope/createAppScope.ts';

const THEMES = ['light', 'dark'] as const;

describe('the pictures', () => {
    it('are there for every language, every color theme and every name', () => {
        for (const locale of LOCALES) {
            for (const theme of THEMES) {
                expect(Object.keys(SHOT_IMAGES[locale][theme])).toEqual([...SHOT_IDS]);
                for (const id of SHOT_IDS) expect(SHOT_IMAGES[locale][theme][id]).toBeTruthy();
            }
        }
    });

    it('have a title and words in every language', () => {
        for (const locale of LOCALES) {
            expect(Object.keys(MESSAGES[locale].shots)).toEqual([...SHOT_IDS]);
            for (const id of SHOT_IDS) {
                expect(MESSAGES[locale].shots[id].title.trim()).not.toBe('');
                expect(MESSAGES[locale].shots[id].caption.trim()).not.toBe('');
            }
        }
    });

    it('differ by language and by theme (one file is not shared by two of them)', () => {
        const addresses = LOCALES.flatMap((locale) => THEMES.map((theme) => SHOT_IMAGES[locale][theme].screen));
        expect(new Set(addresses).size).toBe(addresses.length);
    });
});

describe('the viewer', () => {
    it('is closed to begin with, opens on a picture and closes', () => {
        const {scope, dispose} = createAppScope();
        const lightbox = scope.get(lightboxToken);
        expect(lightbox.getData().shot).toBeNull();
        lightbox.show('calendar');
        expect(lightbox.getData().shot).toBe('calendar');
        lightbox.hide();
        expect(lightbox.getData().shot).toBeNull();
        dispose();
    });

    it('steps round the ring of the pictures, forward and back', () => {
        const {scope, dispose} = createAppScope();
        const lightbox = scope.get(lightboxToken);
        lightbox.show(SHOT_IDS[SHOT_IDS.length - 1] ?? 'screen');
        lightbox.step(1);
        expect(lightbox.getData().shot).toBe(SHOT_IDS[0]);
        lightbox.step(-1);
        expect(lightbox.getData().shot).toBe(SHOT_IDS[SHOT_IDS.length - 1]);
        dispose();
    });

    it('does not open by a step while it is closed', () => {
        const {scope, dispose} = createAppScope();
        const lightbox = scope.get(lightboxToken);
        lightbox.step(1);
        expect(lightbox.getData().shot).toBeNull();
        dispose();
    });
});
