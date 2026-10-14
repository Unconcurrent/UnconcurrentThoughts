#nullable enable
using System;
using System.Buffers;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Text.Unicode;
using FrontendControls;
using SoloDatabase.JsonSerializator;
#if !JSON_NATIVE_COMPARISON
using Newtonsoft.Json.Serialization;
#endif

namespace BenchMaster;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Default)]
[JsonSerializable(typeof(JsonComparisonModel))]
[JsonSerializable(typeof(JsonComparisonChild))]
[JsonSerializable(typeof(int[]))]
[JsonSerializable(typeof(string))]
internal partial class ComparisonJsonContext : JsonSerializerContext { }

[SoloDatabase.SoloDBAOT(typeof(byte))]
[SoloDatabase.SoloDBAOT(typeof(sbyte))]
[SoloDatabase.SoloDBAOT(typeof(short))]
[SoloDatabase.SoloDBAOT(typeof(ushort))]
[SoloDatabase.SoloDBAOT(typeof(int))]
[SoloDatabase.SoloDBAOT(typeof(uint))]
[SoloDatabase.SoloDBAOT(typeof(long))]
[SoloDatabase.SoloDBAOT(typeof(ulong))]
[SoloDatabase.SoloDBAOT(typeof(IntPtr))]
[SoloDatabase.SoloDBAOT(typeof(UIntPtr))]
[SoloDatabase.SoloDBAOT(typeof(Half))]
[SoloDatabase.SoloDBAOT(typeof(float))]
[SoloDatabase.SoloDBAOT(typeof(double))]
[SoloDatabase.SoloDBAOT(typeof(decimal))]
[SoloDatabase.SoloDBAOT(typeof(Guid))]
[SoloDatabase.SoloDBAOT(typeof(byte[]))]
[SoloDatabase.SoloDBAOT(typeof(char))]
[SoloDatabase.SoloDBAOT(typeof(System.Numerics.BigInteger))]
[SoloDatabase.SoloDBAOT(typeof(JsonValue))]
internal static partial class TypedJsonComparison
{
    private static readonly JavaScriptEncoder UnicodeEncoder = JavaScriptEncoder.Create(UnicodeRanges.All);
#if !JSON_NATIVE_COMPARISON
    private static readonly Newtonsoft.Json.JsonSerializer JsonNet = Newtonsoft.Json.JsonSerializer.Create(new() {
        CheckAdditionalContent = true, ContractResolver = new DefaultContractResolver(), StringEscapeHandling = Newtonsoft.Json.StringEscapeHandling.EscapeHtml,
        Culture = CultureInfo.InvariantCulture
    });
#endif
    private static long sink;

    internal static void Run(bool generated, bool measure, bool includeHalf = true, bool stringReadsOnly = false, bool optionalOnly = false, bool outputOnly = false, bool decimalOnly = false, bool numericWritesOnly = false, bool nameReadsOnly = false, bool appendWritesOnly = false, bool byteOutputsOnly = false)
    {
        Console.WriteLine($"ENV runtime={RuntimeInformation.FrameworkDescription} platform={RuntimeInformation.RuntimeIdentifier} dynamic={System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported} route={(generated ? "generated" : "ordinary")} solodb={typeof(JsonValue).Assembly.GetCustomAttributes(typeof(System.Runtime.Versioning.TargetFrameworkAttribute),false).Cast<System.Runtime.Versioning.TargetFrameworkAttribute>().SingleOrDefault()?.FrameworkName ?? "unavailable"} stj={typeof(JsonSerializer).Assembly.GetName().Version} tiered={Environment.GetEnvironmentVariable("DOTNET_TieredCompilation") ?? "default"}");
#if !JSON_NATIVE_COMPARISON
        Console.WriteLine($"ENV newtonsoft={typeof(Newtonsoft.Json.JsonSerializer).Assembly.GetName().Version} package=13.0.4 contracts=reused escaping=EscapeHtml");
#else
        Console.WriteLine("ENV newtonsoft=omitted native reflection contracts not established");
#endif
        AppContext.SetSwitch("SoloDB.Metadata.DynamicDiscovery", !generated);
        if (generated) {
            var clock = Stopwatch.StartNew();
            SoloDBAOT.Register();
            JsonComparisonFixture.Register();
            Console.WriteLine($"SETUP generated-registration-ms={clock.Elapsed.TotalMilliseconds:F3}");
        }
        if(byteOutputsOnly) { ByteOutputs(measure); return; }
        if(appendWritesOnly) { AppendWrites(measure); return; }
        if(nameReadsOnly) { NameReads(measure); return; }
        if(optionalOnly) { OptionalRoots(measure); return; }
        if(outputOnly || decimalOnly || numericWritesOnly) { OutputScope(measure,decimalOnly,numericWritesOnly); return; }
        Require(JsonValue.ParseInto<string>("\"\"".AsSpan()) == "");
        Require(JsonValue.ParseInto<string>(Encoding.UTF8.GetBytes("\"\"").AsSpan()) == "");
        var model = new JsonComparisonModel {
            Name = "plain ASCII", Integer = 9007199254740993, Unsigned = uint.MaxValue,
            Ratio = 1.25, Amount = 0.1234567890123456789012345678M, Enabled = true,
            Numbers = new[] {1,-2,3,4,5,6,7,8,9}, Child = new() {Name="child",Count=17}
        };
        Case("primitive-object",model,ComparisonJsonContext.Default.JsonComparisonModel,v => CheckModel(v,model),800,measure,stringReadsOnly);
        var escaped = new JsonComparisonModel {
            Name = "λ 🚀 <tag>&' quote\" slash\\ line\n\t\0", Integer = long.MaxValue,
            Unsigned=uint.MaxValue,Ratio=1.25,Amount=model.Amount,Enabled=true,Optional=17,
            Numbers=model.Numbers,Child=new() {Name="nested é\n",Count=31}
        };
        Case("escaped-nested",escaped,ComparisonJsonContext.Default.JsonComparisonModel,v => CheckModel(v,escaped),800,measure,stringReadsOnly);
        var text = string.Concat(Enumerable.Repeat("ASCII long string: 0123456789 ",40));
        Case("plain-string",text,ComparisonJsonContext.Default.String,v => Require(v == text),800,measure,stringReadsOnly);
        var unicode = string.Concat(Enumerable.Repeat("plain é λ 中 🚀 tail ",40));
        ReadStringCase("unicode-string",unicode,measure);
        if (stringReadsOnly) {
            Console.WriteLine($"PASS typed-json string reads complete values and ownership sink={sink}");
            return;
        }
        foreach (var length in new[] {9,4096}) {
            var values = Enumerable.Range(0,length).Select(i => i%2 == 0 ? i : -i).ToArray();
            Case("array-"+length,values,ComparisonJsonContext.Default.Int32Array,v => Require(v.SequenceEqual(values)),length==9?800:80,measure);
        }
        NumericRoots(measure,includeHalf);
        Console.WriteLine($"PASS typed-json complete values and ownership sink={sink}");
    }

    private static void ReadStringCase(string name,string expected,bool measure)
    {
        // Fixed unescaped input; default STJ escaping would turn this into another escape cell.
        var input = "\"" + expected + "\"";
        var bytes = Encoding.UTF8.GetBytes(input);
        Func<string> chars = () => JsonValue.ParseInto<string>(input.AsSpan());
        Func<string> utf8 = () => JsonValue.ParseInto<string>(bytes.AsSpan());
        Action<string> verify = value => Require(value == expected);
        verify(chars()); verify(utf8());
        Console.WriteLine($"STRING_READ_INPUT case={name} chars={input.Length} bytes={bytes.Length} escaped=false");
        if (!measure) return;
        for (var warm=0;warm<64;warm++) { verify(chars()); verify(utf8()); }
        for (var sample=0;sample<5;sample++) {
            if (sample%2==0) {
                Measure(name,"solodb","read-utf16",sample,800,chars,_=>1,verify);
                Measure(name,"solodb","read-utf8",sample,800,utf8,_=>1,verify);
            }
            else {
                Measure(name,"solodb","read-utf8",sample,800,utf8,_=>1,verify);
                Measure(name,"solodb","read-utf16",sample,800,chars,_=>1,verify);
            }
        }
    }

    private static void NumericRoots(bool measure,bool includeHalf)
    {
        Root("byte","251",(byte)251,measure);
        Root("sbyte","-123",(sbyte)-123,measure);
        Root("int16","-30123",(short)-30123,measure);
        Root("uint16","60123",(ushort)60123,measure);
        Root("int32","-2000123456",-2000123456,measure);
        Root("uint32","4000123456",4000123456U,measure);
        Root("int64","-9007199254740993",-9007199254740993L,measure);
        Root("uint64","18014398509481985",18014398509481985UL,measure);
        Console.WriteLine($"NUMERIC_POINTER_WIDTH bits={IntPtr.Size*8}");
        if (IntPtr.Size==8) {
            Root("intptr","-9007199254740993",new IntPtr(-9007199254740993L),measure);
            Root("uintptr","18014398509481985",new UIntPtr(18014398509481985UL),measure);
        }
        else {
            Root("intptr","-2000123456",new IntPtr(-2000123456),measure);
            Root("uintptr","4000123456",new UIntPtr(4000123456U),measure);
        }
        Root("single-general","3.4028234663852886e38",float.MaxValue,measure);
        Root("double-general","1.7976931348623157e308",double.MaxValue,measure);
        Root("decimal","0.1234567890123456789012345678",0.1234567890123456789012345678M,measure);
        if (includeHalf) Root("half","65504",Half.MaxValue,measure);
        else Console.WriteLine("OMITTED case=numeric-half reason=not-admitted-in-this-comparison");
    }

    private static void Root<T>(string name,string text,T expected,bool measure) where T : IEquatable<T>
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        Func<T> chars = () => JsonValue.ParseInto<T>(text.AsSpan());
        Func<T> utf8 = () => JsonValue.ParseInto<T>(bytes.AsSpan());
        Action<T> verify = value => Require(expected.Equals(value));
        verify(chars()); verify(utf8());
        Console.WriteLine($"NUMERIC_ROOT case=numeric-{name} literal={text}");
        if (!measure) return;
        for (var warm=0;warm<64;warm++) { verify(chars()); verify(utf8()); }
        for (var sample=0;sample<5;sample++)
        {
            if (sample%2==0) {
                Measure("numeric-"+name,"solodb","read-utf16",sample,10000,chars,_=>1,verify);
                Measure("numeric-"+name,"solodb","read-utf8",sample,10000,utf8,_=>1,verify);
            }
            else {
                Measure("numeric-"+name,"solodb","read-utf8",sample,10000,utf8,_=>1,verify);
                Measure("numeric-"+name,"solodb","read-utf16",sample,10000,chars,_=>1,verify);
            }
        }
    }

    private static void CheckModel(JsonComparisonModel actual, JsonComparisonModel expected)
    {
        Require(actual.Name==expected.Name && actual.Integer==expected.Integer && actual.Unsigned==expected.Unsigned &&
            actual.Ratio==expected.Ratio && actual.Amount==expected.Amount && actual.Enabled==expected.Enabled &&
            actual.Optional==expected.Optional && actual.Missing==expected.Missing && actual.Numbers.SequenceEqual(expected.Numbers) &&
            actual.Child?.Name==expected.Child?.Name && actual.Child?.Count==expected.Child?.Count);
    }
    private static void Require(bool condition) { if (!condition) throw new InvalidOperationException("JSON comparison changed a declared value or ownership contract."); }

    private static void Case<T>(string name,T value,JsonTypeInfo<T> type,Action<T> verify,int iterations,bool measure,bool readsOnly = false)
    {
        // One common strict input for every reader; output policy is verified separately.
        var input = JsonSerializer.Serialize(value,type);
        var inputBytes = Encoding.UTF8.GetBytes(input);
        var setup = Stopwatch.StartNew();
        verify(JsonValue.ParseInto<T>(input.AsSpan()));
        var coldRead = setup.Elapsed.TotalMilliseconds;
        setup.Restart(); var soloText = SoloText(value); var coldWrite = setup.Elapsed.TotalMilliseconds;
        Console.WriteLine($"FIRST_CALL_IN_INITIALIZED_PROCESS case={name} solo-read-ms={coldRead:F3} solo-write-ms={coldWrite:F3}");
        var writes = new (string Name,Func<string>? Text,Func<byte[]> Bytes)[] {
            ("solodb",() => SoloText(value),() => SoloBytes(value)),
            ("stj-owned",() => JsonSerializer.Serialize(value,type),() => JsonSerializer.SerializeToUtf8Bytes(value,type)),
            ("stj-writer",() => Encoding.UTF8.GetString(StjWriter(value,type)),() => StjWriter(value,type)),
#if !JSON_NATIVE_COMPARISON
            ("newtonsoft",() => NewtonsoftText(value),() => Encoding.UTF8.GetBytes(NewtonsoftText(value))),
            ("newtonsoft-stream",null,() => NewtonsoftBytes(value)),
#endif
        };
        var reads = new (string Name,Func<T>? Chars,Func<T> Bytes)[] {
            ("solodb",() => JsonValue.ParseInto<T>(input.AsSpan()),() => JsonValue.ParseInto<T>(inputBytes.AsSpan())),
            ("stj",() => JsonSerializer.Deserialize(input.AsSpan(),type)!,() => JsonSerializer.Deserialize(inputBytes.AsSpan(),type)!),
#if !JSON_NATIVE_COMPARISON
            ("newtonsoft",() => NewtonsoftRead<T>(input),() => NewtonsoftRead<T>(Encoding.UTF8.GetString(inputBytes))),
            ("newtonsoft-stream",null,() => NewtonsoftReadBytes<T>(inputBytes)),
#endif
        };
        foreach (var writer in readsOnly ? Array.Empty<(string Name,Func<string>? Text,Func<byte[]> Bytes)>() : writes) {
            var first = Stopwatch.StartNew();
            var bytes = writer.Bytes();
            Console.WriteLine($"FIRST_CALL_IN_INITIALIZED_PROCESS case={name} engine={writer.Name} utf8-write-ms={first.Elapsed.TotalMilliseconds:F3}");
            var text = writer.Text is { } toText ? toText() : Encoding.UTF8.GetString(bytes);
            verify(JsonSerializer.Deserialize(text,type)!); verify(JsonSerializer.Deserialize(bytes,type)!);
            Require(Encoding.UTF8.GetString(bytes)==text);
            // A later call cannot change an independently published earlier result.
            var snapshot=(byte[])bytes.Clone(); writer.Bytes(); Require(bytes.SequenceEqual(snapshot));
            Console.WriteLine($"WIRE case={name} engine={writer.Name} chars={text.Length} bytes={bytes.Length} exact-solo={text==soloText} stj-route={(writer.Name=="stj-writer" ? (type.SerializeHandler is not null ? "direct-generated-handler" : "intrinsic") : writer.Name=="stj-owned" ? (type.SerializeHandler is not null ? "default-options-generated-handler" : "intrinsic") : "not-stj")} input-bytes={inputBytes.Length}");
        }
        foreach (var reader in reads) { if(reader.Chars is { } chars) verify(chars());verify(reader.Bytes()); }
        if (!measure) return;
        foreach (var writer in readsOnly ? Array.Empty<(string Name,Func<string>? Text,Func<byte[]> Bytes)>() : writes) { for(var i=0;i<64;i++) { if(writer.Text is { } chars) sink+=chars().Length; sink+=writer.Bytes().Length; } }
        foreach (var reader in reads) { for(var i=0;i<64;i++) { if(reader.Chars is { } chars) GC.KeepAlive(chars());GC.KeepAlive(reader.Bytes()); } }
        for (var sample=0;sample<5;sample++) {
            for(var offset=0;offset<(readsOnly ? 0 : writes.Length);offset++) {
                var writer=writes[(offset+sample)%writes.Length];
                if(writer.Text is { } chars) Measure(name,writer.Name,"write-utf16",sample,iterations,chars,text=>text.Length,text=>verify(JsonSerializer.Deserialize(text,type)!));
                Measure(name,writer.Name,"write-utf8",sample,iterations,writer.Bytes,bytes=>bytes.Length,bytes=>verify(JsonSerializer.Deserialize(bytes,type)!));
            }
            for(var offset=0;offset<reads.Length;offset++) {
                var reader=reads[(offset+sample)%reads.Length];
                if(reader.Chars is { } chars) Measure(name,reader.Name,"read-utf16",sample,iterations,chars,_=>1,verify);
                Measure(name,reader.Name,"read-utf8",sample,iterations,reader.Bytes,_=>1,verify);
            }
        }
    }

    private static void Measure<T>(string name,string engine,string operation,int sample,int iterations,Func<T> operationBody,Func<T,int> consume,Action<T> verify)
    {
        T last=default!; long count=0;
        var clock=new Stopwatch(); var allocated=GC.GetAllocatedBytesForCurrentThread();clock.Start();
        for(var i=0;i<iterations;i++) { last=operationBody();count+=consume(last); }
        clock.Stop();allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;sink+=count;verify(last);
        Console.WriteLine(FormattableString.Invariant($"SAMPLE case={name} engine={engine} operation={operation} sample={sample} iterations={iterations} us={clock.Elapsed.TotalMilliseconds*1000/iterations:F3} bytes={(double)allocated/iterations:F1}"));
    }
    private static string SoloText<T>(T value) { Span<char> span=Span<char>.Empty;var count=JsonValue.WriteJson(value,ref span);return new string(span[..count]); }
    private static byte[] SoloBytes<T>(T value) { Span<byte> span=Span<byte>.Empty;var count=JsonValue.WriteJson(value,ref span);return span[..count].ToArray(); }
    private static byte[] StjWriter<T>(T value,JsonTypeInfo<T> type)
    {
        var output=new ArrayBufferWriter<byte>();
        using(var writer=new Utf8JsonWriter(output,new() { Encoder=UnicodeEncoder })) {
            if(type.SerializeHandler is { } handler) { handler(writer,value);writer.Flush(); }
            else JsonSerializer.Serialize(writer,value,type);
        }
        return output.WrittenSpan.ToArray();
    }
#if !JSON_NATIVE_COMPARISON
    private static string NewtonsoftText<T>(T value)
    {
        using var output=new StringWriter(CultureInfo.InvariantCulture);
        using(var writer=new Newtonsoft.Json.JsonTextWriter(output)) JsonNet.Serialize(writer,value);
        return output.ToString();
    }
    private static byte[] NewtonsoftBytes<T>(T value)
    {
        using var output=new MemoryStream();
        using(var text=new StreamWriter(output,new UTF8Encoding(false),1024,true))
        using(var writer=new Newtonsoft.Json.JsonTextWriter(text)) { JsonNet.Serialize(writer,value);writer.Flush(); }
        return output.ToArray();
    }
    private static T NewtonsoftRead<T>(string json)
    {
        using var text=new StringReader(json);using var reader=new Newtonsoft.Json.JsonTextReader(text);
        return JsonNet.Deserialize<T>(reader)!;
    }
    private static T NewtonsoftReadBytes<T>(byte[] json)
    {
        using var input=new MemoryStream(json,false);using var text=new StreamReader(input,Encoding.UTF8,false,1024);
        using var reader=new Newtonsoft.Json.JsonTextReader(text);return JsonNet.Deserialize<T>(reader)!;
    }
#endif
}
