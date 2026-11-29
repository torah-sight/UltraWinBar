const REPO = 'https://github.com/torah-sight/UltraWinBar';

/** The addresses the page points to. */
export const LINKS = {
    /** The repository of the program. */
    repo: REPO,
    /** The releases page: the installer and the portable build. */
    releases: `${REPO}/releases`,
    /** The page for reporting a problem. */
    issues: `${REPO}/issues`,
    /** The license of the program. */
    license: `${REPO}/blob/master/LICENSE`,
    /** The organization that owns the repository. */
    organization: 'https://github.com/torah-sight',
    /** The Discord server of the program. */
    discord: 'https://discord.gg/8bGuPmerxC',
    /** Where the site lives, for the alternate-language links. */
    site: 'https://torah-sight.github.io/UltraWinBar/'
} as const;
