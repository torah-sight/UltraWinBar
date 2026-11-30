import {describe, expect, it} from '@rstest/core';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {createAppScope} from '#src/stores/scope/createAppScope.ts';
import {PREFS_KEY} from '#src/stores/scope/prefsKey.ts';

/** A storage that lives in memory, as the part of the Storage API that persistence needs. */
const memoryStorage = (initial: Record<string, string> = {}) => {
    const items = new Map(Object.entries(initial));
    return {
        items,
        getItem: (key: string): string | null => items.get(key) ?? null,
        setItem: (key: string, value: string): void => {
            items.set(key, value);
        },
        removeItem: (key: string): void => {
            items.delete(key);
        }
    };
};

describe('the preferences', () => {
    it('start in English with the light theme, for the page and for the pictures', () => {
        const {scope, dispose} = createAppScope();
        expect(scope.get(prefsToken).getData()).toEqual({
            locale: 'en',
            theme: 'light',
            shotTheme: 'light',
            lightboxTheme: null
        });
        dispose();
    });

    it('change the language and the theme of the page, and leave the theme of the pictures as it was', () => {
        const {scope, dispose} = createAppScope();
        const prefs = scope.get(prefsToken);
        prefs.setLocale('he');
        prefs.setTheme('dark');
        expect(prefs.getData()).toEqual({locale: 'he', theme: 'dark', shotTheme: 'light', lightboxTheme: null});
        dispose();
    });

    it('change the theme of the pictures apart from the theme of the page', () => {
        const {scope, dispose} = createAppScope();
        const prefs = scope.get(prefsToken);
        prefs.setShotTheme('dark');
        expect(prefs.getData()).toEqual({locale: 'en', theme: 'light', shotTheme: 'dark', lightboxTheme: null});
        prefs.setTheme('dark');
        prefs.setShotTheme('light');
        expect(prefs.getData()).toEqual({locale: 'en', theme: 'dark', shotTheme: 'light', lightboxTheme: null});
        dispose();
    });

    it('are kept in the storage and restored from it', () => {
        const storage = memoryStorage();
        const first = createAppScope(storage);
        first.scope.get(prefsToken).setLocale('ru');
        first.dispose();
        expect(storage.items.has(PREFS_KEY)).toBe(true);
        const second = createAppScope(storage);
        expect(second.scope.get(prefsToken).getData().locale).toBe('ru');
        second.dispose();
    });
});
