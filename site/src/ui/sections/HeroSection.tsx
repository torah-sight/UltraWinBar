import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {LINKS} from '#src/content/links.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ExternalLink} from '#src/ui/common/ExternalLink.tsx';
import {PanelMock} from '#src/ui/mock/PanelMock.tsx';

/** The first screen: what the program is, the two ways on (download, source) and a drawing of its panel. */
export class HeroSection extends ScopedAntiHookComponent {
    /** The screen. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].hero;
        return (
            <section className="hero-block">
                <div className="hero-copy">
                    <p className="hero-eyebrow">{t.eyebrow}</p>
                    <h1 className="hero-title">{t.title}</h1>
                    <p className="hero-lead">{t.lead}</p>
                    <div className="hero-actions">
                        <ExternalLink kind="primary" href={LINKS.releases} label={t.download} />
                        <ExternalLink kind="secondary" href={LINKS.repo} label={t.source} />
                    </div>
                </div>
                <PanelMock />
            </section>
        );
    }
}
