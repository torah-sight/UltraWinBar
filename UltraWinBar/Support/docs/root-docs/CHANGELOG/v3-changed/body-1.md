>>>>> lang=en
### Changed

- The repository is now `torah-sight/UltraWinBar` (the old address redirects): the check for updates, the installer, the link in the settings and the README name the new one.
- A theme change merges the brushes it derives (the accent's layers, the panel's fills) as one dictionary instead of putting about seventy keys into the application's resources one by one, each of which made every window refresh its references; the log tells how long each step took, and a busy UI thread is named when it is free again.
- The documents are written in English, Hebrew and Russian with polydoc, from units under `root-docs/`; the Jewish calendar's features are described in blocks of their own, so each can be translated and kept up to date alone (see `STRUCTURE.md`).

>>>>> lang=he
### שונה

- המאגר הוא כעת `torah-sight/UltraWinBar` (הכתובת הישנה מפנה): בדיקת העדכונים, המתקין, הקישור בהגדרות וה-README מציינים את החדשה.
- החלפת ערכה ממזגת את המברשות שהיא גוזרת (שכבות ההדגשה, מילויי שורת המשימות) כמילון אחד, במקום להכניס כשבעים מפתחות למשאבי היישום אחד אחד, שכל אחד מהם גרם לכל חלון לרענן את ההפניות שלו; היומן מספר כמה זמן ארך כל צעד, וחוט ממשק עמוס נקרא בשמו כשהוא מתפנה.
- המסמכים כתובים באנגלית, בעברית וברוסית עם polydoc, מיחידות תחת `root-docs/`; יכולות הלוח היהודי מתוארות בבלוקים משלהן, כך שאפשר לתרגם כל אחד ולעדכן אותו בנפרד (ראו `STRUCTURE.he.md`).

>>>>> lang=ru
### Изменено

- Репозиторий теперь `torah-sight/UltraWinBar` (старый адрес перенаправляет): проверка обновлений, установщик, ссылка в настройках и README называют новый.
- Смена темы подключает выводимые ею кисти (слои акцента, фоны панели) одним словарём вместо того, чтобы класть около семидесяти ключей в ресурсы приложения по одному, из-за чего каждое окно обновляло свои ссылки; журнал сообщает, сколько длился каждый шаг, а занятый поток интерфейса называется по имени, когда освобождается.
- Документы написаны на английском, иврите и русском с помощью polydoc из юнитов в `root-docs/`; возможности еврейского календаря описаны отдельными блоками, так что каждый можно переводить и поддерживать отдельно (см. `STRUCTURE.ru.md`).

