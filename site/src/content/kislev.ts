/** How a day of the sample month is dressed in the grid. */
export type DayKind = 'blank' | 'plain' | 'shabbat' | 'minor' | 'chodesh' | 'today';

/** One cell of the sample month: the Hebrew day on top, the civil date below. */
export interface IDayCell {
    hebrew: string;
    civil: string;
    kind: DayKind;
}

const BLANK: IDayCell = {hebrew: '', civil: '', kind: 'blank'};

const day = (hebrew: number, civil: string, kind: DayKind = 'plain'): IDayCell =>
    ({hebrew: String(hebrew), civil, kind});

/**
 * Kislev 5787 as the program draws it: 1 Kislev falls on Wednesday 11.11.2026, the month has 30 days, the three
 * Shabbatot before Hanukkah are shaded, Hanukkah begins on the 25th and the 30th is also Rosh Chodesh Tevet.
 */
export const KISLEV: readonly IDayCell[] = [
    BLANK, BLANK, BLANK,
    day(1, '11.11'), day(2, '12.11'), day(3, '13.11'), day(4, '14.11', 'shabbat'),
    day(5, '15.11'), day(6, '16.11'), day(7, '17.11'), day(8, '18.11'), day(9, '19.11'), day(10, '20.11'),
    day(11, '21.11', 'shabbat'),
    day(12, '22.11'), day(13, '23.11'), day(14, '24.11'), day(15, '25.11'), day(16, '26.11'), day(17, '27.11'),
    day(18, '28.11', 'shabbat'),
    day(19, '29.11', 'today'), day(20, '30.11'), day(21, '01.12'), day(22, '02.12'), day(23, '03.12'),
    day(24, '04.12'), day(25, '05.12', 'minor'),
    day(26, '06.12', 'minor'), day(27, '07.12', 'minor'), day(28, '08.12', 'minor'), day(29, '09.12', 'minor'),
    day(30, '10.12', 'chodesh'),
    BLANK, BLANK
];
