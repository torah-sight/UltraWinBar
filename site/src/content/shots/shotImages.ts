import type {Locale} from '#src/i18n/locales.ts';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';
import type {ShotId} from './shotIds.ts';
import enLightScreen from './en/light/screen.webp';
import enLightClocks from './en/light/clocks.webp';
import enLightCalendar from './en/light/calendar.webp';
import enLightCalendarHanukkah from './en/light/calendar-hanukkah.webp';
import enLightCalendarTimes from './en/light/calendar-times.webp';
import enLightCalendarCells from './en/light/calendar-cells.webp';
import enLightSettingsCheckbox from './en/light/settings-checkbox.webp';
import enLightSettingsDate from './en/light/settings-date.webp';
import enLightSettingsZones from './en/light/settings-zones.webp';
import enLightCalendarPlace from './en/light/calendar-place.webp';
import enDarkScreen from './en/dark/screen.webp';
import enDarkClocks from './en/dark/clocks.webp';
import enDarkCalendar from './en/dark/calendar.webp';
import enDarkCalendarHanukkah from './en/dark/calendar-hanukkah.webp';
import enDarkCalendarTimes from './en/dark/calendar-times.webp';
import enDarkCalendarCells from './en/dark/calendar-cells.webp';
import enDarkSettingsCheckbox from './en/dark/settings-checkbox.webp';
import enDarkSettingsDate from './en/dark/settings-date.webp';
import enDarkSettingsZones from './en/dark/settings-zones.webp';
import enDarkCalendarPlace from './en/dark/calendar-place.webp';
import heLightScreen from './he/light/screen.webp';
import heLightClocks from './he/light/clocks.webp';
import heLightCalendar from './he/light/calendar.webp';
import heLightCalendarHanukkah from './he/light/calendar-hanukkah.webp';
import heLightCalendarTimes from './he/light/calendar-times.webp';
import heLightCalendarCells from './he/light/calendar-cells.webp';
import heLightSettingsCheckbox from './he/light/settings-checkbox.webp';
import heLightSettingsDate from './he/light/settings-date.webp';
import heLightSettingsZones from './he/light/settings-zones.webp';
import heLightCalendarPlace from './he/light/calendar-place.webp';
import heDarkScreen from './he/dark/screen.webp';
import heDarkClocks from './he/dark/clocks.webp';
import heDarkCalendar from './he/dark/calendar.webp';
import heDarkCalendarHanukkah from './he/dark/calendar-hanukkah.webp';
import heDarkCalendarTimes from './he/dark/calendar-times.webp';
import heDarkCalendarCells from './he/dark/calendar-cells.webp';
import heDarkSettingsCheckbox from './he/dark/settings-checkbox.webp';
import heDarkSettingsDate from './he/dark/settings-date.webp';
import heDarkSettingsZones from './he/dark/settings-zones.webp';
import heDarkCalendarPlace from './he/dark/calendar-place.webp';
import ruLightScreen from './ru/light/screen.webp';
import ruLightClocks from './ru/light/clocks.webp';
import ruLightCalendar from './ru/light/calendar.webp';
import ruLightCalendarHanukkah from './ru/light/calendar-hanukkah.webp';
import ruLightCalendarTimes from './ru/light/calendar-times.webp';
import ruLightCalendarCells from './ru/light/calendar-cells.webp';
import ruLightSettingsCheckbox from './ru/light/settings-checkbox.webp';
import ruLightSettingsDate from './ru/light/settings-date.webp';
import ruLightSettingsZones from './ru/light/settings-zones.webp';
import ruLightCalendarPlace from './ru/light/calendar-place.webp';
import ruDarkScreen from './ru/dark/screen.webp';
import ruDarkClocks from './ru/dark/clocks.webp';
import ruDarkCalendar from './ru/dark/calendar.webp';
import ruDarkCalendarHanukkah from './ru/dark/calendar-hanukkah.webp';
import ruDarkCalendarTimes from './ru/dark/calendar-times.webp';
import ruDarkCalendarCells from './ru/dark/calendar-cells.webp';
import ruDarkSettingsCheckbox from './ru/dark/settings-checkbox.webp';
import ruDarkSettingsDate from './ru/dark/settings-date.webp';
import ruDarkSettingsZones from './ru/dark/settings-zones.webp';
import ruDarkCalendarPlace from './ru/dark/calendar-place.webp';

/** The address of every picture: by language, by color theme of the page, by name. */
export const SHOT_IMAGES: Record<Locale, Record<Theme, Record<ShotId, string>>> = {
    en: {
        light: {
            screen: enLightScreen,
            clocks: enLightClocks,
            calendar: enLightCalendar,
            'calendar-hanukkah': enLightCalendarHanukkah,
            'calendar-times': enLightCalendarTimes,
            'calendar-cells': enLightCalendarCells,
            'settings-checkbox': enLightSettingsCheckbox,
            'settings-date': enLightSettingsDate,
            'settings-zones': enLightSettingsZones,
            'calendar-place': enLightCalendarPlace
        },
        dark: {
            screen: enDarkScreen,
            clocks: enDarkClocks,
            calendar: enDarkCalendar,
            'calendar-hanukkah': enDarkCalendarHanukkah,
            'calendar-times': enDarkCalendarTimes,
            'calendar-cells': enDarkCalendarCells,
            'settings-checkbox': enDarkSettingsCheckbox,
            'settings-date': enDarkSettingsDate,
            'settings-zones': enDarkSettingsZones,
            'calendar-place': enDarkCalendarPlace
        }
    },
    he: {
        light: {
            screen: heLightScreen,
            clocks: heLightClocks,
            calendar: heLightCalendar,
            'calendar-hanukkah': heLightCalendarHanukkah,
            'calendar-times': heLightCalendarTimes,
            'calendar-cells': heLightCalendarCells,
            'settings-checkbox': heLightSettingsCheckbox,
            'settings-date': heLightSettingsDate,
            'settings-zones': heLightSettingsZones,
            'calendar-place': heLightCalendarPlace
        },
        dark: {
            screen: heDarkScreen,
            clocks: heDarkClocks,
            calendar: heDarkCalendar,
            'calendar-hanukkah': heDarkCalendarHanukkah,
            'calendar-times': heDarkCalendarTimes,
            'calendar-cells': heDarkCalendarCells,
            'settings-checkbox': heDarkSettingsCheckbox,
            'settings-date': heDarkSettingsDate,
            'settings-zones': heDarkSettingsZones,
            'calendar-place': heDarkCalendarPlace
        }
    },
    ru: {
        light: {
            screen: ruLightScreen,
            clocks: ruLightClocks,
            calendar: ruLightCalendar,
            'calendar-hanukkah': ruLightCalendarHanukkah,
            'calendar-times': ruLightCalendarTimes,
            'calendar-cells': ruLightCalendarCells,
            'settings-checkbox': ruLightSettingsCheckbox,
            'settings-date': ruLightSettingsDate,
            'settings-zones': ruLightSettingsZones,
            'calendar-place': ruLightCalendarPlace
        },
        dark: {
            screen: ruDarkScreen,
            clocks: ruDarkClocks,
            calendar: ruDarkCalendar,
            'calendar-hanukkah': ruDarkCalendarHanukkah,
            'calendar-times': ruDarkCalendarTimes,
            'calendar-cells': ruDarkCalendarCells,
            'settings-checkbox': ruDarkSettingsCheckbox,
            'settings-date': ruDarkSettingsDate,
            'settings-zones': ruDarkSettingsZones,
            'calendar-place': ruDarkCalendarPlace
        }
    }
};
