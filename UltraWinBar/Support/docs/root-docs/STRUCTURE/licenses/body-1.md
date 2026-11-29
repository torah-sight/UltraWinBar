>>>>> lang=en
## The Licenses workflow

The `Licenses` workflow (`.github/workflows/licenses.yml`) checks the license of every restored package against `.github/licenses/policy.json`: the project is Apache-2.0, so only permissive licenses are listed, and a package that states its license as a file needs that file's SHA-256 pinned in the policy (a new package version with different license text fails until someone reads it and pins it). It starts only when a `.csproj`, `.props`, `.targets` or `packages.lock.json` file, the policy or the script changes in a push to `master` or a pull request, or by hand; `Check-Licenses.ps1 -SelfTest` checks the checker itself before each run.

>>>>> lang=he
## תהליך Licenses

תהליך `Licenses` (`.github/workflows/licenses.yml`) בודק את הרישיון של כל חבילה ששוחזרה מול `.github/licenses/policy.json`: הפרויקט הוא Apache-2.0, ולכן רק רישיונות מתירניים רשומים, וחבילה שמצהירה על רישיונה כקובץ דורשת שה-SHA-256 של אותו קובץ יהיה מקובע במדיניות (גרסת חבילה חדשה עם נוסח רישיון שונה נכשלת עד שמישהו קורא אותה ומקבע). הוא מתחיל רק כשקובץ `.csproj`, `.props`, `.targets` או `packages.lock.json`, המדיניות או הסקריפט משתנים בדחיפה אל `master` או בבקשת מיזוג, או ידנית; `Check-Licenses.ps1 -SelfTest` בודק את הבודק עצמו לפני כל הרצה.

>>>>> lang=ru
## Рабочий процесс Licenses

Рабочий процесс `Licenses` (`.github/workflows/licenses.yml`) проверяет лицензию каждого восстановленного пакета по `.github/licenses/policy.json`: проект под Apache-2.0, поэтому перечислены только разрешительные лицензии, а пакету, который указывает лицензию файлом, нужен закреплённый в политике SHA-256 этого файла (новая версия пакета с другим текстом лицензии падает, пока кто-нибудь не прочтёт его и не закрепит). Он запускается, только когда в пуше в `master` или в запросе на слияние меняется файл `.csproj`, `.props`, `.targets` или `packages.lock.json`, политика или скрипт, либо вручную; `Check-Licenses.ps1 -SelfTest` проверяет сам проверяющий перед каждым запуском.

