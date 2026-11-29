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
    it('start in English with the light theme', () => {
        const {scope, dispose} = createAppScope();
        expect(scope.get(prefsToken).getData()).toEqual({locale: 'en', theme: 'light'});
        dispose();
    });

    it('change the language and the theme', () => {
        const {scope, dispose} = createAppScope();
        const prefs = scope.get(prefsToken);
        prefs.setLocale('he');
        prefs.setTheme('dark');
        expect(prefs.getData()).toEqual({locale: 'he', theme: 'dark'});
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
