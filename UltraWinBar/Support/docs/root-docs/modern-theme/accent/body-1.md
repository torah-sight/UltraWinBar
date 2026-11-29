>>>>> lang=en
## The accent colors

`Settings.AccentColor` is one of `cyan` (default), `violet`, `fuchsia`, `emerald`, `amber`, `rose`: the 400 and 500 shades of those Tailwind colors. The theme's dictionary holds the cyan brushes as defaults; `ModernTheme.Apply` (run when the theme is read and when the accent or the blur setting changes, before the flat panel brushes of `FlatTheme.Apply`, which derive from the surfaces it sets; `ModernTheme.ApplyPanel` after them) puts the chosen accent and the tinted surfaces over them at the application level, and takes them away when another theme is chosen. The row to choose it is in the settings under the theme, shown only for this theme. No restart is needed.

>>>>> lang=he
## צבעי ההדגשה

`Settings.AccentColor` הוא אחד מ-`cyan` (ברירת מחדל), `violet`, `fuchsia`, `emerald`, `amber`, `rose`: גווני 400 ו-500 של צבעי Tailwind אלה. מילון הערכה מחזיק את מברשות ה-cyan כברירת מחדל; `ModernTheme.Apply` (רץ כשהערכה נקראת וכשההדגשה או הגדרת הטשטוש משתנות, לפני מברשות השורה השטוחות של `FlatTheme.Apply`, הנגזרות מהמשטחים שהוא קובע; `ModernTheme.ApplyPanel` אחריהן) מניח את ההדגשה שנבחרה ואת המשטחים בגוון מעליהן ברמת היישום, ומסיר אותם כשנבחרת ערכה אחרת. השורה לבחירתה נמצאת בהגדרות מתחת לערכה, ומוצגת רק לערכה זו. אין צורך בהפעלה מחדש.

>>>>> lang=ru
## Цвета акцента

`Settings.AccentColor` - один из `cyan` (по умолчанию), `violet`, `fuchsia`, `emerald`, `amber`, `rose`: оттенки 400 и 500 этих цветов Tailwind. Словарь темы держит кисти cyan как значения по умолчанию; `ModernTheme.Apply` (запускается при чтении темы и при смене акцента или настройки размытия, до плоских кистей панели из `FlatTheme.Apply`, которые выводятся из поверхностей, что он задаёт; `ModernTheme.ApplyPanel` - после них) кладёт выбранный акцент и оттенённые поверхности поверх них на уровне приложения и убирает их, когда выбрана другая тема. Строка выбора - в настройках под темой, показывается только для этой темы. Перезапуск не нужен.

