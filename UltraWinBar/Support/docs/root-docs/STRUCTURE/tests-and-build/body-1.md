>>>>> lang=en
## Tests and build

Tests in `Support/tests/DesktopRules` are split into `Features` (task order, pins and assignments under `Features/Tasks`; `TaskModel` under `Features/TaskModel`), `Platform`, `Native` and `Logging` suites; `Program.cs` only orders them and runs Settings on a scratch file (`ULTRAWINBAR_SETTINGS_PATH`) so a test run can never touch the user's settings. The test program checks the layout limits of the code and loads the grouped resources.

Build outputs live under `Support/BuildTools/artifacts`; test outputs use their own ignored `bin` and `obj` directories. NuGet package versions and the base project version remain unchanged. The installed application still receives flat `Themes`, `Languages`, and `Resources` directories. The project file maps grouped source assets to these runtime paths. Built-in base dictionaries are compiled into the application.

Build and verify from the repository root:

```powershell
dotnet restore UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows
dotnet build UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows --no-restore
dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj -- --themes
```

>>>>> lang=he
## בדיקות ובנייה

הבדיקות ב-`Support/tests/DesktopRules` מחולקות לסוויטות `Features` (סדר משימות, הצמדות והצבות תחת `Features/Tasks`; `TaskModel` תחת `Features/TaskModel`), `Platform`, `Native` ו-`Logging`; `Program.cs` רק מסדר אותן ומריץ את Settings על קובץ זמני (`ULTRAWINBAR_SETTINGS_PATH`), כך שהרצת בדיקות לעולם אינה נוגעת בהגדרות המשתמש. תוכנית הבדיקות בודקת את מגבלות המבנה של הקוד וטוענת את המשאבים המקובצים.

פלטי הבנייה נמצאים תחת `Support/BuildTools/artifacts`; פלטי הבדיקות משתמשים בתיקיות `bin` ו-`obj` משלהם שאינן במעקב. גרסאות חבילות NuGet וגרסת הפרויקט הבסיסית נשארות ללא שינוי. היישום המותקן עדיין מקבל תיקיות שטוחות `Themes`, `Languages` ו-`Resources`. קובץ הפרויקט ממפה את נכסי המקור המקובצים לנתיבי זמן הריצה האלה. מילוני הבסיס המובנים מהודרים אל תוך היישום.

בנייה ובדיקה משורש המאגר:

```powershell
dotnet restore UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows
dotnet build UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows --no-restore
dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj -- --themes
```

>>>>> lang=ru
## Тесты и сборка

Тесты в `Support/tests/DesktopRules` разделены на наборы `Features` (порядок задач, закрепления и назначения в `Features/Tasks`; `TaskModel` в `Features/TaskModel`), `Platform`, `Native` и `Logging`; `Program.cs` лишь упорядочивает их и запускает Settings на временном файле (`ULTRAWINBAR_SETTINGS_PATH`), так что прогон тестов никогда не трогает настройки пользователя. Тестовая программа проверяет пределы раскладки кода и загружает сгруппированные ресурсы.

Результаты сборки лежат в `Support/BuildTools/artifacts`; результаты тестов используют свои игнорируемые каталоги `bin` и `obj`. Версии пакетов NuGet и базовая версия проекта не меняются. Установленное приложение по-прежнему получает плоские каталоги `Themes`, `Languages` и `Resources`. Файл проекта сопоставляет сгруппированные исходные ресурсы с этими путями времени выполнения. Встроенные базовые словари компилируются в приложение.

Собрать и проверить из корня репозитория:

```powershell
dotnet restore UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows
dotnet build UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows --no-restore
dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj -- --themes
```

