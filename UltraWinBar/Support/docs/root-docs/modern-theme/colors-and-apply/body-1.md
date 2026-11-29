>>>>> lang=en
## Colors

The palette is the one of Tailwind CSS (MIT License, Copyright (c) Tailwind Labs, Inc.); only the color values are used.

## Applying the theme

A theme change loads the base dictionary and the theme's, then the brushes the theme derives from the accent (`ModernTheme.Apply`, `FlatTheme.Apply`, `ModernTheme.ApplyPanel`). Those brushes are collected in a dictionary of their own (`ThemeBatch`, `DictionaryManager.ApplyDerivedBrushes`) and merged once, the previous one going after it: every key put into the application's resources makes WPF walk all its windows to refresh what refers to the key, and about seventy keys put one by one made a theme change hang. The log names the time of each step (`DictionaryManager: theme ... loaded, ms: ...`), and `Settings: Theme changed, its subscribers took ... ms` when the subscribers are slow.
>>>>> lang=he
## צבעים

הפלטה היא זו של Tailwind CSS (רישיון MIT, Copyright (c) Tailwind Labs, Inc.); רק ערכי הצבעים בשימוש.

## החלת הערכה

החלפת ערכה טוענת את מילון הבסיס ואת מילון הערכה, ואחר כך את המברשות שהערכה גוזרת מההדגשה (`ModernTheme.Apply`, `FlatTheme.Apply`, `ModernTheme.ApplyPanel`). המברשות האלה נאספות במילון משלהן (`ThemeBatch`, `DictionaryManager.ApplyDerivedBrushes`) וממוזגות פעם אחת, כשהקודם יוצא אחריו: כל מפתח שמוכנס למשאבי היישום גורם ל-WPF לעבור על כל חלונותיו כדי לרענן את מה שמפנה למפתח, וכשבעים מפתחות שהוכנסו אחד אחד תלו את החלפת הערכה. היומן מציין את הזמן של כל צעד (`DictionaryManager: theme ... loaded, ms: ...`), ואת `Settings: Theme changed, its subscribers took ... ms` כשהמנויים איטיים.
>>>>> lang=ru
## Цвета

Палитра - от Tailwind CSS (лицензия MIT, Copyright (c) Tailwind Labs, Inc.); используются только значения цветов.

## Применение темы

Смена темы загружает базовый словарь и словарь темы, затем кисти, которые тема выводит из акцента (`ModernTheme.Apply`, `FlatTheme.Apply`, `ModernTheme.ApplyPanel`). Эти кисти собираются в собственный словарь (`ThemeBatch`, `DictionaryManager.ApplyDerivedBrushes`) и подключаются один раз, а прежний уходит после него: каждый ключ, положенный в ресурсы приложения, заставляет WPF обходить все его окна, чтобы обновить то, что на ключ ссылается, и около семидесяти ключей, положенных по одному, подвешивали смену темы. Журнал называет время каждого шага (`DictionaryManager: theme ... loaded, ms: ...`) и `Settings: Theme changed, its subscribers took ... ms`, когда подписчики медленные.
