import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';
import {PanelMock} from './PanelMock.tsx';

/** Properties of a preview of a theme. */
export interface IThemePreviewProps {
    theme: Theme;
    caption: string;
}

/** A panel drawn in one theme whatever the theme of the page is. */
export class ThemePreview extends AntiHookComponent<IThemePreviewProps> {
    /** The preview: the theme is set on the wrapper, so the colors inside are its own. */
    public render(): ReactNode {
        return (
            <div data-theme={this.props.theme} className="theme-preview">
                <PanelMock />
                <p className="preview-caption">{this.props.caption}</p>
            </div>
        );
    }
}
