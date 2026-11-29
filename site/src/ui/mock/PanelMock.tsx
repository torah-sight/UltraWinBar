import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';

/** A drawing of a panel of the program: the Start button, three windows (one active) and the clock. */
export class PanelMock extends ScopedAntiHookComponent {
    /** The panel; the drawing has one description for assistive technology. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale];
        return (
            <figure aria-label={t.hero.mock} className="panel-mock">
                <span className="mock-start" />
                <span className="mock-task" data-active="true" />
                <span className="mock-task" data-active="false" />
                <span className="mock-task" data-active="false" />
                <div className="mock-tray">
                    <span className="mock-clock">17:42</span>
                    <span className="mock-date">{t.calendar.month}, 19</span>
                </div>
            </figure>
        );
    }
}
