>>>>> lang=en
## 3.0.0-alpha-2 (2026-11-30)

The second alpha of 3.0: the glass of the panels can be thinned with a slider, the Start button and the accents are finer, the program has a website with pictures of itself and a mode that a script can drive, and the repository has a new home.

### Added

- A slider in the settings, "Taskbar glass transparency", under the choice of the theme and the accent (0 to 90 percent, 85 by default): it sets how much of the blurred desktop shows through the glass of the panels; the windows keep their own fill. It is for Modern Glass on Windows 10 or later and waits for the "blur behind" tick.
- Twenty-two accents instead of six: sky, blue, indigo, purple, pink, red, orange, yellow, lime, green and teal join the Tailwind colors, in the order of the spectrum, then a copper, a gold and three silvers of different brightness (dark silver, silver, bright silver); each is named in all 47 languages. The surfaces under a silver are tinted with a darker step of it so that the text stays readable, and on the light variant a silver takes a deeper step that keeps the order of brightness.
- The website of the program, https://torah-sight.github.io/UltraWinBar/, in English, Hebrew and Russian, with pictures of the program by section (a viewer; the pictures follow the language of the page and a theme of their own).
- An automation mode (`--automation NAME`): a copy of the program with its own data that a script drives through a named pipe on a desktop of its own and takes pictures of its windows; the scripts that make the pictures of the website are in `Support/screenshots` (see `STRUCTURE.md`).

### Changed

- The Start button is a mark of four rounded panes of the accent, smaller, with room around it; the frames of the clock's zones are a thin half-transparent line with a soft glow.
- The text on the panel (the task labels and the clock) has a thin sharp outline opposite to its color all around the letters (dark around the light text of Modern Glass, light around the dark text of Modern Glass Light), so that it does not dissolve into the glass over a desktop of its own color; it is drawn under the text, with no blur and no bitmap effect.
- The list of the accents shows a swatch of each color before its name; the glass of the panels is 85 percent transparent by default.
- The clock is in the language of the program: the names of the time zones and the word "Day" (Russian, Hebrew).
- The default accent of Modern Glass is rose (it was cyan): a new installation, and a settings file with an unknown accent, start in it; an accent already chosen is kept.
- The repository is now `torah-sight/UltraWinBar` (the old address redirects): the check for updates, the installer, the link in the settings and the README name the new one.
- The documents are written in English, Hebrew and Russian with polydoc, from units under `root-docs/`; the Jewish calendar's features are described in blocks of their own, so each can be translated and kept up to date alone (see `STRUCTURE.md`).

### Fixed

- A click on a control of an unlocked panel (the date of the clock, which opens the calendar, a button) no longer starts a drag of the panel, and no drag outlives its press: soon after the start the handler of a press could run after the button was let go, and the hook it put in never saw the release, so the pointer, with the resize arrows, dragged the panel until the next click. A drag of the panel, of its clock or tray, or of a toolbar button now exists only while the primary button is held (looked at when it would start, after the hook is in and at every move), and the strip that resizes the panel is measured on the rectangle of the window, not on its Left and Top.
- The running lights round the Hebrew date start at once when the pointer comes to it: their timer was of the lowest priority and waited behind the input and the queue of the start, and the calendar made ahead (steps of 100 to 600 ms of the UI thread) froze them. The timer is now of render priority, the calendar waits until the pointer leaves the date, and a step of the lights that comes late is said in the log.
- The clock of a vertical panel no longer leaves an empty strip of glass under the date: it had a bottom margin of 22.5 pixels of its own, and now the frames' own margin is all there is.

>>>>> lang=he
## 3.0.0-alpha-2 (2026-11-30)

האלפא השנייה של 3.0: אפשר לדלל את זכוכית שורות המשימות במחוון, כפתור התחלה וההדגשות עדינים יותר, לתוכנה יש אתר עם תמונות שלה ומצב שסקריפט יכול להפעיל, ולמאגר יש בית חדש.

### נוסף

- מחוון בהגדרות, "שקיפות הזכוכית של שורת המשימות", מתחת לבחירת הערכה וההדגשה (מ-0 עד 90 אחוז, ברירת מחדל 85): הוא קובע כמה מהשולחן המטושטש נראה דרך הזכוכית של השורות; החלונות שומרים על המילוי שלהם. הוא מיועד ל-Modern Glass ב-Windows 10 ואילך וממתין לסימון "טשטוש מאחור".
- עשרים ושתיים הדגשות במקום שש: sky, blue, indigo, purple, pink, red, orange, yellow, lime, green ו-teal מצטרפים לצבעי Tailwind, לפי סדר הספקטרום, ואחריהם נחושת, זהב ושלושה כספים בבהירות שונות (כסף כהה, כסף, כסף בהיר); כל אחד נקרא בשמו בכל 47 השפות. המשטחים מתחת לכסף מגוונים בשלב כהה יותר שלו כדי שהטקסט יישאר קריא, ובגוון הבהיר כסף לוקח שלב עמוק יותר ששומר על סדר הבהירות.
- אתר התוכנה, https://torah-sight.github.io/UltraWinBar/, באנגלית, בעברית וברוסית, עם תמונות של התוכנה לפי חלקים (מציג תמונות; התמונות הולכות אחרי שפת הדף ובערכת נושא משלהן).
- מצב אוטומציה (`--automation NAME`): עותק של התוכנה עם נתונים משלו שסקריפט מפעיל דרך צינור בעל שם על שולחן עבודה משלו ומצלם את חלוניו; הסקריפטים שיוצרים את תמונות האתר נמצאים ב-`Support/screenshots` (ראו `STRUCTURE.he.md`).

### שונה

- כפתור התחלה הוא סימן של ארבע לוחות מעוגלים בצבע ההדגשה, קטן יותר, עם מרווח סביבו; מסגרות אזורי הזמן בשעון הן קו דק שקוף למחצה עם זוהר רך.
- לטקסט השורה (תוויות המשימות והשעון) יש מתאר דק וחד בצבע ההפוך לצבעו סביב האותיות (כהה סביב הטקסט הבהיר של Modern Glass, בהיר סביב הטקסט הכהה של Modern Glass Light), כדי שלא יימוס בזכוכית מעל שולחן עבודה בצבעו; הוא מצויר מתחת לטקסט, בלי טשטוש ובלי אפקט מפת סיביות.
- רשימת ההדגשות מציגה דוגמית צבע לפני כל שם; זכוכית שורות המשימות שקופה ב-85 אחוז כברירת מחדל.
- השעון בשפת התוכנה: שמות אזורי הזמן והמילה "יום" (ברוסית, בעברית).
- ברירת המחדל להדגשה של Modern Glass היא rose (הייתה cyan): התקנה חדשה וקובץ הגדרות עם הדגשה לא ידועה מתחילים בה; הדגשה שכבר נבחרה נשמרת.
- המאגר הוא כעת `torah-sight/UltraWinBar` (הכתובת הישנה מפנה): בדיקת העדכונים, המתקין, הקישור בהגדרות וה-README מציינים את החדשה.
- המסמכים כתובים באנגלית, בעברית וברוסית עם polydoc, מיחידות תחת `root-docs/`; יכולות הלוח היהודי מתוארות בבלוקים משלהן, כך שאפשר לתרגם כל אחד ולעדכן אותו בנפרד (ראו `STRUCTURE.he.md`).

### תוקן

- לחיצה על רכיב בשורת משימות לא נעולה (תאריך השעון, שפותח את לוח השנה, כפתור) כבר אינה מתחילה גרירה של השורה, ושום גרירה אינה שורדת את הלחיצה שלה: זמן קצר אחרי ההפעלה המטפל בלחיצה יכול היה לרוץ אחרי שהכפתור שוחרר, והוו שהתקין לא ראה את השחרור, ולכן המצביע, עם חיצי שינוי הגודל, גרר את השורה עד הלחיצה הבאה. גרירה של השורה, של השעון או אזור ההודעות שלה או של כפתור סרגל כלים קיימת כעת רק כל עוד הכפתור הראשי לחוץ (נבדק כשהיא עומדת להתחיל, אחרי שהוו במקום ובכל תזוזה), והרצועה שמשנה את גודל השורה נמדדת על מלבן החלון, לא על ה-Left וה-Top שלו.
- האורות הרצים סביב התאריך העברי מתחילים מיד כשהמצביע מגיע אליו: הטיימר שלהם היה בעדיפות הנמוכה ביותר והמתין מאחורי הקלט ותור ההפעלה, והלוח שנוצר מראש (שלבים של 100 עד 600 מילישניות של תהליכון הממשק) הקפיא אותם. הטיימר הוא כעת בעדיפות ציור, הלוח ממתין עד שהמצביע עוזב את התאריך, וצעד של האורות שמגיע באיחור נרשם ביומן.
- השעון בשורה אנכית כבר אינו משאיר פס ריק של זכוכית מתחת לתאריך: היה לו שוליים תחתונים משלו של 22.5 פיקסלים, וכעת נשארים רק השוליים של המסגרות.

>>>>> lang=ru
## 3.0.0-alpha-2 (2026-11-30)

Вторая альфа 3.0: стекло панелей можно сделать прозрачнее бегунком, кнопка «Пуск» и акценты стали тоньше, у программы есть сайт с её картинками и режим, которым управляет скрипт, а у репозитория новый дом.

### Добавлено

- Бегунок в настройках «Прозрачность стекла панелей» под выбором темы и акцента (от 0 до 90 процентов, по умолчанию 85): задаёт, сколько размытого рабочего стола видно сквозь стекло панелей; у окон свой фон. Он для Modern Glass в Windows 10 и новее и ждёт галочку «размытие за».
- Двадцать два акцента вместо шести: к цветам Tailwind в порядке спектра добавились sky, blue, indigo, purple, pink, red, orange, yellow, lime, green и teal, а затем медь, золото и три серебристых разной яркости (тёмное серебро, серебро, светлое серебро); у каждого есть название на всех 47 языках. Поверхности под серебристым оттенены его более тёмной ступенью, чтобы текст оставался читаемым, а в светлом варианте серебристый берёт более глубокую ступень, сохраняющую порядок яркости.
- Сайт программы, https://torah-sight.github.io/UltraWinBar/, на английском, иврите и русском, с картинками программы по разделам (просмотрщик; картинки следуют языку страницы и своей теме).
- Режим автоматизации (`--automation NAME`): копия программы со своими данными, которой скрипт управляет через именованный канал на отдельном рабочем столе и снимает её окна; скрипты, делающие картинки сайта, лежат в `Support/screenshots` (см. `STRUCTURE.ru.md`).

### Изменено

- Кнопка «Пуск» - знак из четырёх скруглённых панелей цвета акцента, меньше и с отступами вокруг; рамки часовых поясов в часах - тонкая полупрозрачная линия с мягким свечением.
- У текста на панели (подписи задач и часы) есть тонкий резкий контур противоположного цвета вокруг букв (тёмный вокруг светлого текста Modern Glass, светлый вокруг тёмного текста Modern Glass Light), чтобы он не растворялся в стекле над рабочим столом своего цвета; он нарисован под текстом, без размытия и без растрового эффекта.
- Список акцентов показывает образец цвета перед каждым названием; стекло панелей по умолчанию прозрачно на 85 процентов.
- Часы на языке программы: названия часовых поясов и слово «День» (русский, иврит).
- Акцент Modern Glass по умолчанию теперь rose (был cyan): с него начинают новая установка и файл настроек с неизвестным акцентом; уже выбранный акцент сохраняется.
- Репозиторий теперь `torah-sight/UltraWinBar` (старый адрес перенаправляет): проверка обновлений, установщик, ссылка в настройках и README называют новый.
- Документы написаны на английском, иврите и русском с помощью polydoc из юнитов в `root-docs/`; возможности еврейского календаря описаны отдельными блоками, так что каждый можно переводить и поддерживать отдельно (см. `STRUCTURE.ru.md`).

### Исправлено

- Щелчок по элементу разблокированной панели (дата часов, которая открывает календарь, кнопка) больше не начинает перетаскивание панели, и ни одно перетаскивание не переживает своё нажатие: вскоре после запуска обработчик нажатия мог выполниться уже после отпускания кнопки, а поставленный им перехватчик не видел отпускания, поэтому указатель со стрелками изменения размера тащил панель до следующего щелчка. Перетаскивание панели, её часов или трея и кнопки панели инструментов теперь существует, только пока нажата основная кнопка (это проверяется при начале, после установки перехватчика и при каждом движении), а полоса, которой меняют размер панели, измеряется по прямоугольнику окна, а не по его Left и Top.
- Бегущие огни вокруг еврейской даты начинаются сразу, как указатель приходит на неё: их таймер был самого низкого приоритета и ждал за вводом и очередью старта, а календарь, готовящийся заранее (шаги по 100–600 мс потока интерфейса), замораживал их. Теперь таймер приоритета отрисовки, календарь ждёт, пока указатель уйдёт с даты, а шаг огней, пришедший с опозданием, записывается в журнал.
- У часов вертикальной панели больше нет пустой полосы стекла под датой: у них был свой нижний отступ в 22,5 пикселя, теперь остаётся только отступ самих рамок.

