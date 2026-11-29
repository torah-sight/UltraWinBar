>>>>> lang=en
Panel assignments, pinned applications, and task order are saved by virtual
desktop ID. Restarting UltraWinBar preserves these settings for already-running
windows. This does not relaunch applications or recreate windows after Windows
reboots. Existing assignments without a desktop ID remain fallback rules;
new assignments override them only on their own desktop. Existing pins are
initially associated with the desktop active when this feature is first loaded.

The desktop assignment checks run without creating any windows:
`dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj`
(build `UltraWinBar/Support/BuildTools/UltraWinBar.sln` for `net6.0-windows` first).

>>>>> lang=he
הצבות לשורות משימות, יישומים מוצמדים וסדר המשימות נשמרים לפי מזהה שולחן העבודה
הווירטואלי. הפעלה מחדש של UltraWinBar שומרת את ההגדרות האלה לחלונות שכבר פועלים.
היא אינה מפעילה מחדש יישומים ואינה יוצרת מחדש חלונות לאחר הפעלה מחדש של Windows.
הצבות קיימות ללא מזהה שולחן עבודה נשארות כללי גיבוי; הצבות חדשות גוברות עליהן
רק בשולחן העבודה שלהן. הצמדות קיימות משויכות בתחילה לשולחן העבודה הפעיל בעת הטעינה
הראשונה של היכולת הזו.

בדיקות ההצבה לשולחנות העבודה פועלות בלי ליצור אף חלון:
`dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj`
(קודם יש לבנות את `UltraWinBar/Support/BuildTools/UltraWinBar.sln` עבור `net6.0-windows`).

>>>>> lang=ru
Назначения панелей, закреплённые приложения и порядок задач сохраняются по
идентификатору виртуального рабочего стола. Перезапуск UltraWinBar сохраняет эти
настройки для уже запущенных окон. Приложения не запускаются заново, и окна не
создаются заново после перезагрузки Windows. Прежние назначения без идентификатора
стола остаются правилами по умолчанию; новые назначения переопределяют их только на
своём столе. Прежние закрепления сначала привязываются к рабочему столу, активному
при первой загрузке этой возможности.

Проверки назначения по рабочим столам идут без создания окон:
`dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj`
(сначала соберите `UltraWinBar/Support/BuildTools/UltraWinBar.sln` для `net6.0-windows`).

