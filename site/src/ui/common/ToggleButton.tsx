import {AntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';

/** Properties of a toggle button. */
export interface IToggleButtonProps<V> {
    value: V;
    active: boolean;
    label: ReactNode;
    title: string;
    /** Language of the label, when it differs from the page's. */
    lang?: string;
    /** True when the label is a picture (a flag, an icon) and not words: the button is small and named by its title. */
    icon?: boolean;
    onPick: (value: V) => void;
}

/** A button of a group of switches; the chosen one is marked with `aria-pressed`, and the style follows it. */
export class ToggleButton<V> extends AntiHookComponent<IToggleButtonProps<V>> {
    /** Reports the value of the button. */
    @bind
    protected onClick(): void {
        this.props.onPick(this.props.value);
    }

    /** The button. */
    public render(): ReactNode {
        return (
            <button
                type="button"
                lang={this.props.lang}
                title={this.props.title}
                aria-label={this.props.icon ? this.props.title : undefined}
                aria-pressed={this.props.active}
                onClick={this.onClick}
                className={this.props.icon ? 'toggle-icon' : 'toggle-button'}
            >
                {this.props.label}
            </button>
        );
    }
}
