/** The accent colors of the Modern Glass theme in the order of the program: the spectrum, then three silvers. */
export const ACCENTS = [
    'cyan', 'sky', 'blue', 'violet', 'purple', 'fuchsia', 'rose', 'red', 'orange', 'amber', 'yellow', 'lime', 'emerald',
    'silver-dark', 'silver', 'silver-bright'
] as const;

/** One accent color. */
export type Accent = (typeof ACCENTS)[number];
