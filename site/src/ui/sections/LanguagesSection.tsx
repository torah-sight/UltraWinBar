import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {LANGUAGE_NAMES} from '#src/content/languages.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {SectionFrame} from '#src/ui/common/SectionFrame.tsx';

const renderLanguage = (name: string): ReactNode => (
    <li key={name} className="language-chip">
        <bdi>{name}</bdi>
    </li>
);

/** The languages of the program, each in its own language and script. */
export class LanguagesSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].languages;
        return (
            <SectionFrame id="languages" title={t.title} lead={t.lead}>
                <ul className="language-cloud">{LANGUAGE_NAMES.map(renderLanguage)}</ul>
            </SectionFrame>
        );
    }
}
