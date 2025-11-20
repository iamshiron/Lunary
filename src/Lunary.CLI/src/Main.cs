using Shiron.Lunary;
using Shiron.Lunary.CLI.Commands;
using Spectre.Console.Cli;

const string VERSION = "0.0.1";
const string APP_NAME = "Lunary";

var app = new CommandApp();
app.Configure(c => {
    _ = c.SetApplicationVersion(VERSION)
        .SetApplicationName(APP_NAME.ToLower());

    _ = c.AddCommand<InitCommand>("init");
});

await app.RunAsync(args);
