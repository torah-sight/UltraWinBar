using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Threading;
using ManagedShell.Common.Logging;

namespace UltraWinBar.Automation
{
    /// <summary>A command that cannot be done; its text goes back to the script.</summary>
    internal sealed class AutomationException : Exception
    {
        internal AutomationException(string message) : base(message) { }
    }

    /// <summary>
    /// What a script can ask for, one JSON object per command: {"cmd": "ping"}, "windows", "capture" (window, element, name, scale),
    /// "open-calendar" (date), "open-calendar-settings", "open-settings" (path: the tabs to open, by resource name), "place" (window,
    /// rect [x, y, width, height] in pixels, center: keep the size and centre it in the rect), "close" (window), "quit". The answer is {"ok": true, "result": ...} or {"ok": false, "error": ...}.
    /// Everything that touches a window runs on the UI thread; the script can only reach the windows of this program.
    /// </summary>
    internal static class AutomationCommands
    {
        private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        // Layout and the first render settle before a picture; a program that never gets idle still gets its picture.
        private static readonly TimeSpan SettleLimit = TimeSpan.FromSeconds(2);

        internal static async Task<string> HandleAsync(string line)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(line);
                JsonElement request = document.RootElement;
                string command = Text(request, "cmd") ?? throw new AutomationException("the command has no \"cmd\"");
                object result = await RunAsync(command, request).ConfigureAwait(false);
                return JsonSerializer.Serialize(new { ok = true, result }, Json);
            }
            catch (Exception e)
            {
                ShellLogger.Warning($"Automation: a command failed: {e.Message}");
                return JsonSerializer.Serialize(new { ok = false, error = e.Message }, Json);
            }
        }

        // The UI thread's dispatcher; asked for only by a command that needs it.
        private static Dispatcher Ui =>
            System.Windows.Application.Current?.Dispatcher ?? throw new AutomationException("the program has no windows yet");

        private static async Task<object> RunAsync(string command, JsonElement request)
        {
            switch (command)
            {
                case "ping":
                    return new { pid = Environment.ProcessId, name = AutomationMode.Name };
                case "windows":
                    return await Ui.InvokeAsync(() => AutomationWindows.List());
                case "capture":
                    return await CaptureAsync(request);
                case "open-calendar":
                    return await Ui.InvokeAsync(() => DialogCommands.OpenCalendar(Text(request, "date")));
                case "open-calendar-settings":
                    return await Ui.InvokeAsync(() => DialogCommands.OpenCalendarSettings());
                case "open-settings":
                    return await Ui.InvokeAsync(() => DialogCommands.OpenSettings(TextList(request, "path")));
                case "place":
                    return await PlaceAsync(request);
                case "close":
                    return await Ui.InvokeAsync(() => DialogCommands.Close(Text(request, "window")));
                case "quit":
                    // The answer is written before the program goes.
                    _ = Ui.BeginInvoke(DispatcherPriority.Background, new Action(() => ((App)System.Windows.Application.Current).ExitGracefully()));
                    return new { quitting = true };
                default:
                    throw new AutomationException("unknown command: " + command);
            }
        }

        // A window put where the script wants it: the calendar fills the work area of the real screen, which is not the one the panels of
        // this copy leave free, so a script gives it the free area of the copy.
        private static async Task<object> PlaceAsync(JsonElement request)
        {
            IReadOnlyList<int> rect = Numbers(request, "rect");
            if (rect.Count != 4 || rect[2] <= 0 || rect[3] <= 0) throw new AutomationException("\"rect\" must be [x, y, width, height] in pixels");
            string window = Text(request, "window");
            bool center = request.TryGetProperty("center", out JsonElement value) && value.ValueKind == JsonValueKind.True;
            return await Ui.InvokeAsync(() => DialogCommands.Place(window, rect[0], rect[1], rect[2], rect[3], center));
        }

        private static async Task<object> CaptureAsync(JsonElement request)
        {
            string path = ElementSnapshot.PathFor(Text(request, "name"));
            Dispatcher ui = Ui;
            string window = Text(request, "window");
            string element = Text(request, "element");
            await Task.WhenAny(ui.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle).Task, Task.Delay(SettleLimit));
            double scale = request.TryGetProperty("scale", out JsonElement value) && value.ValueKind == JsonValueKind.Number ? value.GetDouble() : 1;
            return await ui.InvokeAsync(() => ElementSnapshot.Save(AutomationWindows.Target(window, element), path, scale));
        }

        /// <summary>A field that is a list of whole numbers; empty when it is not there.</summary>
        internal static IReadOnlyList<int> Numbers(JsonElement request, string field)
        {
            var list = new List<int>();
            if (request.TryGetProperty(field, out JsonElement value) && value.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in value.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.Number && item.TryGetInt32(out int number)) list.Add(number);
            }
            return list;
        }

        /// <summary>A field that is a list of texts; empty when it is not there.</summary>
        internal static IReadOnlyList<string> TextList(JsonElement request, string field)
        {
            var list = new List<string>();
            if (request.TryGetProperty(field, out JsonElement value) && value.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in value.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.String) list.Add(item.GetString());
            }
            return list;
        }

        /// <summary>A text field of the request, or null when it is not there.</summary>
        internal static string Text(JsonElement request, string field) =>
            request.TryGetProperty(field, out JsonElement value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }
}
