import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {Locale} from '#src/i18n/locales.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {localePath} from '#src/i18n/route/localePath.ts';
import {textDir} from '#src/i18n/textDir.ts';
import type {IPrefs, Theme} from '#src/stores/prefs/PrefsStore.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {Footer} from '#src/ui/common/Footer.tsx';
import {Lightbox} from '#src/ui/gallery/Lightbox.tsx';
import {Header} from '#src/ui/header/Header.tsx';
import {CalendarSection} from '#src/ui/sections/CalendarSection.tsx';
import {FeaturesSection} from '#src/ui/sections/FeaturesSection.tsx';
import {HeroSection} from '#src/ui/sections/HeroSection.tsx';
import {InstallSection} from '#src/ui/sections/InstallSection.tsx';
import {LanguagesSection} from '#src/ui/sections/LanguagesSection.tsx';
import {LinksSection} from '#src/ui/sections/LinksSection.tsx';
import {SetupSection} from '#src/ui/gallery/SetupSection.tsx';
import {ThemesSection} from '#src/ui/sections/ThemesSection.tsx';

/** The language from the preferences. */
const selectLocale = (data: Readonly<IPrefs>): Locale => data.locale;

/** The theme from the preferences. */
const selectTheme = (data: Readonly<IPrefs>): Theme => data.theme;

/** The whole page: the top bar, the sections in their order and the foot. */
export class App extends ScopedAntiHookComponent {
    /** The language, the direction and the theme of the document follow the preferences. */
    protected useEffects(): void {
        const prefs = this.resolve(prefsToken);
        this.useStoreEffect('document-locale', prefs, selectLocale, this.applyLocale);
        this.useStoreEffect('document-theme', prefs, selectTheme, this.applyTheme);
    }

    /** The attribute on the root element switches the Roles of the colors: the page and every component follow. */
    @bind
    protected applyTheme(theme: Theme): void {
        document.documentElement.dataset.theme = theme;
    }

    /** Sets the language, direction, title and description of the document, and the address of the language's page. */
    @bind
    protected applyLocale(locale: Locale): void {
        const t = MESSAGES[locale];
        document.documentElement.lang = locale;
        document.documentElement.dir = textDir(locale);
        document.title = t.siteTitle;
        document.querySelector('meta[name="description"]')?.setAttribute('content', t.siteDescription);
        const {pathname, search, hash, protocol} = window.location;
        // A page opened from a file cannot be renamed: replaceState is refused there.
        if (protocol === 'file:') return;
        const path = localePath(pathname, locale);
        if (path !== pathname) window.history.replaceState(window.history.state, '', path + search + hash);
    }

    /** The page. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        return (
            <div id="top" dir={textDir(locale)} className="page-shell">
                <Header />
                <main className="page-main">
                    <HeroSection />
                    <FeaturesSection />
                    <CalendarSection />
                    <SetupSection />
                    <ThemesSection />
                    <LanguagesSection />
                    <InstallSection />
                    <LinksSection />
                </main>
                <Footer />
                <Lightbox />
            </div>
        );
    }
}
