>>>>> lang=en
### The engine: the window

- `Window/CalendarWindow.xaml` and `CalendarWindow.xaml.cs`: the window a click on the Hebrew date opens; `CalendarWindow.Details.cs`: the cards of the details of a day; `Window/CalendarSettingsWindow.xaml`: its settings (place, second time zone, the tree of yahrzeits, `Window/YahrzeitNode.cs`).
- `Window/WeekRowsPanel.cs`: the panel of the grid: seven equal columns and weeks on whole device pixels, so the gaps between the day cards are equal whatever the width.
- `Days/CalendarGrid.cs`: the months the grid can show, a civil one (1 January to 31 January) or a Hebrew one (1 Kislev to the end of Kislev), named by the date of the first day.

A year of months before and after the one shown is made ahead in hidden grids, nearest first, one at a time when the program is idle and the calendar is on the screen (only the two next ones while it waits for the click), so an arrow only brings one into sight; as the months go by, the grids that leave the year are reused for the ones that enter it.

>>>>> lang=he
### המנוע: החלון

- `Window/CalendarWindow.xaml` ו-`CalendarWindow.xaml.cs`: החלון שלחיצה על התאריך העברי פותחת; `CalendarWindow.Details.cs`: כרטיסי פרטי היום; `Window/CalendarSettingsWindow.xaml`: הגדרותיו (מקום, אזור זמן שני, עץ היארצייטים, `Window/YahrzeitNode.cs`).
- `Window/WeekRowsPanel.cs`: לוח הרשת: שבעה טורים שווים ושבועות על פיקסלי מכשיר שלמים, כך שהרווחים בין כרטיסי הימים שווים בכל רוחב.
- `Days/CalendarGrid.cs`: החודשים שהרשת יכולה להציג, אזרחי (1 בינואר עד 31 בינואר) או עברי (1 בכסלו עד סוף כסלו), הנקראים לפי תאריך היום הראשון שלהם.

שנה של חודשים לפני החודש המוצג ואחריו מוכנה מראש ברשתות מוסתרות, הקרוב ראשון, אחד בכל פעם כשהתוכנה בטלה והלוח על המסך (רק שני הבאים בזמן שהוא מחכה ללחיצה), כך שחץ רק מביא אחת מהן לעין; ככל שהחודשים עוברים, הרשתות שיוצאות מהשנה משמשות שוב לאלה שנכנסות אליה.

>>>>> lang=ru
### Движок: окно

- `Window/CalendarWindow.xaml` и `CalendarWindow.xaml.cs`: окно, которое открывает щелчок по еврейской дате; `CalendarWindow.Details.cs`: карточки сведений о дне; `Window/CalendarSettingsWindow.xaml`: его настройки (место, второй часовой пояс, дерево йорцайтов, `Window/YahrzeitNode.cs`).
- `Window/WeekRowsPanel.cs`: панель сетки: семь равных колонок и недели на целых пикселях устройства, поэтому промежутки между карточками дней равны при любой ширине.
- `Days/CalendarGrid.cs`: месяцы, которые может показать сетка, обычный (с 1 по 31 января) или еврейский (с 1 кислева до конца кислева), называемые по дате первого дня.

Год месяцев до показанного и после него готовится заранее в скрытых сетках, ближайшие первыми, по одному, когда программа простаивает и календарь на экране (пока он ждёт щелчка - только два следующих), так что стрелка лишь выводит одну из них на виду; по мере листания сетки, выходящие из года, используются заново для входящих в него.

