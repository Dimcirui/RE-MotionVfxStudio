// GPU types in the native preview, run as their CPU stand-ins (PreviewGpuStandIn).
// Usage: dotnet run -c Release --project tools/Re4GpuTests [-- --corpus [limit]]
using ReeLib;
using ReeLib.Efx;
using VfxStudio.Re4Render;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("windows")]

Console.OutputEncoding = new System.Text.UTF8Encoding(false);
string exe = Environment.GetEnvironmentVariable("RE4_EXE") ?? @"E:\Program\Steam\steamapps\common\RESIDENT EVIL 4  BIOHAZARD RE4\re4.exe";
string game = Path.GetDirectoryName(exe)!;
string repo = FindRepository();
string script = Path.Combine(repo, "tools", "Re4Native", "re4host.py");
string stm = Path.Combine(game, "RE4_EXTRACT", "natives", "stm");
using var resources = new Re4ResourceSource(game, Path.Combine(game, "RE4_EXTRACT"));
int checks = 0, failures = 0;
void Check(bool ok, string name, object? detail = null)
{
    checks++;
    Console.WriteLine((ok ? "ok   " : "FAIL ") + name + (detail == null ? "" : " :: " + detail));
    if (!ok) failures++;
}

using var client = new NativePreviewClient("python", script, exe);
var files = args.Length > 0 && args[0] == "--corpus"
    ? GpuFiles(stm, args.Length > 1 ? int.Parse(args[1]) : 40)
    : [Path.Combine(stm, @"_anotherorder\vfx\effecteditor\efd_character\efd_ao_chf9\efd_0015_ao_chf9_down_0000.efx.3539837")];
var reasons = new Dictionary<string, int>();
int gpuShown = 0, gpuTotal = 0, gpuAlive = 0, cpuFaults = 0;
var byType = new SortedDictionary<string, int[]>();   // type -> [entries, shown, with particles, faulted]
foreach (var file in files)
{
    var excluded = new Dictionary<int, string>();
    PreviewScene scene;
    try { scene = await PreviewSceneLoader.LoadAsync(client, file, resources, excluded); }
    catch (Exception ex) { Check(false, "load " + Path.GetFileName(file), ex.Message.Split('\n')[0]); continue; }
    var gpu = scene.Entries.Where(e => e.StandIn != null).ToList();
    gpuTotal += gpu.Count;
    foreach (var e in gpu.Where(e => !e.Shown)) { var k = (e.Excluded ?? "?").Split('：', 2)[^1]; k = k.Length > 90 ? k[..90] : k; reasons[k] = reasons.GetValueOrDefault(k) + 1; }
    foreach (var e in gpu) { var c = Count(e.Type); c[0]++; if (e.Shown) c[1]++; }
    var shownGpu = gpu.Where(e => e.Shown).ToList();
    var tables = shownGpu.Select(e => scene.TableOf(e.Position)).ToList();
    gpuShown += tables.Count;
    var peak = new int[tables.Count];
    try
    {
        for (int tick = 1; tick <= 90; tick += 1)
        {
            using var frame = await client.FrameAsync(tick);
            for (int i = 0; i < tables.Count; i++) peak[i] = Math.Max(peak[i], frame.EntryStates![tables[i]].Count);
            if (Environment.GetEnvironmentVariable("GPU_TRACE") == "1" && tables.Count > 0 && tick <= 12)
                Console.WriteLine($"       tick {tick}: " + string.Join(" ", tables.Select(t => frame.EntryStates![t].Count)));
        }
    }
    catch (Exception ex) when (ex is HostFaultException or NativeCommandException)
    {
        var failed = PreviewSceneLoader.ExcludeFailedEntry(scene, ex, excluded, -1);
        string detail = $"{failed?.Label} {failed?.Type} [{string.Join(",", failed?.Document?.Entry.Attributes.Select(a => a.type) ?? [])}] {PreviewSceneLoader.Summarize(ex.Message)}";
        // A fault in a CPU entry is not the stand-in's doing; it is listed, not counted.
        if (failed?.StandIn == null) { cpuFaults++; Console.WriteLine($"     (CPU entry fault, not counted) {Path.GetFileName(file)} :: {detail}"); }
        else { Count(failed.Type)[3]++; Check(false, $"frame of {Path.GetFileName(file)}", detail); }
    }
    gpuAlive += peak.Count(p => p > 0);
    for (int i = 0; i < tables.Count; i++) if (peak[i] > 0) Count(shownGpu[i].Type)[2]++;
    Console.WriteLine($"     {Path.GetFileName(file)}: GPU entries {gpu.Count}, shown {tables.Count}, with particles in 90 ticks {peak.Count(p => p > 0)} [{string.Join(",", peak)}]");
}
Console.WriteLine($"GPU entries {gpuTotal}, shown {gpuShown}, with particles {gpuAlive}; CPU entry faults (not counted) {cpuFaults}");
foreach (var (type, c) in byType) Console.WriteLine($"  {type}: entries {c[0]}, shown {c[1]}, with particles in 90 ticks {c[2]}, native faults {c[3]}");
foreach (var (k, n) in reasons.OrderByDescending(r => r.Value)) Console.WriteLine($"  excluded {n}: {k}");
Check(gpuShown > 0 && gpuAlive > 0, "GPU entries are simulated as CPU stand-ins and spawn particles");
Console.WriteLine($"{checks - failures}/{checks} checks passed");
return failures == 0 ? 0 : 1;

int[] Count(string type) => byType.TryGetValue(type, out var c) ? c : byType[type] = new int[4];

static IEnumerable<string> GpuFiles(string stm, int limit)
{
    int n = 0;
    foreach (var p in Directory.EnumerateFiles(stm, "*.efx.3539837", SearchOption.AllDirectories))
    {
        if (n >= limit) yield break;
        EfxFile efx;
        try { efx = new EfxFile(new FileHandler(new MemoryStream(File.ReadAllBytes(p), false)) { FileVersion = (int)EfxVersion.RE4 }); if (!efx.Read()) continue; }
        catch { continue; }
        if (efx.Entries.Any(PreviewGpuStandIn.IsGpu)) { n++; yield return p; }
    }
}

static string FindRepository()
{
    for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        if (File.Exists(Path.Combine(d.FullName, "RE-MotionVfxStudio.sln"))) return d.FullName;
    throw new DirectoryNotFoundException("repository root");
}
