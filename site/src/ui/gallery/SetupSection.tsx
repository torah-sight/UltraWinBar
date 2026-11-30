import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {SectionFrame} from '#src/ui/common/SectionFrame.tsx';
import {ShotFigure} from '#src/ui/gallery/ShotFigure.tsx';
import {ShotThemeSwitch} from '#src/ui/gallery/ShotThemeSwitch.tsx';

/** How to turn the calendar on: the tick up close, then the three places in the settings where it is set up. */
export class SetupSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].setup;
        return (
            <SectionFrame id="setup" title={t.title} lead={t.lead}>
                <div className="shot-spotlight">
                    <ShotThemeSwitch />
                    <ShotFigure id="settings-checkbox" />
                </div>
                <div className="shot-group">
                    <div className="shot-trio">
                        <ShotFigure id="settings-date" />
                        <ShotFigure id="settings-zones" />
                        <ShotFigure id="calendar-place" />
                    </div>
                </div>
            </SectionFrame>
        );
    }
}
