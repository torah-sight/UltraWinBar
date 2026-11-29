>>>>> lang=en
### Where it comes from, and the licenses

Everything is written for this project from public rules and formulas: the rules of the Hebrew calendar, the series of Jean Meeus' "Astronomical Algorithms", the schedules of Torah readings (facts of the calendar), the laws about the modern days. The widespread libraries Hebcal (GPL-2.0) and KosherJava Zmanim and its .NET ports (LGPL-2.1) are not used, linked, copied or ported: their licenses do not fit a program under Apache-2.0 that is handed out as a whole.

The expected values in the tests were taken from programs run as black boxes, only their printed numbers kept: pyluach (MIT) for Torah portions, festivals, fasts, Rosh Chodesh and the molad, astral (Apache-2.0) for the moments of the sun, and the printed references of Hebcal for the maftir and haftarah and for the Daf Yomi (the books, chapters and verses are facts of the Torah; no code or table of Hebcal is part of the program). Neither is part of the program or of its build. The solar fixtures drop the 21 of 200 values on which astral and this code name the day differently (astral takes the UTC date of the event, this code the solar date of the place).
>>>>> lang=he
### מהיכן זה בא, והרישיונות

הכול נכתב לפרויקט הזה מכללים ונוסחאות פומביים: כללי הלוח העברי, הטורים של "Astronomical Algorithms" מאת Jean Meeus, לוחות קריאות התורה (עובדות הלוח), החוקים על הימים המודרניים. הספריות הנפוצות Hebcal (GPL-2.0) ו-KosherJava Zmanim והעיבודים שלה ל-.NET (LGPL-2.1) אינן בשימוש, אינן מקושרות, אינן מועתקות ואינן מועברות: הרישיונות שלהן אינם מתאימים לתוכנה תחת Apache-2.0 המופצת כשלם.

הערכים הצפויים בבדיקות נלקחו מתוכנות שהורצו כקופסה שחורה, ורק המספרים המודפסים שלהן נשמרו: pyluach (MIT) לפרשות, מועדים, תעניות, ראש חודש ומולד, astral (Apache-2.0) לרגעי השמש, וההפניות המודפסות של Hebcal למפטיר ולהפטרה ולדף היומי (הספרים, הפרקים והפסוקים הם עובדות של התורה; שום קוד או טבלה של Hebcal אינם חלק מהתוכנה). אף אחת מהן אינה חלק מהתוכנה או מהבנייה שלה. נתוני השמש משמיטים את 21 מתוך 200 הערכים שבהם astral והקוד הזה קוראים ליום בשם שונה (astral לוקח את תאריך ה-UTC של האירוע, הקוד הזה את תאריך השמש של המקום).
>>>>> lang=ru
### Откуда это взято, и лицензии

Всё написано для этого проекта по общедоступным правилам и формулам: правилам еврейского календаря, рядам из «Astronomical Algorithms» Жана Мёса, расписаниям чтений Торы (факты календаря), законам о современных днях. Распространённые библиотеки Hebcal (GPL-2.0) и KosherJava Zmanim с её портами на .NET (LGPL-2.1) не используются, не подключаются, не копируются и не переносятся: их лицензии не подходят программе под Apache-2.0, которая раздаётся целиком.

Ожидаемые значения в тестах взяты из программ, запущенных как чёрные ящики, сохранены только их напечатанные числа: pyluach (MIT) для глав Торы, праздников, постов, Рош-ходеша и молада, astral (Apache-2.0) для моментов Солнца и печатные справочники Hebcal для мафтира и гафтары и для Даф Йоми (книги, главы и стихи - факты Торы; ни код, ни таблицы Hebcal не входят в программу). Ни то, ни другое не входит в программу или её сборку. Солнечные эталоны отбрасывают 21 из 200 значений, на которых astral и этот код называют день по-разному (astral берёт дату UTC события, этот код - солнечную дату места).
