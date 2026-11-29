>>>>> lang=en
## Rules it is built on

Speed comes first, so the theme is made of plain brushes:

- no `Effect` (blur, drop shadow, glow): WPF draws them slowly;
- no gradients (the theme check refuses them in every theme) and no animations or storyboards: a state change is one property change and one repaint;
- no animated popups: the popups of menus and drop-downs are ordinary windows, so their corners are square;
- the only layered window (`AllowsTransparency`) is the panel, because the blur behind it needs one; the windows are ordinary ones.

`ModernThemeChecks` reads the files of the theme and fails on any of these, and on a file of over 1000 lines.

>>>>> lang=he
## הכללים שעליהם הערכה בנויה

המהירות קודמת לכול, ולכן הערכה עשויה ממברשות פשוטות:

- בלי `Effect` (טשטוש, צל, זוהר): WPF מציירת אותם לאט;
- בלי מעברי צבע (בדיקת הערכה אוסרת אותם בכל ערכה) ובלי הנפשות או storyboards: שינוי מצב הוא שינוי מאפיין אחד וציור מחדש אחד;
- בלי חלונות קופצים מונפשים: החלונות הקופצים של תפריטים ורשימות נפתחות הם חלונות רגילים, ולכן פינותיהם ישרות;
- החלון השכבתי היחיד (`AllowsTransparency`) הוא שורת המשימות, כי הטשטוש מאחוריה דורש זאת; החלונות הם רגילים.

`ModernThemeChecks` קורא את קובצי הערכה ונכשל על כל אחד מאלה, ועל קובץ של יותר מ-1000 שורות.

>>>>> lang=ru
## Правила, на которых она построена

Скорость важнее всего, поэтому тема сделана из простых кистей:

- никаких `Effect` (размытие, тень, свечение): WPF рисует их медленно;
- никаких градиентов (проверка тем отвергает их в любой теме) и никаких анимаций и раскадровок: смена состояния - это одно изменение свойства и одна перерисовка;
- никаких анимированных всплывающих окон: всплывающие окна меню и выпадающих списков - обычные окна, поэтому их углы прямые;
- единственное слоистое окно (`AllowsTransparency`) - панель, потому что размытие за ней требует этого; окна обычные.

`ModernThemeChecks` читает файлы темы и падает на любом из этого и на файле больше 1000 строк.

