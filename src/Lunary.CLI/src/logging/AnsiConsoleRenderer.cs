
using Shiron.Logging;
using Shiron.Logging.Renderer;
using Shiron.Utils;
using Spectre.Console;

namespace Shiron.Lunary.CLI.Logging;

public class AnsiConsoleRenderer : ILogRenderer {
    public bool RenderLog(ILogEntry entry) {
        switch (entry) {
            case BasicLogEntry e:
                Console.WriteLine($"<{TimeUtils.FormatTimestamp(e.Timestamp)}>[{e.Level}]: {e.Message}");
                return true;
            case MarkupLogEntry e:
                AnsiConsole.MarkupLine($"<{TimeUtils.FormatTimestamp(e.Timestamp)}>[[{e.Level}]]: {e.Message}");
                return true;
            default:
                return false;
        }
    }
}
