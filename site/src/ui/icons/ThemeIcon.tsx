import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';

/** The sun: a disc and eight rays. */
const SUN: ReactNode = (
    <>
        <circle cx="12" cy="12" r="5" />
        <path d="M12 1v2M12 21v2M4.2 4.2l1.4 1.4M18.4 18.4l1.4 1.4M1 12h2M21 12h2M4.2 19.8l1.4-1.4M18.4 5.6l1.4-1.4" />
    </>
);

/** The moon: a crescent. */
const MOON: ReactNode = <path d="M21 12.8A9 9 0 1 1 11.2 3 7 7 0 0 0 21 12.8z" />;

/** Properties of the icon of a theme. */
export interface IThemeIconProps {
    theme: Theme;
}

/** The icon of a color theme: the sun for the light one, the moon for the dark one, in the color of the text. */
export class ThemeIcon extends AntiHookComponent<IThemeIconProps> {
    /** The icon. */
    public render(): ReactNode {
        return (
            <svg
                viewBox="0 0 24 24"
                aria-hidden="true"
                fill="none"
                stroke="currentColor"
                strokeWidth="2"
                strokeLinecap="round"
                strokeLinejoin="round"
                className="theme-icon"
            >
                {this.props.theme === 'dark' ? MOON : SUN}
            </svg>
        );
    }
}
