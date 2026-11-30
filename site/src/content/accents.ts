/** The accents of the Modern Glass theme in the order of the program: the spectrum, a copper, a gold, three silvers. */
export const ACCENTS = [
    'cyan', 'sky', 'blue', 'indigo', 'violet', 'purple', 'fuchsia', 'pink', 'rose', 'red', 'orange', 'amber', 'yellow', 'lime',
    'green', 'emerald', 'teal', 'copper', 'gold', 'silver-dark', 'silver', 'silver-bright'
] as const;

/** One accent color. */
export type Accent = (typeof ACCENTS)[number];
