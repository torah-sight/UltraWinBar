import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';

/** Properties of a chip of an accent color. */
export interface IAccentChipProps {
    accent: string;
    name: string;
}

/** An accent color of the theme: a swatch painted in it and its name. */
export class AccentChip extends AntiHookComponent<IAccentChipProps> {
    /** The chip. */
    public render(): ReactNode {
        return (
            <li className="accent-item">
                <span data-accent={this.props.accent} className="accent-swatch" />
                {this.props.name}
            </li>
        );
    }
}
