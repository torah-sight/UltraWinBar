import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ToggleButton} from '#src/ui/common/ToggleButton.tsx';
import {ThemeIcon} from '#src/ui/icons/ThemeIcon.tsx';

/** The switch of the color theme: the sun for the light one, the moon for the dark one. */
export class ThemeSwitch extends ScopedAntiHookComponent {
    /** Changes the theme. */
    @bind
    protected pick(theme: Theme): void {
        this.resolve(prefsToken).setTheme(theme);
    }

    /** The two buttons. */
    public render(): ReactNode {
        const {locale, theme} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale];
        return (
            <fieldset aria-label={t.theme} className="switch-group">
                <ToggleButton
                    value="light"
                    active={theme === 'light'}
                    label={<ThemeIcon theme="light" />}
                    title={t.themeLight}
                    icon
                    onPick={this.pick}
                />
                <ToggleButton
                    value="dark"
                    active={theme === 'dark'}
                    label={<ThemeIcon theme="dark" />}
                    title={t.themeDark}
                    icon
                    onPick={this.pick}
                />
            </fieldset>
        );
    }
}
