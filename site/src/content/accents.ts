/** The six accent colors of the Modern Glass theme, in the order the program lists them. */
export const ACCENTS = ['cyan', 'violet', 'fuchsia', 'emerald', 'amber', 'rose'] as const;

/** One accent color. */
export type Accent = (typeof ACCENTS)[number];
