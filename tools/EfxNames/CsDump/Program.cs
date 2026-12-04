using System.Text.Json;
using ReeLib; using ReeLib.Efx;
var res = new Dictionary<string, object>();
var versions = args.Length > 1
  ? args.Skip(1).Select(Enum.Parse<EfxVersion>).ToArray()
  : new[]{EfxVersion.RE4, EfxVersion.MHWilds};
foreach (var ver in versions) {
  var list = new List<object>();
  IEnumerable<KeyValuePair<int, EfxAttributeType>> types;
  try { types = EfxAttributeTypeRemapper.GetAllTypes(ver).OrderBy(p=>p.Key).ToList(); }
  catch (Exception e) { Console.WriteLine($"{ver}: {e.Message}"); continue; }
  foreach (var (id, kind) in types) {
    string cls=null; int size=-1; string err=null; List<string[]> fields=new();
    try {
      var a = EFXAttribute.Create(ver, kind);
      cls = a.GetType().Name;
      // BitSet is written as its int array; its length comes from the instance's bit count.
      // A field with RszPaddingAfter (Spawn's switches: a bool plus 3 bytes before DD2) gets its padded length.
      foreach (var (n,t) in EfxTools.GetFieldInfo(a.GetType(), ver)) {
        var bits = t == typeof(BitSet) ? a.GetType().GetField(n)?.GetValue(a) as BitSet : null;
        var pad = Padding(a.GetType().GetField(n), ver);
        fields.Add(bits != null ? new[]{n, t.Name, (bits.Bits.Length * 4).ToString()}
          : pad > 0 && t == typeof(bool) ? new[]{n, t.Name, (1 + pad).ToString()} : new[]{n, t.Name});
      }
      using var ms = new MemoryStream(); var h = new FileHandler(ms);
      try { a.Write(h); size=(int)ms.Length; } catch(Exception e){ err="write:"+e.GetType().Name; }
    } catch(Exception e) { err=e.GetType().Name; }
    list.Add(new { id, kind=kind.ToString(), cls, size, err, fields });
  }
  res[ver.ToString()] = list;
}
File.WriteAllText(args[0], JsonSerializer.Serialize(res, new JsonSerializerOptions{WriteIndented=false}));
Console.WriteLine("ok");

static int Padding(System.Reflection.FieldInfo? field, EfxVersion ver)
{
  var attr = field?.GetCustomAttributes(false).FirstOrDefault(x => x.GetType().Name == "RszPaddingAfterAttribute");
  if (attr == null) return 0;
  var amount = (int)attr.GetType().GetProperty("Amount")!.GetValue(attr)!;
  var cond = (object[])attr.GetType().GetProperty("Condition")!.GetValue(attr)!;
  if (cond.Length == 0) return amount;
  if (cond.Length != 3 || cond[0] as string != "Version") throw new NotSupportedException("padding condition " + string.Join(" ", cond));
  long v = (long)ver, w = Convert.ToInt64(cond[2]);
  bool on = (cond[1] as string) switch { "<" => v < w, "<=" => v <= w, ">" => v > w, ">=" => v >= w, "==" => v == w, "!=" => v != w, _ => throw new NotSupportedException((string)cond[1]) };
  return on ? amount : 0;
}
