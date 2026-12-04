using ReeLib.Efx.Structs.Common;
using ReeLib.Efx.Enums;
using ReeLib.InternalAttributes;
using System.Numerics;

namespace ReeLib.Efx.Structs.Main;

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeBillboard2D, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RERT, EfxVersion.RE4)]
public partial class EFXAttributeTypeBillboard2D : ReeLib.Efx.EFXAttribute
{
    public EFXAttributeTypeBillboard2D() : base(EfxAttributeType.TypeBillboard2D) { }

    public uint Flags;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;

    public CenterSpread Rotation;
    public CenterSpread SizeScalar;
    public CenterSpread SizeX;
    public CenterSpread SizeY;
    // 低 2 位写入粒子标志位 30-31（re4.exe 3d1756d）；语料 0 / 3。作用在渲染侧，未追。
    public Repeat Flags2D;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeBillboard2DExpression, EfxVersion.RE7, EfxVersion.RERT, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeTypeBillboard2DExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeBillboard2DExpression() : base(EfxAttributeType.TypeBillboard2DExpression) { }

	// re4.exe 槽位名（B 类：引擎按名字登记槽位，bit i = 槽位 i）。运算 = op(文件原值, 表达式)，每帧重算；旋转槽按角度。 引擎别名：ColorRate = ColorRate/EmissionRate/ContrastRate/InnerIntensity/MultiplyColorRate，Intensity = BackIntensity/OuterIntensity/MultiplyBlackRate；*Range 在引擎里有的写作 *_Random。
	[RszClassInstance] public BitSet expressionBits = new BitSet(13) { BitNames = [ nameof(Color), nameof(ColorAlpha), nameof(ColorRange), nameof(ColorRangeAlpha), nameof(ColorRate), nameof(Intensity), nameof(SizeScalar), nameof(SizeScalarRange), nameof(AlphaRate), nameof(SizeX), nameof(SizeXRange), nameof(SizeY), nameof(SizeYRange) ] };
	public ExpressionAssignType Color;
	public ExpressionAssignType ColorAlpha;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType ColorRangeAlpha;
	public ExpressionAssignType ColorRate;
    public ExpressionAssignType Intensity;
    public ExpressionAssignType SizeScalar;
	[RszVersion(EfxVersion.RERT, EndAt = nameof(SizeYRange))]
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType AlphaRate;
    public ExpressionAssignType SizeX;
    public ExpressionAssignType SizeXRange;
    public ExpressionAssignType SizeY;
	[RszVersion(">", EfxVersion.RERT)]
    public ExpressionAssignType SizeYRange;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeBillboard3D, EfxVersion.DMC5, EfxVersion.RE4)]
public partial class EFXAttributeTypeBillboard3D : EFXAttribute
{
	public EFXAttributeTypeBillboard3D() : base(EfxAttributeType.TypeBillboard3D) { }

	// 共用颜色头部（re4.exe 3e0eae0 原样复制 7 个 dword，3e0ebe0 上传，文本解析器 3d0e520 给出引擎名）：
	// Flags 低 4 位 = 混合方式（BlendType：0 AlphaBlend、1 Physical、2 AddContrast、3 EdgeBlend、4 Multiply），
	// 0x10 = 出生时颜色在 Color 与 ColorRange 间随机（一个 u 共用四通道），0x20 = 着色器开关（含义未知）。
	public uint Flags;
	public via.Color Color;
	// EdgeBlend 时引擎称 EdgeOuterColor。
	public via.Color ColorRange;
	// 同一槽位按混合方式另有引擎名：ContrastRate / InnerIntensity / MultiplyColorRate / EmissionRate。
	public float ColorRate;
	// 引擎没有 "Intensity" 这个名字；该槽位按混合方式叫 BackIntensity / OuterIntensity / MultiplyBlackRate。
    public float Intensity;
	// 头部第 6、7 个 dword 依次是 EdgeBlendRange、AlphaRate（与 Ribbon/Polygon/GpuBillboard 相同；旧代码把两者名字写反了）。
    public float EdgeBlendRange;
    public float AlphaRate;

	public CenterSpread Rotation;
    public CenterSpread SizeScalar;
    public CenterSpread SizeX;
    public CenterSpread SizeY;

	[RszVersion("<", EfxVersion.RERT)]
    public ShadowType ShadowType; // TODO verify wilds
	// 传给头部着色器参数构造（3e0ebe0 的第三参数 → 常量 +0x178），解析器名 ShadowMultiplier。
	[RszVersion(EfxVersion.RERT)]
	public float ShadowMultiplier;

	// RE4 里这 4 个字节是一个 u32 位域（加载器 3d18511..）：位 0-2 未知，位 3 = 忽略发射器缩放（语料值 8），
	// 位 4、5 写入发射器标志，含义未知。字节 1-3 在 RE4 语料里恒为 0。
    [RszVersion(EfxVersion.RERT, EndAt = nameof(Reserved))]
    public byte ParticleIgnoreScale; // TODO is byte/int in MHWs, bool in < MHWs
    public bool EnableGroupColor;
    public bool OcclusionByParticleShadow;
    public bool Reserved;

    [RszVersion(EfxVersion.RE2)]
    public via.Range Offset;

}
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeBillboard3DExpression, EfxVersion.DMC5, EfxVersion.RE4)]
public partial class EFXAttributeTypeBillboard3DExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeBillboard3DExpression() : base(EfxAttributeType.TypeBillboard3DExpression) { }

	// >= RE4
	// re4.exe 槽位名（B 类：引擎按名字登记槽位，bit i = 槽位 i）。运算 = op(文件原值, 表达式)，每帧重算；旋转槽按角度。 引擎别名：ColorRate = ColorRate/EmissionRate/ContrastRate/InnerIntensity/MultiplyColorRate，Intensity = BackIntensity/OuterIntensity/MultiplyBlackRate；*Range 在引擎里有的写作 *_Random。
	[RszClassInstance] public BitSet expressionBits = new BitSet(13) { BitNames = [ nameof(Color), nameof(ColorAlpha), nameof(ColorRange), nameof(ColorRangeAlpha), nameof(ColorRate), nameof(Intensity), nameof(SizeScalar), nameof(SizeScalarRange), nameof(AlphaRate), nameof(SizeX), nameof(SizeXRange), nameof(SizeY), nameof(SizeYRange) ] };

	// <= RE RT: TODO versioned bitsets
	// [RszClassInstance] public BitSet expressionBits = new BitSet(13) { BitNameDict = new () {
	// 	[1] = nameof(Color),
	// 	[2] = nameof(ColorAlpha),
	// 	[3] = nameof(ColorRange),
	// 	[4] = nameof(ColorRangeAlpha),
	// 	[5] = nameof(SizeScalar),
	//	[6] = nameof(SizeScalarRange),
	// 	[7] = nameof(colorRate),
	// 	[8] = nameof(alphaRate2),
	// } };

	public ExpressionAssignType Color;
	public ExpressionAssignType ColorAlpha;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType ColorRangeAlpha;
	public ExpressionAssignType ColorRate;
    [RszVersion(EfxVersion.RE2)]
	public ExpressionAssignType Intensity;
	public ExpressionAssignType SizeScalar;
	public ExpressionAssignType SizeScalarRange;
    [RszVersion(EfxVersion.RE3, EndAt = nameof(SizeY))]
	public ExpressionAssignType AlphaRate;
	public ExpressionAssignType SizeX;
	public ExpressionAssignType SizeXRange;
	public ExpressionAssignType SizeY;
    [RszVersion(EfxVersion.RE4)]
	public ExpressionAssignType SizeYRange;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeBillboard3DMaterial, EfxVersion.DD2)]
public partial class EFXAttributeTypeBillboard3DMaterial : EFXAttribute
{
	public EFXAttributeTypeBillboard3DMaterial() : base(EfxAttributeType.TypeBillboard3DMaterial) { }

	public uint Flags;
	public via.Color Color;
	public via.Color ColorRange;
    public via.Range Rotation;
    public via.Range SizeScalar;
    public via.Range SizeX;
    public via.Range SizeY;
    public via.Range Offset;

    [RszConstructorParams(nameof(Version)), RszSwitch(
		nameof(Version), ">=", EfxVersion.DD2, typeof(EfxMaterialStructV2),
		typeof(EfxMaterialStructV1)
	)]
	public EfxMaterialStructBase? material;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeBillboard3DMaterialClip, EfxVersion.DD2)]
public partial class EFXAttributeTypeBillboard3DMaterialClip : EFXAttribute, IMaterialClipAttribute
{
    public EfxMaterialClipData MaterialClip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeTypeBillboard3DMaterialClip() : base(EfxAttributeType.TypeBillboard3DMaterialClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(5);
    public uint unkn1;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public readonly EfxMaterialClipData clipData = new();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeBillboard3DMaterialExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeBillboard3DMaterialExpression : EFXAttribute, IExpressionAttribute, IMaterialExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeBillboard3DMaterialExpression() : base(EfxAttributeType.TypeBillboard3DMaterialExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(13) { BitNameDict = new () {
		[1] = nameof(color),
		[7] = nameof(SizeScalar),
	} };
	public ExpressionAssignType color;
	public ExpressionAssignType Alpha;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType AlphaRange;
	public ExpressionAssignType Rotation;
	public ExpressionAssignType RotationRange;
	public ExpressionAssignType SizeScalar;
	public ExpressionAssignType SizeScalarRange;
	public ExpressionAssignType SizeX;
	public ExpressionAssignType SizeXRange;
	public ExpressionAssignType SizeY;
	public ExpressionAssignType SizeYRange;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
	public uint MaterialFlags;
	public uint materialExpressionCount;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeNodeBillboard, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE3, EfxVersion.RERT, EfxVersion.DD2)]
public partial class EFXAttributeTypeNodeBillboard : EFXAttribute
{
	public EFXAttributeTypeNodeBillboard() : base(EfxAttributeType.TypeNodeBillboard) { }

    public uint Flags;
	[RszVersion(EfxVersion.RE2)]
    public uint BlendType;
    public NodeBillboardType Type;
    public uint MaxParticles;

    public Vector3 Area0Position;
    public Vector3 Area0Size;
    public via.Color Area0Color;
	[RszVersion(EfxVersion.RE2, EndAt = nameof(Area0BlendParam))]
    public via.Color Area0BlendColor;
    public Vector3 Area0BlendParam;
	[RszVersionExact(EfxVersion.RE7)]
	public float Area0Blend_RE7;


    public Vector3 Area1Position;
    public Vector3 Area1Size;
    public via.Color Area1Color;
	[RszVersion(EfxVersion.RE2, EndAt = nameof(Area1BlendParam))]
    public via.Color Area1BlendColor;
    public Vector3 Area1BlendParam;
	[RszVersionExact(EfxVersion.RE7)]
	public float Area1Blend_RE7;

    public Vector3 Area2Position;
    public Vector3 Area2Size;
    public via.Color Area2Color;
	[RszVersion(EfxVersion.RE2, EndAt = nameof(Area2BlendParam))]
    public via.Color Area2BlendColor;
    public Vector3 Area2BlendParam;
	[RszVersionExact(EfxVersion.RE7)]
	public float Area2Blend_RE7;

    public Vector3 Area3Position;
    public Vector3 Area3Size;
    public via.Color Area3Color;
	[RszVersion(EfxVersion.RE2, EndAt = nameof(Area3BlendParam))]
    public via.Color Area3BlendColor;
    public Vector3 Area3BlendParam;
	[RszVersionExact(EfxVersion.RE7)]
	public float Area3Blend_RE7;

    public via.Range ParticleRotation;
    public via.Range ParticleSize;
    public uint Stretch;
    public via.Range StretchSize;
    public via.Range Speed;
    public via.RangeI IntervalFrame;
	[RszVersion(EfxVersion.RERT)]
    public via.RangeI LoopCount;
    public float alphaRate;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeNodeBillboardExpression, EfxVersion.DMC5, EfxVersion.RERT, EfxVersion.RE4)]
public partial class EFXAttributeTypeNodeBillboardExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeNodeBillboardExpression() : base(EfxAttributeType.TypeNodeBillboardExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(42){ BitNameDict = new () {
		[1] = nameof(PathXPosX),
		[2] = nameof(PathXPosY),
		[3] = nameof(PathXPosZ),
		[4] = nameof(PathXSizeX),
		[5] = nameof(PathXSizeY),
		[6] = nameof(PathXSizeZ),
		[7] = nameof(PathXColor),
		[8] = nameof(PathXAlpha),

		[9] = nameof(PathYPosX),
		[10] = nameof(PathYPosY),
		[11] = nameof(PathYPosZ),
		[12] = nameof(PathYSizeX),
		[13] = nameof(PathYSizeY),
		[14] = nameof(PathYSizeZ),
		[15] = nameof(PathYColor),
		[16] = nameof(PathYAlpha),

		[17] = nameof(PathZPosX),
		[18] = nameof(PathZPosY),
		[19] = nameof(PathZPosZ),
		[20] = nameof(PathZSizeX),
		[21] = nameof(PathZSizeY),
		[22] = nameof(PathZSizeZ),
		[23] = nameof(PathZColor),
		[24] = nameof(PathZAlpha),

		[25] = nameof(PathWPosX),
		[26] = nameof(PathWPosY),
		[27] = nameof(PathWPosZ),
		[28] = nameof(PathWSizeX),
		[29] = nameof(PathWSizeY),
		[30] = nameof(PathWSizeZ),
		[31] = nameof(PathWColor),
		[32] = nameof(PathWAlpha),

		[35] = nameof(Size),
		[36] = nameof(SizeRange),
		[37] = nameof(StretchSize),
		[38] = nameof(StretchSizeRange),
		[39] = nameof(Speed),
		[40] = nameof(SpeedRange),
	} };

	public ExpressionAssignType PathXPosX;
	public ExpressionAssignType PathXPosY;
	public ExpressionAssignType PathXPosZ;
	public ExpressionAssignType PathXSizeX;
	public ExpressionAssignType PathXSizeY;
	public ExpressionAssignType PathXSizeZ;
	public ExpressionAssignType PathXColor;
	public ExpressionAssignType PathXAlpha;
	public ExpressionAssignType PathYPosX;
	public ExpressionAssignType PathYPosY;
	public ExpressionAssignType PathYPosZ;
	public ExpressionAssignType PathYSizeX;
	public ExpressionAssignType PathYSizeY;
	public ExpressionAssignType PathYSizeZ;
	public ExpressionAssignType PathYColor;
	public ExpressionAssignType PathYAlpha;
	public ExpressionAssignType PathZPosX;
	public ExpressionAssignType PathZPosY;
	public ExpressionAssignType PathZPosZ;
	public ExpressionAssignType PathZSizeX;
	public ExpressionAssignType PathZSizeY;
	public ExpressionAssignType PathZSizeZ;
	public ExpressionAssignType PathZColor;
	public ExpressionAssignType PathZAlpha;
	public ExpressionAssignType PathWPosX;
	public ExpressionAssignType PathWPosY;
	public ExpressionAssignType PathWPosZ;
	public ExpressionAssignType PathWSizeX;
	public ExpressionAssignType PathWSizeY;
	public ExpressionAssignType PathWSizeZ;
	public ExpressionAssignType PathWColor;
	public ExpressionAssignType PathWAlpha;
	public ExpressionAssignType Rotation;
	public ExpressionAssignType RotationRange;
	public ExpressionAssignType Size;
	public ExpressionAssignType SizeRange;
	public ExpressionAssignType StretchSize;
	public ExpressionAssignType StretchSizeRange;
	public ExpressionAssignType Speed;
	public ExpressionAssignType SpeedRange;
	public ExpressionAssignType IntervalFrame;
	public ExpressionAssignType IntervalFrameRange;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuBillboard, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE3, EfxVersion.RE8, EfxVersion.RERT)]
public partial class EFXAttributeTypeGpuBillboard : EFXAttribute
{
	public EFXAttributeTypeGpuBillboard() : base(EfxAttributeType.TypeGpuBillboard) { }

    [RszVersion('<', EfxVersion.RE4)]
	public uint instanceCount;
    public uint BlendTypeParameterFlags;
    [RszVersion(nameof(Version), ">=", EfxVersion.RE8, "&&", nameof(Version), '<', EfxVersion.RE4)]
	public uint unkn3; // TODO is this also instance count?

    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;

	// BlendFlags 规则同 Billboard3D.Flags：低 4 位 = 混合方式（3e1ab6d 存成 4 位渲染状态），0x10 = 颜色随机（3d88de0）。
	// ParticleNum = GPU 粒子池容量，向上取整到 64 的倍数，每粒子 256 字节（3e0b5b8、3e1bc40）。
	// Flags 位 0 = 尺寸不乘发射器缩放（3d89137）。
	[RszVersion(EfxVersion.RE4, EndAt = nameof(Flags))]
    public uint ParticleNum;
    public uint Flags;
	[RszVersion("==", EfxVersion.RE4)] // TODO verify
    public int BufferType;

    public via.Range Rotation;
    public via.Range SizeScalar;
    [RszVersion(EfxVersion.RERT, EndAt = nameof(Offset))]
    public via.Range SizeX;
    public via.Range SizeY;
    public Vector2 Offset;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuBillboardExpression, EfxVersion.DMC5, EfxVersion.RE4)]
public partial class EFXAttributeTypeGpuBillboardExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeGpuBillboardExpression() : base(EfxAttributeType.TypeGpuBillboardExpression) { }

	// re4.exe 槽位名（B 类：引擎按名字登记槽位，bit i = 槽位 i）。运算 = op(文件原值, 表达式)，每帧重算；旋转槽按角度。 引擎别名：ColorRate = ColorRate/EmissionRate/ContrastRate/InnerIntensity/MultiplyColorRate，Intensity = BackIntensity/OuterIntensity/MultiplyBlackRate；*Range 在引擎里有的写作 *_Random。
	[RszClassInstance] public BitSet expressionBits = new BitSet(14) { BitNames = [ nameof(Color), nameof(ColorAlpha), nameof(ColorRange), nameof(ColorRangeAlpha), nameof(ColorRate), nameof(Intensity), nameof(SizeScalar), nameof(SizeScalarRange), nameof(SizeX), nameof(SizeXRange), nameof(SizeY), nameof(SizeYRange), nameof(OffsetX), nameof(OffsetY) ] };
	public ExpressionAssignType Color;
	public ExpressionAssignType ColorAlpha;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType ColorRangeAlpha;
	public ExpressionAssignType ColorRate;
	public ExpressionAssignType Intensity;
	public ExpressionAssignType SizeScalar;
    [RszVersion(EfxVersion.RERT, EndAt = nameof(OffsetX))]
	public ExpressionAssignType SizeScalarRange;
	public ExpressionAssignType SizeX;
	public ExpressionAssignType SizeXRange;
	public ExpressionAssignType SizeY;
	public ExpressionAssignType SizeYRange;
	public ExpressionAssignType OffsetX;
    [RszVersion(EfxVersion.RE4)]
	public ExpressionAssignType OffsetY;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuBillboardClip, EfxVersion.RE4)]
public partial class EFXAttributeTypeGpuBillboardClip : EFXAttribute, IClipAttribute
{
    public EfxClipData Clip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeTypeGpuBillboardClip() : base(EfxAttributeType.TypeGpuBillboardClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(7);
    public UndeterminedFieldType unkn1;
	[RszClassInstance] public EfxClipData clipData = new();
}
