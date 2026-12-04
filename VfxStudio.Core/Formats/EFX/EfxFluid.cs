using ReeLib.Efx.Structs.Common;
using ReeLib.InternalAttributes;

namespace ReeLib.Efx.Structs.Fluid;

public struct FloatWithColor
{
    public float value;
    public via.Color color;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.FluidEmitter2D, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE8)]
public partial class EFXAttributeFluidEmitter2D : ReeLib.Efx.EFXAttribute
{
    public EFXAttributeFluidEmitter2D() : base(EfxAttributeType.FluidEmitter2D) { }

    public uint Flags;
    [RszVersion(EfxVersion.DD2)]
    public int EmitType;
    public float Radius;
    public float Length;
    public float Density;
    public float Force;
    public float InnerForceRatio;
    public float DensityJitter;
    public float ForceJitter;
    [RszVersion(EfxVersion.RE8, EndAt = nameof(Angle))]
    public float ForceScale;
    public float Angle;
    [RszVersion(EfxVersion.DD2, EndAt = nameof(FadeAlphaSmoothness))]
	public float FadeAlphaRadius;
	public float FadeAlphaSmoothness;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.FluidEmitter2DExpression, EfxVersion.DD2)]
public partial class EFXAttributeFluidEmitter2DExpression : EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeFluidEmitter2DExpression() : base(EfxAttributeType.FluidEmitter2DExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(2);
	public ExpressionAssignType ForceScale;
	public ExpressionAssignType Angle;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.FluidSimulator2D, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE8, EfxVersion.RERT)]
public partial class EFXAttributeFluidSimulator2D : ReeLib.Efx.EFXAttribute
{
    public EFXAttributeFluidSimulator2D() : base(EfxAttributeType.FluidSimulator2D) { }

    // 已命名字段取自 re4.exe 文本解析器（slot 18），文件偏移由原生标记实验（加载器 slot 5 → 构建器 slot 15）对上。
    public byte unkn0_1;
    public byte unkn0_2;
    public byte unkn0_3;
    public byte unkn0_4;
    public int GridResolutionS;
    public int GridResolutionR;
    public int VisualResolutionScale;
    public int JacobiIterationCount;

    public float SwirlCoefficient;
    public float EdgeDropoff;
    public float PostEdgeDropoff;
    public float TurbulenceScale;

    public int TurbulenceSequenceNoS;
    public int TurbulenceSequenceNoR;
    public int TurbulencePatternNoS;
    public int TurbulencePatternNoR;

    public float TurbulencePlaySpeedS;
    public float TurbulencePlaySpeedR;
    public float DensityColorMin;
    public float DensityColorMax;
    public float DensityAlphaMin;
    public float DensityAlphaMax;

    public int DensitySequenceNoS;
    public int DensitySequenceNoR;
    public int DensityPatternNoS;
    public int DensityPatternNoR;
    [RszVersion(EfxVersion.RE4, EndAt = nameof(DensityPlaySpeedR))]
    public float DensityPlaySpeedS;
    public float DensityPlaySpeedR;

    public float Dissipation;
    public float SourceDensityScale;
    public float SourceDensityRestoreSpeed;
    public float InternalInherit;
    public float Buoyancy;
    // NOTE: the fields here seem to have gotten order swapped around past this point
    // TODO figure out correct re-ordering, match up names and read/write procedures
    [RszVersion(EfxVersion.RE8, EndAt = nameof(ProjectionAdjustment))]
    public float FlowStrength;
    public float ProjectionAdjustment;
    [RszVersion('<', EfxVersion.RE8, EndAt = nameof(unkn1_29_re3))] // else
    public int unkn1_28_re3;
    public int unkn1_29_re3;
    public float ProjectionTimeScale;
    public int ProjectionSequenceNoS;
    public int ProjectionSequenceNoR;
    public int ProjectionPatternNoS;

    [RszVersion("<", EfxVersion.DD2)]
    public int ProjectionPatternNoR;
    [RszVersion(EfxVersion.DD2)] // else
    public uint unkn1_34_v2;
    public float ProjectionPlaySpeedS;

    [RszVersion(EfxVersion.RE4, EndAt = nameof(EmitterDensityMaskUVScale))]
    public float ProjectionPlaySpeedR;
    public float TurbulenceNoiseVScrollSpeed;
    public float SourceDencityVScrollSpeed;
    public float TurbulenceUVScale;
    public int EmitterDensityMaskSequenceNoS;
    public int EmitterDensityMaskSequenceNoR;
    public int EmitterDensityMaskPatternNoS;
    public int EmitterDensityMaskPatternNoR;
    public float EmitterDensityMaskPlaySpeedS;
    public float EmitterDensityMaskPlaySpeedR;
    public float EmitterDensityMaskUVScale;

    [RszVersion("<", EfxVersion.DD2)]
    public float EmitterDensityMaskVScroll;
    [RszVersion(EfxVersion.DD2)] // else
    public float unkn1_36_v2;

    public float EmitterDensityMaskIntensity;
    public int EmitterDelayFrameS;
    [RszVersion(EfxVersion.RE8)]
    public int EmitterDelayFrameR;
    [RszVersion("<", EfxVersion.RE8)] // else
    public int unkn1_39_re3;
    public float VelocityLimit;

    [RszVersion("<", EfxVersion.RE4)]
    public float unkn1_41;
    [RszVersion(EfxVersion.RE8)]
    public int TraceSplitNumVel;
    [RszVersion("<", EfxVersion.RE8)] // else
    public float unkn1_42_re3;

    [RszVersion(EfxVersion.DD2, EndAt = nameof(dd2_unk2))]
    public float dd2_unk1;
    public uint dd2_unk2;

    [RszVersion("<", EfxVersion.RERT)]
    public UndeterminedFieldType unkn2_0;
    [RszVersion("!=", EfxVersion.RE8, EndAt = nameof(MotionBlurIteration))]
    public int TraceSplitNumDensity;
    public int MotionBlurIteration;
    [RszVersion(EfxVersion.RE4, EndAt = nameof(ColorMapRampKeyNum))]
    public float MotionBlurScale;
    public float MotionBlurThresholdUVSpeed;
    public int ColorMapRampKeyNum;

    public uint ChildrenLength;
    public uint TurbulenceNoisePathLength;
    public uint SourceDensityMapPathLength;
    public uint DensityColorMapPathLength;
    public uint ProjectionDiffuseMapPathLength;
    [RszVersion(nameof(Version), "<=", EfxVersion.RE3, "||", nameof(Version), ">=", EfxVersion.RE4)]
    public uint EmitterDensityMaskPathLength;
    [RszInlineWString(nameof(TurbulenceNoisePathLength))] public string? uvsPath1; // turbulence
    [RszInlineWString(nameof(SourceDensityMapPathLength))] public string? uvsPath2; // source density map
    [RszInlineWString(nameof(DensityColorMapPathLength))] public string? uvsPath3;
    [RszInlineWString(nameof(ProjectionDiffuseMapPathLength))] public string? uvsPath4; // density colormap
    [RszVersion(nameof(Version), "<=", EfxVersion.RE3, "||", nameof(Version), ">=", EfxVersion.RE4), RszInlineWString(nameof(EmitterDensityMaskPathLength))]
    public string? uvsPath5; // projection diffuse map
    [RszFixedSizeArray(nameof(ChildrenLength))] public byte[]? extraBytes;

    // may be an array - count in ColorMapRampKeyNum?
    [RszVersion(EfxVersion.DD2), RszFixedSizeArray(nameof(ColorMapRampKeyNum))]
    public FloatWithColor[]? gradient;
}

/// <summary>FluidSimulator2D from MHWilds on. Layout and names follow REasy (resources/data/efx/items.json, EFX
/// 5965310 family): the shared class above puts the Wilds fields one word early from GridResolution on, and reads
/// the five path lengths as one block, which breaks as soon as a path is not empty. Here each path carries its own
/// byte length, then come the child bytes and the colour-ramp keys.</summary>
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.FluidSimulator2D, EfxVersion.MHWilds)]
public partial class EFXAttributeFluidSimulator2DV2 : ReeLib.Efx.EFXAttribute
{
    public EFXAttributeFluidSimulator2DV2() : base(EfxAttributeType.FluidSimulator2D) { }

    /// <summary>Bits 0–23: play order, vertical flip and horizontal flip (2 bits each) for the turbulence, density,
    /// projection and emitter density mask sequences; 24 useObstacleVelocity, 25 movingVelocityToBoundary,
    /// 26 ignoreObstacles, 27 continuousDensity, 28 useDensityColorMapRamp, 29 emitterFadeAlpha, 30 useColorMapAlpha.</summary>
    public uint Flags;
    /// <summary>Bit 0 useMacCormackAdvectionToElement, bit 1 useMacCormackAdvectionToVelocity.</summary>
    public uint AdvectionFlags;
    public via.RangeI GridResolution;
    public int VisualResolutionScale;
    public int JacobiIterationCount;
    public float SwirlCoefficient;
    public float EdgeDropoff;
    public float PostEdgeDropoff;
    public float TurbulenceScale;
    public via.RangeI TurbulenceSequenceNo;
    public via.RangeI TurbulencePatternNo;
    public via.Range TurbulencePlaySpeed;
    public float DensityColorMin;
    public float DensityColorMax;
    public float DensityAlphaMin;
    public float DensityAlphaMax;
    public via.RangeI DensitySequenceNo;
    public via.RangeI DensityPatternNo;
    public via.Range DensityPlaySpeed;
    public float Dissipation;
    public float SourceDensityScale;
    public float SourceDensityRestoreSpeed;
    public float InternalInherit;
    public float Buoyancy;
    public float FlowStrength;
    public float ProjectionAdjustment;
    public float ProjectionTimeScale;
    public via.RangeI ProjectionSequenceNo;
    public via.RangeI ProjectionPatternNo;
    public via.Range ProjectionPlaySpeed;
    public float ProjectionUVScale;
    public float ProjectionVScroll;
    public float TurbulenceNoiseVScrollSpeed;
    public float SourceDencityVScrollSpeed;
    public float TurbulenceUVScale;
    public via.RangeI EmitterDensityMaskSequenceNo;
    public via.RangeI EmitterDensityMaskPatternNo;
    public via.Range EmitterDensityMaskPlaySpeed;
    public float EmitterDensityMaskUVScale;
    public float EmitterDensityMaskVScroll;
    public float EmitterDensityMaskIntensity;
    public via.RangeI EmitterDelayFrame;
    public float VelocityLimit;
    public int TraceSplitNumVel;
    public int TraceSplitNumDensity;
    public int MotionBlurIteration;
    public float MotionBlurScale;
    public float MotionBlurThresholdUVSpeed;

    [RszInlineWString(ByteSize = true)] public string? TurbulenceNoisePath;
    [RszInlineWString(ByteSize = true)] public string? SourceDensityPath;
    [RszInlineWString(ByteSize = true)] public string? DensityColorMapPath;
    [RszInlineWString(ByteSize = true)] public string? ProjectionDiffuseMapPath;
    [RszInlineWString(ByteSize = true)] public string? EmitterDensityMaskPath;

    public int childrenLength;
    [RszFixedSizeArray(nameof(childrenLength))] public byte[]? Children;

    public int ColorMapRampKeyNum;
    /// <summary>Read only with Flags bit 28 (useDensityColorMapRamp).</summary>
    [RszConditional("(Flags & (1u << 28)) != 0"), RszFixedSizeArray(nameof(ColorMapRampKeyNum))]
    public FloatWithColor[]? ColorRampKeys;

    public override string ToString() => DensityColorMapPath is { Length: > 0 } path ? path : type.ToString();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.FluidParticle2DSimulator, EfxVersion.MHWilds)]
public partial class EFXAttributeFluidParticle2DSimulator : ReeLib.Efx.EFXAttribute, IBoneRelationAttribute
{
    public EFXAttributeFluidParticle2DSimulator() : base(EfxAttributeType.FluidParticle2DSimulator) { }

    // 命名字段取自 MonsterHunterWilds.exe 文本解析器（vtable e100240），文件偏移经构建器（slot 16）对上；
    // 加载器先读 168 字节定长段（Flags .. dataCount），其余字符串与数组另读。
    public uint Flags;
    public int GridResolutionX;
    public int GridResolutionY;
    public int VisualResolutionScale;
    public int JacobiIterationCount;

    public float SwirlCoefficient;
    public float VortexelWindTransitionRate;
    public float VortexelWindTransitionThreshold;
    public float VortexelWindMaxSpeed;

    public uint VortexelWindStartFrame;
    public uint VortexelWindTransitionFrame;
    public float EdgeDropoff;
    public float PostEdgeDropoff;

    public float DensityColorMin;
    public float DensityColorMax;
    public float DensityAlphaMin;
    public float DensityAlphaMax;
    public float Dissipation;
    public float SourceDensityDecayCoef;

    public float SourceVelocityDecayCoef;
    public float SourceDensityScale;
    public float SourceVelocityScale;
    public float SourcePressureScale;
    public float ParticleRangeScale;
    public float WaterVelocityScale;

    public float WaterVelocityAddRate;
    public float WaterMinPosX;
    public float WaterMinPosZ;
    public float WaterMaxPosX;
    public float WaterMaxPosZ;
    public float DepthCollisionZWidth;
    public float VortexelCollisionZWidth;
    public float VortexelCollisionZOffset;
    public float InternalInherit;

    public float Buoyancy;
    public float VelocityLimit;
    public int TraceSplitNumVel;
    public int TraceSplitNumDensity;
    public int MotionBlurIteration;
    public float MotionBlurScale;
    public float MotionBlurThresholdUVSpeed;
    public int ColorMapRampKeyNum;
    [RszInlineWString(ByteSize = true)] public string? str1;
    [RszInlineWString(ByteSize = true)] public string? str2;
    [RszInlineWString(ByteSize = true)] public string? str3;
    [RszInlineWString(ByteSize = true)] public string? str4;
    [RszInlineWString(ByteSize = true)] public string? str5;

    [RszFixedSizeArray(nameof(ColorMapRampKeyNum))] public HashValue[]? data;

    // MHWs-EFX-Editor 本地补丁：这个类型在 MHWilds 下确实会消费一个 BoneRelations 槽位（全语料
    // 9175 个文件实测：不把它当消费者时，220 个作用域的索引流整体错位、导致 1158 处
    // ParentBone 被解析成别的骨骼；两个类型（TypeStrainRibbonV3 + FluidParticle2DSimulator）都算上后降到 1 处）。
    // 见 KNOWN_UPSTREAM_ISSUES.md #9 / tools/vendor-patches/README.md。
    public string? ParentBone { get; set; }

    public struct HashValue
    {
        public float Value;
        public uint Hash;
    }
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.FluidParticleEmitter, EfxVersion.MHWilds)]
public partial class EFXAttributeFluidParticleEmitter : EFXAttribute
{
	public EFXAttributeFluidParticleEmitter() : base(EfxAttributeType.FluidParticleEmitter) { }

	// 名字取自 MonsterHunterWilds.exe 文本解析器（vtable e1088f0）；Flags 不在解析器里。
	public uint Flags;
	public float DensityScale;
	public float VelocityScale;
	public float SizeScale;
	public float PressureScale;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.FluidParticleEmitterTarget, EfxVersion.MHWilds)]
public partial class EFXAttributeFluidParticleEmitterTarget : EFXAttribute
{
	public EFXAttributeFluidParticleEmitterTarget() : base(EfxAttributeType.FluidParticleEmitterTarget) { }

	public uint Flags;
	public uint ResolutionX;
	public uint ResolutionY;
	public uint DensityResolutionX;
	public uint DensityResolutionY;
	[RszInlineWString(ByteSize = true)] public string? UserDataFilePath;
}
