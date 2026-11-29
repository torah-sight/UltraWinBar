import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ToggleButton} from '#src/ui/common/ToggleButton.tsx';

/** The switch of the color theme of the program in its pictures: light or dark, apart from the theme of the page. */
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
                    label={t.themeLight}
                    title={`${t.gallery.theme} ${t.themeLight}`}
                    onPick={this.pick}
                />
                <ToggleButton
                    value="dark"
                    active={shotTheme === 'dark'}
                    label={t.themeDark}
                    title={`${t.gallery.theme} ${t.themeDark}`}
                    onPick={this.pick}
                />
            </fieldset>
        );
    }
}
