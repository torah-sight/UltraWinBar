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

/** What the taskbar does: the clocks in a picture, then a card for each of its features. */
export class FeaturesSection extends ScopedAntiHookComponent {
    /** The section. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale].features;
        return (
            <SectionFrame id="features" title={t.title} lead={t.lead}>
                <div className="shot-spotlight">
                    <ShotThemeSwitch />
                    <ShotFigure id="clocks" />
                </div>
                <div className="item-grid">{t.items.map(renderItem)}</div>
            </SectionFrame>
        );
    }
}
