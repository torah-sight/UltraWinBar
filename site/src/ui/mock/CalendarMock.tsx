import {ScopedAntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {KISLEV, type IDayCell} from '#src/content/kislev.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {DayCell} from './DayCell.tsx';
import {LegendChip} from './LegendChip.tsx';

/** The year of the sample month. */
const YEAR = 5787;

/** The weekdays over the grid, numbered as in the program: 1 (Sunday) to 6 (Friday), then Shabbat. */
const NUMBERS = ['1', '2', '3', '4', '5', '6'];

const renderHead = (label: string): ReactNode => <span key={label} className="weekday-cell">{label}</span>;

const renderCell = (cell: IDayCell, index: number): ReactNode => <DayCell key={index} cell={cell} />;

/** The sample month: Kislev 5787 as the program draws it, a Hebrew month with its days running from right to left. */
export class CalendarMock extends ScopedAntiHookComponent {
    /** The month, its legend and the heads of the weekdays. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        const c = MESSAGES[locale].calendar;
        return (
            <figure className="calendar-mock">
                <figcaption className="calendar-month">{`${c.month} ${YEAR}`}</figcaption>
                <div dir="rtl" className="calendar-weekdays">{[...NUMBERS, c.shabbat].map(renderHead)}</div>
                <div dir="rtl" className="calendar-grid">{KISLEV.map(renderCell)}</div>
                <ul className="calendar-legend">
                    <LegendChip kind="shabbat" label={c.shabbat} />
                    <LegendChip kind="minor" label={c.hanukkah} />
                    <LegendChip kind="chodesh" label={c.roshChodesh} />
                    <LegendChip kind="today" label={c.today} />
                </ul>
            </figure>
        );
    }
}
