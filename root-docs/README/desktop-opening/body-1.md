>>>>> lang=en
### Opening on the current desktop

With **Try to keep opened windows on this desktop (experimental)** enabled,
pinned launchers and unmodified desktop-icon double-clicks follow this order:

- Reuse a matching window already available on the current desktop. Windows
  shown on **all desktops** count as available: activate them without moving
  them or creating another instance.
- If no matching local window exists, open a new browser window or Explorer
  folder window here, leaving windows on other desktops unchanged. Folder
  matching uses the actual folder path, not just `explorer.exe`.
- Notepad++ uses `-multiInst -nosession`: a separate instance without restoring
  the previous session.
- Other applications retain the existing window-transfer behavior.

Supported browser executables are Chrome/Chromium, Edge, Yandex Browser, Brave,
Vivaldi, Opera, Firefox, Waterfox and LibreWolf. Shortcut arguments, working
directory and the shortcut's administrator flag are retained.

This does not intercept links/documents launched from other applications or
change file/URL associations. Tray activation keeps its existing behavior.
Keyboard-modified desktop clicks are left to Windows.

>>>>> lang=he
### פתיחה בשולחן העבודה הנוכחי

כאשר האפשרות **נסה להשאיר חלונות שנפתחו בשולחן העבודה הזה (ניסיוני)** מופעלת,
מפעילים מוצמדים ולחיצות כפולות רגילות על סמלי שולחן העבודה פועלים לפי הסדר הבא:

- שימוש חוזר בחלון מתאים שכבר זמין בשולחן העבודה הנוכחי. חלונות המוצגים
  ב**כל שולחנות העבודה** נחשבים זמינים: מפעילים אותם בלי להזיז אותם
  ובלי ליצור מופע נוסף.
- אם אין חלון מקומי מתאים, נפתח כאן חלון דפדפן חדש או חלון תיקיית Explorer,
  וחלונות בשולחנות עבודה אחרים נשארים כפי שהיו. התאמת תיקייה נעשית לפי נתיב
  התיקייה בפועל, לא רק לפי `explorer.exe`.
- Notepad++ משתמש ב-`-multiInst -nosession`: מופע נפרד בלי שחזור ההפעלה הקודמת.
- יישומים אחרים שומרים על התנהגות העברת החלונות הקיימת.

קובצי ההפעלה הנתמכים של דפדפנים הם Chrome/Chromium, Edge, Yandex Browser, Brave,
Vivaldi, Opera, Firefox, Waterfox ו-LibreWolf. ארגומנטים של הקיצור, תיקיית העבודה
ודגל המנהל של הקיצור נשמרים.

זה אינו מיירט קישורים או מסמכים שנפתחים מיישומים אחרים ואינו משנה שיוכי קבצים או
כתובות. הפעלה מאזור ההתרעות שומרת על התנהגותה הקיימת. לחיצות על שולחן העבודה
יחד עם מקש במקלדת נשארות ל-Windows.

>>>>> lang=ru
### Открытие на текущем рабочем столе

Когда включено **Пробовать оставлять открываемые окна на этом столе (экспериментально)**,
закреплённые запускатели и двойные щелчки по значкам рабочего стола без модификаторов
идут в таком порядке:

- Использовать подходящее окно, уже доступное на текущем рабочем столе. Окна,
  показанные на **всех рабочих столах**, считаются доступными: их активируют, не
  перенося и не создавая второй экземпляр.
- Если подходящего локального окна нет, открыть здесь новое окно браузера или окно
  папки Проводника, не трогая окна на других рабочих столах. Папки сопоставляются по
  настоящему пути, а не просто по `explorer.exe`.
- Notepad++ запускается с `-multiInst -nosession`: отдельный экземпляр без
  восстановления прежнего сеанса.
- Остальные приложения сохраняют прежнее поведение с переносом окна.

Поддерживаются браузеры Chrome/Chromium, Edge, Яндекс Браузер, Brave, Vivaldi, Opera,
Firefox, Waterfox и LibreWolf. Аргументы ярлыка, рабочий каталог и флаг запуска от
администратора сохраняются.

Это не перехватывает ссылки и документы, открываемые из других приложений, и не
меняет сопоставления файлов и адресов. Запуск из области уведомлений ведёт себя как
прежде. Щелчки по рабочему столу с клавишами-модификаторами остаются за Windows.

