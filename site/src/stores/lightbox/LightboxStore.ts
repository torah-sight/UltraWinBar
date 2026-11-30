import {Carburetor} from '@react-carburetor/core';
import {SHOT_IDS, type ShotId} from '#src/content/shots/shotIds.ts';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';

/** What the viewer shows. */
export interface ILightbox {
    /** The picture that is open, or null when the viewer is closed. */
    shot: ShotId | null;
    /** The theme the visitor chose inside the viewer, or null while the pictures follow the theme of the page. */
    theme: Theme | null;
}

const showShot = (draft: ILightbox, shot: ShotId): void => {
    draft.shot = shot;
};

const hideShot = (draft: ILightbox): void => {
    draft.shot = null;
    draft.theme = null;
};

const setViewerTheme = (draft: ILightbox, theme: Theme): void => {
    draft.theme = theme;
};

/** Moves to the picture `delta` places on, round the ring of all of them; a closed viewer stays closed. */
const stepShot = (draft: ILightbox, delta: number): void => {
    if (draft.shot === null) return;
    const count = SHOT_IDS.length;
    const at = SHOT_IDS.indexOf(draft.shot);
    draft.shot = SHOT_IDS[(at + delta + count) % count] ?? null;
};

/** The viewer of the pictures: which one is open, and the theme chosen inside it. */
export class LightboxStore extends Carburetor<ILightbox> {
    /** Closed to begin with, and following the theme of the page. */
    public constructor() {
        super({shot: null, theme: null});
    }

    /** Opens the viewer on a picture. */
    public show(shot: ShotId): void {
        this.update(showShot, shot);
    }

    /** Closes the viewer; the next opening follows the theme of the page again. */
    public hide(): void {
        this.update(hideShot);
    }

    /** Chooses the theme of the pictures inside the viewer, apart from the page and the pictures on it. */
    public setTheme(theme: Theme): void {
        this.update(setViewerTheme, theme);
    }

    /** Goes to the next picture (1) or to the one before (-1). */
    public step(delta: number): void {
        this.update(stepShot, delta);
    }
}
