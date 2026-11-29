import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {LINKS} from '#src/content/links.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ExternalLink} from '#src/ui/common/ExternalLink.tsx';
import {SectionFrame} from '#src/ui/common/SectionFrame.tsx';

const renderRequirement = (text: string): ReactNode => <li key={text} className="requirement-item">{text}</li>;

/** Where to get the program and what it needs. */
export class InstallSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale];
        return (
            <SectionFrame id="install" title={t.install.title} lead={t.install.lead}>
                <ul className="requirement-list">{t.install.requirements.map(renderRequirement)}</ul>
                <div className="install-actions">
                    <ExternalLink kind="primary" href={LINKS.releases} label={t.install.download} />
                    <ExternalLink kind="secondary" href={LINKS.repo} label={t.hero.source} />
                </div>
            </SectionFrame>
        );
    }
}
