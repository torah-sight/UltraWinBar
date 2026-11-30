import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ToggleButton} from '#src/ui/common/ToggleButton.tsx';
import {ThemeIcon} from '#src/ui/icons/ThemeIcon.tsx';

/** The switch of the color theme of the program in its pictures: the sun or the moon, apart from the page's theme. */
export class ShotThemeSwitch extends ScopedAntiHookComponent {
    /** Changes the theme of the pictures. */
    @bind
    protected pick(theme: Theme): void {
        this.resolve(prefsToken).setShotTheme(theme);
    }

    /** The words that name the group, and the two buttons. */
    public render(): ReactNode {
        const {locale, shotTheme} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale];
        return (
            <fieldset className="shot-theme">
                <legend className="shot-theme-label">{t.gallery.theme}</legend>
                <ToggleButton
                    value="light"
                    active={shotTheme === 'light'}
                    label={<ThemeIcon theme="light" />}
                    title={`${t.gallery.theme} ${t.themeLight}`}
                    onPick={this.pick}
                />
                <ToggleButton
                    value="dark"
                    active={shotTheme === 'dark'}
                    label={<ThemeIcon theme="dark" />}
                    title={`${t.gallery.theme} ${t.themeDark}`}
                    onPick={this.pick}
                />
            </fieldset>
        );
    }
}
