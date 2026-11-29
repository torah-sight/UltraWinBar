import {carburetorToken} from '@react-carburetor/core';
import {PrefsStore} from './PrefsStore.ts';

const createPrefs = (): PrefsStore => new PrefsStore();

/** The preferences store inside the scope of the page. */
export const prefsToken = carburetorToken(createPrefs, 'ultrawinbar-site/prefs');
