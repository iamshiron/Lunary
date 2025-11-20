using Shiron.Logging;
using Shiron.Lunary;
using Shiron.Lunary.CLI.Commands;
using Shiron.Lunary.CLI.Logging;
using Spectre.Console.Cli;

const string VERSION = "0.0.1";
const string APP_NAME = "Lunary";

var logger = new Logger(null);
logger.AddRenderer(new AnsiConsoleRenderer());

var app = new CommandApp();
app.Configure(c => {
    _ = c.SetApplicationVersion(VERSION)
        .SetApplicationName(APP_NAME.ToLower());

    _ = c.AddCommand<InitCommand>("init");
});

await app.RunAsync(args);
