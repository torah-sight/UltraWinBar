import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import type {IItem} from '#src/i18n/messages/types.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ItemCard} from '#src/ui/common/ItemCard.tsx';
import {SectionFrame} from '#src/ui/common/SectionFrame.tsx';
import {ShotFigure} from '#src/ui/gallery/ShotFigure.tsx';
import {ShotThemeSwitch} from '#src/ui/gallery/ShotThemeSwitch.tsx';

const renderItem = (item: IItem): ReactNode => <ItemCard key={item.title} item={item} />;

/** The Jewish calendar: its pictures (a month, a festival, a rich day, nine cells) and a card for each capability. */
export class CalendarSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].calendar;
        return (
            <SectionFrame id="calendar" title={t.title} lead={t.lead}>
                <div className="shot-group">
                    <ShotThemeSwitch />
                    <div className="shot-pair">
                        <ShotFigure id="calendar" />
                        <ShotFigure id="calendar-hanukkah" />
                    </div>
                </div>
                <div className="shot-group">
                    <div className="shot-pair">
                        <ShotFigure id="calendar-times" />
                        <ShotFigure id="calendar-cells" />
                    </div>
                </div>
                <div className="item-grid-four">{t.items.map(renderItem)}</div>
            </SectionFrame>
        );
    }
}
