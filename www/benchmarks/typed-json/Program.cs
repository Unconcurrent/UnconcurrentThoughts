using System;

namespace BenchMaster;

internal static partial class TypedJsonComparison
{
    private static void OptionalRoots(bool measure) => throw new NotSupportedException("Optional roots are not part of the output observations.");
    private static void NameReads(bool measure) => throw new NotSupportedException("Name reads are not part of the output observations.");

    private static int Main(string[] args)
    {
        // Without "engines" the run compares SoloDB direct with its own JsonValue tree;
        // with it, SoloDB direct runs beside System.Text.Json and Newtonsoft.Json.
        if (args.Length is < 1 or > 2 || (args[0] != "ordinary" && args[0] != "generated") || (args.Length == 2 && args[1] != "engines"))
        {
            Console.Error.WriteLine("Usage: BenchMaster ordinary|generated [engines]");
            return 2;
        }
        Run(generated: args[0] == "generated", measure: true, outputOnly: args.Length == 1);
        return 0;
    }
}
