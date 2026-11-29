import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {LINKS} from '#src/content/links.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';

/** The foot of the page: the license, what the program is built on, the organization that owns it. */
export class Footer extends ScopedAntiHookComponent {
    /** The foot. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].footer;
        return (
            <footer className="footer-bar">
                <p className="footer-text">{t.basedOn}</p>
                <p className="footer-text">
                    <a href={LINKS.license} rel="noopener noreferrer" className="footer-link">{t.license}</a>
                    {' · '}
                    <a href={LINKS.organization} rel="noopener noreferrer" className="footer-link">{t.organization}</a>
                </p>
            </footer>
        );
    }
}
