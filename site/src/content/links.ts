const REPO = 'https://github.com/torah-sight/UltraWinBar';

/** The version the page offers; its files are on the page of its release. */
const VERSION = '3.0.0';
const RELEASE_FILES = `${REPO}/releases/download/v${VERSION}`;

/** The addresses the page points to. */
export const LINKS = {
    /** The repository of the program. */
    repo: REPO,
    /** The version offered for download. */
    version: VERSION,
    /** The installer of that version, straight from its release. */
    installer: `${RELEASE_FILES}/UltraWinBar-${VERSION}-Setup.exe`,
    /** The portable build of that version (a zip with the 64-bit, 32-bit, ARM64 and Windows 7-8 builds). */
    portable: `${RELEASE_FILES}/UltraWinBar-${VERSION}-Portable.zip`,
    /** The releases page: all the versions. */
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
