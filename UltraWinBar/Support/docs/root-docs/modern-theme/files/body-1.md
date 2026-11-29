>>>>> lang=en
## Where it lives

- `Assets/Themes/Other/Modern Glass Light.xaml` and `Modern Glass.xaml`: the palette, the brushes of the panel, the window style, and the system colors (`SystemColors.*BrushKey`) that plain Windows controls without a template of their own follow.
- `Assets/Resources/Brand/ModernControls.xaml` and `ModernMenus.xaml`: templates of buttons, check boxes, text boxes, group boxes, tabs, lists, scroll bars, the slider, tool tips, drop-downs, menus and trees. The theme merges them.
- `Assets/Resources/Brand/FlatControls.xaml`: the panel's templates; the hairline of the panel (`FlatPanelEdge`) and the bar of the active task (`FlatActiveBar`) are transparent unless a theme colors them.
- `Core/Appearance/Themes/ModernTheme.cs`: the accent, the tinted surfaces and the dark title bar; `ModernBackdrop.cs`: the blur behind a window.
- The windows' own styles (`Shell/Dialogs/SettingsStyles.xaml` and the ones inside the calendar and place windows) extend the controls of the theme with `BasedOn="{StaticResource {x:Type ...}}"`; `Assets/Themes/Core/System.xaml` holds empty base styles for them so that a custom theme keeps its look. The open settings window reads its styles again when a theme is chosen in it.

>>>>> lang=he
## איפה זה נמצא

- `Assets/Themes/Other/Modern Glass Light.xaml` ו-`Modern Glass.xaml`: הפלטה, מברשות שורת המשימות, סגנון החלון וצבעי המערכת (`SystemColors.*BrushKey`) שבקרות Windows פשוטות ללא תבנית משלהן הולכות אחריהם.
- `Assets/Resources/Brand/ModernControls.xaml` ו-`ModernMenus.xaml`: תבניות של כפתורים, תיבות סימון, תיבות טקסט, תיבות קבוצה, לשוניות, רשימות, פסי גלילה, המחוון, רמזי כלים, רשימות נפתחות, תפריטים ועצים. הערכה ממזגת אותן.
- `Assets/Resources/Brand/FlatControls.xaml`: תבניות שורת המשימות; הקו הדק של השורה (`FlatPanelEdge`) והפס של המשימה הפעילה (`FlatActiveBar`) שקופים אלא אם ערכה צובעת אותם.
- `Core/Appearance/Themes/ModernTheme.cs`: ההדגשה, המשטחים בגוון וכותרת החלון הכהה; `ModernBackdrop.cs`: הטשטוש מאחורי חלון.
- הסגנונות של החלונות עצמם (`Shell/Dialogs/SettingsStyles.xaml` והסגנונות שבתוך חלון הלוח וחלון המקום) מרחיבים את בקרות הערכה ב-`BasedOn="{StaticResource {x:Type ...}}"`; `Assets/Themes/Core/System.xaml` מחזיק להם סגנונות בסיס ריקים כדי שערכה מותאמת אישית תשמור על מראה. חלון ההגדרות הפתוח קורא את הסגנונות שלו מחדש כשנבחרת בו ערכה.

>>>>> lang=ru
## Где что лежит

- `Assets/Themes/Other/Modern Glass Light.xaml` и `Modern Glass.xaml`: палитра, кисти панели, стиль окна и системные цвета (`SystemColors.*BrushKey`), которым следуют простые элементы Windows без собственного шаблона.
- `Assets/Resources/Brand/ModernControls.xaml` и `ModernMenus.xaml`: шаблоны кнопок, флажков, текстовых полей, групп, вкладок, списков, полос прокрутки, ползунка, подсказок, выпадающих списков, меню и деревьев. Тема подключает их.
- `Assets/Resources/Brand/FlatControls.xaml`: шаблоны панели; тонкая линия панели (`FlatPanelEdge`) и полоса активной задачи (`FlatActiveBar`) прозрачны, пока тема их не окрасит.
- `Core/Appearance/Themes/ModernTheme.cs`: акцент, оттенённые поверхности и тёмная строка заголовка; `ModernBackdrop.cs`: размытие за окном.
- Собственные стили окон (`Shell/Dialogs/SettingsStyles.xaml` и стили внутри окон календаря и места) расширяют элементы темы через `BasedOn="{StaticResource {x:Type ...}}"`; `Assets/Themes/Core/System.xaml` держит для них пустые базовые стили, чтобы собственная тема сохраняла свой вид. Открытое окно настроек перечитывает свои стили, когда в нём выбирают тему.

