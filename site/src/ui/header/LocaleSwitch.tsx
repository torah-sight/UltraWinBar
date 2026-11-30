import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {Locale} from '#src/i18n/locales.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ToggleButton} from '#src/ui/common/ToggleButton.tsx';
import {Flag} from '#src/ui/icons/Flag.tsx';

/** The switch of the language: the flags of English, Hebrew and Russian, each button named in its own language. */
export class LocaleSwitch extends ScopedAntiHookComponent {
    /** Changes the language. */
    @bind
    protected pick(locale: Locale): void {
        this.resolve(prefsToken).setLocale(locale);
    }

    /** A button of a language: its flag, and its name in that language for the tip and for a screen reader. */
    protected button(value: Locale, name: string, current: Locale): ReactNode {
        return (
            <ToggleButton
                value={value}
                active={current === value}
                label={<Flag locale={value} />}
                title={name}
                lang={value}
                icon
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
