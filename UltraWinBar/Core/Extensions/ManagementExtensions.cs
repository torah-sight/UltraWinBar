using System;
using System.Collections.Generic;
using System.IO;

internal static class ManagementExtensions
{
    /// <summary>The variable that moves everything the program keeps (settings, logs, marks) to another folder.</summary>
    internal const string DataDirectoryVariable = "ULTRAWINBAR_DATA_DIR";

    /// <summary>The folder of the program's data: the one the variable names, else UltraWinBar in the user's local data.</summary>
    internal static string DataDirectory() =>
        Environment.GetEnvironmentVariable(DataDirectoryVariable) is { Length: > 0 } moved
            ? moved
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UltraWinBar");

    public static string InLocalAppData(this string path1, string path2 = "")
    {
        return Path.Combine(DataDirectory(), path1, path2);
    }

    public static void AddFrom(this List<string> list, string path, string extension, bool skipExisting = false)
    {
        if (!Directory.Exists(path))
        {
            return;
        }

        foreach (string file in Directory.GetFiles(path, $"*.{extension}"))
        {
            string fileName = Path.GetFileNameWithoutExtension(file);
            if (skipExisting && list.Contains(fileName))
            {
                continue;
            }
            list.Add(fileName);
        }
    }
}