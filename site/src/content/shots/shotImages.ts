import type {Locale} from '#src/i18n/locales.ts';
import type {Theme} from '#src/stores/prefs/PrefsStore.ts';
import type {ShotId} from './shotIds.ts';
import enLightScreen from './en/light/screen.webp';
import enLightClocks from './en/light/clocks.webp';
import enLightCalendar from './en/light/calendar.webp';
import enLightCalendarHanukkah from './en/light/calendar-hanukkah.webp';
import enLightSettingsDate from './en/light/settings-date.webp';
import enLightSettingsZones from './en/light/settings-zones.webp';
import enLightCalendarPlace from './en/light/calendar-place.webp';
import enDarkScreen from './en/dark/screen.webp';
import enDarkClocks from './en/dark/clocks.webp';
import enDarkCalendar from './en/dark/calendar.webp';
import enDarkCalendarHanukkah from './en/dark/calendar-hanukkah.webp';
import enDarkSettingsDate from './en/dark/settings-date.webp';
import enDarkSettingsZones from './en/dark/settings-zones.webp';
import enDarkCalendarPlace from './en/dark/calendar-place.webp';
import heLightScreen from './he/light/screen.webp';
import heLightClocks from './he/light/clocks.webp';
import heLightCalendar from './he/light/calendar.webp';
import heLightCalendarHanukkah from './he/light/calendar-hanukkah.webp';
import heLightSettingsDate from './he/light/settings-date.webp';
import heLightSettingsZones from './he/light/settings-zones.webp';
import heLightCalendarPlace from './he/light/calendar-place.webp';
import heDarkScreen from './he/dark/screen.webp';
import heDarkClocks from './he/dark/clocks.webp';
import heDarkCalendar from './he/dark/calendar.webp';
import heDarkCalendarHanukkah from './he/dark/calendar-hanukkah.webp';
import heDarkSettingsDate from './he/dark/settings-date.webp';
import heDarkSettingsZones from './he/dark/settings-zones.webp';
import heDarkCalendarPlace from './he/dark/calendar-place.webp';
import ruLightScreen from './ru/light/screen.webp';
import ruLightClocks from './ru/light/clocks.webp';
import ruLightCalendar from './ru/light/calendar.webp';
import ruLightCalendarHanukkah from './ru/light/calendar-hanukkah.webp';
import ruLightSettingsDate from './ru/light/settings-date.webp';
import ruLightSettingsZones from './ru/light/settings-zones.webp';
import ruLightCalendarPlace from './ru/light/calendar-place.webp';
import ruDarkScreen from './ru/dark/screen.webp';
import ruDarkClocks from './ru/dark/clocks.webp';
import ruDarkCalendar from './ru/dark/calendar.webp';
import ruDarkCalendarHanukkah from './ru/dark/calendar-hanukkah.webp';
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
            'settings-date': enLightSettingsDate,
            'settings-zones': enLightSettingsZones,
            'calendar-place': enLightCalendarPlace
        },
        dark: {
            screen: enDarkScreen,
            clocks: enDarkClocks,
            calendar: enDarkCalendar,
            'calendar-hanukkah': enDarkCalendarHanukkah,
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
            'settings-date': heLightSettingsDate,
            'settings-zones': heLightSettingsZones,
            'calendar-place': heLightCalendarPlace
        },
        dark: {
            screen: heDarkScreen,
            clocks: heDarkClocks,
            calendar: heDarkCalendar,
            'calendar-hanukkah': heDarkCalendarHanukkah,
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
            'settings-date': ruLightSettingsDate,
            'settings-zones': ruLightSettingsZones,
            'calendar-place': ruLightCalendarPlace
        },
        dark: {
            screen: ruDarkScreen,
            clocks: ruDarkClocks,
            calendar: ruDarkCalendar,
            'calendar-hanukkah': ruDarkCalendarHanukkah,
            'settings-date': ruDarkSettingsDate,
            'settings-zones': ruDarkSettingsZones,
            'calendar-place': ruDarkCalendarPlace
        }
    }
};
