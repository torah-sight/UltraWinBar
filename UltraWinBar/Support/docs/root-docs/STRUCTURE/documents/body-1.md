>>>>> lang=en
## The documents

The README and the documents under `UltraWinBar/Support/docs` are written in English, Hebrew and Russian with [polydoc](https://github.com/ktav-lang/polydoc). Do not edit the generated files (`README.md`, `README.he.md`, `README.ru.md`, `CHANGELOG*.md` and the rest): edit the units under `root-docs/<DOCUMENT>/` (at the repository root for the README, in `UltraWinBar/Support/docs/root-docs/` for the others). A unit is a directory with `meta.js` and `body-1.md`; the body holds the text of every language behind `>>>>> lang=en`, `>>>>> lang=he` and `>>>>> lang=ru` lines, so one block, one feature, is translated and kept up to date by itself. A unit stays under 40 lines in each language (polydoc asks for more body parts beyond that).

Build the documents in `UltraWinBar/Support/docs` (Node 24 or later): `npm ci`, then `npm run docs:build` to write them and `npm run docs:check` to verify that the written files match the units. The `Docs` workflow (`.github/workflows/docs.yml`) runs the check on every push and pull request that touches the documents.
>>>>> lang=he
## המסמכים

ה-README והמסמכים שתחת `UltraWinBar/Support/docs` כתובים באנגלית, בעברית וברוסית באמצעות [polydoc](https://github.com/ktav-lang/polydoc). אין לערוך את הקבצים שנוצרו (`README.md`, `README.he.md`, `README.ru.md`, `CHANGELOG*.md` והשאר): יש לערוך את היחידות תחת `root-docs/<DOCUMENT>/` (בשורש המאגר ל-README, ב-`UltraWinBar/Support/docs/root-docs/` לאחרים). יחידה היא תיקייה עם `meta.js` ו-`body-1.md`; הגוף מחזיק את הטקסט של כל שפה אחרי השורות `>>>>> lang=en`, `>>>>> lang=he` ו-`>>>>> lang=ru`, כך שבלוק אחד, יכולת אחת, מתורגם ומתעדכן בפני עצמו. יחידה נשארת מתחת ל-40 שורות בכל שפה (מעבר לכך polydoc דורש עוד חלקי גוף).

בונים את המסמכים ב-`UltraWinBar/Support/docs` (Node 24 ומעלה): `npm ci`, ואחר כך `npm run docs:build` לכתיבתם ו-`npm run docs:check` לוודא שהקבצים שנכתבו תואמים ליחידות. תהליך `Docs` (`.github/workflows/docs.yml`) מריץ את הבדיקה בכל דחיפה ובקשת מיזוג שנוגעות במסמכים.
>>>>> lang=ru
## Документы

README и документы в `UltraWinBar/Support/docs` написаны на английском, иврите и русском с помощью [polydoc](https://github.com/ktav-lang/polydoc). Не правьте созданные файлы (`README.md`, `README.he.md`, `README.ru.md`, `CHANGELOG*.md` и остальные): правьте юниты в `root-docs/<ДОКУМЕНТ>/` (в корне репозитория для README, в `UltraWinBar/Support/docs/root-docs/` для остальных). Юнит - каталог с `meta.js` и `body-1.md`; в теле текст каждого языка стоит за строками `>>>>> lang=en`, `>>>>> lang=he` и `>>>>> lang=ru`, так что один блок, одну возможность, переводят и поддерживают отдельно. Юнит остаётся короче 40 строк на каждом языке (сверх этого polydoc требует больше частей тела).

Документы собирают в `UltraWinBar/Support/docs` (Node 24 и новее): `npm ci`, затем `npm run docs:build`, чтобы записать их, и `npm run docs:check`, чтобы убедиться, что записанные файлы соответствуют юнитам. Рабочий процесс `Docs` (`.github/workflows/docs.yml`) запускает проверку при каждом пуше и запросе на слияние, затрагивающих документы.
