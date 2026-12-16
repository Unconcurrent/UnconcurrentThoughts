using System;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using FrontendControls;
using SoloDatabase.JsonSerializator;

namespace BenchMaster;

internal static partial class TypedJsonComparison
{
    private static void OutputScope(bool measure, bool decimalOnly, bool numericWritesOnly)
    {
        Console.WriteLine("OUTPUT_SCOPE owning results; indirect read=Parse.ToObject write=Serialize.WriteJson(JsonValue); identical UTF8 and UTF16 destination ownership");
        var amounts = new[] { 0M, 7M, 123.4500M, 4294967295M, 18446744073709551615M,
            0.1234567890123456789012345678M, 0.0000000000000000000000000001M, decimal.MaxValue };
        for (var index = 0; index < amounts.Length; index++)
            OutputCase("decimal-output-" + index, amounts[index], TrimFraction(amounts[index].ToString(CultureInfo.InvariantCulture)), false, measure);
        if (decimalOnly) { Console.WriteLine($"PASS decimal output values and ownership sink={sink}"); return; }
        OutputCase("output-byte",byte.MaxValue,"255",false,measure);
        OutputCase("output-sbyte",sbyte.MinValue,"-128",false,measure);
        OutputCase("output-int16",short.MinValue,"-32768",false,measure);
        OutputCase("output-uint16",ushort.MaxValue,"65535",false,measure);
        OutputCase("output-int32",int.MinValue,"-2147483648",false,measure);
        OutputCase("output-uint32",uint.MaxValue,"4294967295",false,measure);
        OutputCase("output-int64",long.MinValue,"-9223372036854775808",false,measure);
        OutputCase("output-uint64",ulong.MaxValue,"18446744073709551615",false,measure);
        Console.WriteLine($"OUTPUT_POINTER_WIDTH bits={IntPtr.Size * 8}");
        OutputCase("output-intptr",new IntPtr(-123456789),"-123456789",false,measure);
        OutputCase("output-uintptr",new UIntPtr(4000000000U),"4000000000",false,measure);
        OutputCase("output-single",1.25F,"1.25",false,measure);
        OutputCase("output-double",1.25,"1.25",false,measure);
        OutputCase("output-single-general",float.MaxValue,"3.4028235E+38",false,measure);
        OutputCase("output-double-general",double.MaxValue,"1.7976931348623157E+308",false,measure);
        OutputCase("output-half",Half.MaxValue,"65500",false,measure);
        OutputCase("output-char",char.MaxValue,"65535",false,measure);
        OutputCase("output-bigint-inline",new BigInteger(-37),"-37",false,measure);
        OutputCase("output-bigint-wide",BigInteger.Pow(10,40)+17,"1"+new string('0',38)+"17",false,measure);
        OutputCase("output-boolean",true,"true",false,measure);
        if (!numericWritesOnly) {
        var guid = Guid.Parse("01234567-89ab-cdef-0123-456789abcdef");
        OutputCase("guid",guid,"\"01234567-89ab-cdef-0123-456789abcdef\"",true,measure);
        Base64Cases(measure);
        var ascii = "literal text 0123456789";
        OutputCase("output-string",ascii,"\""+ascii+"\"",true,measure);
        OutputCase("output-string-unicode","λ🚀<","\"λ🚀\\u003c\"",true,measure);
        }
        var model = new JsonComparisonModel {
            Name="plain ASCII", Integer=9007199254740993, Unsigned=uint.MaxValue, Ratio=1.25,
            Amount=0.1234567890123456789012345678M, Enabled=true, Numbers=new[] {1,-2,3},
            Child=new() {Name="child",Count=17}
        };
        var modelText=SoloText(model);
        CheckModel(JsonSerializer.Deserialize(modelText,ComparisonJsonContext.Default.JsonComparisonModel)!,model);
        OutputCase("output-model",model,modelText,!numericWritesOnly,measure,actual=>CheckModel(actual,model));
        Console.WriteLine($"PASS formatted output values and ownership sink={sink}");
    }

    private static void Base64Cases(bool measure)
    {
        foreach (var length in new[] {0,3,64,4096}) {
            var bytes = Enumerable.Range(0,length).Select(index => (byte)(index * 71)).ToArray();
            OutputCase("base64-"+length,bytes,"\""+Convert.ToBase64String(bytes)+"\"",true,measure);
        }
    }

    private static void ByteOutputs(bool measure)
    {
        Console.WriteLine("OUTPUT_SCOPE byte cases only; original owning calls and eight-operation rotation; reads=context");
        Base64Cases(measure);
        Console.WriteLine($"PASS formatted output values and ownership sink={sink}");
    }

    private static void AppendWrites(bool measure)
    {
        Console.WriteLine("OUTPUT_SCOPE append writes only; owning direct versus Serialize.WriteJson(JsonValue); power=uncontrolled");
        OutputCase("guid",Guid.Parse("01234567-89ab-cdef-0123-456789abcdef"),"\"01234567-89ab-cdef-0123-456789abcdef\"",false,measure);
        foreach(var length in new[] {3,64,4096}) {
            var bytes=Enumerable.Range(0,length).Select(index=>(byte)(index*71)).ToArray();
            OutputCase("base64-"+length,bytes,"\""+Convert.ToBase64String(bytes)+"\"",false,measure);
        }
        OutputCase("output-string-unicode","λ🚀<","\"λ🚀\\u003c\"",false,measure);
        Console.WriteLine($"PASS append output values and ownership sink={sink}");
    }

    private static string TrimFraction(string text)
    {
        if (!text.Contains('.')) return text;
        return text.TrimEnd('0').TrimEnd('.');
    }

    private static string TreeText<T>(T value)
    {
        var tree=JsonValue.Serialize(value);
        Span<char> destination=Span<char>.Empty;
        var count=JsonValue.WriteJson(ref tree,ref destination);
        return new string(destination[..count]);
    }

    private static byte[] TreeBytes<T>(T value)
    {
        var tree=JsonValue.Serialize(value);
        Span<byte> destination=Span<byte>.Empty;
        var count=JsonValue.WriteJson(ref tree,ref destination);
        return destination[..count].ToArray();
    }

    private static void OutputCase<T>(string name,T value,string text,bool reads,bool measure,Action<T>? checkValue=null)
    {
        var input=Encoding.UTF8.GetBytes(text);
        Action<string> checkChars=actual=>Require(actual==text);
        Action<byte[]> checkBytes=actual=>Require(actual.AsSpan().SequenceEqual(input));
        Func<string> directChars=()=>SoloText(value);
        Func<byte[]> directBytes=()=>SoloBytes(value);
        Func<string> treeChars=()=>TreeText(value);
        Func<byte[]> treeBytes=()=>TreeBytes(value);
        checkChars(directChars());checkBytes(directBytes());
        var treeMatches=true; var treeReason="tree-precision-or-range-does-not-match";
        try { treeMatches=treeChars()==text && treeBytes().AsSpan().SequenceEqual(input); }
        catch (OverflowException) { treeMatches=false; }
        catch (InvalidCastException) { treeMatches=false; treeReason="tree-serialize-raises-InvalidCastException"; }
        Console.WriteLine($"OUTPUT_CASE name={name} chars={text.Length} indirect-wire-match={treeMatches}");
        if(!treeMatches) Console.WriteLine($"OMITTED case={name} engine=indirect reason={treeReason}");
        Func<T> readChars=()=>JsonValue.ParseInto<T>(text.AsSpan());
        Func<T> readBytes=()=>JsonValue.ParseInto<T>(input.AsSpan());
        Func<T> treeReadChars=()=>JsonValue.Parse(text.AsSpan()).ToObject<T>();
        Func<T> treeReadBytes=()=>JsonValue.Parse(input.AsSpan()).ToObject<T>();
        Action<T> checkRead=actual=> { checkValue?.Invoke(actual); checkChars(SoloText(actual)); };
        if(reads) { checkRead(readChars());checkRead(readBytes());checkRead(treeReadChars());checkRead(treeReadBytes()); }
        if(!measure)return;
        for(var warm=0;warm<64;warm++) {
            sink += directChars().Length + directBytes().Length;
            if(treeMatches) sink += treeChars().Length + treeBytes().Length;
            if(reads) {GC.KeepAlive(readChars());GC.KeepAlive(readBytes());GC.KeepAlive(treeReadChars());GC.KeepAlive(treeReadBytes());}
        }
        for(var sample=0;sample<5;sample++) {
            var operations=new System.Collections.Generic.List<Action> {
                ()=>Measure(name,"direct","write-utf16",sample,1000,directChars,actual=>actual.Length,checkChars),
                ()=>Measure(name,"direct","write-utf8",sample,1000,directBytes,actual=>actual.Length,checkBytes)
            };
            if(treeMatches) {
                operations.Add(()=>Measure(name,"indirect","write-utf16",sample,1000,treeChars,actual=>actual.Length,checkChars));
                operations.Add(()=>Measure(name,"indirect","write-utf8",sample,1000,treeBytes,actual=>actual.Length,checkBytes));
            }
            if(reads) {
                operations.Add(()=>Measure(name,"direct","read-utf16",sample,1000,readChars,_=>1,checkRead));
                operations.Add(()=>Measure(name,"direct","read-utf8",sample,1000,readBytes,_=>1,checkRead));
                operations.Add(()=>Measure(name,"indirect","read-utf16",sample,1000,treeReadChars,_=>1,checkRead));
                operations.Add(()=>Measure(name,"indirect","read-utf8",sample,1000,treeReadBytes,_=>1,checkRead));
            }
            for(var offset=0;offset<operations.Count;offset++) operations[(offset+sample)%operations.Count]();
        }
    }
}
