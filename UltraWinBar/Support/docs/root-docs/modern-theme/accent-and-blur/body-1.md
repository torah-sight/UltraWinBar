>>>>> lang=en
## The accent and the blur

- The accent colors everything: the surfaces are slate-900, 950 and 800 (Tailwind CSS, MIT) tinted with the accent (14, 10 and 20 percent), the glass layers are the accent itself at 8, 15 and 22 percent (rest, pointer over, pressed) and the hairlines are the accent at 25 and 45 percent. A change of the accent changes the whole look. In the light variant the surfaces are slate-100 to 400 tinted the same way and the accent is one shade deeper.
- The desktop is blurred behind the panel and behind the windows (the blur DWM does, Windows 10 version 1803 or later; the "blur behind" setting of the settings window turns it off). The panel is the theme's layered window and the existing blur-behind machinery of the program blurs it; its fill is the tinted panel color, by default 15 percent dense (85 percent transparent): the slider "Taskbar glass transparency" of the settings window (`Settings.PanelGlassTransparency`, 0 to 90 percent, only the panels: the windows keep their fill) sets it; the task buttons are layers of the accent over it.
- A window is not layered: `ModernBackdrop` makes its client area part of the frame (`DwmExtendFrameIntoClientArea`), sets the plain DWM blur on it (not the acrylic one, which stutters when the window is dragged) and the window's own fill is the tinted base at 72 percent. Where DWM refuses the blur the windows paint themselves opaque; with the setting off, or under another theme, nothing is blurred and the fills are opaque.

>>>>> lang=he
## הדגשה וטשטוש

- ההדגשה צובעת הכול: המשטחים הם slate-900, 950 ו-800 (Tailwind CSS, MIT) בגוון ההדגשה (14, 10 ו-20 אחוז), שכבות הזכוכית הן ההדגשה עצמה ב-8, 15 ו-22 אחוז (מנוחה, סמן מעל, לחוץ) והקווים הדקים הם ההדגשה ב-25 וב-45 אחוז. שינוי ההדגשה משנה את המראה כולו. בגוון הבהיר המשטחים הם slate-100 עד 400 בגוון באותו אופן וההדגשה עמוקה בגוון אחד.
- שולחן העבודה מטושטש מאחורי שורת המשימות ומאחורי החלונות (הטשטוש ש-DWM עושה, Windows 10 גרסה 1803 ואילך; ההגדרה "טשטוש מאחור" בחלון ההגדרות מכבה אותו). שורת המשימות היא החלון השכבתי של הערכה ומנגנון הטשטוש-מאחור הקיים של התוכנה מטשטש אותה; המילוי שלה הוא צבע השורה בגוון, כברירת מחדל צפוף ב-15 אחוז (שקוף ב-85 אחוז): המחוון "שקיפות הזכוכית של שורת המשימות" בחלון ההגדרות (`Settings.PanelGlassTransparency`, מ-0 עד 90 אחוז, רק השורות: החלונות שומרים על המילוי שלהם) קובע אותו; כפתורי המשימות הם שכבות של ההדגשה מעליה.
- חלון אינו שכבתי: `ModernBackdrop` הופך את אזור הלקוח שלו לחלק מהמסגרת (`DwmExtendFrameIntoClientArea`), מציב עליו את טשטוש DWM הפשוט (לא האקרילי, שמגמגם בגרירת החלון) והמילוי של החלון עצמו הוא הבסיס בגוון ב-72 אחוז. היכן ש-DWM מסרב לטשטוש החלונות מציירים את עצמם אטומים; כשההגדרה כבויה, או תחת ערכה אחרת, דבר אינו מטושטש והמילויים אטומים.

>>>>> lang=ru
## Акцент и размытие

- Акцент красит всё: поверхности - slate-900, 950 и 800 (Tailwind CSS, MIT) с оттенком акцента (14, 10 и 20 процентов), стеклянные слои - сам акцент на 8, 15 и 22 процента (покой, указатель сверху, нажатие), тонкие линии - акцент на 25 и 45 процентов. Смена акцента меняет весь вид. В светлом варианте поверхности - slate-100…400 с тем же оттенком, а акцент на тон глубже.
- Рабочий стол размыт за панелью и за окнами (размытие делает DWM, Windows 10 версии 1803 и новее; настройка «размытие за» в окне настроек выключает его). Панель - слоистое окно темы, и её размывает уже существующий механизм программы; её фон - оттенённый цвет панели, по умолчанию плотностью 15 процентов (прозрачность 85): его задаёт бегунок «Прозрачность стекла панелей» в окне настроек (`Settings.PanelGlassTransparency`, от 0 до 90 процентов, только у панелей: у окон свой фон); кнопки задач - слои акцента поверх него.
- Окно не слоистое: `ModernBackdrop` делает его клиентскую область частью рамки (`DwmExtendFrameIntoClientArea`), включает на нём простое размытие DWM (не акриловое, которое дёргается при перетаскивании окна), а собственный фон окна - оттенённая основа на 72 процента. Где DWM отказывает в размытии, окна рисуют себя непрозрачными; при выключенной настройке или под другой темой ничего не размывается и фоны непрозрачны.

