import {Carburetor} from '@react-carburetor/core';
import {SHOT_IDS, type ShotId} from '#src/content/shots/shotIds.ts';

/** What the viewer shows. */
export interface ILightbox {
    /** The picture that is open, or null when the viewer is closed. */
    shot: ShotId | null;
}

const showShot = (draft: ILightbox, shot: ShotId): void => {
    draft.shot = shot;
};

const hideShot = (draft: ILightbox): void => {
    draft.shot = null;
};

/** Moves to the picture `delta` places on, round the ring of all of them; a closed viewer stays closed. */
const stepShot = (draft: ILightbox, delta: number): void => {
    if (draft.shot === null) return;
    const count = SHOT_IDS.length;
    const at = SHOT_IDS.indexOf(draft.shot);
    draft.shot = SHOT_IDS[(at + delta + count) % count] ?? null;
};

/** The viewer of the pictures: which one is open. */
export class LightboxStore extends Carburetor<ILightbox> {
    /** Closed to begin with. */
    public constructor() {
        super({shot: null});
    }

    /** Opens the viewer on a picture. */
    public show(shot: ShotId): void {
        this.update(showShot, shot);
    }

    /** Closes the viewer. */
    public hide(): void {
        this.update(hideShot);
    }

    /** Goes to the next picture (1) or to the one before (-1). */
    public step(delta: number): void {
        this.update(stepShot, delta);
    }
}
