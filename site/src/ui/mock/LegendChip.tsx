import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {DayKind} from '#src/content/kislev.ts';

/** Properties of a chip of the legend. */
export interface ILegendChipProps {
    kind: DayKind;
    label: string;
}

/** A chip of the legend under the sample month, dressed as the days of its kind. */
export class LegendChip extends AntiHookComponent<ILegendChipProps> {
    /** The chip. */
    public render(): ReactNode {
        return (
            <li className="legend-chip" data-kind={this.props.kind}>
                {this.props.label}
            </li>
        );
    }
}
