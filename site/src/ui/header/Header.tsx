import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {LogoMark} from '#src/ui/common/LogoMark.tsx';
import {LocaleSwitch} from './LocaleSwitch.tsx';
import {ThemeSwitch} from './ThemeSwitch.tsx';

/** The top bar: the name of the program, the sections, the switches of the language and of the theme. */
export class Header extends ScopedAntiHookComponent {
    /**
     * The bar; it stays at the top of the screen while the page scrolls. Its layout is always left to right:
     * a change of the language swaps the words, not the places.
     */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale];
        return (
            <header dir="ltr" className="site-header">
                <div className="header-inner">
                    <a href="#top" className="brand-link">
                        <LogoMark />
                        <span className="brand-name">UltraWinBar</span>
                    </a>
                    <nav aria-label={t.menu} className="header-nav">
                        <a href="#features" className="nav-link">{t.nav.features}</a>
                        <a href="#calendar" className="nav-link">{t.nav.calendar}</a>
                        <a href="#setup" className="nav-link">{t.nav.setup}</a>
                        <a href="#themes" className="nav-link">{t.nav.themes}</a>
                        <a href="#languages" className="nav-link">{t.nav.languages}</a>
                        <a href="#install" className="nav-link">{t.nav.install}</a>
                    </nav>
                    <div className="header-tools">
                        <LocaleSwitch />
                        <ThemeSwitch />
                    </div>
                </div>
            </header>
        );
    }
}
