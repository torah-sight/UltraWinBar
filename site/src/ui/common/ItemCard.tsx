import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {IItem} from '#src/i18n/messages/types.ts';

/** Properties of a card. */
export interface IItemCardProps {
    item: IItem;
}

/** A card with a title and a short paragraph: a feature or a capability of the calendar. */
export class ItemCard extends AntiHookComponent<IItemCardProps> {
    /** The card. */
    public render(): ReactNode {
        return (
            <article className="item-card">
                <h3 className="item-title">{this.props.item.title}</h3>
                <p className="item-text">{this.props.item.text}</p>
            </article>
        );
    }
}
