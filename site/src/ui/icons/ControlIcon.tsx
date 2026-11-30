import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';

/** What an icon of a control draws: a cross, or a chevron pointing left or right. */
export type ControlKind = 'close' | 'left' | 'right';

/** The strokes of each icon, drawn round the middle of its square so that it sits in the middle of its button. */
const STROKES: Readonly<Record<ControlKind, ReactNode>> = {
    close: <path d="M6 6l12 12M18 6L6 18" />,
    left: <path d="M15 5l-7 7 7 7" />,
    right: <path d="M9 5l7 7-7 7" />
};

/** Properties of the icon of a control. */
export interface IControlIconProps {
    kind: ControlKind;
}

/**
 * The icon of a button of the viewer (close, previous, next). It is drawn, not set as a letter: the letters of a font
 * sit above or below the middle of their line, and the arrows were low in their circles.
 */
export class ControlIcon extends AntiHookComponent<IControlIconProps> {
    /** The icon, in the color of the text of the button. */
    public render(): ReactNode {
        return (
            <svg
                viewBox="0 0 24 24"
                aria-hidden="true"
                fill="none"
                stroke="currentColor"
                strokeWidth="2.5"
                strokeLinecap="round"
                strokeLinejoin="round"
                className="glyph-icon"
            >
                {STROKES[this.props.kind]}
            </svg>
        );
    }
}
