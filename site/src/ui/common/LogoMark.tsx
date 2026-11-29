import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';

/** The mark of the program: a glass panel with its Start button and two windows. */
export class LogoMark extends AntiHookComponent {
    /** The mark, drawn in the color of the text around it. */
    public render(): ReactNode {
        return (
            <svg viewBox="0 0 32 32" aria-hidden="true" className="brand-mark">
                <rect x="2" y="8" width="28" height="16" rx="5" fill="none" stroke="currentColor" strokeWidth="2" />
                <rect x="6" y="12" width="8" height="8" rx="2" fill="currentColor" />
                <rect x="17" y="12" width="9" height="3" rx="1.5" fill="currentColor" />
                <rect x="17" y="17" width="6" height="3" rx="1.5" fill="currentColor" />
            </svg>
        );
    }
}
