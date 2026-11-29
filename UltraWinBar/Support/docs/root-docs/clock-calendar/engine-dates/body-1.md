>>>>> lang=en
### Dates and month names

Calendar arithmetic uses .NET `System.Globalization.HebrewCalendar`. The Hebrew date follows the local civil date (midnight), not astronomical sunset, unless a place is chosen (see the turn of the Hebrew day). The ordinary date and time keep the user's Windows formats and clock overrides. Only the separate weekday line uses `Day-1` through `Day-6`, then `Shabbat`.

Month labels in `../../Assets/Resources/Calendar/HebrewMonths.json` are extracted from Unicode CLDR's `cldr-cal-hebrew-full/main/<locale>/ca-hebrew.json`, `months.format.wide`. The data includes a project-local Belarusian Cyrillic translation because CLDR's Belarusian entries inherit Latin fallback names. Roman numerals distinguish the two Adars. The associated Unicode license is distributed in `../../Assets/Resources/Calendar/Unicode-LICENSE.txt`.

Sources:

- https://learn.microsoft.com/dotnet/api/system.globalization.hebrewcalendar
- https://github.com/unicode-org/cldr-json/tree/main/cldr-json/cldr-cal-hebrew-full

>>>>> lang=he
### תאריכים ושמות חודשים

חשבון הלוח משתמש ב-`System.Globalization.HebrewCalendar` של .NET. התאריך העברי הולך אחרי התאריך האזרחי המקומי (חצות), לא אחרי שקיעה אסטרונומית, אלא אם נבחר מקום (ראו מעבר היום העברי). התאריך והשעה הרגילים שומרים על תבניות Windows של המשתמש ועל עקיפות השעון. רק שורת יום השבוע הנפרדת משתמשת ב-`Day-1` עד `Day-6`, ואחר כך ב-`Shabbat`.

תוויות החודשים ב-`../../Assets/Resources/Calendar/HebrewMonths.json` מופקות מ-`cldr-cal-hebrew-full/main/<locale>/ca-hebrew.json` של Unicode CLDR, `months.format.wide`. הנתונים כוללים תרגום בלארוסי בכתב קירילי של הפרויקט, כי רשומות CLDR הבלארוסיות יורשות שמות גיבוי לטיניים. ספרות רומיות מבדילות בין שני האדרים. רישיון Unicode הנלווה מופץ ב-`../../Assets/Resources/Calendar/Unicode-LICENSE.txt`.

מקורות:

- https://learn.microsoft.com/dotnet/api/system.globalization.hebrewcalendar
- https://github.com/unicode-org/cldr-json/tree/main/cldr-json/cldr-cal-hebrew-full

>>>>> lang=ru
### Даты и названия месяцев

Арифметика календаря использует .NET `System.Globalization.HebrewCalendar`. Еврейская дата следует местной гражданской дате (полночь), а не астрономическому закату, если не выбрано место (см. «Смена еврейского дня»). Обычные дата и время сохраняют форматы Windows пользователя и его переопределения часов. Только отдельная строка дня недели использует `Day-1` … `Day-6`, а затем `Shabbat`.

Подписи месяцев в `../../Assets/Resources/Calendar/HebrewMonths.json` извлечены из `cldr-cal-hebrew-full/main/<locale>/ca-hebrew.json`, `months.format.wide`, Unicode CLDR. В данные входит собственный перевод на белорусский кириллицей, потому что белорусские записи CLDR наследуют латинские запасные названия. Римские цифры различают два Адара. Лицензия Unicode распространяется в `../../Assets/Resources/Calendar/Unicode-LICENSE.txt`.

Источники:

- https://learn.microsoft.com/dotnet/api/system.globalization.hebrewcalendar
- https://github.com/unicode-org/cldr-json/tree/main/cldr-json/cldr-cal-hebrew-full

