>>>>> lang=en
## 3.0.0 (2026-11-30)

The first public release of 3.0, after 2.5.0. The major number is for the Jewish calendar, which has grown from a month of days into a calendar of its own, built into the clock and drawn in a new look, Modern Glass. The two alphas below (builds of the repository, never published) describe every part in detail; this entry says what 3.0.0 is as a whole.

### What is new since 2.5.0

- The Jewish calendar: a click on the Hebrew date of the clock opens a calendar of its own at once. It shows a month of days (by civil months or by Hebrew ones) and, for the chosen day, its festivals and fasts, the weekly portion and the haftarah, the times of the day (zmanim) at the chosen place, the Omer, Hanukkah, Daf Yomi, the Hallel, the changes between the summer and the winter prayers, the new and full moon and the eclipses, and 365 yahrzeits of 13 categories. Everything is computed by the program itself, with no outside libraries; each feature has a block of its own in [clock-calendar.md](clock-calendar.md).
- Modern Glass, the only family of themes now, light and dark: matte glass with the desktop blurred behind the panels and the windows, 22 accents (a copper, a gold and three silvers among them), a slider for the transparency of the glass of the panels (85 percent by default), a thin outline round the text of the panel, a new Start mark. The default accent is rose.
- The clock: three time zones, each with a name of its own; the Hebrew date with the weekday, the candle of a yahrzeit, the count of the Omer and the candles of Hanukkah; running lights round the Hebrew date under the pointer; on a vertical panel each zone in a frame of its own.
- The calendar and the clock speak the language of the program: 47 languages, the calendar's labels in all of them.
- A website, https://torah-sight.github.io/UltraWinBar/, in English, Hebrew and Russian, with pictures of the program, and an automation mode (`--automation NAME`) that a script can drive to take them.
- The documents in English, Hebrew and Russian, the repository at `torah-sight/UltraWinBar` (the old address redirects; the check for updates and the installer use the new one).

### Notes

- The installer and the portable build need the Microsoft .NET Desktop Runtime, as before: the installer fetches it when it is missing, the portable build asks on the first launch.
- An accent already chosen is kept; a new installation starts in rose, with the glass of the panels 85 percent transparent.

>>>>> lang=he
## 3.0.0 (2026-11-30)

הגרסה הציבורית הראשונה של 3.0, אחרי 2.5.0. המספר הראשי מוקדש ללוח היהודי, שצמח מחודש של ימים ללוח בפני עצמו, המובנה בשעון ומצויר במראה חדש, Modern Glass. שתי האלפות שלהלן (גרסאות של המאגר שלא פורסמו מעולם) מתארות כל חלק בפירוט; רשומה זו אומרת מהי 3.0.0 בשלמותה.

### מה חדש מאז 2.5.0

- הלוח היהודי: לחיצה על התאריך העברי בשעון פותחת מיד לוח משלו. הוא מציג חודש של ימים (לפי חודשים אזרחיים או עבריים) ולכל יום נבחר: חגיו וצומותיו, פרשת השבוע וההפטרה, זמני היום (זמנים) במקום שנבחר, העומר, חנוכה, דף יומי, ההלל, המעברים בין תפילות הקיץ והחורף, המולד ומילוי הלבנה והליקויים, ו-365 יארצייטים ב-13 קטגוריות. הכול מחושב בתוכנה עצמה, בלי ספריות חיצוניות; לכל יכולת יש בלוק משלה ב-[clock-calendar.he.md](clock-calendar.he.md).
- Modern Glass, משפחת ערכות הנושא היחידה כעת, בהירה וכהה: זכוכית מט עם שולחן העבודה מטושטש מאחורי השורות והחלונות, 22 הדגשות (ביניהן נחושת, זהב ושלושה כספים), מחוון לשקיפות הזכוכית של השורות (85 אחוז כברירת מחדל), מתאר דק סביב הטקסט בשורה, סימן התחלה חדש. ברירת המחדל להדגשה היא rose.
- השעון: שלושה אזורי זמן, לכל אחד שם משלו; התאריך העברי עם היום בשבוע, נר יארצייט, ספירת העומר ונרות חנוכה; אורות רצים סביב התאריך העברי כשהמצביע עליו; בשורה אנכית כל אזור במסגרת משלו.
- הלוח והשעון מדברים בשפת התוכנה: 47 שפות, ותוויות הלוח בכולן.
- אתר, https://torah-sight.github.io/UltraWinBar/, באנגלית, בעברית וברוסית, עם תמונות של התוכנה, ומצב אוטומציה (`--automation NAME`) שסקריפט יכול להפעיל כדי לצלם אותן.
- המסמכים באנגלית, בעברית וברוסית, והמאגר ב-`torah-sight/UltraWinBar` (הכתובת הישנה מפנה; בדיקת העדכונים והמתקין משתמשים בחדשה).

### הערות

- המתקין והגרסה הניידת דורשים את Microsoft .NET Desktop Runtime, כמו קודם: המתקין מוריד אותו כשהוא חסר, והגרסה הניידת שואלת בהפעלה הראשונה.
- הדגשה שכבר נבחרה נשמרת; התקנה חדשה מתחילה ב-rose, עם זכוכית השורות שקופה ב-85 אחוז.

>>>>> lang=ru
## 3.0.0 (2026-11-30)

Первый публичный выпуск 3.0, после 2.5.0. Старший номер отдан еврейскому календарю, который вырос из месяца дней в самостоятельный календарь, встроенный в часы и нарисованный в новом оформлении Modern Glass. Две альфы ниже (сборки репозитория, которые никогда не публиковались) описывают каждую часть подробно; эта запись говорит, что такое 3.0.0 в целом.

### Что нового с 2.5.0

- Еврейский календарь: щелчок по еврейской дате в часах сразу открывает свой календарь. Он показывает месяц дней (по гражданским или по еврейским месяцам) и для выбранного дня праздники и посты, недельную главу и гафтару, времена суток (зманим) в выбранном месте, Омер, Хануку, Даф Йоми, Халель, переходы между летними и зимними молитвами, новолуние и полнолуние и затмения, а также 365 йорцайтов в 13 категориях. Всё считает сама программа, без внешних библиотек; у каждой возможности есть свой блок в [clock-calendar.ru.md](clock-calendar.ru.md).
- Modern Glass, теперь единственное семейство тем, светлое и тёмное: матовое стекло с размытым рабочим столом за панелями и окнами, 22 акцента (среди них медь, золото и три серебристых), бегунок прозрачности стекла панелей (по умолчанию 85 процентов), тонкий контур вокруг текста панели, новый знак «Пуск». Акцент по умолчанию - rose.
- Часы: три часовых пояса, у каждого своё название; еврейская дата с днём недели, свеча йорцайта, счёт Омера и свечи Хануки; бегущие огни вокруг еврейской даты под указателем; на вертикальной панели каждый пояс в своей рамке.
- Календарь и часы говорят на языке программы: 47 языков, подписи календаря - на всех.
- Сайт https://torah-sight.github.io/UltraWinBar/ на английском, иврите и русском с картинками программы и режим автоматизации (`--automation NAME`), которым скрипт управляет, чтобы их снимать.
- Документы на английском, иврите и русском, репозиторий `torah-sight/UltraWinBar` (старый адрес перенаправляет; проверка обновлений и установщик используют новый).

### Заметки

- Установщику и переносной сборке, как и раньше, нужна Microsoft .NET Desktop Runtime: установщик скачивает её, если её нет, переносная сборка спрашивает при первом запуске.
- Уже выбранный акцент сохраняется; новая установка начинается с rose и со стеклом панелей, прозрачным на 85 процентов.

