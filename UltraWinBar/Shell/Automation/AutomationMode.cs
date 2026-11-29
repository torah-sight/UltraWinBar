using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace UltraWinBar.Automation
{
    /// <summary>
    /// The automation mode: UltraWinBar.exe --automation NAME, for a copy of the program that a script drives (it opens the
    /// windows, takes pictures of them) on a desktop nobody looks at. The copy lives beside the user's own program, so it has
    /// a mutex and a pipe of its own, keeps its settings and logs in the folder of ULTRAWINBAR_DATA_DIR, and never writes the
    /// work area, which belongs to the whole session and would shrink the user's windows.
    /// </summary>
    internal static class AutomationMode
    {
        internal const string Flag = "--automation";
        internal const string InteractiveDesktop = "Default";

        private static readonly Regex NamePattern = new(@"\A[A-Za-z0-9_-]{1,32}\z", RegexOptions.CultureInvariant);

        /// <summary>True when this run is an automation copy.</summary>
        internal static bool IsOn { get; private set; }

        /// <summary>The name given on the command line.</summary>
        internal static string Name { get; private set; }

        /// <summary>The mutex of the single-instance check: a copy and the user's program do not meet.</summary>
        internal static string MutexName => IsOn ? "UltraWinBar.automation." + Name : "UltraWinBar";

        /// <summary>The pipe a script connects to.</summary>
        internal static string PipeName => "UltraWinBar.automation." + Name;

        /// <summary>The folder the pictures are written to, inside the data folder of the copy.</summary>
        internal static string CapturesDirectory => Path.Combine(ManagementExtensions.DataDirectory(), "captures");

        /// <summary>What the command line asks for.</summary>
        internal readonly record struct Request(bool On, string Name, string Refusal);

        /// <summary>
        /// Reads the command line. Without the flag the run is a normal one. With it the run is refused (the reason is in the
        /// result) unless the name is a plain word, the data folder is moved away from the user's, and the process does not
        /// stand on the desktop the user works on: there its panels would take the real screen's edges.
        /// </summary>
        internal static Request Parse(string[] args, string dataDirectory, string desktopName)
        {
            int at = Array.IndexOf(args, Flag);
            if (at < 0) return new Request(false, null, null);
            string name = at + 1 < args.Length ? args[at + 1] : null;
            if (name == null || !NamePattern.IsMatch(name))
                return new Request(false, null, Flag + " needs a name of letters, digits, - and _ (1 to 32 characters).");
            if (string.IsNullOrWhiteSpace(dataDirectory))
                return new Request(false, null, Flag + " needs " + ManagementExtensions.DataDirectoryVariable + ": it must not touch the user's settings.");
            if (string.Equals(desktopName, InteractiveDesktop, StringComparison.OrdinalIgnoreCase))
                return new Request(false, null, Flag + " is refused on the desktop the user works on: run it on a desktop of its own.");
            return new Request(true, name, null);
        }

        /// <summary>
        /// Switches the mode on for this run when the command line asks for it. Returns the reason to stop, or null to go on.
        /// </summary>
        internal static string Enter(string[] args)
        {
            string variable = Environment.GetEnvironmentVariable(ManagementExtensions.DataDirectoryVariable);
            Request request = Parse(args, variable, CurrentDesktopName());
            if (request.Refusal != null)
            {
                WriteRefusal(request.Refusal);
                return request.Refusal;
            }
            if (!request.On) return null;
            IsOn = true;
            Name = request.Name;
            ManagedShell.AppBar.AppBarManager.WorkAreaWritesDisabled = true;
            return null;
        }

        // A GUI program has no console: the reason waits in the data folder for the script that started it.
        private static void WriteRefusal(string reason)
        {
            try
            {
                string folder = ManagementExtensions.DataDirectory();
                if (Environment.GetEnvironmentVariable(ManagementExtensions.DataDirectoryVariable) is not { Length: > 0 }) return;
                Directory.CreateDirectory(folder);
                File.WriteAllText(Path.Combine(folder, "automation-refused.txt"), reason);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }

        private const int UserObjectName = 2;

        [DllImport("user32.dll")]
        private static extern IntPtr GetThreadDesktop(uint threadId);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool GetUserObjectInformation(IntPtr handle, int index, StringBuilder name, int length, out int needed);

        /// <summary>The name of the desktop this thread stands on ("Default" is the one the user works on).</summary>
        internal static string CurrentDesktopName()
        {
            var name = new StringBuilder(256);
            IntPtr desktop = GetThreadDesktop(GetCurrentThreadId());
            return desktop != IntPtr.Zero && GetUserObjectInformation(desktop, UserObjectName, name, name.Capacity, out _)
                ? name.ToString()
                : InteractiveDesktop;
        }
    }
}
