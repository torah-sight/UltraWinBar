import type {Locale} from '#src/i18n/locales.ts';
import {LINKS} from './links.ts';

/** A document of the repository. */
export type DocName = 'README' | 'CHANGELOG' | 'STRUCTURE' | 'clock-calendar' | 'modern-theme';

const DOCS_FOLDER = 'UltraWinBar/Support/docs/';

const SUFFIX: Record<Locale, string> = {en: '', he: '.he', ru: '.ru'};

/** Address of a document in the language: English at `name.md`, the others at `name.he.md` and `name.ru.md`. */
export const docUrl = (name: DocName, locale: Locale): string => {
    const folder = name === 'README' ? '' : DOCS_FOLDER;
    return `${LINKS.repo}/blob/master/${folder}${name}${SUFFIX[locale]}.md`;
};
