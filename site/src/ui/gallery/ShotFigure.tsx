import {ScopedAntiHookComponent, bind} from '@react-carburetor/core';
import type {ReactNode} from 'react';
import type {ShotId} from '#src/content/shots/shotIds.ts';
import {SHOT_IMAGES} from '#src/content/shots/shotImages.ts';
import {SHOT_SIZES} from '#src/content/shots/shotSizes.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {lightboxToken} from '#src/stores/lightbox/lightboxToken.ts';
import {prefsToken} from '#src/stores/prefs/prefsToken.ts';

/** Properties of a picture on the page. */
export interface IShotFigureProps {
    id: ShotId;
    /** True for a picture in the first screen: it is loaded at once, the others when they come near. */
    eager?: boolean;
}

/** A picture of the program in the language of the page and the theme chosen for pictures; a click enlarges it. */
export class ShotFigure extends ScopedAntiHookComponent<IShotFigureProps> {
    /** Opens the viewer on this picture. */
    @bind
    protected open(): void {
        this.resolve(lightboxToken).show(this.props.id);
    }

    /** The picture and its words. */
    public render(): ReactNode {
        const {locale, shotTheme} = this.useCarburetor(this.resolve(prefsToken));
        const t = MESSAGES[locale];
        const text = t.shots[this.props.id];
        return (
            <figure className="shot-figure">
                <button
                    type="button"
                    aria-label={`${t.gallery.open}: ${text.title}`}
                    onClick={this.open}
                    className="shot-button"
                >
                    <img
                        src={SHOT_IMAGES[locale][shotTheme][this.props.id]}
                        alt=""
                        width={SHOT_SIZES[this.props.id].width}
                        height={SHOT_SIZES[this.props.id].height}
                        loading={this.props.eager ? 'eager' : 'lazy'}
                        decoding="async"
                        className="shot-image"
                    />
                </button>
                <figcaption className="shot-caption">
                    <strong className="shot-title">{text.title}</strong>
                    <span className="shot-text">{text.caption}</span>
                </figcaption>
            </figure>
        );
    }
}
