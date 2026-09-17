using System.Diagnostics;
using System.Text.Json;
using SJ=SoloDatabase.JsonSerializator.JsonValue;
using MJ=MongoDB.Bson.BsonDocument;
using MongoDB.Bson;
using MongoDB.Bson.IO;

var documentCases=Directory.EnumerateFiles(Path.Combine(AppContext.BaseDirectory,"Documents"),"*.json")
    .OrderBy(path=>path,StringComparer.Ordinal)
    .Select(path=>(name:Path.GetFileNameWithoutExtension(path),text:File.ReadAllText(path),json5:false)).ToArray();
if(documentCases.Length==0)throw new InvalidOperationException("No document fixtures found");
var cases=documentCases.Concat(new (string name,string text,bool json5)[] {
    ("unquoted-key","{name:'sample'}",true),
    ("trailing-comma","{\"name\":\"sample\",}",true),
    ("comment","{/* note */\"name\":\"sample\"}",true),
    ("hexadecimal","{\"number\":0x10}",true)
}).ToArray();
var parsers=new (string name,Func<string,object> parse)[] {
    ("SoloDB",s=>SJ.Parse(s)),("LiteDB",s=>LiteDB.JsonSerializer.Deserialize(s)),("MongoDB",s=>MJ.Parse(s))
};
var mongoJsonSettings=new JsonWriterSettings {OutputMode=JsonOutputMode.RelaxedExtendedJson};
string Render(object value)=>value switch {
    SJ json=>json.ToJsonString(),
    LiteDB.BsonValue json=>LiteDB.JsonSerializer.Serialize(json),
    MJ json=>json.ToJson(mongoJsonSettings),
    _=>throw new Exception("unknown DOM")
};
bool EqualNumber(JsonElement expected,string actual)
{
    var number=expected.GetRawText();
    // Fractional JSON numbers may be stored as binary64 and rendered with more digits.
    // Compare that exact binary value, not decimal spellings or an epsilon.
    if(number.IndexOfAny(new[]{'.','e','E'})>=0)
        return expected.GetDouble().Equals(double.Parse(actual,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture));
    return expected.GetDecimal()==decimal.Parse(actual,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture);
}
bool Equal(JsonElement left,JsonElement right)
{
    // LiteDB renders BSON numeric types through Extended JSON wrappers.
    if(left.ValueKind==JsonValueKind.Number && right.ValueKind==JsonValueKind.Object && right.EnumerateObject().Count()==1)
        foreach(string name in new[]{"$numberLong","$numberDecimal","$numberDouble"})
            if(right.TryGetProperty(name,out var number))return EqualNumber(left,number.GetString());
    if(left.ValueKind!=right.ValueKind)return false;
    return left.ValueKind switch {
        JsonValueKind.Object=>left.EnumerateObject().Count()==right.EnumerateObject().Count()&&left.EnumerateObject().All(p=>right.TryGetProperty(p.Name,out var value)&&Equal(p.Value,value)),
        JsonValueKind.Array=>left.GetArrayLength()==right.GetArrayLength()&&left.EnumerateArray().Zip(right.EnumerateArray()).All(pair=>Equal(pair.First,pair.Second)),
        JsonValueKind.Number=>EqualNumber(left,right.GetRawText()),
        JsonValueKind.String=>left.GetString()==right.GetString(),
        _=>left.GetRawText()==right.GetRawText()
    };
}
var results=new List<object>();
foreach(var item in cases) {
    var accepted=new bool[parsers.Length];
    var serializedBytes=new int[parsers.Length];
    var samples=Enumerable.Range(0,parsers.Length).Select(_=>new List<(double ms,long bytes)>()).ToArray();
    for(int pi=0;pi<parsers.Length;pi++) {
        var parser=parsers[pi];object value;
        try {value=parser.parse(item.text);}catch(Exception ex) {results.Add(new {corpus=item.name,parser=parser.name,item.json5,accepted=false,error=ex.GetType().FullName,ex.Message});continue;}
        string expected=item.json5?(item.name=="hexadecimal"?"{\"number\":16}":"{\"name\":\"sample\"}"):item.text;
        string rendered=Render(value);
        using var oracle=JsonDocument.Parse(expected);using var actual=JsonDocument.Parse(rendered);
        if(!Equal(oracle.RootElement,actual.RootElement))throw new Exception(parser.name+" semantic mismatch on "+item.name+": "+Render(value));
        accepted[pi]=true;serializedBytes[pi]=System.Text.Encoding.UTF8.GetByteCount(rendered);
        if(!item.json5)for(int warm=0;warm<1000;warm++)GC.KeepAlive(Render(parser.parse(item.text)));
    }
    if(!item.json5)for(int iteration=0;iteration<6;iteration++)for(int j=0;j<parsers.Length;j++) {
        int pi=(iteration+j)%parsers.Length;if(!accepted[pi])continue;
        var parser=parsers[pi];string rendered=null;
        long before=GC.GetAllocatedBytesForCurrentThread();var watch=Stopwatch.StartNew();
        for(int i=0;i<10000;i++)rendered=Render(parser.parse(item.text));
        watch.Stop();long allocated=GC.GetAllocatedBytesForCurrentThread()-before;GC.KeepAlive(rendered);
        using var expected=JsonDocument.Parse(item.text);using var actual=JsonDocument.Parse(rendered);
        if(!Equal(expected.RootElement,actual.RootElement))throw new Exception(parser.name+" round-trip mismatch on "+item.name);
        samples[pi].Add((watch.Elapsed.TotalMilliseconds,allocated));
    }
    for(int pi=0;pi<parsers.Length;pi++)if(accepted[pi]) {
        if(item.json5) {results.Add(new {corpus=item.name,parser=parsers[pi].name,item.json5,accepted=true});continue;}
        var times=samples[pi].Select(x=>x.ms).Order().ToArray();
        results.Add(new {corpus=item.name,parser=parsers[pi].name,item.json5,accepted=true,roundTripsPerSample=10000,serializedUtf8Bytes=serializedBytes[pi],medianMs=(times[2]+times[3])/2,samples=samples[pi].Select(x=>new {x.ms,managedBytes=x.bytes})});
    }
}
File.WriteAllText(args[0],JsonSerializer.Serialize(new {operation="deserialize-and-serialize",documents=documentCases.Select(item=>new {item.name,file="Parsers/Documents/"+item.name+".json",utf8Bytes=System.Text.Encoding.UTF8.GetByteCount(item.text),characters=item.text.Length}),cases,results},new JsonSerializerOptions {WriteIndented=true,IncludeFields=true}));
Console.WriteLine("PASS JSON round-trip corpus completed; output values checked for every measured sample");
