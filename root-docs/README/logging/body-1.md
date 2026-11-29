>>>>> lang=en
## Live diagnostic logging

Logs are written to `%LOCALAPPDATA%\UltraWinBar\Logs`; ordinary information,
warnings and errors remain enabled. For detailed logging without restarting,
create `%LOCALAPPDATA%\UltraWinBar\debug-logging.enabled` (contents do not matter).
Delete that file to return to ordinary logging. Changes take effect on the next
background UI timer tick, normally within one second, and are recorded in the log.
The `DebugLogging` setting independently enables detailed logging, so removing
the flag does not override a setting explicitly enabled by the user. Existing
`DebugLogMasks` still apply.

>>>>> lang=he
## רישום אבחון חי

היומנים נכתבים ל-`%LOCALAPPDATA%\UltraWinBar\Logs`; מידע רגיל, אזהרות ושגיאות
נשארים מופעלים. לרישום מפורט בלי הפעלה מחדש, צרו את הקובץ
`%LOCALAPPDATA%\UltraWinBar\debug-logging.enabled` (התוכן אינו משנה). מחיקת הקובץ
מחזירה לרישום רגיל. השינוי נכנס לתוקף בתקתוק הבא של שעון הרקע של הממשק, בדרך כלל
בתוך שנייה, ונרשם ביומן. ההגדרה `DebugLogging` מפעילה רישום מפורט באופן עצמאי,
ולכן הסרת הדגל אינה מבטלת הגדרה שהמשתמש הפעיל במפורש. ה-`DebugLogMasks` הקיימים
ממשיכים לחול.

>>>>> lang=ru
## Живой диагностический журнал

Журналы пишутся в `%LOCALAPPDATA%\UltraWinBar\Logs`; обычные сведения, предупреждения
и ошибки остаются включёнными. Чтобы получить подробный журнал без перезапуска,
создайте файл `%LOCALAPPDATA%\UltraWinBar\debug-logging.enabled` (содержимое не
важно). Удалите файл, чтобы вернуться к обычному журналу. Изменение вступает в силу
на следующем такте фонового таймера интерфейса, обычно в течение секунды, и
записывается в журнал. Параметр `DebugLogging` включает подробный журнал
независимо, поэтому удаление флага не отменяет параметр, явно включённый
пользователем. Действующие `DebugLogMasks` продолжают работать.

