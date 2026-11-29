import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {SectionFrame} from '#src/ui/common/SectionFrame.tsx';
import {ShotFigure} from '#src/ui/gallery/ShotFigure.tsx';
import {ShotThemeSwitch} from '#src/ui/gallery/ShotThemeSwitch.tsx';

/** How to turn the calendar on: three steps, each a picture of the place in the settings where it is done. */
export class SetupSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].setup;
        return (
            <SectionFrame id="setup" title={t.title} lead={t.lead}>
                <div className="shot-switch">
                    <ShotThemeSwitch />
                </div>
                <div className="shot-trio">
                    <ShotFigure id="settings-date" />
                    <ShotFigure id="settings-zones" />
                    <ShotFigure id="calendar-place" />
                </div>
            </SectionFrame>
        );
    }
}
