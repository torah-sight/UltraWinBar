>>>>> lang=en
### Changed

- The repository is now `torah-sight/UltraWinBar` (the old address redirects): the check for updates, the installer, the link in the settings and the README name the new one.
- The default accent of Modern Glass is rose (it was cyan): a new installation, and a settings file with an unknown accent, start in it; an accent already chosen is kept.
- A theme change puts the new theme together off to the side (its file and the brushes it derives, the accent's layers and the panel's fills, as one layer) and merges it in one step, the previous one going after it, instead of removing the old theme, leaving the base alone for a moment and putting about seventy keys into the application's resources one by one: the windows no longer show the plain system look for an instant while the theme changes, and they are walked twice instead of six times. The base is read once; the Properties window restyles in the same turn. The log tells how long each step took, and a busy UI thread is named when it is free again.
- The documents are written in English, Hebrew and Russian with polydoc, from units under `root-docs/`; the Jewish calendar's features are described in blocks of their own, so each can be translated and kept up to date alone (see `STRUCTURE.md`).

>>>>> lang=he
### שונה

- המאגר הוא כעת `torah-sight/UltraWinBar` (הכתובת הישנה מפנה): בדיקת העדכונים, המתקין, הקישור בהגדרות וה-README מציינים את החדשה.
- ברירת המחדל להדגשה של Modern Glass היא rose (הייתה cyan): התקנה חדשה וקובץ הגדרות עם הדגשה לא ידועה מתחילים בה; הדגשה שכבר נבחרה נשמרת.
- החלפת ערכה מרכיבה את הערכה החדשה בצד (הקובץ שלה והמברשות שהיא גוזרת, שכבות ההדגשה ומילויי שורת המשימות, כשכבה אחת) וממזגת אותה בצעד אחד, כשהקודמת יוצאת אחריה, במקום להסיר את הערכה הישנה, להשאיר לרגע את הבסיס לבדו ולהכניס כשבעים מפתחות למשאבי היישום אחד אחד: החלונות כבר אינם מציגים לרגע את המראה הפשוט של המערכת בזמן החלפת הערכה, והם נסרקים פעמיים במקום שש. הבסיס נקרא פעם אחת; חלון המאפיינים מעדכן את הסגנונות שלו באותו תור. היומן מספר כמה זמן ארך כל צעד, וחוט ממשק עמוס נקרא בשמו כשהוא מתפנה.
- המסמכים כתובים באנגלית, בעברית וברוסית עם polydoc, מיחידות תחת `root-docs/`; יכולות הלוח היהודי מתוארות בבלוקים משלהן, כך שאפשר לתרגם כל אחד ולעדכן אותו בנפרד (ראו `STRUCTURE.he.md`).

>>>>> lang=ru
### Изменено

- Репозиторий теперь `torah-sight/UltraWinBar` (старый адрес перенаправляет): проверка обновлений, установщик, ссылка в настройках и README называют новый.
- Акцент Modern Glass по умолчанию теперь rose (был cyan): с него начинают новая установка и файл настроек с неизвестным акцентом; уже выбранный акцент сохраняется.
- Смена темы собирает новую тему в стороне (её файл и выводимые ею кисти, слои акцента и фоны панели, одним слоем) и подключает её одним шагом, а прежняя уходит после неё, вместо того чтобы снимать старую тему, на миг оставлять одну базу и класть около семидесяти ключей в ресурсы приложения по одному: окна больше не показывают на мгновение простой вид системы, пока меняется тема, а обходятся дважды, а не шесть раз. База читается один раз; окно «Свойства» перечитывает свои стили в тот же ход. Журнал сообщает, сколько длился каждый шаг, а занятый поток интерфейса называется по имени, когда освобождается.
- Документы написаны на английском, иврите и русском с помощью polydoc из юнитов в `root-docs/`; возможности еврейского календаря описаны отдельными блоками, так что каждый можно переводить и поддерживать отдельно (см. `STRUCTURE.ru.md`).

