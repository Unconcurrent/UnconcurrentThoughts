using System;

namespace BenchMaster;

internal static partial class TypedJsonComparison
{
    private static void OptionalRoots(bool measure) => throw new NotSupportedException("Optional roots are not part of the output observations.");
    private static void NameReads(bool measure) => throw new NotSupportedException("Name reads are not part of the output observations.");

    private static int Main(string[] args)
    {
        if (args.Length != 1 || (args[0] != "ordinary" && args[0] != "generated"))
        {
            Console.Error.WriteLine("Usage: BenchMaster ordinary|generated");
            return 2;
        }
        Run(generated: args[0] == "generated", measure: true, outputOnly: true);
        return 0;
    }
}
