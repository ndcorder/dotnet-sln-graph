using SlnGraph.Commands;
using Spectre.Console.Cli;

var app = new CommandApp<GraphCommand>();
return app.Run(args);
