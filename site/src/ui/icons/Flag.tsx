import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {Locale} from '#src/i18n/locales.ts';

/** The flag of the United Kingdom: a blue field, white and red diagonals, a white and red cross. */
const UNITED_KINGDOM: ReactNode = (
    <>
        <rect width="30" height="20" fill="#012169" />
        <path d="M0 0L30 20M30 0L0 20" stroke="#ffffff" strokeWidth="4" />
        <path d="M0 0L30 20M30 0L0 20" stroke="#c8102e" strokeWidth="1.3" />
        <path d="M15 0V20M0 10H30" stroke="#ffffff" strokeWidth="6.6" />
        <path d="M15 0V20M0 10H30" stroke="#c8102e" strokeWidth="4" />
    </>
);

/** The flag of Israel: two blue stripes and the star of David on white. */
const ISRAEL: ReactNode = (
    <>
        <rect width="30" height="20" fill="#ffffff" />
        <rect y="2.5" width="30" height="2.8" fill="#0038b8" />
        <rect y="14.7" width="30" height="2.8" fill="#0038b8" />
        <path
            d="M15 5.6L18.8 12.2H11.2zM15 14.4L18.8 7.8H11.2z"
            fill="none"
            stroke="#0038b8"
            strokeWidth="0.9"
            strokeLinejoin="round"
        />
    </>
);

/** The flag of Russia: white, blue and red stripes. */
const RUSSIA: ReactNode = (
    <>
        <rect width="30" height="6.67" fill="#ffffff" />
        <rect y="6.67" width="30" height="6.67" fill="#0039a6" />
        <rect y="13.33" width="30" height="6.67" fill="#d52b1e" />
    </>
);

/** The flag of the country of each language of the page. */
const FLAGS: Readonly<Record<Locale, ReactNode>> = {en: UNITED_KINGDOM, he: ISRAEL, ru: RUSSIA};

/** Properties of the flag of a language. */
export interface IFlagProps {
    locale: Locale;
}

/**
 * The flag of a language, drawn (a flag emoji shows as two letters on Windows), with a thin edge so that a white
 * stripe has a border.
 */
export class Flag extends AntiHookComponent<IFlagProps> {
    /** The flag. */
    public render(): ReactNode {
        return (
            <svg viewBox="0 0 30 20" aria-hidden="true" className="flag-icon">
                {FLAGS[this.props.locale]}
                <rect
                    x="0.5"
                    y="0.5"
                    width="29"
                    height="19"
                    rx="1.5"
                    fill="none"
                    stroke="currentColor"
                    strokeOpacity="0.35"
                />
            </svg>
        );
    }
}
