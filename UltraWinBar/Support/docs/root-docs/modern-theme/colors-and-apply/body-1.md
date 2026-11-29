>>>>> lang=en
## Colors

The palette is the one of Tailwind CSS (MIT License, Copyright (c) Tailwind Labs, Inc.); only the color values are used.

## Applying the theme

A theme change puts the new theme together off to the side: the theme's dictionary, then the brushes it derives from the accent (`ModernTheme.Apply`, `FlatTheme.Apply`, `ModernTheme.ApplyPanel`), collected in a dictionary of their own (`ThemeBatch`) inside the same layer. The layer is merged in one step (`DictionaryManager.SetThemeFromSettings`) and the previous one goes after it. There is no moment with the base alone or with half a theme (a window open at such a moment took the plain system look, the default frame, colors and templates, for as long as it lasted), and the windows are walked twice: every key put into the application's resources makes WPF walk all its windows to refresh what refers to the key, and about seventy keys put one by one made a theme change hang. The base (`System.xaml`) is read once, and again only when the system colors change. A change of the accent or of the blur setting makes the derived brushes again inside the layer (`DictionaryManager.ApplyDerivedBrushes`). The log names the time of each step (`DictionaryManager: theme ... loaded, ms: ...`), and `Settings: Theme changed, its subscribers took ... ms` when the subscribers are slow.
>>>>> lang=he
## צבעים

הפלטה היא זו של Tailwind CSS (רישיון MIT, Copyright (c) Tailwind Labs, Inc.); רק ערכי הצבעים בשימוש.

## החלת הערכה

החלפת ערכה מרכיבה את הערכה החדשה בצד: מילון הערכה, ואחר כך המברשות שהיא גוזרת מההדגשה (`ModernTheme.Apply`, `FlatTheme.Apply`, `ModernTheme.ApplyPanel`), הנאספות במילון משלהן (`ThemeBatch`) באותה שכבה. השכבה ממוזגת בצעד אחד (`DictionaryManager.SetThemeFromSettings`) והקודמת יוצאת אחריה. אין רגע עם הבסיס לבדו או עם חצי ערכה (חלון פתוח ברגע כזה קיבל את המראה הפשוט של המערכת, המסגרת, הצבעים והתבניות המוגדרים כברירת מחדל, כל עוד הוא נמשך), והחלונות נסרקים פעמיים: כל מפתח שמוכנס למשאבי היישום גורם ל-WPF לעבור על כל חלונותיו כדי לרענן את מה שמפנה למפתח, וכשבעים מפתחות שהוכנסו אחד אחד תלו את החלפת הערכה. הבסיס (`System.xaml`) נקרא פעם אחת, ושוב רק כשצבעי המערכת משתנים. שינוי ההדגשה או הגדרת הטשטוש יוצר מחדש את המברשות הנגזרות בתוך השכבה (`DictionaryManager.ApplyDerivedBrushes`). היומן מציין את הזמן של כל צעד (`DictionaryManager: theme ... loaded, ms: ...`), ואת `Settings: Theme changed, its subscribers took ... ms` כשהמנויים איטיים.
>>>>> lang=ru
## Цвета

Палитра - от Tailwind CSS (лицензия MIT, Copyright (c) Tailwind Labs, Inc.); используются только значения цветов.

## Применение темы

Смена темы собирает новую тему в стороне: словарь темы, затем кисти, которые тема выводит из акцента (`ModernTheme.Apply`, `FlatTheme.Apply`, `ModernTheme.ApplyPanel`), собранные в собственный словарь (`ThemeBatch`) внутри того же слоя. Слой подключается одним шагом (`DictionaryManager.SetThemeFromSettings`), а прежний уходит после него. Нет ни мгновения с одной базой или с половиной темы (окно, открытое в такой миг, принимало простой вид системы - рамку, цвета и шаблоны по умолчанию - на то время, пока он длился), а окна обходятся дважды: каждый ключ, положенный в ресурсы приложения, заставляет WPF обходить все его окна, чтобы обновить то, что на ключ ссылается, и около семидесяти ключей, положенных по одному, подвешивали смену темы. База (`System.xaml`) читается один раз и заново только при смене системных цветов. Смена акцента или настройки размытия делает производные кисти заново внутри слоя (`DictionaryManager.ApplyDerivedBrushes`). Журнал называет время каждого шага (`DictionaryManager: theme ... loaded, ms: ...`) и `Settings: Theme changed, its subscribers took ... ms`, когда подписчики медленные.
