
using Spectre.Console.Cli;

namespace Shiron.Lunary.CLI.Commands;

public sealed class InitCommand : Command<InitCommand.Settings> {
    public sealed class Settings : CommandSettings {
    }

    public override int Execute(CommandContext context, Settings settings) {
        Console.WriteLine("Initializing Lunary project...");

        return 0;
    }
}
