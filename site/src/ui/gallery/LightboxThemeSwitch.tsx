import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {lightboxToken} from '#src/stores/lightbox/lightboxToken.ts';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ToggleButton} from '#src/ui/common/ToggleButton.tsx';
import {ThemeIcon} from '#src/ui/icons/ThemeIcon.tsx';

/**
 * The switch of the theme of the pictures inside the viewer: the sun or the moon. It starts on the theme of the
 * page and follows it; a choice made here holds while the viewer is open and touches neither the page nor the
 * pictures on it.
 */
export class LightboxThemeSwitch extends ScopedAntiHookComponent {
    /** Chooses the theme of the pictures in the viewer. */
    @bind
    protected pick(theme: Theme): void {
        this.resolve(lightboxToken).setTheme(theme);
    }

    /** The words that name the group, and the two buttons. */
    public render(): ReactNode {
        const {locale, theme: pageTheme} = this.useCarburetor(this.resolve(prefsToken));
        const {theme: chosen} = this.useCarburetor(this.resolve(lightboxToken));
        const shown = chosen ?? pageTheme;
        const t = MESSAGES[locale];
        return (
            <fieldset className="shot-theme">
                <legend className="shot-theme-label">{t.gallery.theme}</legend>
                <ToggleButton
                    value="light"
                    active={shown === 'light'}
                    label={<ThemeIcon theme="light" />}
                    title={`${t.gallery.theme} ${t.themeLight}`}
                    icon
                    onPick={this.pick}
                />
                <ToggleButton
                    value="dark"
                    active={shown === 'dark'}
                    label={<ThemeIcon theme="dark" />}
                    title={`${t.gallery.theme} ${t.themeDark}`}
                    icon
                    onPick={this.pick}
                />
            </fieldset>
        );
    }
}
