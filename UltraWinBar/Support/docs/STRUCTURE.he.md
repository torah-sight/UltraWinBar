# מבנה המאגר

**שפות:** [English](STRUCTURE.md) · **עברית** · [Русский](STRUCTURE.ru.md)

קוד המקור מחזיק לכל היותר שבעה פריטים בכל תיקייה ולכל היותר 1000 שורות פיזיות בכל קובץ מקור. מטא-נתוני Git, תיקיות בנייה שנוצרו, המסמכים ומקורותיהם (`root-docs`) ותמונות האתר (`*.webp`) אינם נכללים במגבלה זו. [חזרה אל README](../../../README.he.md).

## תיקיות

- שורש המאגר מחזיק את הגדרות Git, הרישיון, README, הגדרות הגרסה, ה-props המשותפים של הבנייה ותיקיית הפרויקט `UltraWinBar`.
- `Shell` מכילה את נקודת הכניסה של היישום, את חלון שורת המשימות ואת הדיאלוגים.
- `UI` מקבצת בקרות וממירים לפי יכולת.
- `Core` מקבצת הגדרות, שילוב עם שולחן העבודה, קלט, מראה והיגיון של שורות המשימות.
- `Assets/Languages` משתמשת בשבע קבוצות ממוספרות של עד שבעה תרגומים. מספר הקבוצה הוא חלוקה של עץ המקורות, לא הגדרת שפה.
- `Assets/Themes` מקבצת את ערכות הנושא המובנות (Modern Glass Light ו-Modern Glass); `Assets/Resources` מקבצת תמונות, נתוני לוח ואפקטים מהודרים.
- `Support` מכילה סקריפטים למפתחים, אריזת גרסאות, בדיקות ומסמכים.
- `Shell/Automation` הוא מצב האוטומציה (`UltraWinBar.exe --automation NAME`): עותק של התוכנה שסקריפט מפעיל על שולחן עבודה משלו, דרך צינור הפתוח למשתמש הנוכחי בלבד. הוא שומר הגדרות ויומנים בתיקייה ש-`ULTRAWINBAR_DATA_DIR` מציינת, יש לו mutex משלו, הוא אינו כותב את אזור העבודה של ההפעלה, מסרב להתחיל על שולחן העבודה שהמשתמש עובד עליו, ומצייר בעצמו תמונות של החלונות שלו.
- `Support/screenshots` מחזיקה את הסקריפטים שמכינים בעזרת המצב הזה את תמונות האתר: `make_site_shots.py` מצלם כל שפה בשתי ערכות הצבעים של התוכנה, מניח את התמונות על אורות ניאון ומעתיק אותן אל `site/src/content/shots`. נדרשים Python ו-Pillow.
- `site` הוא אתר האינטרנט של התוכנה (React, TypeScript, Tailwind, Rsbuild) באנגלית, בעברית וברוסית, המפורסם ב-GitHub Pages בכתובת https://torah-sight.github.io/UltraWinBar/. יש לו `package.json` משלו, בודקי קוד (oxlint, carburetor-lint, tsgo), בדיקות ותהליך (`.github/workflows/site.yml`); מגבלות שבעת הפריטים ו-1000 השורות חלות גם על הקוד שלו, ו-`package-lock.json` אינו נכלל במגבלת השורות.
- `Support/vendor/ManagedShell` הוא מקור ManagedShell המשולב (קומיט upstream ‏`b4521b2`, גרסה 0.0.358) הנבנה כהפניות פרויקט; ה-`README.md` שלו מונה כל תיקון מקומי. קוד משולב שומר על מבנה ה-upstream ופטור ממגבלת שבעת הפריטים ו-1000 השורות כדי שיישאר ניתן להשוואה מול ה-upstream.

## קריאות חוזרות מקוריות ומשימות

- `Core/Infrastructure/Native` מחזיקה את הדרכים היחידות לגעת בקריאות חוזרות מקוריות: `WinEventHook` (ווי WinEvent מושרשים ובטוחים לחריגות), `CallbackGuard` ו-`ShellComProxy` (אובייקטי COM המאוחסנים ב-Explorer, הנוצרים מחדש אחרי הפעלה מחדש של Explorer).
- `Core/Panels/Tasks` מחזיקה עזרי סדר, הצבה והפרש של משימות, וכן את `TaskModel`: פונקציה טהורה ללא WPF שמחשבת את רשימת המשימות המסודרת של כל שורת משימות רשומה (וגם גיזום TaskOrder/TaskbarAssignments והתאמת הצמדות) מתצלום אחד במעבר אחד, ואת `TaskModelHost`, המתאם שכל לוח `TaskList` נרשם אצלו בטעינה ומבטל רישום בפריקה (בחולשה, כך שביטול רישום שהוחמץ עדיין מאפשר לאסוף שורת משימות סגורה); הוא מריץ מעבר `TaskModel.Compute` אחד בכל תקתוק של ה-dispatcher לכל שורה חיה - כולל כמה שורות החולקות קצה במצב כמה מסכים, משורשרות לפי סדר הרישום - ומחיל את כתיבות ההגדרות שהתקבלו פעם אחת, מחוץ לעדכון התצוגה של כל שורה.
- `Core/Panels/Tasks/DesktopTaskLists.cs` הוא מטמון המטען לכל שולחן עבודה וירטואלי שמאחורי המעברים המיידיים בין שולחנות עבודה: כל שולחן עבודה מחזיק מטען חי משלו (`ItemsControl` של `TaskList`, הנוצר לפי דרישה על ידי `UI/Tasks/List/TaskList.Desktops.cs`), ולכן מעבר בין שולחנות עבודה רק מחליף נראות במקום לרוקן ולמלא רשימה משותפת אחת.

## בדיקות ובנייה

הבדיקות ב-`Support/tests/DesktopRules` מחולקות לסוויטות `Features` (סדר משימות, הצמדות והצבות תחת `Features/Tasks`; `TaskModel` תחת `Features/TaskModel`), `Platform`, `Native` ו-`Logging`; `Program.cs` רק מסדר אותן ומריץ את Settings על קובץ זמני (`ULTRAWINBAR_SETTINGS_PATH`), כך שהרצת בדיקות לעולם אינה נוגעת בהגדרות המשתמש. תוכנית הבדיקות בודקת את מגבלות המבנה של הקוד וטוענת את המשאבים המקובצים.

פלטי הבנייה נמצאים תחת `Support/BuildTools/artifacts`; פלטי הבדיקות משתמשים בתיקיות `bin` ו-`obj` משלהם שאינן במעקב. גרסאות חבילות NuGet וגרסת הפרויקט הבסיסית נשארות ללא שינוי. היישום המותקן עדיין מקבל תיקיות שטוחות `Themes`, `Languages` ו-`Resources`. קובץ הפרויקט ממפה את נכסי המקור המקובצים לנתיבי זמן הריצה האלה. מילוני הבסיס המובנים מהודרים אל תוך היישום.

בנייה ובדיקה משורש המאגר:

```powershell
dotnet restore UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows
dotnet build UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows --no-restore
dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj -- --themes
```

## החלפת העותק המותקן

כדי לבנות מחדש ולהחליף את העותק המותקן של המשתמש הנוכחי, הריצו את `UltraWinBar\Support\BuildTools\scripts\reinstall.cmd` מ-cmd (אפשרויות: `-NoBuild`, `-NoReadyToRun`, `-NoStart`, `-DryRun`, `-InstallDir <path>`); הוא מפרסם בנייה מסוג ReadyToRun (כמו אלה ששוחררו) ומגבה קודם את העותק הישן אל `%LOCALAPPDATA%\UltraWinBar\DeploymentBackups`.

## תהליך Licenses

תהליך `Licenses` (`.github/workflows/licenses.yml`) בודק את הרישיון של כל חבילה ששוחזרה מול `.github/licenses/policy.json`: הפרויקט הוא Apache-2.0, ולכן רק רישיונות מתירניים רשומים, וחבילה שמצהירה על רישיונה כקובץ דורשת שה-SHA-256 של אותו קובץ יהיה מקובע במדיניות (גרסת חבילה חדשה עם נוסח רישיון שונה נכשלת עד שמישהו קורא אותה ומקבע). הוא מתחיל רק כשקובץ `.csproj`, `.props`, `.targets` או `packages.lock.json`, המדיניות או הסקריפט משתנים בדחיפה אל `master` או בבקשת מיזוג, או ידנית; `Check-Licenses.ps1 -SelfTest` בודק את הבודק עצמו לפני כל הרצה.

## המסמכים

ה-README והמסמכים שתחת `UltraWinBar/Support/docs` כתובים באנגלית, בעברית וברוסית באמצעות [polydoc](https://github.com/ktav-lang/polydoc). אין לערוך את הקבצים שנוצרו (`README.md`, `README.he.md`, `README.ru.md`, `CHANGELOG*.md` והשאר): יש לערוך את היחידות תחת `root-docs/<DOCUMENT>/` (בשורש המאגר ל-README, ב-`UltraWinBar/Support/docs/root-docs/` לאחרים). יחידה היא תיקייה עם `meta.js` ו-`body-1.md`; הגוף מחזיק את הטקסט של כל שפה אחרי השורות `>>>>> lang=en`, `>>>>> lang=he` ו-`>>>>> lang=ru`, כך שבלוק אחד, יכולת אחת, מתורגם ומתעדכן בפני עצמו. יחידה נשארת מתחת ל-40 שורות בכל שפה (מעבר לכך polydoc דורש עוד חלקי גוף).

בונים את המסמכים ב-`UltraWinBar/Support/docs` (Node 24 ומעלה): `npm ci`, ואחר כך `npm run docs:build` לכתיבתם ו-`npm run docs:check` לוודא שהקבצים שנכתבו תואמים ליחידות. תהליך `Docs` (`.github/workflows/docs.yml`) מריץ את הבדיקה בכל דחיפה ובקשת מיזוג שנוגעות במסמכים.
