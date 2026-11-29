>>>>> lang=en
## Native callbacks and tasks

- `Core/Infrastructure/Native` holds the only ways to touch native callbacks: `WinEventHook` (rooted, exception-safe WinEvent hooks), `CallbackGuard`, and `ShellComProxy` (Explorer-hosted COM objects recreated after Explorer restarts).
- `Core/Panels/Tasks` holds task order/assignment/diff helpers plus `TaskModel`: a pure, WPF-free function that computes every registered panel's ordered task list (and TaskOrder/TaskbarAssignments pruning, pin reconciliation) from one snapshot in a single pass, and `TaskModelHost`, the coordinator every `TaskList` panel registers with on load/unregisters on unload (weakly, so a missed unregister still lets a closed panel be collected); it runs one `TaskModel.Compute` pass per dispatcher tick for every live panel - including several panels sharing an edge under multi-monitor mode, chained in registration order - and applies the resulting Settings writes once, outside any panel's view update.
- `Core/Panels/Tasks/DesktopTaskLists.cs` is the per-virtual-desktop payload cache behind instant desktop switches: each desktop keeps its own live payload (a `TaskList`'s `ItemsControl`, created on demand by `UI/Tasks/List/TaskList.Desktops.cs`), so switching desktops only flips visibility instead of clearing and refilling one shared list.

>>>>> lang=he
## קריאות חוזרות מקוריות ומשימות

- `Core/Infrastructure/Native` מחזיקה את הדרכים היחידות לגעת בקריאות חוזרות מקוריות: `WinEventHook` (ווי WinEvent מושרשים ובטוחים לחריגות), `CallbackGuard` ו-`ShellComProxy` (אובייקטי COM המאוחסנים ב-Explorer, הנוצרים מחדש אחרי הפעלה מחדש של Explorer).
- `Core/Panels/Tasks` מחזיקה עזרי סדר, הצבה והפרש של משימות, וכן את `TaskModel`: פונקציה טהורה ללא WPF שמחשבת את רשימת המשימות המסודרת של כל שורת משימות רשומה (וגם גיזום TaskOrder/TaskbarAssignments והתאמת הצמדות) מתצלום אחד במעבר אחד, ואת `TaskModelHost`, המתאם שכל לוח `TaskList` נרשם אצלו בטעינה ומבטל רישום בפריקה (בחולשה, כך שביטול רישום שהוחמץ עדיין מאפשר לאסוף שורת משימות סגורה); הוא מריץ מעבר `TaskModel.Compute` אחד בכל תקתוק של ה-dispatcher לכל שורה חיה - כולל כמה שורות החולקות קצה במצב כמה מסכים, משורשרות לפי סדר הרישום - ומחיל את כתיבות ההגדרות שהתקבלו פעם אחת, מחוץ לעדכון התצוגה של כל שורה.
- `Core/Panels/Tasks/DesktopTaskLists.cs` הוא מטמון המטען לכל שולחן עבודה וירטואלי שמאחורי המעברים המיידיים בין שולחנות עבודה: כל שולחן עבודה מחזיק מטען חי משלו (`ItemsControl` של `TaskList`, הנוצר לפי דרישה על ידי `UI/Tasks/List/TaskList.Desktops.cs`), ולכן מעבר בין שולחנות עבודה רק מחליף נראות במקום לרוקן ולמלא רשימה משותפת אחת.

>>>>> lang=ru
## Нативные обратные вызовы и задачи

- `Core/Infrastructure/Native` содержит единственные способы трогать нативные обратные вызовы: `WinEventHook` (укоренённые, безопасные к исключениям хуки WinEvent), `CallbackGuard` и `ShellComProxy` (COM-объекты, размещённые в Проводнике, создаваемые заново после его перезапуска).
- `Core/Panels/Tasks` содержит помощников порядка, назначения и различий задач, а также `TaskModel`: чистую функцию без WPF, которая за один проход вычисляет упорядоченный список задач каждой зарегистрированной панели (а также чистку TaskOrder/TaskbarAssignments и согласование закреплений) по одному снимку, и `TaskModelHost`, координатор, у которого каждая панель `TaskList` регистрируется при загрузке и снимается при выгрузке (слабо, так что пропущенное снятие всё равно позволяет собрать закрытую панель); он выполняет один проход `TaskModel.Compute` за такт диспетчера для каждой живой панели - включая несколько панелей на одном краю в режиме нескольких мониторов, связанных в порядке регистрации - и применяет получившиеся записи в Settings один раз, вне обновления вида любой панели.
- `Core/Panels/Tasks/DesktopTaskLists.cs` - кэш содержимого по виртуальным рабочим столам, стоящий за мгновенным переключением столов: у каждого стола своё живое содержимое (`ItemsControl` списка `TaskList`, создаваемый по требованию `UI/Tasks/List/TaskList.Desktops.cs`), поэтому переключение столов лишь меняет видимость, а не очищает и заполняет один общий список.

