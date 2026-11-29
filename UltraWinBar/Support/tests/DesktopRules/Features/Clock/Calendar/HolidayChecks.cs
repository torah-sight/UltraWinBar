using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UltraWinBar.Utilities;

// The festivals, fasts and Rosh Chodesh by date, and the molad of every month.
internal static class HolidayChecks
{
    private static readonly HebrewCalendar Calendar = new HebrewCalendar();

    // The days an independent reference calendar does not know; they are checked by date below.
    private static readonly string[] Modern = { "YomHashoah", "YomHazikaron", "YomHaatzmaut", "YomYerushalayim" };

    internal static void Run(string[] args, System.IO.DirectoryInfo repositoryRoot)
    {
        CheckWholeYears();
        CheckModernDays();
        CheckFirstborn();
        CheckSpecialShabbatot();
        CheckMourning();
        CheckBirkatHachama();
        CheckHallel();
        CheckMevarchim();
        CheckDafYomi();
        CheckNames();
        CheckMolad();
    }

    private static string Group(string key) => key switch
    {
        "CholHamoedSukkot" or "HoshanaRabba" => "Sukkot",
        "CholHamoedPesach" => "Pesach",
        _ => key,
    };

    // The days of a year as "Group@first day+days", the first day counted from Rosh Hashana.
    private static string Tokens(Dictionary<string, SortedSet<int>> offsets)
    {
        var tokens = new List<(int Start, string Group, int Length)>();
        foreach (var (group, set) in offsets)
        {
            int start = -1, previous = -2;
            foreach (int offset in set)
            {
                if (offset != previous + 1)
                {
                    if (start >= 0) tokens.Add((start, group, previous - start + 1));
                    start = offset;
                }
                previous = offset;
            }
            tokens.Add((start, group, previous - start + 1));
        }
        return string.Join(" ", tokens.OrderBy(token => token.Start).ThenBy(token => token.Group, StringComparer.Ordinal)
            .Select(token => $"{token.Group}@{token.Start}+{token.Length}"));
    }

    private static void CheckWholeYears()
    {
        // One whole year of each of the 14 kinds, in the diaspora and in Israel, as an independent calendar (pyluach,
        // MIT, used only as a reference for the expected values) knows its festivals, fasts and Rosh Chodesh. A festival
        // of several days is one entry whatever the day of it is (Sukkot with its Chol HaMoed and Hoshana Rabba).
        var wholeYears = new (int Year, bool Israel, string Expected)[]
        {
            (5780, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 FastOfEsther@161+1 Purim@162+1 ShushanPurim@163+1 RoshChodesh@178+1 Pesach@192+8 RoshChodesh@207+2 PesachSheni@221+1 LagBaomer@225+1 RoshChodesh@237+1 Shavuot@242+2 RoshChodesh@266+2 FastOfTammuz@283+1 RoshChodesh@296+1 TishaBeav@304+1 TuBeav@310+1 RoshChodesh@325+2"),
            (5780, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 FastOfEsther@161+1 Purim@162+1 ShushanPurim@163+1 RoshChodesh@178+1 Pesach@192+7 RoshChodesh@207+2 PesachSheni@221+1 LagBaomer@225+1 RoshChodesh@237+1 Shavuot@242+1 RoshChodesh@266+2 FastOfTammuz@283+1 RoshChodesh@296+1 TishaBeav@304+1 TuBeav@310+1 RoshChodesh@325+2"),
            (5781, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 FastOfEsther@159+1 Purim@160+1 ShushanPurim@161+1 RoshChodesh@176+1 Pesach@190+8 RoshChodesh@205+2 PesachSheni@219+1 LagBaomer@223+1 RoshChodesh@235+1 Shavuot@240+2 RoshChodesh@264+2 FastOfTammuz@281+1 RoshChodesh@294+1 TishaBeav@302+1 TuBeav@308+1 RoshChodesh@323+2"),
            (5781, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 FastOfEsther@159+1 Purim@160+1 ShushanPurim@161+1 RoshChodesh@176+1 Pesach@190+7 RoshChodesh@205+2 PesachSheni@219+1 LagBaomer@223+1 RoshChodesh@235+1 Shavuot@240+1 RoshChodesh@264+2 FastOfTammuz@281+1 RoshChodesh@294+1 TishaBeav@302+1 TuBeav@308+1 RoshChodesh@323+2"),
            (5782, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+2 FastOfTevet@98+1 RoshChodesh@118+1 TuBishvat@132+1 RoshChodesh@147+2 PurimKatan@161+1 RoshChodesh@177+2 FastOfEsther@190+1 Purim@191+1 ShushanPurim@192+1 RoshChodesh@207+1 Pesach@221+8 RoshChodesh@236+2 PesachSheni@250+1 LagBaomer@254+1 RoshChodesh@266+1 Shavuot@271+2 RoshChodesh@295+2 FastOfTammuz@313+1 RoshChodesh@325+1 TishaBeav@334+1 TuBeav@339+1 RoshChodesh@354+2"),
            (5782, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+2 FastOfTevet@98+1 RoshChodesh@118+1 TuBishvat@132+1 RoshChodesh@147+2 PurimKatan@161+1 RoshChodesh@177+2 FastOfEsther@190+1 Purim@191+1 ShushanPurim@192+1 RoshChodesh@207+1 Pesach@221+7 RoshChodesh@236+2 PesachSheni@250+1 LagBaomer@254+1 RoshChodesh@266+1 Shavuot@271+1 RoshChodesh@295+2 FastOfTammuz@313+1 RoshChodesh@325+1 TishaBeav@334+1 TuBeav@339+1 RoshChodesh@354+2"),
            (5784, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 PurimKatan@160+1 RoshChodesh@176+2 FastOfEsther@187+1 Purim@190+1 ShushanPurim@191+1 RoshChodesh@206+1 Pesach@220+8 RoshChodesh@235+2 PesachSheni@249+1 LagBaomer@253+1 RoshChodesh@265+1 Shavuot@270+2 RoshChodesh@294+2 FastOfTammuz@311+1 RoshChodesh@324+1 TishaBeav@332+1 TuBeav@338+1 RoshChodesh@353+2"),
            (5784, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 PurimKatan@160+1 RoshChodesh@176+2 FastOfEsther@187+1 Purim@190+1 ShushanPurim@191+1 RoshChodesh@206+1 Pesach@220+7 RoshChodesh@235+2 PesachSheni@249+1 LagBaomer@253+1 RoshChodesh@265+1 Shavuot@270+1 RoshChodesh@294+2 FastOfTammuz@311+1 RoshChodesh@324+1 TishaBeav@332+1 TuBeav@338+1 RoshChodesh@353+2"),
            (5785, false, "RoshHashana@0+2 FastOfGedaliah@3+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 FastOfEsther@161+1 Purim@162+1 ShushanPurim@163+1 RoshChodesh@178+1 Pesach@192+8 RoshChodesh@207+2 PesachSheni@221+1 LagBaomer@225+1 RoshChodesh@237+1 Shavuot@242+2 RoshChodesh@266+2 FastOfTammuz@283+1 RoshChodesh@296+1 TishaBeav@304+1 TuBeav@310+1 RoshChodesh@325+2"),
            (5785, true, "RoshHashana@0+2 FastOfGedaliah@3+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 FastOfEsther@161+1 Purim@162+1 ShushanPurim@163+1 RoshChodesh@178+1 Pesach@192+7 RoshChodesh@207+2 PesachSheni@221+1 LagBaomer@225+1 RoshChodesh@237+1 Shavuot@242+1 RoshChodesh@266+2 FastOfTammuz@283+1 RoshChodesh@296+1 TishaBeav@304+1 TuBeav@310+1 RoshChodesh@325+2"),
            (5786, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+2 FastOfTevet@98+1 RoshChodesh@118+1 TuBishvat@132+1 RoshChodesh@147+2 FastOfEsther@160+1 Purim@161+1 ShushanPurim@162+1 RoshChodesh@177+1 Pesach@191+8 RoshChodesh@206+2 PesachSheni@220+1 LagBaomer@224+1 RoshChodesh@236+1 Shavuot@241+2 RoshChodesh@265+2 FastOfTammuz@282+1 RoshChodesh@295+1 TishaBeav@303+1 TuBeav@309+1 RoshChodesh@324+2"),
            (5786, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+2 FastOfTevet@98+1 RoshChodesh@118+1 TuBishvat@132+1 RoshChodesh@147+2 FastOfEsther@160+1 Purim@161+1 ShushanPurim@162+1 RoshChodesh@177+1 Pesach@191+7 RoshChodesh@206+2 PesachSheni@220+1 LagBaomer@224+1 RoshChodesh@236+1 Shavuot@241+1 RoshChodesh@265+2 FastOfTammuz@282+1 RoshChodesh@295+1 TishaBeav@303+1 TuBeav@309+1 RoshChodesh@324+2"),
            (5787, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 PurimKatan@162+1 RoshChodesh@178+2 FastOfEsther@191+1 Purim@192+1 ShushanPurim@193+1 RoshChodesh@208+1 Pesach@222+8 RoshChodesh@237+2 PesachSheni@251+1 LagBaomer@255+1 RoshChodesh@267+1 Shavuot@272+2 RoshChodesh@296+2 FastOfTammuz@313+1 RoshChodesh@326+1 TishaBeav@334+1 TuBeav@340+1 RoshChodesh@355+2"),
            (5787, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 PurimKatan@162+1 RoshChodesh@178+2 FastOfEsther@191+1 Purim@192+1 ShushanPurim@193+1 RoshChodesh@208+1 Pesach@222+7 RoshChodesh@237+2 PesachSheni@251+1 LagBaomer@255+1 RoshChodesh@267+1 Shavuot@272+1 RoshChodesh@296+2 FastOfTammuz@313+1 RoshChodesh@326+1 TishaBeav@334+1 TuBeav@340+1 RoshChodesh@355+2"),
            (5788, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 FastOfEsther@159+1 Purim@162+1 ShushanPurim@163+1 RoshChodesh@178+1 Pesach@192+8 RoshChodesh@207+2 PesachSheni@221+1 LagBaomer@225+1 RoshChodesh@237+1 Shavuot@242+2 RoshChodesh@266+2 FastOfTammuz@283+1 RoshChodesh@296+1 TishaBeav@304+1 TuBeav@310+1 RoshChodesh@325+2"),
            (5788, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 FastOfEsther@159+1 Purim@162+1 ShushanPurim@163+1 RoshChodesh@178+1 Pesach@192+7 RoshChodesh@207+2 PesachSheni@221+1 LagBaomer@225+1 RoshChodesh@237+1 Shavuot@242+1 RoshChodesh@266+2 FastOfTammuz@283+1 RoshChodesh@296+1 TishaBeav@304+1 TuBeav@310+1 RoshChodesh@325+2"),
            (5789, false, "RoshHashana@0+2 FastOfGedaliah@3+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+2 FastOfTevet@98+1 RoshChodesh@118+1 TuBishvat@132+1 RoshChodesh@147+2 FastOfEsther@160+1 Purim@161+1 ShushanPurim@162+1 RoshChodesh@177+1 Pesach@191+8 RoshChodesh@206+2 PesachSheni@220+1 LagBaomer@224+1 RoshChodesh@236+1 Shavuot@241+2 RoshChodesh@265+2 FastOfTammuz@283+1 RoshChodesh@295+1 TishaBeav@304+1 TuBeav@309+1 RoshChodesh@324+2"),
            (5789, true, "RoshHashana@0+2 FastOfGedaliah@3+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+2 FastOfTevet@98+1 RoshChodesh@118+1 TuBishvat@132+1 RoshChodesh@147+2 FastOfEsther@160+1 Purim@161+1 ShushanPurim@162+1 RoshChodesh@177+1 Pesach@191+7 RoshChodesh@206+2 PesachSheni@220+1 LagBaomer@224+1 RoshChodesh@236+1 Shavuot@241+1 RoshChodesh@265+2 FastOfTammuz@283+1 RoshChodesh@295+1 TishaBeav@304+1 TuBeav@309+1 RoshChodesh@324+2"),
            (5790, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 PurimKatan@160+1 RoshChodesh@176+2 FastOfEsther@189+1 Purim@190+1 ShushanPurim@191+1 RoshChodesh@206+1 Pesach@220+8 RoshChodesh@235+2 PesachSheni@249+1 LagBaomer@253+1 RoshChodesh@265+1 Shavuot@270+2 RoshChodesh@294+2 FastOfTammuz@311+1 RoshChodesh@324+1 TishaBeav@332+1 TuBeav@338+1 RoshChodesh@353+2"),
            (5790, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 PurimKatan@160+1 RoshChodesh@176+2 FastOfEsther@189+1 Purim@190+1 ShushanPurim@191+1 RoshChodesh@206+1 Pesach@220+7 RoshChodesh@235+2 PesachSheni@249+1 LagBaomer@253+1 RoshChodesh@265+1 Shavuot@270+1 RoshChodesh@294+2 FastOfTammuz@311+1 RoshChodesh@324+1 TishaBeav@332+1 TuBeav@338+1 RoshChodesh@353+2"),
            (5795, false, "RoshHashana@0+2 FastOfGedaliah@3+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 PurimKatan@162+1 RoshChodesh@178+2 FastOfEsther@189+1 Purim@192+1 ShushanPurim@193+1 RoshChodesh@208+1 Pesach@222+8 RoshChodesh@237+2 PesachSheni@251+1 LagBaomer@255+1 RoshChodesh@267+1 Shavuot@272+2 RoshChodesh@296+2 FastOfTammuz@313+1 RoshChodesh@326+1 TishaBeav@334+1 TuBeav@340+1 RoshChodesh@355+2"),
            (5795, true, "RoshHashana@0+2 FastOfGedaliah@3+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 PurimKatan@162+1 RoshChodesh@178+2 FastOfEsther@189+1 Purim@192+1 ShushanPurim@193+1 RoshChodesh@208+1 Pesach@222+7 RoshChodesh@237+2 PesachSheni@251+1 LagBaomer@255+1 RoshChodesh@267+1 Shavuot@272+1 RoshChodesh@296+2 FastOfTammuz@313+1 RoshChodesh@326+1 TishaBeav@334+1 TuBeav@340+1 RoshChodesh@355+2"),
            (5797, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 FastOfEsther@157+1 Purim@160+1 ShushanPurim@161+1 RoshChodesh@176+1 Pesach@190+8 RoshChodesh@205+2 PesachSheni@219+1 LagBaomer@223+1 RoshChodesh@235+1 Shavuot@240+2 RoshChodesh@264+2 FastOfTammuz@281+1 RoshChodesh@294+1 TishaBeav@302+1 TuBeav@308+1 RoshChodesh@323+2"),
            (5797, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 FastOfEsther@157+1 Purim@160+1 ShushanPurim@161+1 RoshChodesh@176+1 Pesach@190+7 RoshChodesh@205+2 PesachSheni@219+1 LagBaomer@223+1 RoshChodesh@235+1 Shavuot@240+1 RoshChodesh@264+2 FastOfTammuz@281+1 RoshChodesh@294+1 TishaBeav@302+1 TuBeav@308+1 RoshChodesh@323+2"),
            (5803, false, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 PurimKatan@162+1 RoshChodesh@178+2 FastOfEsther@191+1 Purim@192+1 ShushanPurim@193+1 RoshChodesh@208+1 Pesach@222+8 RoshChodesh@237+2 PesachSheni@251+1 LagBaomer@255+1 RoshChodesh@267+1 Shavuot@272+2 RoshChodesh@296+2 FastOfTammuz@314+1 RoshChodesh@326+1 TishaBeav@335+1 TuBeav@340+1 RoshChodesh@355+2"),
            (5803, true, "RoshHashana@0+2 FastOfGedaliah@2+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+2 Hanukkah@84+8 RoshChodesh@89+2 FastOfTevet@99+1 RoshChodesh@119+1 TuBishvat@133+1 RoshChodesh@148+2 PurimKatan@162+1 RoshChodesh@178+2 FastOfEsther@191+1 Purim@192+1 ShushanPurim@193+1 RoshChodesh@208+1 Pesach@222+7 RoshChodesh@237+2 PesachSheni@251+1 LagBaomer@255+1 RoshChodesh@267+1 Shavuot@272+1 RoshChodesh@296+2 FastOfTammuz@314+1 RoshChodesh@326+1 TishaBeav@335+1 TuBeav@340+1 RoshChodesh@355+2"),
            (5812, false, "RoshHashana@0+2 FastOfGedaliah@3+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 SimchatTorah@22+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 PurimKatan@160+1 RoshChodesh@176+2 FastOfEsther@189+1 Purim@190+1 ShushanPurim@191+1 RoshChodesh@206+1 Pesach@220+8 RoshChodesh@235+2 PesachSheni@249+1 LagBaomer@253+1 RoshChodesh@265+1 Shavuot@270+2 RoshChodesh@294+2 FastOfTammuz@311+1 RoshChodesh@324+1 TishaBeav@332+1 TuBeav@338+1 RoshChodesh@353+2"),
            (5812, true, "RoshHashana@0+2 FastOfGedaliah@3+1 YomKippur@9+1 Sukkot@14+7 SheminiAtzeret@21+1 RoshChodesh@29+2 RoshChodesh@59+1 Hanukkah@83+8 RoshChodesh@88+1 FastOfTevet@97+1 RoshChodesh@117+1 TuBishvat@131+1 RoshChodesh@146+2 PurimKatan@160+1 RoshChodesh@176+2 FastOfEsther@189+1 Purim@190+1 ShushanPurim@191+1 RoshChodesh@206+1 Pesach@220+7 RoshChodesh@235+2 PesachSheni@249+1 LagBaomer@253+1 RoshChodesh@265+1 Shavuot@270+1 RoshChodesh@294+2 FastOfTammuz@311+1 RoshChodesh@324+1 TishaBeav@332+1 TuBeav@338+1 RoshChodesh@353+2"),
        };
        foreach (var (year, israel, expected) in wholeYears)
        {
            DateTime start = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0), end = Calendar.ToDateTime(year + 1, 1, 1, 0, 0, 0, 0);
            var offsets = new Dictionary<string, SortedSet<int>>();
            for (DateTime day = start; day < end; day = day.AddDays(1))
            {
                foreach (var item in JewishCalendar.Days(day, israel))
                {
                    string group = Group(item.Key);
                    if (Modern.Contains(group) || group == "FastOfFirstborn" || israel && group == "SimchatTorah") continue;
                    if (!offsets.TryGetValue(group, out var set)) offsets[group] = set = new SortedSet<int>();
                    set.Add((day - start).Days);
                }
            }
            string actual = Tokens(offsets);
            if (actual != expected) throw new Exception($"{year} ({(israel ? "Israel" : "diaspora")}): expected\n{expected}\ngot\n{actual}");
        }
        Console.WriteLine($"PASS: {wholeYears.Length} whole years (every kind of year, diaspora and Israel) have the festivals, fasts and Rosh Chodesh the reference calendar has.");

        // The days one day's list must carry: day numbers, the end of the festivals and the Israeli second days.
        DateTime Gregorian(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var pesachDiaspora = JewishCalendar.Days(Gregorian("2026-04-09"), false).Single();
        var pesachIsrael = JewishCalendar.Days(Gregorian("2026-04-09"), true);
        if (pesachDiaspora.Key != "Pesach" || pesachDiaspora.Number != 8 || pesachDiaspora.Count != 8 || !pesachDiaspora.IsYomTov || !pesachDiaspora.IsLast)
            throw new Exception("The eighth day of Pesach, 22 Nisan 5786, is a festival in the diaspora.");
        if (pesachIsrael.Count != 0) throw new Exception("22 Nisan 5786 is an ordinary day in Israel.");
        var middle = JewishCalendar.Days(Gregorian("2026-04-05"), true).Single();
        if (middle.Key != "CholHamoedPesach" || middle.Kind != DayKind.CholHamoed || middle.Number != 4 || middle.Count != 7 || middle.IsYomTov)
            throw new Exception("18 Nisan 5786 is Chol HaMoed, day 4 of 7 in Israel.");
        var simchat = JewishCalendar.Days(Gregorian("2025-10-14"), true).Select(item => item.Key).ToArray();
        if (!simchat.SequenceEqual(new[] { "SheminiAtzeret", "SimchatTorah" }) || JewishCalendar.Days(Gregorian("2025-10-15"), false).Single().Key != "SimchatTorah")
            throw new Exception("Shemini Atzeret and Simchat Torah are one day in Israel, two in the diaspora.");
        var hanukkah = JewishCalendar.Days(Gregorian("2025-12-22"), false).Single(item => item.Key == "Hanukkah");
        if (hanukkah.Number != 8 || !hanukkah.IsLast || hanukkah.Kind != DayKind.Minor) throw new Exception("22 December 2025 is the eighth day of Hanukkah.");
        // 22 December 2025 is 2 Tevet 5786, the eighth day because Kislev has 30 days that year; Rosh Chodesh runs on beside it.
        var roshChodesh = JewishCalendar.Days(Gregorian("2025-12-21"), false).Single(item => item.Key == "RoshChodesh");
        if (roshChodesh.Number != 2 || roshChodesh.Count != 2 || roshChodesh.Month != 4 || roshChodesh.LeapYear) throw new Exception("21 December 2025 is the second day of Rosh Chodesh Tevet.");
        // Fasts moved off the Shabbat: 9 Av 5785 was Shabbat, 2 August 2025, so the fast is the Sunday after.
        if (JewishCalendar.Days(Gregorian("2025-08-02"), false).Any(item => item.Key == "TishaBeav") ||
            JewishCalendar.Days(Gregorian("2025-08-03"), false).Single(item => item.Key == "TishaBeav").Kind != DayKind.Fast)
            throw new Exception("Tisha B'Av that falls on Shabbat is fasted on Sunday.");
        // No day of an out of range date.
        if (JewishCalendar.Days(new DateTime(1500, 1, 1), false).Count != 0 || JewishCalendar.Days(new DateTime(2300, 1, 1), false).Count != 0)
            throw new Exception("A date outside the Hebrew calendar has no special days.");
        // The time of day does not matter.
        if (JewishCalendar.Days(Gregorian("2025-12-22").AddHours(23), false).Single().Key != "Hanukkah")
            throw new Exception("The time of day must not matter.");
        Console.WriteLine("PASS: day numbers, Israeli and diaspora second days, Chol HaMoed, Hanukkah across the turn of the month, a fast moved off Shabbat, Rosh Chodesh of two days, and the range are right.");
    }

    // The modern days and their moves, from the law of Israel: Yom HaShoah is on the Thursday before when the 27th of Nisan is
    // a Friday and on the Monday after when it is a Sunday; Yom HaAtzmaut is the 5th of Iyar, on the Thursday before when
    // that is Friday or Shabbat and (from 5764) on the Tuesday after when that is a Monday; Yom HaZikaron is the day before it.
    private static void CheckModernDays()
    {
        var modern = new (string Date, string Key)[]
        {
            ("2014-04-28", "YomHashoah"), ("2018-04-12", "YomHashoah"), ("2024-05-06", "YomHashoah"), ("2025-04-24", "YomHashoah"), ("2026-04-14", "YomHashoah"),
            ("2018-04-18", "YomHazikaron"), ("2018-04-19", "YomHaatzmaut"), ("2021-04-14", "YomHazikaron"), ("2021-04-15", "YomHaatzmaut"),
            ("2022-05-04", "YomHazikaron"), ("2022-05-05", "YomHaatzmaut"), ("2024-05-13", "YomHazikaron"), ("2024-05-14", "YomHaatzmaut"),
            ("2025-04-30", "YomHazikaron"), ("2025-05-01", "YomHaatzmaut"), ("2026-04-21", "YomHazikaron"), ("2026-04-22", "YomHaatzmaut"),
            ("2024-06-05", "YomYerushalayim"), ("2025-05-26", "YomYerushalayim"),
        };
        foreach (var (date, key) in modern)
        {
            var found = JewishCalendar.Days(DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture), true).Where(item => item.Key == key).ToArray();
            if (found.Length != 1 || found[0].Kind != DayKind.Minor) throw new Exception($"{date} is {key}.");
        }
        // They begin in the years of the law: Yom HaAtzmaut and Yom HaZikaron in 5709 (1949; 5 Iyar 5708 was the Declaration itself,
        // Friday 14 May 1948), Yom HaShoah in 5711 (1951), Yom Yerushalayim in 5727 (7 June 1967); and the move of Yom HaAtzmaut from a
        // Monday to the Tuesday is of 5764 (2004), before it the day stayed on the Monday (12 May 1997).
        bool Has(string date, string key) =>
            JewishCalendar.Days(DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture), true).Any(item => item.Key == key);
        if (Has("1948-05-13", "YomHazikaron") || Has("1948-05-13", "YomHaatzmaut") || Has("1948-05-14", "YomHaatzmaut") ||
            !Has("1949-05-03", "YomHazikaron") || !Has("1949-05-04", "YomHaatzmaut") ||
            Has("1950-04-14", "YomHashoah") || Has("1950-04-13", "YomHashoah") || !Has("1951-05-03", "YomHashoah") ||
            Has("1966-05-18", "YomYerushalayim") || !Has("1967-06-07", "YomYerushalayim") ||
            !Has("1997-05-11", "YomHazikaron") || !Has("1997-05-12", "YomHaatzmaut") || Has("1997-05-13", "YomHaatzmaut") ||
            !Has("2004-04-26", "YomHazikaron") || !Has("2004-04-27", "YomHaatzmaut") || Has("2004-04-26", "YomHaatzmaut"))
            throw new Exception("The modern days begin in the years of the law, and the Monday move of Yom HaAtzmaut in 5764.");
        // Each of them comes once a year, from 5727 to 5900. Yom HaShoah is never on a Friday, Shabbat or Sunday, Yom
        // HaAtzmaut never on a Friday or Shabbat (nor on a Monday from 5764), Yom HaZikaron never on a Friday or Shabbat.
        for (int year = 5727; year <= 5900; year++)
        {
            var counts = new Dictionary<string, List<DateTime>>();
            for (DateTime day = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0); day < Calendar.ToDateTime(year + 1, 1, 1, 0, 0, 0, 0); day = day.AddDays(1))
                foreach (var item in JewishCalendar.Days(day, true).Where(item => Modern.Contains(item.Key)))
                {
                    if (!counts.TryGetValue(item.Key, out var list)) counts[item.Key] = list = new List<DateTime>();
                    list.Add(day);
                }
            foreach (string key in Modern)
            {
                int times = counts.TryGetValue(key, out var found) ? found.Count : 0;
                if (times != 1) throw new Exception($"{year}: {key} must come once, came {times} times.");
            }
            DayOfWeek Of(string key) => counts[key][0].DayOfWeek;
            if (Of("YomHashoah") == DayOfWeek.Friday || Of("YomHashoah") == DayOfWeek.Saturday || Of("YomHashoah") == DayOfWeek.Sunday ||
                Of("YomHaatzmaut") == DayOfWeek.Friday || Of("YomHaatzmaut") == DayOfWeek.Saturday || Of("YomHaatzmaut") == DayOfWeek.Monday && year >= 5764 ||
                Of("YomHazikaron") == DayOfWeek.Friday || Of("YomHazikaron") == DayOfWeek.Saturday ||
                (counts["YomHaatzmaut"][0] - counts["YomHazikaron"][0]).Days != 1)
                throw new Exception($"{year}: the modern days are on days the law does not allow.");
        }
        Console.WriteLine($"PASS: {modern.Length} modern days by date, the years they begin in, and in 174 years each comes once, on a weekday the law allows, Yom HaZikaron the day before Yom HaAtzmaut.");
    }

    // The fast of the firstborn (the reference calendar does not know it): 14 Nisan, the Thursday before (12 Nisan) when that is Shabbat.
    private static void CheckFirstborn()
    {
        DateTime Gregorian(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        bool Fasts(string date, bool israel) => JewishCalendar.Days(Gregorian(date), israel).Any(item => item.Key == "FastOfFirstborn" && item.Kind == DayKind.Fast);
        // Pesach 5786 began on Thursday 2 April 2026 (the eve, Wednesday 1 April); 5785 on Sunday 13 April 2025 (the eve was Shabbat).
        if (!Fasts("2026-04-01", false) || !Fasts("2026-04-01", true) || Fasts("2026-03-31", false) || Fasts("2025-04-12", false) || !Fasts("2025-04-10", false) || Fasts("2025-04-11", false))
            throw new Exception("The fast of the firstborn is on the eve of Pesach, on the Thursday before when the eve is Shabbat.");
        for (int year = 5700; year <= 5900; year++)
        {
            var fasts = new List<DateTime>();
            for (DateTime day = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0); day < Calendar.ToDateTime(year + 1, 1, 1, 0, 0, 0, 0); day = day.AddDays(1))
                if (JewishCalendar.Days(day, false).Any(item => item.Key == "FastOfFirstborn")) fasts.Add(day);
            // Nisan is the 7th month of a plain year of the .NET calendar and the 8th of a leap one.
            DateTime eve = Calendar.ToDateTime(year, Calendar.IsLeapYear(year) ? 8 : 7, 14, 0, 0, 0, 0);
            DateTime expected = eve.DayOfWeek == DayOfWeek.Saturday ? eve.AddDays(-2) : eve;
            if (fasts.Count != 1 || fasts[0] != expected || expected.DayOfWeek == DayOfWeek.Saturday)
                throw new Exception($"{year}: the fast of the firstborn must come once, on {expected:yyyy-MM-dd}, not {string.Join(", ", fasts.Select(day => day.ToString("yyyy-MM-dd")))}.");
        }
        Console.WriteLine("PASS: the fast of the firstborn comes once in each of 201 years, on the eve of Pesach or the Thursday before it.");
    }

    // Bein HaMetzarim. The dates are pyluach's: in 5786 17 Tammuz is Thursday 2 July 2026, 1 Av 15 July, 9 Av 23 July; in
    // 5782 17 Tammuz was Shabbat 16 July 2022, 1 Av 29 July, 9 Av Shabbat 6 August, so the fast was on 10 Av, 7 August.
    private static void CheckMourning()
    {
        DateTime Gregorian(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var expected = new (string Date, Mourning Mourning)[]
        {
            ("2026-07-01", Mourning.None), ("2026-07-02", Mourning.ThreeWeeks), ("2026-07-14", Mourning.ThreeWeeks),
            ("2026-07-15", Mourning.NineDays), ("2026-07-23", Mourning.NineDays), ("2026-07-24", Mourning.None),
            ("2022-07-15", Mourning.None), ("2022-07-16", Mourning.ThreeWeeks), ("2022-07-28", Mourning.ThreeWeeks),
            ("2022-07-29", Mourning.NineDays), ("2022-08-06", Mourning.NineDays), ("2022-08-07", Mourning.NineDays),
            ("2022-08-08", Mourning.None), ("2026-11-28", Mourning.None),
        };
        foreach (var (date, mourning) in expected)
            if (JewishCalendar.MourningOf(Gregorian(date)) != mourning)
                throw new Exception($"{date}: expected {mourning}, got {JewishCalendar.MourningOf(Gregorian(date))}.");
        // Every year: 22 days from 17 Tammuz to 9 Av, of them 9 from 1 Av, and one more when 9 Av is Shabbat.
        for (int year = 5700; year <= 5900; year++)
        {
            int threeWeeks = 0, nineDays = 0;
            for (DateTime day = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0); day < Calendar.ToDateTime(year + 1, 1, 1, 0, 0, 0, 0); day = day.AddDays(1))
            {
                Mourning mourning = JewishCalendar.MourningOf(day);
                if (mourning != Mourning.None) threeWeeks++;
                if (mourning == Mourning.NineDays) nineDays++;
            }
            // Av is the 11th month of a plain year of the .NET calendar and the 12th of a leap one.
            bool moved = Calendar.ToDateTime(year, Calendar.IsLeapYear(year) ? 12 : 11, 9, 0, 0, 0, 0).DayOfWeek == DayOfWeek.Saturday;
            if (threeWeeks != (moved ? 23 : 22) || nineDays != (moved ? 10 : 9))
                throw new Exception($"{year}: Bein HaMetzarim must have {(moved ? 23 : 22)} days and the Nine Days {(moved ? 10 : 9)}, not {threeWeeks} and {nineDays}.");
        }
        if (JewishCalendar.MourningName(Mourning.NineDays, "русский") != "Девять дней" || JewishCalendar.MourningName(Mourning.None, "English") != null)
            throw new Exception("The times of mourning are named wrong.");
        Console.WriteLine("PASS: Bein HaMetzarim runs from 17 Tammuz to Tisha B'Av, the Nine Days from 1 Av, to 10 Av when the fast is moved off the Shabbat.");
    }

    // Birkat HaChama: Hebcal lists 8 April 2009, 2037, 2065 and 2093 and 9 April 2121, 2149 and 2177 (14 Nisan 5769, 23 Nisan 5797, 2 Nisan
    // 5825, 12 Nisan 5853, 21 Nisan 5881); the rest follow from the same rule, a day later each century without a leap day.
    private static void CheckBirkatHachama()
    {
        var expected = new[]
        {
            "1925-04-08", "1953-04-08", "1981-04-08", "2009-04-08", "2037-04-08", "2065-04-08", "2093-04-08", "2121-04-09", "2149-04-09", "2177-04-09",
            "2205-04-10", "2233-04-10", "2261-04-10", "2289-04-10",
        };
        var found = new List<DateTime>();
        for (DateTime day = new DateTime(1900, 1, 1); day < new DateTime(2300, 1, 1); day = day.AddDays(1))
            if (JewishCalendar.BirkatHachama(day)) found.Add(day);
        if (!found.Select(day => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).SequenceEqual(expected) || found.Any(day => day.DayOfWeek != DayOfWeek.Wednesday))
            throw new Exception($"Birkat HaChama is a Wednesday every 28 years, expected {string.Join(", ", expected)}, got {string.Join(", ", found.Select(day => day.ToString("yyyy-MM-dd")))}.");
        // Its Hebrew dates (Nisan is the 7th month of a plain year of the .NET calendar, the 8th of a leap one).
        (int Year, int Day)[] hebrew = { (2009, 14), (2037, 23), (2065, 2), (2093, 12), (2121, 21) };
        foreach (var (year, dayOfNisan) in hebrew)
        {
            DateTime blessing = found.Single(day => day.Year == year);
            int hebrewYear = Calendar.GetYear(blessing);
            if (Calendar.GetMonth(blessing) != (Calendar.IsLeapYear(hebrewYear) ? 8 : 7) || Calendar.GetDayOfMonth(blessing) != dayOfNisan)
                throw new Exception($"Birkat HaChama of {year} is on {dayOfNisan} Nisan, not on month {Calendar.GetMonth(blessing)} day {Calendar.GetDayOfMonth(blessing)}.");
        }
        if (JewishCalendar.BirkatHachama(new DateTime(2037, 4, 7)) || JewishCalendar.BirkatHachama(new DateTime(2037, 4, 15)) || JewishCalendar.BirkatHachamaName("עברית") != "ברכת החמה")
            throw new Exception("Birkat HaChama is on its day only, and named.");
        Console.WriteLine("PASS: Birkat HaChama falls on 14 Wednesdays from 1900 to 2300, as Hebcal gives them, 28 years apart.");
    }

    // The Hallel by date: the dates are of 5786 and 5787 as an independent calendar (pyluach) gives them.
    private static void CheckHallel()
    {
        DateTime Gregorian(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var expected = new (string Date, Hallel Diaspora, Hallel Israel)[]
        {
            ("2026-09-12", Hallel.None, Hallel.None), ("2026-09-13", Hallel.None, Hallel.None), ("2026-09-21", Hallel.None, Hallel.None), // Rosh Hashana, Yom Kippur
            ("2026-09-26", Hallel.Full, Hallel.Full), ("2026-09-27", Hallel.Full, Hallel.Full), ("2026-10-02", Hallel.Full, Hallel.Full), // Sukkot, its second day, Hoshana Rabba
            ("2026-10-03", Hallel.Full, Hallel.Full), ("2026-10-04", Hallel.Full, Hallel.None), // Shemini Atzeret, Simchat Torah outside Israel only
            ("2026-10-11", Hallel.Half, Hallel.Half), ("2026-10-12", Hallel.Half, Hallel.Half), // Rosh Chodesh Cheshvan
            ("2026-12-05", Hallel.Full, Hallel.Full), ("2026-12-10", Hallel.Full, Hallel.Full), ("2026-12-12", Hallel.Full, Hallel.Full), ("2026-12-13", Hallel.None, Hallel.None), // Hanukkah, Rosh Chodesh Tevet in it, its eighth day
            ("2026-03-03", Hallel.None, Hallel.None), ("2026-07-23", Hallel.None, Hallel.None), // Purim, Tisha B'Av
            ("2026-04-02", Hallel.Full, Hallel.Full), ("2026-04-03", Hallel.Full, Hallel.Half), ("2026-04-04", Hallel.Half, Hallel.Half), // Pesach, its second day, a middle day
            ("2026-04-08", Hallel.Half, Hallel.Half), ("2026-04-09", Hallel.Half, Hallel.None), // the last days of Pesach
            ("2026-04-17", Hallel.Half, Hallel.Half), ("2026-04-18", Hallel.Half, Hallel.Half), ("2026-04-19", Hallel.None, Hallel.None), // Rosh Chodesh Iyar
            ("2026-05-22", Hallel.Full, Hallel.Full), ("2026-05-23", Hallel.Full, Hallel.None), ("2026-11-28", Hallel.None, Hallel.None), // Shavuot, an ordinary Shabbat
        };
        foreach (var (date, diaspora, israel) in expected)
        {
            if (JewishCalendar.HallelOn(Gregorian(date), false) != diaspora || JewishCalendar.HallelOn(Gregorian(date), true) != israel)
                throw new Exception($"{date}: the Hallel is {diaspora} outside Israel and {israel} in it, not {JewishCalendar.HallelOn(Gregorian(date), false)} and {JewishCalendar.HallelOn(Gregorian(date), true)}.");
        }
        // Every year: 21 days of the whole Hallel outside Israel (Sukkot 7, Shemini Atzeret and Simchat Torah 2, Hanukkah 8, Pesach 2,
        // Shavuot 2) and 18 in it (the festivals are a day shorter); the half on 6 days of Pesach and on the days of Rosh Chodesh that Hanukkah has not.
        for (int year = 5700; year <= 5900; year++)
        {
            int[] full = new int[2], half = new int[2], roshChodesh = new int[2];
            for (DateTime day = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0); day < Calendar.ToDateTime(year + 1, 1, 1, 0, 0, 0, 0); day = day.AddDays(1))
                for (int where = 0; where < 2; where++)
                {
                    Hallel hallel = JewishCalendar.HallelOn(day, where == 1);
                    if (hallel == Hallel.Full) full[where]++;
                    if (hallel == Hallel.Half) half[where]++;
                    var days = JewishCalendar.Days(day, where == 1);
                    if (days.Any(item => item.Key == "RoshChodesh") && !days.Any(item => item.Key == "Hanukkah")) roshChodesh[where]++;
                }
            if (full[0] != 21 || full[1] != 18 || half[0] != 6 + roshChodesh[0] || half[1] != 6 + roshChodesh[1] || roshChodesh[0] < 12)
                throw new Exception($"{year}: whole Hallel on {full[0]} days outside Israel and {full[1]} in it, half on {half[0]} / {half[1]} (Rosh Chodesh {roshChodesh[0]}).");
        }
        if (JewishCalendar.HallelName(Hallel.None, "English") != null || JewishCalendar.HallelName(Hallel.Half, "עברית") != "חצי הלל" || JewishCalendar.HallelName(Hallel.Full, "русский") != "Халель полный")
            throw new Exception("The Hallel is named wrong.");
        Console.WriteLine("PASS: the Hallel of the days of 5786 and 5787 (whole, half, none, in Israel and outside it), and 21 / 18 days of the whole Hallel in each of 201 years.");
    }

    // The Shabbat that blesses the month: the last Shabbat before the first day of Rosh Chodesh, none before Tishrei.
    private static void CheckMevarchim()
    {
        DateTime Gregorian(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        string Month(string date) => JewishCalendar.Mevarchim(Gregorian(date)) is { } day ? HebrewClockFormatter.MonthName(day.Month, day.LeapYear, "English") : null;
        // 14 February 2026 blesses Adar (Rosh Chodesh is Tuesday 17 and Wednesday 18); 11 April Iyar (Friday 17 and Shabbat 18, which blesses nothing);
        // 9 May is too early for Sivan (Rosh Chodesh Sunday 17 May), 16 May is the one; Rosh Hashana of 5787 is Shabbat 12 September, and the
        // Shabbat before it blesses no Tishrei; Cheshvan is blessed on Shabbat 10 October (Rosh Chodesh Sunday 11 and Monday 12), not on Shemini Atzeret.
        var expected = new (string Date, string Month)[]
        {
            ("2026-02-14", "Adar"), ("2026-02-21", null), ("2026-04-11", "Iyar"), ("2026-04-18", null), ("2026-05-09", null), ("2026-05-16", "Sivan"),
            ("2026-09-05", null), ("2026-09-12", null), ("2026-09-19", null), ("2026-10-03", null), ("2026-10-10", "Cheshvan"), ("2026-02-17", null),
        };
        foreach (var (date, month) in expected)
            if (Month(date) != month) throw new Exception($"{date}: the Shabbat blesses {month ?? "no month"}, not {Month(date) ?? "none"}.");
        // In a leap year 5787 both Adars are blessed: Adar I (Rosh Chodesh on 30 Shevat) and Adar II.
        var leap = Enumerable.Range(0, 400).Select(offset => Gregorian("2026-09-12").AddDays(offset)).Where(day => JewishCalendar.Mevarchim(day) != null)
            .Select(day => HebrewClockFormatter.MonthName(JewishCalendar.Mevarchim(day).Month, JewishCalendar.Mevarchim(day).LeapYear, "English")).ToList();
        if (!leap.Contains("Adar I") || !leap.Contains("Adar II")) throw new Exception($"A leap year blesses both Adars: {string.Join(", ", leap)}.");
        for (int year = 5700; year <= 5900; year++)
        {
            DateTime first = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0), next = Calendar.ToDateTime(year + 1, 1, 1, 0, 0, 0, 0);
            int count = 0;
            for (DateTime day = first; day < next; day = day.AddDays(1))
            {
                var blessed = JewishCalendar.Mevarchim(day);
                if (blessed == null) continue;
                count++;
                // The first day of the Rosh Chodesh it blesses comes within the week after it.
                bool within = Enumerable.Range(1, 7).Any(ahead => JewishCalendar.Days(day.AddDays(ahead), false).Any(item => item.Key == "RoshChodesh" && item.Number == 1));
                if (day.DayOfWeek != DayOfWeek.Saturday || !within) throw new Exception($"{day:yyyy-MM-dd} blesses a month badly.");
            }
            int months = Calendar.IsLeapYear(year) ? 13 : 12;
            if (count != months - 1) throw new Exception($"{year}: {count} Shabbatot bless a month, not {months - 1} (every month but Tishrei).");
        }
        Console.WriteLine("PASS: the Shabbat that blesses the month is the last before Rosh Chodesh, 11 times in a plain year and 12 in a leap one over 201 years, none for Tishrei.");
    }

    // The Daf Yomi. Anchors: the dates and pages Hebcal gives (1924 to 2200, the old and the new cycles) and the ends of the cycles.
    private static void CheckDafYomi()
    {
        DateTime Gregorian(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        string Page(string date, string language = "English") => DafYomi.Describe(DafYomi.On(Gregorian(date)), language);
        var anchors = new (string Date, string Page)[]
        {
            ("1923-09-11", "Berachot 2"), ("1924-01-01", "Shabbat 51"), ("1924-02-14", "Shabbat 95"), ("1950-06-15", "Bava Batra 44"), ("1975-06-23", "Niddah 73"),
            ("1975-06-24", "Berachot 2"), ("1982-02-01", "Chullin 107"), ("2005-03-10", "Berachot 10"), ("2013-11-05", "Shekalim 18"), ("2019-12-31", "Niddah 69"),
            ("2020-01-04", "Niddah 73"), ("2020-01-05", "Berachot 2"), ("2026-04-02", "Menachot 81"), ("2026-11-28", "Arachin 11"), ("2027-06-07", "Niddah 73"),
            ("2027-06-08", "Berachot 2"), ("2100-12-31", "Bechorot 22"), ("2200-07-04", "Yevamot 68"),
        };
        foreach (var (date, page) in anchors)
            if (Page(date) != page) throw new Exception($"{date}: the Daf Yomi is {page}, not {Page(date)}.");
        if (DafYomi.On(Gregorian("1923-09-10")) != null) throw new Exception("There is no Daf Yomi before 11 September 1923.");
        // The days follow one another: the next page of the tractate, or the first page of the next one (Meilah 22, Kinnim 23, Tamid 26, Midot 34),
        // and after Niddah 73 the cycle begins again; the cycles are 2702 days long up to 24 June 1975 and 2711 after it.
        int[] first = Enumerable.Repeat(2, DafYomi.Count).ToArray();
        first[36] = 23;
        first[37] = 26;
        first[38] = 34;
        DafPage before = DafYomi.On(Gregorian("1923-09-11"));
        DateTime start = Gregorian("1923-09-11");
        var starts = new List<DateTime> { start };
        for (DateTime day = start.AddDays(1); day < Gregorian("2300-01-01"); day = day.AddDays(1))
        {
            DafPage page = DafYomi.On(day);
            bool next = page.Tractate == before.Tractate && page.Page == before.Page + 1 ||
                        page.Tractate == before.Tractate + 1 && page.Page == first[page.Tractate] ||
                        before.Tractate == DafYomi.Count - 1 && before.Page == 73 && page.Tractate == 0 && page.Page == 2;
            if (!next) throw new Exception($"{day:yyyy-MM-dd}: {page} does not follow {before}.");
            if (page.Tractate == 0 && page.Page == 2) starts.Add(day);
            before = page;
        }
        for (int cycle = 1; cycle < starts.Count; cycle++)
        {
            int length = (starts[cycle] - starts[cycle - 1]).Days;
            if (length != (starts[cycle] <= Gregorian("1975-06-24") ? 2702 : 2711)) throw new Exception($"The cycle that ended on {starts[cycle]:yyyy-MM-dd} was {length} days long.");
        }
        // The 8th cycle is the first of 2711 days, the 13th began on 3 August 2012 and the 14th on 5 January 2020; 51 cycles begin before 2300.
        if (starts.Count != 51 || starts[7] != Gregorian("1975-06-24") || starts[12] != Gregorian("2012-08-03") || starts[13] != Gregorian("2020-01-05"))
            throw new Exception($"The cycles begin on {string.Join(", ", starts.Select(day => day.ToString("yyyy-MM-dd")))}.");
        // The names and the pages in letters, as Hebcal writes them in Hebrew.
        if (Page("2026-11-28", "русский") != "Арахин 11" || Page("2026-11-28", "עברית") != "ערכין י״א" || Page("2005-03-10", "עברית") != "ברכות י׳" ||
            Page("2013-11-05", "עברית") != "שקלים י״ח" || Page("1982-02-01", "עברית") != "חולין ק״ז" || Page("1924-01-01", "עברית") != "שבת נ״א" || Page("2100-12-31", "עברית") != "בכורות כ״ב" ||
            DafYomi.HebrewNumber(15) != "ט״ו" || DafYomi.HebrewNumber(16) != "ט״ז" || DafYomi.HebrewNumber(100) != "ק׳" || DafYomi.HebrewNumber(115) != "קט״ו" || DafYomi.HebrewNumber(176) != "קע״ו" ||
            DafYomi.LabelOf("English") != "Daf Yomi" || DafYomi.Count != 40)
            throw new Exception("The Daf Yomi is named wrong.");
        for (int tractate = 0; tractate < DafYomi.Count; tractate++)
            if (new[] { "English", "русский", "עברית" }.Any(language => string.IsNullOrWhiteSpace(DafYomi.TractateName(tractate, language))))
                throw new Exception($"Tractate {tractate} has no name in a language.");
        Console.WriteLine("PASS: the Daf Yomi of 1923 to 2300 follows page after page through 51 cycles (2702 days, then 2711), as Hebcal gives it, named in three languages.");
    }

    // The Shabbatot with names of their own. The reference values are what an independent calendar (pyluach) gives for the four
    // before Pesach and for Beshalach, and the dates of the others follow from the rules (the one before Tisha B'Av, and so on).
    private static void CheckSpecialShabbatot()
    {
        DateTime Gregorian(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var expected = new (int Year, string Expected)[]
        {
            (5786, "2025-09-27 ShabbatShuva 2026-01-31 ShabbatShirah 2026-02-14 ShabbatShekalim 2026-02-28 ShabbatZachor 2026-03-07 ShabbatParah 2026-03-14 ShabbatHachodesh 2026-03-28 ShabbatHagadol 2026-07-18 ShabbatChazon 2026-07-25 ShabbatNachamu"),
            (5787, "2026-09-19 ShabbatShuva 2027-01-23 ShabbatShirah 2027-03-06 ShabbatShekalim 2027-03-20 ShabbatZachor 2027-03-27 ShabbatParah 2027-04-03 ShabbatHachodesh 2027-04-17 ShabbatHagadol 2027-08-07 ShabbatChazon 2027-08-14 ShabbatNachamu"),
        };
        foreach (var (year, text) in expected)
        {
            foreach (bool israel in new[] { false, true })
            {
                var found = new List<string>();
                for (DateTime day = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0); day < Calendar.ToDateTime(year + 1, 1, 1, 0, 0, 0, 0); day = day.AddDays(1))
                {
                    string key = JewishCalendar.SpecialShabbat(day, israel);
                    if (key != null) found.Add($"{day:yyyy-MM-dd} {key}");
                }
                if (string.Join(" ", found) != text) throw new Exception($"{year} ({(israel ? "Israel" : "diaspora")}): expected\n{text}\ngot\n{string.Join(" ", found)}");
            }
        }
        // In 201 years each of the nine comes once a year, on a Shabbat, and only a Shabbat has one.
        for (int year = 5700; year <= 5900; year++)
        {
            var keys = new List<string>();
            for (DateTime day = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0); day < Calendar.ToDateTime(year + 1, 1, 1, 0, 0, 0, 0); day = day.AddDays(1))
            {
                string key = JewishCalendar.SpecialShabbat(day, false);
                if (key == null) continue;
                if (day.DayOfWeek != DayOfWeek.Saturday) throw new Exception($"{day:yyyy-MM-dd}: {key} is not on a Shabbat.");
                keys.Add(key);
            }
            if (keys.Count != 9 || keys.Distinct().Count() != 9 || !keys.OrderBy(key => key).SequenceEqual(JewishCalendar.SpecialShabbatKeys.OrderBy(key => key)))
                throw new Exception($"{year}: the nine special Shabbatot must come once each, came {string.Join(", ", keys)}.");
        }
        if (JewishCalendar.SpecialShabbat(Gregorian("2026-03-27"), false) != null || JewishCalendar.SpecialShabbat(Gregorian("2300-03-27"), false) != null)
            throw new Exception("Only a Shabbat in the range of the Hebrew calendar is a special one.");
        foreach (string key in JewishCalendar.SpecialShabbatKeys)
        {
            var names = new[] { "English", "русский", "עברית" }.Select(language => JewishCalendar.SpecialShabbatName(key, language)).ToArray();
            if (names.Any(string.IsNullOrWhiteSpace) || names.Distinct().Count() != 3 || JewishCalendar.SpecialShabbatName(key, "Deutsch") != names[0])
                throw new Exception($"{key} needs three different names, English for the other languages.");
        }
        Console.WriteLine("PASS: the nine special Shabbatot come once a year, on a Shabbat, in Israel and the diaspora, as the reference calendar has the four before Pesach and Beshalach, and have names in three languages.");
    }

    private static void CheckNames()
    {
        foreach (string key in JewishCalendar.Keys)
        {
            var names = new[] { "English", "русский", "עברית" }.Select(language => JewishCalendar.NameOf(key, language)).ToArray();
            if (names.Any(string.IsNullOrWhiteSpace) || names.Distinct().Count() != 3) throw new Exception($"{key} needs three different names.");
            if (JewishCalendar.NameOf(key, "Deutsch") != names[0]) throw new Exception($"{key}: a language without names falls back to English.");
        }
        // Every key the calendar knows comes up somewhere in ten years, in Israel or in the diaspora.
        var seen = new HashSet<string>();
        for (DateTime day = new DateTime(2024, 9, 1); day < new DateTime(2034, 9, 1); day = day.AddDays(1))
            foreach (bool israel in new[] { false, true })
                foreach (var item in JewishCalendar.Days(day, israel)) seen.Add(item.Key);
        var missing = JewishCalendar.Keys.Except(seen).ToArray();
        if (missing.Length != 0) throw new Exception("Never comes up in ten years: " + string.Join(", ", missing));

        if (new JewishDay("RoshChodesh", DayKind.RoshChodesh, 1, 1, 3, false).Name("English") != "Rosh Chodesh Kislev" ||
            new JewishDay("RoshChodesh", DayKind.RoshChodesh, 1, 1, 3, false).Name("русский") != "Рош ходеш кислев" ||
            new JewishDay("RoshChodesh", DayKind.RoshChodesh, 1, 2, 7, true).Name("עברית") != "ראש חודש אדר ב׳" ||
            new JewishDay("RoshChodesh", DayKind.RoshChodesh, 1, 2, 7, false).Name("English") != "Rosh Chodesh Adar" ||
            new JewishDay("Purim", DayKind.Minor, 1, 1).Name("русский") != "Пурим")
            throw new Exception("Names of the days are wrong.");
        Console.WriteLine($"PASS: all {JewishCalendar.Keys.Count} days have names in English, Russian and Hebrew and all of them come up in ten years.");
    }

    // The molad of each month. The reference values are what an independent calendar announces: the weekday (1 is Sunday),
    // the hour, the minutes and the chalakim.
    private static void CheckMolad()
    {
        var molads = new (int Year, int Month, int Weekday, int Hour, int Minute, int Parts)[]
        {
            (5703, 5, 4, 17, 1, 10),
            (5703, 11, 6, 21, 25, 16),
            (5704, 7, 5, 3, 18, 6),
            (5707, 3, 1, 4, 16, 4),
            (5710, 13, 1, 14, 2, 14),
            (5711, 2, 4, 15, 30, 16),
            (5713, 5, 5, 12, 4, 8),
            (5716, 7, 7, 15, 58, 10),
            (5717, 1, 4, 9, 6, 17),
            (5719, 5, 6, 18, 24, 10),
            (5721, 8, 6, 2, 14, 1),
            (5730, 13, 3, 4, 8, 10),
            (5732, 9, 5, 18, 49, 12),
            (5733, 3, 2, 11, 58, 1),
            (5735, 3, 5, 18, 19, 8),
            (5736, 10, 6, 20, 16, 9),
            (5737, 9, 2, 16, 21, 2),
            (5738, 4, 7, 22, 13, 10),
            (5741, 1, 3, 23, 11, 8),
            (5747, 10, 5, 0, 8, 1),
            (5747, 13, 2, 14, 20, 4),
            (5750, 9, 4, 2, 34, 1),
            (5754, 4, 2, 23, 36, 10),
            (5758, 13, 7, 18, 11, 14),
            (5760, 7, 1, 20, 8, 15),
            (5760, 11, 7, 23, 5, 1),
            (5764, 4, 3, 18, 39, 8),
            (5766, 8, 4, 15, 13, 0),
            (5769, 4, 7, 16, 10, 16),
            (5770, 5, 6, 13, 43, 11),
            (5770, 7, 1, 2, 27, 12),
            (5773, 7, 1, 17, 37, 13),
            (5773, 8, 3, 6, 21, 14),
            (5775, 8, 6, 12, 43, 3),
            (5777, 11, 7, 9, 16, 13),
            (5779, 8, 6, 1, 25, 17),
            (5779, 12, 5, 4, 22, 3),
            (5781, 8, 7, 19, 3, 5),
            (5782, 4, 7, 13, 39, 14),
            (5782, 7, 5, 3, 51, 17),
            (5784, 12, 2, 1, 53, 11),
            (5789, 3, 6, 4, 48, 10),
            (5790, 13, 4, 20, 57, 14),
            (5800, 8, 3, 11, 36, 6),
            (5803, 1, 1, 22, 22, 1),
            (5804, 3, 3, 21, 22, 16),
            (5805, 1, 5, 4, 43, 8),
            (5807, 13, 4, 7, 9, 8),
            (5815, 5, 5, 2, 42, 10),
            (5818, 13, 2, 11, 1, 0),
            (5820, 13, 5, 17, 22, 7),
            (5824, 11, 7, 15, 53, 0),
            (5825, 13, 2, 14, 53, 15),
            (5828, 2, 7, 9, 59, 5),
            (5829, 10, 3, 0, 40, 7),
            (5831, 6, 7, 4, 5, 10),
            (5833, 13, 7, 3, 35, 6),
            (5835, 9, 2, 18, 16, 8),
            (5838, 10, 4, 22, 10, 10),
            (5839, 7, 6, 5, 31, 2),
            (5839, 10, 3, 19, 43, 5),
            (5840, 12, 4, 6, 0, 1),
            (5850, 1, 2, 4, 58, 6),
            (5860, 3, 6, 1, 29, 6),
            (5864, 8, 4, 17, 8, 6),
            (5866, 7, 6, 10, 45, 12),
            (5868, 12, 1, 20, 3, 5),
            (5873, 10, 2, 16, 6, 11),
            (5874, 3, 4, 20, 30, 17),
            (5874, 8, 5, 12, 11, 4),
            (5879, 4, 3, 6, 46, 8),
            (5879, 7, 7, 20, 58, 11),
            (5880, 9, 1, 7, 15, 7),
            (5883, 12, 6, 12, 37, 11),
            (5888, 6, 1, 5, 44, 13),
            (5888, 8, 4, 7, 12, 15),
            (5889, 4, 4, 1, 49, 6),
            (5895, 10, 5, 23, 49, 13),
            (5898, 12, 4, 5, 11, 17),
            (5899, 12, 1, 14, 0, 11),
        };
        foreach (var (year, month, weekday, hour, minute, parts) in molads)
        {
            var molad = Molads.Of(year, month);
            if ((int)molad.MeanTime.DayOfWeek + 1 != weekday || molad.MeanTime.Hour != hour || molad.MeanTime.Minute != minute || molad.Parts != parts)
                throw new Exception($"Molad of {year} month {month}: expected day {weekday} {hour}:{minute:00} and {parts}, got {molad}.");
        }
        Console.WriteLine($"PASS: {molads.Length} molads are announced the way the reference calendar announces them.");

        // The molad of the coming month, from a date, across the turn of the year and of the Adars.
        var next = new (string Date, int Year, int Month, int Weekday, int Hour, int Minute, int Parts)[]
        {
            ("2026-11-22", 5787, 4, 4, 11, 11, 4), ("2026-09-01", 5787, 1, 6, 20, 59, 1), ("2026-03-05", 5786, 8, 4, 16, 34, 13),
            ("2027-01-15", 5787, 6, 7, 12, 39, 6), ("2027-02-20", 5787, 7, 2, 1, 23, 7), ("2027-03-10", 5787, 8, 3, 14, 7, 8),
            ("2025-12-30", 5786, 5, 1, 15, 6, 11), ("2026-10-12", 5787, 3, 2, 22, 27, 3),
        };
        foreach (var (date, year, month, weekday, hour, minute, parts) in next)
        {
            var molad = Molads.Next(DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (molad.Year != year || molad.Month != month || (int)molad.MeanTime.DayOfWeek + 1 != weekday || molad.MeanTime.Hour != hour || molad.MeanTime.Minute != minute || molad.Parts != parts)
                throw new Exception($"The molad after {date}: expected {year}/{month} day {weekday} {hour}:{minute:00} and {parts}, got {molad}.");
        }
        var tevet = Molads.Next(new DateTime(2026, 11, 22));
        if (tevet.MonthName("English") != "Tevet" || Molads.Next(new DateTime(2027, 2, 20)).MonthName("English") != "Adar II" || Molads.Next(new DateTime(2027, 2, 20)).MonthName("עברית") != "אדר ב׳" ||
            Molads.Next(new DateTime(2026, 3, 5)).MonthName("русский") != "нисан")
            throw new Exception("The month of the molad is named wrong.");
        Console.WriteLine("PASS: the molad of the next month is found from any date, across the turn of the year and in a leap year.");

        // What does not depend on the reference: from 5700 to 5900 the months follow at 29 days 12 hours 793 chalakim
        // (also from the last month of a year to the first of the next, and in a leap year across both Adars), and Rosh
        // Hashana is the day of the molad or one or two days after it, and never on a Sunday, Wednesday or Friday.
        const long monthParts = 29 * 25920 + 12 * 1080 + 793;
        long Parts(Molad molad) => molad.MeanTime.Ticks / TimeSpan.TicksPerMinute * 18 + molad.Parts;
        Molad previous = null;
        for (int year = 5700; year <= 5900; year++)
        {
            bool leap = Calendar.IsLeapYear(year);
            foreach (int month in Enumerable.Range(1, 13).Where(number => leap || number != 6))
            {
                var molad = Molads.Of(year, month);
                if (previous != null && Parts(molad) - Parts(previous) != monthParts) throw new Exception($"{year} month {month}: the months are not one month apart.");
                previous = molad;
                if (month == 1)
                {
                    DateTime day = molad.MeanTime.AddHours(6).Date, roshHashana = Calendar.ToDateTime(year, 1, 1, 0, 0, 0, 0);
                    if ((roshHashana - day).Days < 0 || (roshHashana - day).Days > 2) throw new Exception($"{year}: Rosh Hashana is {(roshHashana - day).Days} days after the molad.");
                    if (roshHashana.DayOfWeek is DayOfWeek.Sunday or DayOfWeek.Wednesday or DayOfWeek.Friday) throw new Exception($"{year}: Rosh Hashana on {roshHashana.DayOfWeek}.");
                }
            }
        }
        foreach (int month in new[] { 0, 14, -1 })
            try { Molads.Of(5787, month); throw new Exception("A month " + month + " does not exist."); } catch (ArgumentOutOfRangeException) { }
        try { Molads.Of(5786, 6); throw new Exception("There is no Adar I in a year that is not a leap year."); } catch (ArgumentOutOfRangeException) { }
        Console.WriteLine("PASS: in 201 years the months of the molad follow at a constant length across year boundaries and Adars, and Rosh Hashana is within two days after its molad, never on Sunday, Wednesday or Friday.");
    }
}
