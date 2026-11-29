import {CarburetorProvider} from '@react-carburetor/core';
import {StrictMode} from 'react';
import {createRoot} from 'react-dom/client';
import {localeFromPath} from '#src/i18n/route/localeFromPath.ts';
import {localeFromTags} from '#src/i18n/route/localeFromTags.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {PREFS_KEY} from '#src/stores/scope/prefsKey.ts';
import {createAppScope} from '#src/stores/scope/createAppScope.ts';
import {App} from '#src/ui/App.tsx';
import './shell/styles.css';

/** The storage of the browser, or nothing when the browser refuses it (a private window, blocked cookies). */
const storageOf = (): Storage | undefined => {
    try {
        return window.localStorage;
    } catch {
        return undefined;
    }
};

const boot = (): void => {
    const container = document.getElementById('root');
    if (!container) throw new Error('#root not found');
    const storage = storageOf();
    const saved = storage !== undefined && storage.getItem(PREFS_KEY) !== null;
    // The scope lives as long as the page (the back-forward cache may bring the page back, so it is not released).
    const {scope} = createAppScope(storage);
    const prefs = scope.get(prefsToken);
    // The address names the language (/en, /he, /ru); then the saved choice; then the language of the browser.
    const urlLocale = localeFromPath(window.location.pathname);
    if (urlLocale !== null) prefs.setLocale(urlLocale);
    else if (!saved) prefs.setLocale(localeFromTags(window.navigator.languages));
    if (!saved) {
        const preferred = window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
        prefs.setTheme(preferred);
        prefs.setShotTheme(preferred);
    }
    createRoot(container).render(
        <StrictMode>
            <CarburetorProvider scope={scope}>
                <App />
            </CarburetorProvider>
        </StrictMode>
    );
};

boot();
