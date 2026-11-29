import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {Locale} from '#src/i18n/locales.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ToggleButton} from '#src/ui/common/ToggleButton.tsx';

/** The switch of the language: English, Hebrew, Russian, each named in its own language. */
export class LocaleSwitch extends ScopedAntiHookComponent {
    /** Changes the language. */
    @bind
    protected pick(locale: Locale): void {
        this.resolve(prefsToken).setLocale(locale);
    }

    /** A button of a language. */
    protected button(value: Locale, label: string, current: Locale): ReactNode {
        return (
            <ToggleButton
                value={value}
                active={current === value}
                label={label}
                title={label}
                lang={value}
                onPick={this.pick}
            />
        );
    }

    /** The three buttons. */
    public render(): ReactNode {
        const {locale} = this.useCarburetor(this.resolve(prefsToken));
        return (
            <fieldset aria-label={MESSAGES[locale].language} className="switch-group">
                {this.button('en', 'English', locale)}
                {this.button('he', 'עברית', locale)}
                {this.button('ru', 'Русский', locale)}
            </fieldset>
        );
    }
}
