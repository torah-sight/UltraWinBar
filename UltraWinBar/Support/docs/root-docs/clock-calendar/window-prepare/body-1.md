>>>>> lang=en
### Preparing the window

The window is made ahead (`CalendarWindow.Prepare`, called on a hover over the clock, once when the program is idle and after a closing): in steps at the lowest priority a window is made, laid out at the size of the work area of the clock's screen and shown at (-10000, -10000) without the focus, with only the two next months made; a click takes it, `FillWorkArea` moves it to its place and the rest of the year is made when idle. A click between the steps is served at once; a window of another day, or on a desktop the user has left and cannot be brought from, is made anew. The log says how long the opening took (5-13 ms).

A window made on the click took about 200 ms and one made ahead but not yet shown about 600 ms: the cost is in the window's handle, its first layout and its first render, which the off-screen show pays beforehand.

>>>>> lang=he
### הכנת החלון

החלון מוכן מראש (`CalendarWindow.Prepare`, הנקרא בהעברת סמן על השעון, פעם אחת כשהתוכנה בטלה ואחרי סגירה): בצעדים בעדיפות הנמוכה ביותר נוצר חלון, נפרש בגודל אזור העבודה של מסך השעון ומוצג ב-(-10000, -10000) בלי מוקד, כשרק שני החודשים הבאים מוכנים; לחיצה לוקחת אותו, `FillWorkArea` מזיז אותו למקומו והשאר של השנה נעשה כשהתוכנה בטלה. לחיצה בין הצעדים מקבלת מענה מיד; חלון של יום אחר, או בשולחן עבודה שהמשתמש עזב ואי אפשר להביא ממנו, נוצר מחדש. היומן אומר כמה זמן ארכה הפתיחה (5-13 מילישניות).

חלון שנוצר בלחיצה ארך כ-200 מילישניות, וחלון שהוכן מראש אך עדיין לא הוצג - כ-600: המחיר הוא בידית החלון, בפריסה הראשונה שלו ובציור הראשון שלו, שההצגה מחוץ למסך משלמת מראש.

>>>>> lang=ru
### Подготовка окна

Окно делается заранее (`CalendarWindow.Prepare`, его вызывают при наведении на часы, один раз в простое программы и после закрытия): шагами с самым низким приоритетом создаётся окно, раскладывается на размер рабочей области экрана часов и показывается в точке (-10000, -10000) без фокуса, причём готовятся только два следующих месяца; щелчок берёт его, `FillWorkArea` переносит окно на место, а остаток года делается в простое. Щелчок между шагами обслуживается сразу; окно другого дня или на рабочем столе, который пользователь покинул и откуда его не принести, делается заново. Журнал говорит, сколько длилось открытие (5-13 мс).

Окно, сделанное по щелчку, занимало около 200 мс, а сделанное заранее, но ещё не показанное, - около 600 мс: цена в дескрипторе окна, его первой раскладке и первой отрисовке, которые показ за экраном оплачивает заранее.

