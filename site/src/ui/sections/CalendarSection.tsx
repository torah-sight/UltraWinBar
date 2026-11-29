import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import type {IItem} from '#src/i18n/messages/types.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ItemCard} from '#src/ui/common/ItemCard.tsx';
import {SectionFrame} from '#src/ui/common/SectionFrame.tsx';
import {CalendarMock} from '#src/ui/mock/CalendarMock.tsx';

const renderItem = (item: IItem): ReactNode => <ItemCard key={item.title} item={item} />;

/** The Jewish calendar: a drawing of its month grid and a card for each of its capabilities. */
export class CalendarSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].calendar;
        return (
            <SectionFrame id="calendar" title={t.title} lead={t.lead}>
                <CalendarMock />
                <div className="item-grid-four">{t.items.map(renderItem)}</div>
            </SectionFrame>
        );
    }
}
