/** The pictures of the program on the page, in the order the page shows them (and the viewer steps through them). */
export const SHOT_IDS = [
    'screen',
    'clocks',
    'calendar',
    'calendar-hanukkah',
    'calendar-times',
    'calendar-cells',
    'settings-checkbox',
    'settings-date',
    'settings-zones',
    'calendar-place'
] as const;

/** The name of one picture. */
export type ShotId = (typeof SHOT_IDS)[number];
