using ReeLib;
using ReeLib.Efx;
using ReeLib.Efx.Enums;
using ReeLib.Efx.Structs.Basic;
using ReeLib.Efx.Structs.Common;
using ReeLib.Efx.Structs.Main;

namespace VfxStudio.Re4Render;

/// <summary>GPU types have no native per-particle data: re4.exe only uploads their parameters, and the compute shaders
/// spawn and move the particles (RUNTIME 4.3.12). The preview runs such an entry as its CPU counterpart instead: the
/// Type attribute is replaced in place by the CPU Type with the same fields, the other attributes stay, and the
/// native worker simulates it like any CPU entry. The result is approximate (RENDER-HOST 5.8): the compute shader
/// draws with another generator (Wang hash, GPU-BILLBOARD 5.1) and differs in a few formulas (Box shells, Life
/// stages, SizeScalar clamped at 0); a GPU entry's attributes that the CPU emitter cannot run are left out.</summary>
public static class PreviewGpuStandIn
{
    /// <summary>The CPU Type a GPU Type is drawn as, by GPU Type.</summary>
    public static string? CpuTypeOf(EFXAttribute? type) => type switch
    {
        EFXAttributeTypeGpuBillboard => "TypeBillboard3D",
        EFXAttributeTypeGpuPolygon => "TypePolygon",
        EFXAttributeTypeGpuRibbonFollow => "TypeRibbonFollow",
        EFXAttributeTypeGpuRibbonLength => "TypeRibbonLength",
        EFXAttributeTypeGpuMesh => "TypeMesh",
        _ => null
    };

    public static bool IsGpu(EFXEntry entry) => CpuTypeOf(entry.TypeAttribute) != null;

    /// <summary>Attributes of a GPU entry that are read (bytes consumed) but left out of the native emitter.</summary>
    public static int[] DroppedTypeIds(EFXEntry entry) =>
        entry.Attributes.Where(Dropped).Select(a => EfxVersion.RE4.ToAttributeTypeID(a.type)).Distinct().ToArray();

    /// <summary>The GPU Type's own Expression and Clip attributes (their slots belong to the GPU type block), and two
    /// attributes whose update (slot 23) reads scene data the preview does not have and faults natively: MeshEmitter
    /// (3d8cbe0, the skinned mesh the entry is attached to; the stand-in emits from its EmitterShape3D alone) and
    /// DepthOcclusion (3dca210, the occlusion depth map of the rain effects).</summary>
    private static bool Dropped(EFXAttribute a) =>
        a.type is EfxAttributeType.MeshEmitter or EfxAttributeType.DepthOcclusion ||
        (a.type.ToString().StartsWith("TypeGpu", StringComparison.Ordinal) && !a.IsTypeAttribute);

    /// <summary>The CPU Type attribute standing in for <paramref name="gpu"/>, or null when it is not a GPU Type.</summary>
    public static EFXAttribute? StandIn(EFXAttribute gpu) => gpu switch
    {
        EFXAttributeTypeGpuBillboard g => Billboard(g),
        EFXAttributeTypeGpuPolygon g => Polygon(g),
        EFXAttributeTypeGpuRibbonFollow g => RibbonFollow(g),
        EFXAttributeTypeGpuRibbonLength g => RibbonLength(g),
        EFXAttributeTypeGpuMesh g => Mesh(g),
        _ => null
    };

    /// <summary>The native worker refuses a pool above 10000 particles (re4host.py).</summary>
    public const uint MaxPool = 10000;

    private static uint? PoolOf(EFXAttribute gpu) => gpu switch
    {
        EFXAttributeTypeGpuBillboard g => g.ParticleNum,
        EFXAttributeTypeGpuPolygon g => g.ParticleNum,
        EFXAttributeTypeGpuRibbonFollow g => g.ParticleNum,
        EFXAttributeTypeGpuRibbonLength g => g.ParticleNum,
        EFXAttributeTypeGpuMesh g => g.ParticleNum,
        _ => null
    };

    private static CenterSpread Pair(ReeLib.via.Range r) => new(r.s, r.r);
    private static ReeLib.via.Color White => new() { rgba = 0xFFFFFFFF };

    /// <summary>GpuBillboard → Billboard3D. The colour header is the same seven words (BlendFlags = Flags: low 4 bits
    /// blend type, 0x10 random colour). Rotation, SizeScalar, SizeX, SizeY are the same centre / spread pairs (the
    /// compute shader reads them as (c, s), GPU-BILLBOARD 5.5). GpuBillboard Flags bit 0 (size ignores the emitter
    /// scale, 3d89137) is Billboard3D's ParticleIgnoreScale bit 3.</summary>
    private static EFXAttributeTypeBillboard3D Billboard(EFXAttributeTypeGpuBillboard g) => new()
    {
        Version = EfxVersion.RE4,
        Flags = g.BlendTypeParameterFlags,
        Color = g.Color, ColorRange = g.ColorRange, ColorRate = g.ColorRate, Intensity = g.Intensity,
        EdgeBlendRange = g.EdgeBlendRange, AlphaRate = g.AlphaRate,
        Rotation = Pair(g.Rotation), SizeScalar = Pair(g.SizeScalar), SizeX = Pair(g.SizeX), SizeY = Pair(g.SizeY),
        ShadowMultiplier = 1,
        ParticleIgnoreScale = (byte)((g.Flags & 1) != 0 ? 8 : 0),
        Offset = new ReeLib.via.Range { s = g.Offset.X, r = g.Offset.Y },
    };

    /// <summary>GpuPolygon → Polygon: same colour header and six (c, s) ranges (RUNTIME 4.3.12, loader 3db8d63).
    /// GpuPolygon has no RotationOrder or Offset; the stand-in takes ZXY, the order of 97% of CPU Polygons.</summary>
    private static EFXAttributeTypePolygon Polygon(EFXAttributeTypeGpuPolygon g) => new()
    {
        Version = EfxVersion.RE4,
        BlendTypeParamsFlags = g.BlendTypeParamsFlags,
        Color = g.Color, ColorRange = g.ColorRange, ColorRate = g.ColorRate, Intensity = g.Intensity,
        EdgeBlendRange = g.EdgeBlendRange, AlphaRate = g.AlphaRate,
        RotationOrder = RotationOrder.RotationOrder_ZXY,
        RotationX = Pair(g.RotationX), RotationY = Pair(g.RotationY), RotationZ = Pair(g.RotationZ),
        SizeScalar = Pair(g.SizeScalar), Width = Pair(g.Width), Height = Pair(g.Height),
        ShadowMultiplier = 1,
        OrientDirectionUpVector = AxisXYZ.AxisXYZ_Y,
    };

    /// <summary>GpuRibbonFollow → RibbonFollow. The GPU ribbon keeps ControlPointNum points (SegmentNum = points − 1
    /// in every file), taken as ShapeDivision without spline points. Its width is SizeScalar alone (WidthSize 1). Its
    /// StretchDistance (metres, 0.2 ± 0.05 typical) is read as the CPU rope length: rope mode (FollowFlags bit 0) when
    /// it is above 0, otherwise the history of the last points. Assumed, not read from the compute shader. The CPU
    /// head-to-tail gradient is neutral (white, scale 1); the GPU ribbon has none.</summary>
    private static EFXAttributeTypeRibbonFollow RibbonFollow(EFXAttributeTypeGpuRibbonFollow g) => new()
    {
        Version = EfxVersion.RE4,
        BlendTypeParamsFlags = g.BlendTypeParamsFlags,
        Color = g.Color, ColorRange = g.ColorRange, ColorRate = g.ColorRate, Intensity = g.Intensity,
        EdgeBlendRange = g.EdgeBlendRange, AlphaRate = g.AlphaRate,
        SizeScalar = Pair(g.SizeScalar), Width = new CenterSpread(1, 0),
        TexRepeatNum = 1, ShadowMultiplier = 1,
        FlagsFollow = g.Flags | (g.StretchDistance.X > 0 ? 1u : 0u),
        StretchDistance = new CenterSpread(g.StretchDistance.X, g.StretchDistance.Y),
        ShapeDivision = Math.Clamp(g.ControlPointNum, 2u, 1000u), SplineDivision = 0, IntervalFrame = 0,
        ColorPlaceHead = White, ColorPlacePlace1 = White, ColorPlacePlace2 = White, ColorPlacePlace1Ratio = 0.5f, ColorPlacePlace2Ratio = 1,
        ScalePlaceHead = 1, ScalePlacePlace1 = 1, ScalePlacePlace2 = 1, ScalePlacePlace1Ratio = 0.5f, ScalePlacePlace2Ratio = 1,
        FadeByTwistMin = 1, FadeByTwistMax = 1,
        GhostStretch = new MinExtra(1, 0),
    };

    /// <summary>GpuRibbonLength → RibbonLength: the same fields (SizeScalar, WidthSize, Length, ShapeDivision,
    /// BasingPoint (width, length), DirX..Z). The GPU segment builder spans P − (1 − bp.length)·L·d to
    /// P + bp.length·L·d like the CPU one and has no head-to-tail gradient (RUNTIME 7.2), so the CPU gradient is
    /// neutral. A ShapeDivision below 2 (39% of GPU files) is raised to 2, the CPU minimum.</summary>
    private static EFXAttributeTypeRibbonLength RibbonLength(EFXAttributeTypeGpuRibbonLength g) => new()
    {
        Version = EfxVersion.RE4,
        BlendTypeParamsFlags = g.BlendTypeParamsFlags,
        Color = g.Color, ColorRange = g.ColorRange, ColorRate = g.ColorRate, Intensity = g.Intensity,
        EdgeBlendRange = g.EdgeBlendRange, AlphaRate = g.AlphaRate,
        SizeScalar = Pair(g.SizeScalar), Width = Pair(g.Width),
        TexRepeatNum = g.TexRepeatNum, ShadowMultiplier = 1,
        Length = Pair(g.Length), ShapeDivision = Math.Max(2u, g.ShapeDivision),
        BasingPoint = new AnchorPair(g.BasingPoint.s, g.BasingPoint.r),
        DirectionX = Pair(g.DirectionX), DirectionY = Pair(g.DirectionY), DirectionZ = Pair(g.DirectionZ),
        ColorPlaceHead = White, ColorPlacePlace1 = White, ColorPlacePlace2 = White, ColorPlacePlace1Ratio = 0.5f, ColorPlacePlace2Ratio = 1,
        ScalePlaceHead = 1, ScalePlacePlace1 = 1, ScalePlacePlace2 = 1, ScalePlacePlace1Ratio = 0.5f, ScalePlacePlace2Ratio = 1,
        GhostStretch = new ReeLib.via.Range { s = 1, r = 0 },
    };

    /// <summary>GpuMesh → Mesh. GpuMesh Flags bits 2-3 are Mesh Flags bits 8-9 (the render state; RUNTIME 4.3.12);
    /// Flags2 2, EmissiveColor white and EmissiveRate 1 are the values of every CPU Mesh in RE4. PartsStartNo is
    /// (min, max exclusive) in both. The material comes from MaterialPath; GpuMesh has no material overrides.</summary>
    private static EFXAttributeTypeMeshV2 Mesh(EFXAttributeTypeGpuMesh g) => new()
    {
        Version = EfxVersion.RE4,
        Flags = ((g.Flags >> 2) & 3) << 8, Flags2 = 2,
        Color = g.Color, ColorRange = g.ColorRange, ColorRate = g.ColorRate,
        EmissiveColor = White, EmissiveRate = 1,
        MaxPartsNum = g.MaxPartsNum,
        PartsStartNo = new MinMaxExclusiveI(g.PartsStartNo.s, g.PartsStartNo.r),
        PlaySpeed = new MinMax(g.PlaySpeed.s, g.PlaySpeed.r),
        PlaySpeedCoef = Pair(g.PlaySpeedCoef),
        PlayType = g.PlayType, PlayOrder = g.PlayOrder, RotationOrder = g.RotationOrder,
        RotationX = Pair(g.RotationX), RotationY = Pair(g.RotationY), RotationZ = Pair(g.RotationZ),
        SizeX = Pair(g.SizeX), SizeY = Pair(g.SizeY), SizeZ = Pair(g.SizeZ), SizeScalar = Pair(g.SizeScalar),
        FrontAxis = AxisXYZ.AxisXYZ_Z,
        cbSize = g.cbSize,
        OrientDirectionUpVector = (int)g.OrientDirectionUpVector,
        MeshPath = g.MeshPath, MirrorMeshPath = g.MirrorMeshPath, MaterialPath = g.MaterialPath,
    };

    /// <summary>Writes a copy of <paramref name="path"/> (its <paramref name="bytes"/>) whose GPU Type attributes are
    /// replaced by their CPU stand-ins, or returns null when the file has no GPU entry. Attribute positions do not
    /// change, so entry positions and attribute indices of the copy match the source. The copy goes to a cache
    /// directory under the user's temp folder; the source is never written.</summary>
    public static string? WriteStandInCopy(string path, byte[] bytes)
    {
        var efx = new EfxFile(new FileHandler(new MemoryStream(bytes, writable: false)) { FileVersion = (int)EfxVersion.RE4 });
        if (!efx.Read()) return null;
        int replaced = 0;
        foreach (var entry in efx.Entries)
            for (int i = 0; i < entry.Attributes.Count; i++)
                if (StandIn(entry.Attributes[i]) is { } cpu)
                {
                    // A GPU entry's Spawn.MaxParticles and ParticleInterval are 1 in the files; its pool is the Type's
                    // ParticleNum, rounded up to a multiple of 64 (3e0b5b8). The CPU emitter takes its pool from Spawn,
                    // and ParticleInterval must equal MaxParticles there (as in every CPU entry): otherwise the pool is
                    // one group that takes a single particle per tick (RUNTIME 2.3.1).
                    if (entry.Attributes.OfType<EFXAttributeSpawn>().FirstOrDefault() is { } spawn && PoolOf(entry.Attributes[i]) is uint pool)
                        spawn.MaxParticles = spawn.ParticleInterval = Math.Min(MaxPool, Math.Max(64, (pool + 63) / 64 * 64));
                    entry.Attributes[i] = cpu;
                    replaced++;
                }
        if (replaced == 0) return null;
        var output = new MemoryStream();
        if (!efx.WriteTo(new FileHandler(output) { FileVersion = (int)EfxVersion.RE4 }, saveFile: false))
            throw new InvalidDataException("GPU 类型替身文件写出失败：" + path);
        // Named after the copy's own content, so a changed source or conversion never reuses a stale copy.
        var converted = output.ToArray();
        string hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(converted))[..16].ToLowerInvariant();
        string directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "VfxStudio", "gpu-standin");
        Directory.CreateDirectory(directory);
        string copy = System.IO.Path.Combine(directory, $"{hash}_{System.IO.Path.GetFileName(path)}");
        if (!File.Exists(copy))
        {
            string partial = copy + "." + Environment.ProcessId + ".tmp";
            File.WriteAllBytes(partial, converted);
            try { File.Move(partial, copy); }
            catch (IOException) when (File.Exists(copy)) { File.Delete(partial); }   // another process wrote the same copy
        }
        return copy;
    }
}
