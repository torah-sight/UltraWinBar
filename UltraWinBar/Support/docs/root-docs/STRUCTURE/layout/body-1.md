>>>>> lang=en
## Directories

- The repository root holds Git configuration, the license, README, version configuration, the shared build props, and the `UltraWinBar` project directory.
- `Shell` contains the application entry point, taskbar window, and dialogs.
- `UI` groups controls and converters by feature.
- `Core` groups settings, desktop integration, input, appearance, and panel logic.
- `Assets/Languages` uses seven numbered groups of at most seven translations. The group number is a source-tree partition, not a locale setting.
- `Assets/Themes` groups the built-in themes (Modern Glass Light and Modern Glass); `Assets/Resources` groups images, calendar data, and compiled effects.
- `Support` contains developer scripts, release packaging, tests, and docs.
- `Support/vendor/ManagedShell` is the vendored ManagedShell source (upstream commit `b4521b2`, release 0.0.358) built as project references; its `README.md` lists every local fix. Vendored code keeps the upstream layout and is exempt from the seven-entry and 1000-line limits so it stays diffable against upstream.

>>>>> lang=he
## תיקיות

- שורש המאגר מחזיק את הגדרות Git, הרישיון, README, הגדרות הגרסה, ה-props המשותפים של הבנייה ותיקיית הפרויקט `UltraWinBar`.
- `Shell` מכילה את נקודת הכניסה של היישום, את חלון שורת המשימות ואת הדיאלוגים.
- `UI` מקבצת בקרות וממירים לפי יכולת.
- `Core` מקבצת הגדרות, שילוב עם שולחן העבודה, קלט, מראה והיגיון של שורות המשימות.
- `Assets/Languages` משתמשת בשבע קבוצות ממוספרות של עד שבעה תרגומים. מספר הקבוצה הוא חלוקה של עץ המקורות, לא הגדרת שפה.
- `Assets/Themes` מקבצת את ערכות הנושא המובנות (Modern Glass Light ו-Modern Glass); `Assets/Resources` מקבצת תמונות, נתוני לוח ואפקטים מהודרים.
- `Support` מכילה סקריפטים למפתחים, אריזת גרסאות, בדיקות ומסמכים.
- `Support/vendor/ManagedShell` הוא מקור ManagedShell המשולב (קומיט upstream ‏`b4521b2`, גרסה 0.0.358) הנבנה כהפניות פרויקט; ה-`README.md` שלו מונה כל תיקון מקומי. קוד משולב שומר על מבנה ה-upstream ופטור ממגבלת שבעת הפריטים ו-1000 השורות כדי שיישאר ניתן להשוואה מול ה-upstream.

>>>>> lang=ru
## Каталоги

- Корень репозитория содержит настройки Git, лицензию, README, настройки версии, общие build props и каталог проекта `UltraWinBar`.
- `Shell` содержит точку входа приложения, окно панели задач и диалоги.
- `UI` группирует элементы управления и конвертеры по возможностям.
- `Core` группирует настройки, интеграцию с рабочим столом, ввод, оформление и логику панелей.
- `Assets/Languages` использует семь пронумерованных групп не более чем по семь переводов. Номер группы - разбиение дерева исходников, а не настройка языка.
- `Assets/Themes` группирует встроенные темы (Modern Glass Light и Modern Glass); `Assets/Resources` - изображения, данные календаря и скомпилированные эффекты.
- `Support` содержит скрипты разработчика, упаковку релизов, тесты и документы.
- `Support/vendor/ManagedShell` - вендорный исходник ManagedShell (upstream-коммит `b4521b2`, релиз 0.0.358), собираемый как ссылки на проекты; его `README.md` перечисляет каждую локальную правку. Вендорный код хранит раскладку upstream и освобождён от предела в семь записей и 1000 строк, чтобы его можно было сравнивать с upstream.

