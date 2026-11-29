>>>>> lang=en
### Place data

The settings keep a place for the Hebrew date (`Settings.HebrewPlace`): a city of the place data, or coordinates typed in with their country, and the IANA time zone chosen with it (`HebrewPlace.TimeZoneId`). The place and its zone are chosen by the user only. With a place chosen the Hebrew day turns at its sunset (`HebrewDayClock`, in `UI/Clock/Calendar/Days/HebrewDay.cs`): from sunset to midnight of the place the date reads `02[01]` and the weekday `Day-2[1]`, after midnight `02`; with no place it changes at midnight of the computer's clock.

The place data, `../../Assets/Resources/Places/places.tsv.gz`, holds the 45 355 cities of the world with at least 10 000 inhabitants: English name, region, country, latitude, longitude, population and time zone. It comes from GeoNames (CC BY 4.0, see `../../Assets/Resources/Places/GeoNames-NOTICE.txt`) by way of a normalized SQLite database, `CompactPlacesExporter` of the AstroPort project writing the text (format `places v2`). `PlaceDatabase` reads it once from the embedded resource.

`CoordinateParser` reads typed coordinates (decimal marks, separators, N/S/E/W and С/Ю/В/З, labels, degrees-minutes-seconds) and finds which number is the latitude: from the text, from the sizes, or from the country, whichever of the two orders lands nearer to the cities of the country.

>>>>> lang=he
### נתוני המקומות

ההגדרות שומרות מקום לתאריך העברי (`Settings.HebrewPlace`): עיר מנתוני המקומות, או קואורדינטות שהוקלדו עם המדינה שלהן, ואת אזור הזמן IANA שנבחר איתו (`HebrewPlace.TimeZoneId`). המקום ואזורו נבחרים על ידי המשתמש בלבד. כשנבחר מקום היום העברי מתחלף בשקיעתו (`HebrewDayClock`, ב-`UI/Clock/Calendar/Days/HebrewDay.cs`): מהשקיעה ועד חצות במקום התאריך נקרא `02[01]` ויום השבוע `Day-2[1]`, אחרי חצות `02`; בלי מקום הוא מתחלף בחצות לפי שעון המחשב.

נתוני המקומות, `../../Assets/Resources/Places/places.tsv.gz`, מכילים את 45 355 ערי העולם עם 10 000 תושבים לפחות: שם באנגלית, אזור, מדינה, קו רוחב, קו אורך, אוכלוסייה ואזור זמן. הם מגיעים מ-GeoNames (CC BY 4.0, ראו `../../Assets/Resources/Places/GeoNames-NOTICE.txt`) דרך מסד נתונים SQLite מנורמל, כש-`CompactPlacesExporter` של פרויקט AstroPort כותב את הטקסט (תבנית `places v2`). `PlaceDatabase` קורא אותם פעם אחת מהמשאב המוטמע.

`CoordinateParser` קורא קואורדינטות שהוקלדו (סימני עשרוניים, מפרידים, N/S/E/W ו-С/Ю/В/З, תוויות, מעלות-דקות-שניות) ומוצא איזה מספר הוא קו הרוחב: מהטקסט, מהגדלים או מהמדינה, לפי איזה משני הסדרים נוחת קרוב יותר לערי המדינה.

>>>>> lang=ru
### Данные о местах

В настройках хранится место для еврейской даты (`Settings.HebrewPlace`): город из данных о местах или введённые координаты со страной, и выбранный вместе с ним часовой пояс IANA (`HebrewPlace.TimeZoneId`). Место и его пояс выбирает только пользователь. Когда место выбрано, еврейский день сменяется на его закате (`HebrewDayClock`, в `UI/Clock/Calendar/Days/HebrewDay.cs`): от заката до полуночи места дата читается `02[01]`, а день недели `Day-2[1]`, после полуночи `02`; без места он меняется в полночь по часам компьютера.

Данные о местах, `../../Assets/Resources/Places/places.tsv.gz`, содержат 45 355 городов мира с не менее чем 10 000 жителей: английское название, регион, страна, широта, долгота, население и часовой пояс. Они взяты из GeoNames (CC BY 4.0, см. `../../Assets/Resources/Places/GeoNames-NOTICE.txt`) через нормализованную базу SQLite, текст пишет `CompactPlacesExporter` проекта AstroPort (формат `places v2`). `PlaceDatabase` читает его один раз из встроенного ресурса.

`CoordinateParser` читает введённые координаты (десятичные знаки, разделители, N/S/E/W и С/Ю/В/З, подписи, градусы-минуты-секунды) и находит, какое число - широта: по тексту, по размерам или по стране, смотря какой из двух порядков ближе к городам страны.

