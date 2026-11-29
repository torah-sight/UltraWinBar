import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {IDayCell} from '#src/content/kislev.ts';

/** Properties of a day of the sample month. */
export interface IDayCellProps {
    cell: IDayCell;
}

/** A day of the sample month: the Hebrew day on top and the civil date below, dressed by the kind of the day. */
export class DayCell extends AntiHookComponent<IDayCellProps> {
    /** The cell; an empty place before the first day and after the last is left blank. */
    public render(): ReactNode {
        const {cell} = this.props;
        if (cell.kind === 'blank') return <span aria-hidden="true" />;
        return (
            <div className="day-cell" data-kind={cell.kind}>
                <span className="day-hebrew">{cell.hebrew}</span>
                <span className="day-civil">{cell.civil}</span>
            </div>
        );
    }
}
