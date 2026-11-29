using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ManagedShell.Common.Logging;

namespace UltraWinBar.Automation
{
    /// <summary>
    /// The pipe a script drives the program through: one script at a time connects, sends a line of JSON for a command and
    /// gets a line of JSON back. Only the user the program runs as can connect.
    /// </summary>
    internal sealed class AutomationServer : IDisposable
    {
        private readonly CancellationTokenSource stop = new();
        private readonly Func<string, Task<string>> handle;

        internal AutomationServer(Func<string, Task<string>> handle)
        {
            this.handle = handle;
            _ = Task.Run(ServeAsync);
            ShellLogger.Info($"Automation: pipe {AutomationMode.PipeName} is open");
        }

        private async Task ServeAsync()
        {
            UTF8Encoding utf8 = new(false);
            while (!stop.IsCancellationRequested)
            {
                try
                {
                    using var pipe = new NamedPipeServerStream(AutomationMode.PipeName, PipeDirection.InOut, 1,
                        PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                    await pipe.WaitForConnectionAsync(stop.Token).ConfigureAwait(false);
                    using var reader = new StreamReader(pipe, utf8);
                    using var writer = new StreamWriter(pipe, utf8) { AutoFlush = true };
                    string line;
                    while ((line = await reader.ReadLineAsync().ConfigureAwait(false)) != null)
                    {
                        await writer.WriteLineAsync(await handle(line).ConfigureAwait(false)).ConfigureAwait(false);
                    }
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (IOException e)
                {
                    // The script went away in the middle of a command: the next one gets a fresh pipe.
                    ShellLogger.Debug($"Automation: the script left: {e.Message}");
                }
                catch (Exception e)
                {
                    ShellLogger.Error($"Automation: the pipe failed: {e.Message}");
                    await Task.Delay(500).ConfigureAwait(false);
                }
            }
        }

        public void Dispose() => stop.Cancel();
    }
}
