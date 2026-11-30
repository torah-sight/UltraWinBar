import type {ShotId} from './shotIds.ts';

/** The size of a picture in pixels. */
export interface IShotSize {
    width: number;
    height: number;
}

/**
 * The size of each picture (the same in every language and theme): the page keeps the room before a picture is
 * loaded and shows the whole of it, whatever its proportions.
 */
export const SHOT_SIZES: Readonly<Record<ShotId, IShotSize>> = {
    screen: {width: 1920, height: 1080},
    clocks: {width: 1280, height: 720},
    calendar: {width: 1920, height: 1080},
    'calendar-hanukkah': {width: 1920, height: 1080},
    'calendar-times': {width: 1280, height: 1043},
    'calendar-cells': {width: 1280, height: 960},
    'settings-checkbox': {width: 1280, height: 520},
    'settings-date': {width: 1280, height: 720},
    'settings-zones': {width: 1280, height: 720},
    'calendar-place': {width: 1280, height: 720}
};
