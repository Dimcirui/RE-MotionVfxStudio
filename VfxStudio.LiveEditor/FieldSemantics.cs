using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using ReeLib.Efx;

namespace VfxStudio.LiveEditor;

/// <summary>One group of bits inside a flag field. Width 1 without options is an independent switch; a group with
/// options is exclusive. Locked bits change the file structure and are edited through the exact value only.</summary>
public sealed record FieldBitGroup(int Shift, int Width, string Label, string[]? Options = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Locked = false);
public sealed record FieldBits(string Summary, FieldBitGroup[] Groups);
/// <summary>When a field takes effect, as a test on another field of the same attribute. Field is that field's path;
/// Shift / Width pick a bit group of it (Width 1 when only Shift is given). In / Not list the values that make the
/// test true / false (enum names, true / false, or numbers); NonZero is true for any value other than 0 / false.
/// Any / All combine nested tests. Why says, for the user, what is switched off when the test fails.</summary>
public sealed record FieldCondition(string? Field, int? Shift, int? Width, string[]? In, string[]? Not, bool? NonZero,
    FieldCondition[]? Any, FieldCondition[]? All, string? Why);
/// <summary>What a field means, read from re4.exe. Status names the part that is not settled. When is set for fields
/// the engine reads only in some mode (another field's value).</summary>
public sealed record FieldSemantic(string? Help, string? Unit, string? Status, FieldBits? Bits, FieldCondition? When = null);

/// <summary>RE4 field semantics from FieldSemantics.re4.json, keyed by attribute type name and field path.
/// A key also covers the paths below it (AppearFrame covers AppearFrame.min). Only RE4 files get them:
/// other games may use the same names differently.</summary>
public static class FieldSemantics
{
    private static readonly Lazy<Dictionary<string, Dictionary<string, FieldSemantic>>> Table = new(Load);

    public static FieldSemantic? For(string? attributeType, string path, EfxVersion version)
    {
        if (version != EfxVersion.RE4 || attributeType == null || !Table.Value.TryGetValue(attributeType, out var fields)) return null;
        for (string key = path; key.Length > 0; key = Parent(key))
            if (fields.TryGetValue(key, out var semantic)) return semantic;
        return null;
    }

    /// <summary>Attribute type names that have entries (for tests and listings).</summary>
    public static IReadOnlyCollection<string> AttributeTypes => Table.Value.Keys;
    public static IReadOnlyDictionary<string, FieldSemantic> Fields(string attributeType) =>
        Table.Value.TryGetValue(attributeType, out var fields) ? fields : new Dictionary<string, FieldSemantic>();

    private static string Parent(string path)
    {
        int cut = Math.Max(path.LastIndexOf('.'), path.LastIndexOf('['));
        return cut > 0 ? path[..cut] : "";
    }

    private static FieldCondition? Condition(JsonNode? node)
    {
        if (node is not JsonObject o) return null;
        static string[]? Values(JsonNode? n) => n is JsonArray a ? a.Select(v => v switch
        {
            JsonValue x when x.TryGetValue(out bool b) => b ? "true" : "false",
            JsonValue x when x.TryGetValue(out string? t) => t!,
            _ => v!.ToJsonString()
        }).ToArray() : null;
        FieldCondition[]? List(JsonNode? n) => n is JsonArray a ? a.Select(v => Condition(v)!).ToArray() : null;
        int? shift = (int?)o["shift"];
        return new((string?)o["field"], shift, (int?)o["width"] ?? (shift == null ? null : 1), Values(o["in"]), Values(o["not"]),
            (bool?)o["nonZero"], List(o["any"]), List(o["all"]), (string?)o["why"]);
    }

    /// <summary>FieldSemantics.re4.json (read from re4.exe), then FieldSemantics.reasy.json (REasy's bit names and
    /// enum values) for what the first leaves empty: help, bits, and bit groups at shifts it does not describe.</summary>
    private static Dictionary<string, Dictionary<string, FieldSemantic>> Load()
    {
        var table = Read("FieldSemantics.re4.json");
        foreach (var (type, extra) in Read("FieldSemantics.reasy.json"))
        {
            if (!table.TryGetValue(type, out var fields)) table[type] = fields = new(StringComparer.Ordinal);
            foreach (var (path, add) in extra)
                fields[path] = fields.TryGetValue(path, out var own) ? Merge(own, add) : add;
        }
        return table;
    }

    private static FieldSemantic Merge(FieldSemantic own, FieldSemantic add)
    {
        var bits = own.Bits;
        if (bits == null) bits = add.Bits;
        else if (add.Bits != null)
        {
            uint taken = bits.Groups.Aggregate(0u, (m, g) => m | Mask(g));
            var more = add.Bits.Groups.Where(g => (Mask(g) & taken) == 0).ToArray();
            if (more.Length > 0) bits = bits with { Groups = [.. bits.Groups, .. more] };
        }
        return own with { Help = own.Help ?? add.Help, Bits = bits };
    }

    private static uint Mask(FieldBitGroup g) => (g.Width >= 32 ? uint.MaxValue : (1u << g.Width) - 1) << g.Shift;

    private static Dictionary<string, Dictionary<string, FieldSemantic>> Read(string file)
    {
        using var stream = typeof(FieldSemantics).Assembly.GetManifestResourceStream("VfxStudio.LiveEditor." + file)
            ?? throw new InvalidOperationException(file + " is not embedded.");
        var root = JsonNode.Parse(stream)!.AsObject();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var shared = (root["bitSets"] as JsonObject ?? []).ToDictionary(p => p.Key, p => p.Value!.Deserialize<FieldBits>(options)!);
        var table = new Dictionary<string, Dictionary<string, FieldSemantic>>(StringComparer.Ordinal);
        foreach (var (type, node) in root["attributes"]!.AsObject())
        {
            var fields = new Dictionary<string, FieldSemantic>(StringComparer.Ordinal);
            foreach (var (path, value) in node!.AsObject())
            {
                var item = value!.AsObject();
                FieldBits? bits = item["bits"] switch
                {
                    JsonValue name => shared[name.GetValue<string>()],
                    JsonObject inline => inline.Deserialize<FieldBits>(options),
                    _ => null
                };
                fields[path] = new((string?)item["help"], (string?)item["unit"], (string?)item["status"], bits, Condition(item["when"]));
            }
            table[type] = fields;
        }
        return table;
    }
}
