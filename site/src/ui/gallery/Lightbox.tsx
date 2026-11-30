import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import {type ReactNode, type RefObject, createRef} from 'react';
import {SHOT_IDS, type ShotId} from '#src/content/shots/shotIds.ts';
import {SHOT_IMAGES} from '#src/content/shots/shotImages.ts';
import type {Locale} from '#src/i18n/locales.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {textDir} from '#src/i18n/textDir.ts';
import type {ILightbox} from '#src/stores/lightbox/LightboxStore.ts';
import {lightboxToken} from '#src/stores/lightbox/lightboxToken.ts';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';
import {ControlIcon} from '#src/ui/icons/ControlIcon.tsx';
import {LightboxThemeSwitch} from './LightboxThemeSwitch.tsx';

/** Whether a picture is open. */
const selectOpen = (data: Readonly<ILightbox>): boolean => data.shot !== null;

/** The picture with its title, its words and its place among the pictures. */
const renderFigure = (shot: ShotId, locale: Locale, theme: Theme): ReactNode => {
    const text = MESSAGES[locale].shots[shot];
    return (
        <figure className="lightbox-figure">
            <img src={SHOT_IMAGES[locale][theme][shot]} alt={text.title} className="lightbox-image" />
            <figcaption className="lightbox-caption">
                <strong className="lightbox-title">{text.title}</strong>
                <span className="lightbox-text">{text.caption}</span>
                <span className="lightbox-count">{`${SHOT_IDS.indexOf(shot) + 1} / ${SHOT_IDS.length}`}</span>
            </figcaption>
        </figure>
    );
};

/** The viewer of the pictures: one picture large over the page, with its words. */
export class Lightbox extends ScopedAntiHookComponent {
    private readonly dialog: RefObject<HTMLDialogElement | null> = createRef();

    /** The viewer watches the store: it opens and closes with it, whatever else renders. */
    protected useEffects(): void {
        this.useStoreEffect('lightbox-open', this.resolve(lightboxToken), selectOpen, this.whileOpen);
    }

    /** While it is open the keys are heard and the page does not scroll; closing gives the focus back. */
    @bind
    protected whileOpen(open: boolean): (() => void) | undefined {
        if (!open) return undefined;
        const opener = document.activeElement;
        document.addEventListener('keydown', this.onKeyDown);
        document.documentElement.style.overflow = 'hidden';
        return (): void => {
            document.removeEventListener('keydown', this.onKeyDown);
            document.documentElement.style.overflow = '';
            if (opener instanceof HTMLElement) opener.focus();
        };
    }

    /** The close button takes the focus when it appears. */
    @bind
    protected focusOnMount(button: HTMLButtonElement | null): void {
        button?.focus();
    }

    /** Escape closes, the arrows step (forward is the way the language reads), Tab stays inside. */
    @bind
    protected onKeyDown(event: KeyboardEvent): void {
        const lightbox = this.resolve(lightboxToken);
        const rtl = textDir(this.resolve(prefsToken).getData().locale) === 'rtl';
        if (event.key === 'Escape') lightbox.hide();
        else if (event.key === 'ArrowRight') lightbox.step(rtl ? -1 : 1);
        else if (event.key === 'ArrowLeft') lightbox.step(rtl ? 1 : -1);
        else if (event.key === 'Tab') this.keepFocusInside(event);
    }

    /** Tab from the last control goes to the first, Shift+Tab from the first to the last. */
    protected keepFocusInside(event: KeyboardEvent): void {
        const controls = this.dialog.current?.querySelectorAll<HTMLElement>('button:not([tabindex="-1"])');
        if (controls === undefined || controls.length === 0) return;
        const first = controls[0];
        const last = controls[controls.length - 1];
        if (first === undefined || last === undefined) return;
        const edge = event.shiftKey ? first : last;
        if (document.activeElement !== edge) return;
        event.preventDefault();
        (event.shiftKey ? last : first).focus();
    }

    /** Closes the viewer. */
    @bind
    protected close(): void {
        this.resolve(lightboxToken).hide();
    }

    /** Goes to the picture before. */
    @bind
    protected previous(): void {
        this.resolve(lightboxToken).step(-1);
    }

    /** Goes to the next picture. */
    @bind
    protected next(): void {
        this.resolve(lightboxToken).step(1);
    }

    /** The buttons: close, previous, next; the arrows point as the language reads. */
    protected renderControls(locale: Locale): ReactNode {
        const t = MESSAGES[locale].gallery;
        const rtl = textDir(locale) === 'rtl';
        return (
            <>
                <button
                    ref={this.focusOnMount}
                    type="button"
                    aria-label={t.close}
                    onClick={this.close}
                    className="lightbox-close"
                >
                    <ControlIcon kind="close" />
                </button>
                <button type="button" aria-label={t.previous} onClick={this.previous} className="lightbox-previous">
                    <ControlIcon kind={rtl ? 'right' : 'left'} />
                </button>
                <button type="button" aria-label={t.next} onClick={this.next} className="lightbox-next">
                    <ControlIcon kind={rtl ? 'left' : 'right'} />
                </button>
            </>
        );
    }

    /** Nothing while closed; open, a dialog over the page, its pictures in the page's theme unless one is chosen. */
    public render(): ReactNode {
        const {locale, theme: pageTheme} = this.useCarburetor(this.resolve(prefsToken));
        const {shot, theme: chosen} = this.useCarburetor(this.resolve(lightboxToken));
        if (shot === null) return null;
        const t = MESSAGES[locale];
        return (
            <dialog
                open
                ref={this.dialog}
                dir={textDir(locale)}
                data-theme="dark"
                aria-label={t.shots[shot].title}
                className="lightbox-dialog"
            >
                <button
                    type="button"
                    tabIndex={-1}
                    aria-label={t.gallery.close}
                    onClick={this.close}
                    className="lightbox-scrim"
                />
                {renderFigure(shot, locale, chosen ?? pageTheme)}
                {this.renderControls(locale)}
                <div className="lightbox-theme">
                    <LightboxThemeSwitch />
                </div>
            </dialog>
        );
    }
}
