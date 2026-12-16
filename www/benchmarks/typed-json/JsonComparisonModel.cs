using SoloDatabase;

namespace FrontendControls;

[SoloDBAOT]
public sealed class JsonComparisonModel
{
    public string Name { get; set; } = "";
    public long Integer { get; set; }
    public uint Unsigned { get; set; }
    public double Ratio { get; set; }
    public decimal Amount { get; set; }
    public bool Enabled { get; set; }
    public int? Optional { get; set; }
    public string? Missing { get; set; }
    public int[] Numbers { get; set; } = System.Array.Empty<int>();
    public JsonComparisonChild? Child { get; set; }
}

[SoloDBAOT]
public sealed class JsonComparisonChild
{
    public string Name { get; set; } = "";
    public int Count { get; set; }
}
