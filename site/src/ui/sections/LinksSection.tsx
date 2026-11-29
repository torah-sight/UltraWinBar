import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {docUrl} from '#src/content/docUrl.ts';
import {LINKS} from '#src/content/links.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ExternalLink} from '#src/ui/common/ExternalLink.tsx';
import {SectionFrame} from '#src/ui/common/SectionFrame.tsx';

/** The documents of the repository in the language of the page, and the places to ask. */
export class LinksSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale];
        return (
            <SectionFrame id="links" title={t.links.title} lead={t.links.lead}>
                <div className="link-grid">
                    <ExternalLink kind="doc" href={docUrl('README', locale)} label={t.links.readme} />
                    <ExternalLink kind="doc" href={docUrl('CHANGELOG', locale)} label={t.links.changelog} />
                    <ExternalLink kind="doc" href={docUrl('clock-calendar', locale)} label={t.links.calendarNotes} />
                    <ExternalLink kind="doc" href={docUrl('modern-theme', locale)} label={t.links.themeNotes} />
                    <ExternalLink kind="doc" href={docUrl('STRUCTURE', locale)} label={t.linksMore.structure} />
                    <ExternalLink kind="doc" href={LINKS.discord} label={t.linksMore.discord} />
                    <ExternalLink kind="doc" href={LINKS.issues} label={t.linksMore.issues} />
                </div>
            </SectionFrame>
        );
    }
}
