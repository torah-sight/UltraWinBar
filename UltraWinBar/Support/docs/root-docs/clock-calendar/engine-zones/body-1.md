>>>>> lang=en
### Time zone arithmetic

`ZoneClock` (`UI/Clock/Place/ZoneClock.cs`) reads time zones by IANA id through .NET's `TimeZoneInfo`, so the rules are the ones Windows has: it brings them up to date with its updates, and a zone applies its changes (summer time, a country moving its clocks) on the date asked about. The program forgets what it read (`ZoneClock.Refresh`) when the computer's time changes and every six hours, so a changed rule is taken up without a restart. A zone that this computer does not know is not offered and shows nothing.

The clock has three time zones (`ClockZones`): the computer's own, `Settings.SecondTimeZone` and `Settings.ThirdTimeZone`; each shows its time under the clock's own and, with its check box set (`ShowMainZoneName`, `ShowSecondZoneName`, `ShowThirdZoneName`), its name: the one given in the settings (`MainZoneLabel`, `SecondZoneLabel`, `ThirdZoneLabel`, e.g. "Heart" for "Jerusalem"), else its place's. `Settings.CalendarZone` (0, 1 or 2) is the zone the calendar goes by: its clock decides the date, where the Hebrew day turns and the times of the day are shown; the place gives only the coordinates and the country.

>>>>> lang=he
### חישוב אזורי הזמן

`ZoneClock` (`UI/Clock/Place/ZoneClock.cs`) קורא אזורי זמן לפי מזהה IANA דרך `TimeZoneInfo` של .NET, ולכן הכללים הם אלה של Windows: הוא מעדכן אותם בעדכוניו, ואזור מחיל את שינוייו (שעון קיץ, מדינה שמזיזה את שעוניה) בתאריך הנשאל. התוכנה שוכחת את מה שקראה (`ZoneClock.Refresh`) כשזמן המחשב משתנה וכל שש שעות, כך שכלל ששונה נקלט בלי הפעלה מחדש. אזור שהמחשב הזה אינו מכיר אינו מוצע ואינו מציג דבר.

לשעון שלושה אזורי זמן (`ClockZones`): של המחשב, `Settings.SecondTimeZone` ו-`Settings.ThirdTimeZone`; כל אחד מציג את שעתו מתחת לשעה של השעון ואם התיבה שלו מסומנת (`ShowMainZoneName`, `ShowSecondZoneName`, `ShowThirdZoneName`) - גם את שמו: זה שניתן בהגדרות (`MainZoneLabel`, `SecondZoneLabel`, `ThirdZoneLabel`, למשל "Heart" במקום "Jerusalem"), ואחרת של המקום שלו. `Settings.CalendarZone` (0, 1 או 2) הוא האזור שהלוח פועל לפיו: שעונו קובע את התאריך, איפה היום העברי מתחלף ואת זמני היום המוצגים; המקום נותן רק את הקואורדינטות ואת המדינה.

>>>>> lang=ru
### Арифметика часовых поясов

`ZoneClock` (`UI/Clock/Place/ZoneClock.cs`) читает часовые пояса по идентификатору IANA через `TimeZoneInfo` .NET, поэтому правила - те, что есть у Windows: она обновляет их своими обновлениями, а пояс применяет свои изменения (летнее время, перевод часов страной) на ту дату, о которой спрашивают. Программа забывает прочитанное (`ZoneClock.Refresh`) при смене времени компьютера и каждые шесть часов, так что изменившееся правило подхватывается без перезапуска. Пояс, которого этот компьютер не знает, не предлагается и ничего не показывает.

В часах три часовых пояса (`ClockZones`): самого компьютера, `Settings.SecondTimeZone` и `Settings.ThirdTimeZone`; каждый показывает своё время под основным и, если отмечен его флажок (`ShowMainZoneName`, `ShowSecondZoneName`, `ShowThirdZoneName`), своё имя: заданное в настройках (`MainZoneLabel`, `SecondZoneLabel`, `ThirdZoneLabel`, например «Heart» вместо «Jerusalem»), иначе имя его места. `Settings.CalendarZone` (0, 1 или 2) - пояс, по которому идёт календарь: его часы решают, какая дата, где сменяется еврейский день и какие времена дня показаны; место даёт только координаты и страну.

