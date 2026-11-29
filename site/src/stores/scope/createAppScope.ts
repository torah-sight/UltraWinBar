import {CarburetorScope, type IStorageLike, persist} from '@react-carburetor/core';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {PREFS_KEY} from './prefsKey.ts';

/** The scope of the page and the way to release it. */
export interface IAppScope {
    scope: CarburetorScope;
    dispose: () => void;
}

const ignore = (): void => undefined;

/** Makes the scope; the preferences are mirrored into `storage` when one is given. */
export const createAppScope = (storage?: IStorageLike): IAppScope => {
    const scope = new CarburetorScope();
    const stop = storage
        ? persist(scope.get(prefsToken), {key: PREFS_KEY, storage, prune: true, onError: ignore})
        : ignore;
    return {
        scope,
        dispose: (): void => {
            stop();
            scope.dispose();
        }
    };
};
