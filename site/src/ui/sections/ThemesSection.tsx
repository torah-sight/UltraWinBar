import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {SectionFrame} from '#src/ui/common/SectionFrame.tsx';
import {AccentChip} from '#src/ui/mock/AccentChip.tsx';
import {ThemePreview} from '#src/ui/mock/ThemePreview.tsx';

const renderAccent = ([accent, name]: readonly [string, string]): ReactNode => (
    <AccentChip key={accent} accent={accent} name={name} />
);

/** The theme: the two variants drawn side by side and the six accents. */
export class ThemesSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].themes;
        return (
            <SectionFrame id="themes" title={t.title} lead={t.lead}>
                <div className="preview-grid">
                    <ThemePreview theme="light" caption={t.light} />
                    <ThemePreview theme="dark" caption={t.dark} />
                </div>
                <h3 className="accent-title">{t.accents}</h3>
                <ul className="accent-list">{Object.entries(t.accentNames).map(renderAccent)}</ul>
            </SectionFrame>
        );
    }
}
