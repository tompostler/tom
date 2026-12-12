using System.CommandLine;
using Unlimitedinf.Utilities.Extensions;

namespace Unlimitedinf.Tom.Commands
{
    internal static class ConvertCommand
    {
        public static Command Create()
        {
            Command rootCommand = new("convert", "Convert one thing to another.");

            Argument<string> sourceArgument = new("source")
            {
                Description = "The source value of any size, in the base given by --from. A leading '-' marks a negative number."
            };
            Argument<byte> targetBaseArgument = new("base")
            {
                Description = "The target baseX, where X is [2,63]."
            };
            Option<byte> fromBaseOption = new("--from", "-f")
            {
                Description = "The source baseX, where X is [2,63]. Letters are case-insensitive up to base36.",
                DefaultValueFactory = _ => 10,
            };
            Command baseCommand = new("base", "Convert from baseX (default base10) to baseY.")
            {
                sourceArgument,
                targetBaseArgument,
                fromBaseOption,
            };
            baseCommand.SetAction(parseResult =>
            {
                string source = parseResult.GetRequiredValue(sourceArgument);
                byte targetBase = parseResult.GetRequiredValue(targetBaseArgument);
                byte fromBase = parseResult.GetValue(fromBaseOption);
                HandleBase(source, fromBase, targetBase);
            });

            rootCommand.Subcommands.Add(baseCommand);
            return rootCommand;
        }

        private static void HandleBase(string source, byte fromBase, byte targetBase) => Console.WriteLine(source.FromBaseXBigInteger(fromBase).ToBaseX(targetBase));
    }
}
