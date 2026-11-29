import type {Locale} from '#src/i18n/locales.ts';
import {EN} from './en.ts';
import {HE} from './he.ts';
import {RU} from './ru.ts';
import type {IMessages} from './types.ts';

/** Interface strings by language. */
export const MESSAGES: Record<Locale, IMessages> = {en: EN, he: HE, ru: RU};
