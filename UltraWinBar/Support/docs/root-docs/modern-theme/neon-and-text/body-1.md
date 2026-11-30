>>>>> lang=en
## Neon, text and corners

- Neon: the accent color as a one-pixel border, and two rings of it at 25 and 12 percent outside the border, shown only on focus (buttons, boxes, drop-downs), on a checked box and on the slider's thumb under the pointer. The active task has a bar of the accent along its foot, and the panel a hairline of it on the side that faces the desktop.
- Text: slate-200, muted slate-400, faint slate-500; dark slate-950 on an accent-colored fill. The check keeps the text readable on the tinted surfaces of every accent. The light variant has dark text, and its panel text is semibold, because text on a layered panel has no ClearType. The panel's text (the task labels and the clock) has a thin sharp outline opposite to its color all around the letters, so that it does not dissolve into the glass over a desktop of its own color: the brush `PanelTextShadow` (slate-950 at 70 percent under the light text, near white under the dark text of the light variant) is set by the theme, and `ShadowText` draws the outline of the letters under the text with a pen 1.5 pixels thick (no blur and no bitmap effect: a layered window renders those on the processor).
- Corners: 6 pixels for buttons and fields, 8 for cards, lists and trees (Tailwind `rounded-md` and `rounded-lg`).
- The window title bar is dark through DWM (`DWMWA_USE_IMMERSIVE_DARK_MODE`) in the dark variant, set by `ModernTheme.Track` on every window of the program while the theme is chosen; DWM draws it, so it costs nothing. The calendar has a title bar of its own (the style `OwnTitleWindow`).

>>>>> lang=he
## ניאון, טקסט ופינות

- ניאון: צבע ההדגשה כגבול של פיקסל אחד, ושתי טבעות שלו ב-25 וב-12 אחוז מחוץ לגבול, מוצגות רק במיקוד (כפתורים, תיבות, רשימות נפתחות), בתיבה מסומנת ובאגודל המחוון תחת הסמן. למשימה הפעילה פס בצבע ההדגשה לאורך תחתיתה, ולשורת המשימות קו דק ממנו בצד הפונה לשולחן העבודה.
- טקסט: slate-200, עמום slate-400, חלש slate-500; slate-950 כהה על מילוי בצבע ההדגשה. הבדיקה שומרת שהטקסט יישאר קריא על המשטחים בגוון של כל ההדגשות. בגוון הבהיר הטקסט כהה, וטקסט השורה בו חצי-מודגש, כי לטקסט על שורה שכבתית אין ClearType. לטקסט השורה (תוויות המשימות והשעון) יש מתאר דק וחד בצבע ההפוך לצבעו סביב האותיות, כדי שלא יימוס בזכוכית מעל שולחן עבודה בצבעו: המברשת `PanelTextShadow` (slate-950 ב-70 אחוז מתחת לטקסט הבהיר, כמעט לבן מתחת לטקסט הכהה של הגוון הבהיר) נקבעת בידי הערכה, ו-`ShadowText` מצייר את מתאר האותיות מתחת לטקסט בעט בעובי 1.5 פיקסל (בלי טשטוש ובלי אפקט מפת סיביות: חלון שכבתי מעבד אותם במעבד).
- פינות: 6 פיקסלים לכפתורים ולשדות, 8 לכרטיסים, רשימות ועצים (`rounded-md` ו-`rounded-lg` של Tailwind).
- כותרת החלון כהה דרך DWM (`DWMWA_USE_IMMERSIVE_DARK_MODE`) בגוון הכהה, מוגדרת על ידי `ModernTheme.Track` בכל חלון של התוכנה כל עוד הערכה נבחרה; DWM מצייר אותה, ולכן היא אינה עולה דבר. ללוח יש כותרת משלו (הסגנון `OwnTitleWindow`).

>>>>> lang=ru
## Неон, текст и углы

- Неон: цвет акцента как граница в один пиксель и два кольца его на 25 и 12 процентов за границей, показываются только в фокусе (кнопки, поля, выпадающие списки), у отмеченного флажка и у бегунка ползунка под указателем. У активной задачи полоса акцента вдоль основания, а у панели - тонкая линия акцента на стороне, обращённой к рабочему столу.
- Текст: slate-200, приглушённый slate-400, слабый slate-500; тёмный slate-950 на заливке цвета акцента. Проверка следит, чтобы текст оставался читаемым на оттенённых поверхностях каждого акцента. В светлом варианте текст тёмный, а текст панели полужирный, потому что у текста на слоистой панели нет ClearType. У текста панели (подписи задач и часы) есть тонкий резкий контур противоположного цвета вокруг букв, чтобы он не растворялся в стекле над рабочим столом своего цвета: кисть `PanelTextShadow` (slate-950 на 70 процентов под светлым текстом, почти белая под тёмным текстом светлого варианта) задаёт тема, а `ShadowText` рисует контур букв под текстом пером толщиной 1,5 пикселя (без размытия и без растрового эффекта: слоистое окно обрабатывает их процессором).
- Углы: 6 пикселей у кнопок и полей, 8 у карточек, списков и деревьев (Tailwind `rounded-md` и `rounded-lg`).
- Строка заголовка окна в тёмном варианте тёмная через DWM (`DWMWA_USE_IMMERSIVE_DARK_MODE`), её ставит `ModernTheme.Track` на каждом окне программы, пока выбрана тема; рисует её DWM, поэтому она ничего не стоит. У календаря своя строка заголовка (стиль `OwnTitleWindow`).

