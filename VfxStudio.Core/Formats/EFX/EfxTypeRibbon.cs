using System.Numerics;
using ReeLib.Bvh;
using ReeLib.Efx.Structs.Common;
using ReeLib.InternalAttributes;
using ReeLib.via;

namespace ReeLib.Efx.Structs.Main;

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonLength, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE3, EfxVersion.RE8, EfxVersion.RERT, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonLength : EFXAttribute
{
	public EFXAttributeTypeRibbonLength() : base(EfxAttributeType.TypeRibbonLength) { }

    public uint BlendTypeParamsFlags;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;

	[RszVersion('>', EfxVersion.RERT)]
    public uint Flags;
    public CenterSpread SizeScalar;
    public CenterSpread Width;

    [RszVersion(EfxVersion.RERT)]
    public float TexRepeatNum;
    public float ShadowMultiplier;
    [RszVersion(EfxVersion.DD2)] public float FadeSide; // TODO verify type
    // re4.exe（加载器 3d7b240，布局 3d7c2b0）：
    // FlagsLength 位 0 = 条带轴取本帧位移方向（跟随速度）；位 1 = 第一次取到方向后锁定；位 2 = 用另一套上下文矩阵测位移；
    // 位 3 = 固定起点（尾端留在出生点，拉到 ReleaseFixEnd 距离后释放）。位 0 关时轴 = normalize(rnd(DirectionX, DirectionY, DirectionZ))，出生时定死。
    [RszVersion(EfxVersion.RE2)] public uint FlagsLength;
    // 长度 = rnd(Length) × 粒子尺寸。
    public CenterSpread Length;
    // 沿长度的点数，夹在 [2, 1000]。
    public uint ShapeDivision;
    // s = 横向锚点（0.5 居中，着色器侧）；r = 纵向锚点：尾 = P − (1−r)·L·d，头 = P + r·L·d。
    public AnchorPair BasingPoint;
    public CenterSpread ReleaseFixEnd;
    // 引擎名 DirectionX / DirectionY / DirectionZ（旧名 DirectionX/Y/Z）。
    public CenterSpread DirectionX;
    public CenterSpread DirectionY;
    public CenterSpread DirectionZ;

	[RszVersion(EfxVersion.RE2, EndAt = nameof(GhostStretch))]
    public via.Color ColorPlaceHead;
    public via.Color ColorPlacePlace1;
    public via.Color ColorPlacePlace2;
    public float ColorPlacePlace1Ratio;
    public float ColorPlacePlace2Ratio;

    public float ScalePlaceHead;
    public float ScalePlacePlace1;
    public float ScalePlacePlace2;
    public float ScalePlacePlace1Ratio;
    public float ScalePlacePlace2Ratio;

    [RszVersion(EfxVersion.RE8)]
    public via.Range GhostStretch;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonLengthExpression, EfxVersion.RE7, EfxVersion.RE8, EfxVersion.RERT, EfxVersion.RE4)]
public partial class EFXAttributeTypeRibbonLengthExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeRibbonLengthExpression() : base(EfxAttributeType.TypeRibbonLengthExpression) { }

	// re4.exe 槽位名（B 类：引擎按名字登记槽位，bit i = 槽位 i）。运算 = op(文件原值, 表达式)，每帧重算；旋转槽按角度。 引擎别名：ColorRate = ColorRate/EmissionRate/ContrastRate/InnerIntensity/MultiplyColorRate，Intensity = BackIntensity/OuterIntensity/MultiplyBlackRate；*Range 在引擎里有的写作 *_Random。
	[RszClassInstance] public BitSet expressionBits = new BitSet(19) { BitNames = [ nameof(Color), nameof(ColorAlpha), nameof(ColorRange), nameof(ColorRangeAlpha), nameof(ColorRate), nameof(Intensity), nameof(SizeScalar), nameof(SizeScalarRange), nameof(AlphaRate), nameof(Width), nameof(WidthRange), nameof(HeadColor), nameof(HeadAlpha), nameof(Place1Color), nameof(Place1Alpha), nameof(Place2Color), nameof(Place2Alpha), nameof(Length), nameof(LengthRange) ] };
	public ExpressionAssignType Color;
	public ExpressionAssignType ColorAlpha;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType ColorRangeAlpha;
	public ExpressionAssignType ColorRate;
	[RszVersion(EfxVersion.RE2, EndAt = nameof(SizeScalar))]
	public ExpressionAssignType Intensity;
	public ExpressionAssignType SizeScalar;
    [RszVersion(EfxVersion.RE8, EndAt = nameof(AlphaRate))]
	public ExpressionAssignType SizeScalarRange;
	public ExpressionAssignType AlphaRate;
    [RszVersion(">", EfxVersion.RERT, EndAt = nameof(Place1Alpha))]
	public ExpressionAssignType Width;
	public ExpressionAssignType WidthRange;
	public ExpressionAssignType HeadColor;
	public ExpressionAssignType HeadAlpha;
	public ExpressionAssignType Place1Color;
	public ExpressionAssignType Place1Alpha;
    [RszVersion(EfxVersion.RE4, EndAt = nameof(LengthRange))]
	public ExpressionAssignType Place2Color;
	public ExpressionAssignType Place2Alpha;
	public ExpressionAssignType Length;
	public ExpressionAssignType LengthRange;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonLengthMaterial, EfxVersion.RE8)]
public partial class EFXAttributeTypeRibbonLengthMaterial : EFXAttribute
{
	public EFXAttributeTypeRibbonLengthMaterial() : base(EfxAttributeType.TypeRibbonLengthMaterial) { }

	public uint RibbonBlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
	public uint RibbonFlags; // TODO 4-byte thing?
	public float SizeScalarS;
	public float SizeScalarR;
	public float WidthS;
	public float WidthR;
	[RszVersionExact(EfxVersion.DD2)]
	public float dd2_unkn1;
	[RszVersion(EfxVersion.MHWilds)]
	public uint ShapeDivision;
	[RszVersion(EfxVersion.DD2)]
	public float TexRepeatNum;
	[RszVersion(EfxVersion.MHWilds)]
	public float ShadowMultiplier;
	[RszVersion(EfxVersion.DD2)]
	public float FadeSide;
	public uint FlagsLength;
	public float LengthS;
	public float LengthR;
	[RszVersion('<', EfxVersion.MHWilds)]
	public uint Flags2;
	public float BasingPointS;
	public float BasingPointR;
	public float ReleaseFixEndS;
	public float ReleaseFixEndR;
	public float DirectionXS;
	public float DirectionXR;
	public float DirectionYS;
	public float DirectionYR;
	public float DirectionZS;
	public float DirectionZR;

	public via.Color RibbonColorPlaceHead;
	public via.Color RibbonColorPlacePlace1;
	public via.Color RibbonColorPlacePlace2;
	public float RibbonColorPlacePlace1Ratio;
	public float RibbonColorPlacePlace2Ratio;
	public float RibbonScalePlaceHead;
	public float RibbonScalePlacePlace1;
	public float RibbonScalePlacePlace2;
	public float RibbonScalePlacePlace1Ratio;
	public float RibbonScalePlacePlace2Ratio;
	public float GhostStretchS;
	public float GhostStretchR;
	/// <summary>REasy flags: bits 0 enableColorRange, 1 frontDirType, 2 particleIgnoreScale, 3 enableGroupColor, 4 quadPolygonRibbon.</summary>
	public uint Flags;

	[RszConstructorParams(nameof(Version)), RszSwitch(
		nameof(Version), ">=", EfxVersion.DD2, typeof(EfxMaterialStructV2),
		typeof(EfxMaterialStructV1)
	)]
	public EfxMaterialStructBase? material;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonLengthMaterialClip, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeRibbonLengthMaterialClip : EFXAttribute, IMaterialClipAttribute
{
    public EfxMaterialClipData MaterialClip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeTypeRibbonLengthMaterialClip() : base(EfxAttributeType.TypeRibbonLengthMaterialClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(4);
    public uint MaterialFlags;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public readonly EfxMaterialClipData clipData = new();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonLengthMaterialExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonLengthMaterialExpression : EFXAttribute, IExpressionAttribute, IMaterialExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeRibbonLengthMaterialExpression() : base(EfxAttributeType.TypeRibbonLengthMaterialExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(15) { BitNameDict = new () {
		[1] = nameof(color),
	} };
    public ExpressionAssignType color;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType Alpha;
    public ExpressionAssignType AlphaRange;
    public ExpressionAssignType SizeScalar;
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType Width;
    public ExpressionAssignType WidthRange;
    public ExpressionAssignType HeadColor;
    public ExpressionAssignType HeadAlpha;
    public ExpressionAssignType Place1Color;
    public ExpressionAssignType Place1Alpha;
    public ExpressionAssignType Place2Color;
    public ExpressionAssignType Place2Alpha;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

	public uint MaterialFlags;
	public int materialExpressionCount;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonChain, EfxVersion.RE7)]
public partial class EFXAttributeTypeRibbonChainV1 : EFXAttribute
{
	public EFXAttributeTypeRibbonChainV1() : base(EfxAttributeType.TypeRibbonChain) { }

	public uint unkn1;
	public via.Color color0;
	public via.Color color1;
	public float unkn2_0;

	public UndeterminedFieldType null2_1;
	public UndeterminedFieldType null2_2;
	public float unkn2_3;
	public UndeterminedFieldType null2_4;
	public float unkn2_5;
	public UndeterminedFieldType null2_6;
	public float unkn2_7;
	public UndeterminedFieldType null2_8;
	public float unkn2_9;
    public float unkn2_10;

	public uint unkn2_11;
	public float unkn2_12;
	public UndeterminedFieldType null2_13;
	public float unkn2_14;
	public UndeterminedFieldType null2_15;
	public float unkn2_16;
	public UndeterminedFieldType null2_17;
	public uint unkn2_18;
	public UndeterminedFieldType null2_19;
	public UndeterminedFieldType null2_20;
	public float unkn2_21;
	[RszVersion(EfxVersion.RERT)]
	public float sb_unkn1;

    public UndeterminedFieldType null2_22;
	public UndeterminedFieldType null2_23;
	public UndeterminedFieldType null2_24;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonChain, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonChain : EFXAttribute
{
	public EFXAttributeTypeRibbonChain() : base(EfxAttributeType.TypeRibbonChain) { }

	// 名字来自 re4.exe：共用条带头部（3e10150）+ 文本解析器 3d7e570（Length、Acceleration、FrameInfluence、VertexInfluence、
	// BasingPoint、DirectionX/Y/Z、BlendDirectionX/Y/Z、AxisBlendRate、FadeByTwistMin/Max 为引擎名）。加载器 3d7eb40，模拟 3d81580。
	public uint BlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;

	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
    [RszVersion(EfxVersion.RE4)]
	public uint Flags;

	public CenterSpread SizeScalar;
	public CenterSpread Width;
	public float TexRepeatNum;
    [RszVersion(EfxVersion.RERT)]
	public float ShadowMultiplier;
	// 同 TypeRibbonLength 在 DD2 的位置（按位置推断）。
    [RszVersion(EfxVersion.DD2)]
	public float FadeSide;
	// 位 0-1 = Dir 取根部本帧位移方向（值 2 为反向）；0x8 = Dir 原样使用；0x10 = 方向不经发射器旋转；
	// 0x20 = 沿链从 Dir 渐变到 BlendDir（用 AxisBlendRate）；0x4000 = 不步进。名字不是引擎名。
	public uint FlagsChain;
	// 链长 = |尺寸 × rnd(Length)|，平均分给 (ShapeDivision − 1) 段，节点被拉回、不可伸长。
	public CenterSpread Length;
	// m/s²，沿 Dir 方向（没有内建重力：要下垂就设 Dir = (0,−1,0)、Acceleration ≈ 9.8）。固定 60 Hz 子步。
	public CenterSpread Acceleration;
	// 阻尼：每步 vel *= FrameInfluence^(dt·60)，1 = 不衰减。出生时夹在 [0,1]。
	public CenterSpread FrameInfluence;
	// 节点被拉回时，拉回量 / dt × VertexInfluence 变成速度（回弹）。出生时夹在 [0,1]。
	public CenterSpread VertexInfluence;
	// 关节数，夹在 [2, 1000]（同 TypeRibbonLength.ShapeDivision；名字不是引擎名）。
	public uint ShapeDivision;
	public AnchorPair BasingPoint;
	public CenterSpread DirectionX;
	[RszVersionExact(EfxVersion.RERT)]
	public float sb_unkn1;
	[RszVersionExact(EfxVersion.RERT)]
	public float sb_unkn2;

    public CenterSpread DirectionY;
	// RE4 起：DirectionZ、BlendDirectionX/Y/Z、AxisBlendRate（旧代码把 DirectionZ.s 当成 uint re4_unkn2_hash）。
	// 更早的版本保持原来的未命名字段。
    [RszVersion(EfxVersion.RE4, EndAt = nameof(AxisBlendRate))]
	public CenterSpread DirectionZ;
	public CenterSpread BlendDirectionX;
	public CenterSpread BlendDirectionY;
	public CenterSpread BlendDirectionZ;
	public CenterSpread AxisBlendRate;
    [RszVersion('<', EfxVersion.RE4, EndAt = nameof(unkn2_32))]
	public float unkn2_24;
	public float unkn2_25;
	public float unkn2_26;
	public float unkn2_27;
	public float unkn2_28;
	public float unkn2_29;
	public float unkn2_30;
	public float unkn2_31;
    [RszVersion('>', EfxVersion.RERT)]
	public float unkn2_32;
	// 渐变色 / 渐变尺寸（3d7e215 读取），字段顺序同 TypeRibbonLength。
	public via.Color ColorPlaceHead;
	public via.Color ColorPlacePlace1;
	public via.Color ColorPlacePlace2;
	public float ColorPlacePlace1Ratio;
	public float ColorPlacePlace2Ratio;
	public float ScalePlaceHead;
	public float ScalePlacePlace1;
	public float ScalePlacePlace2;
	public float ScalePlacePlace1Ratio;
	public float ScalePlacePlace2Ratio;
	// 以下 5 个仍未命名（语料 1 / 1 / 1 / 0.5 / 1 居多，疑为另一组渐变）。
	public float BlendPlaceHead;
	public float BlendPlacePlace1;
	public float BlendPlacePlace2;
	public float BlendPlacePlace1Ratio;
	public float BlendPlacePlace2Ratio;
    [RszVersion(EfxVersion.RE3, EndAt = nameof(FadeByTwistMax))]
	public float FadeByTwistMin;
	public float FadeByTwistMax;

    // [RszVersion(EfxVersion.RERT)]
    // [RszVersion("!=", EfxVersion.RE4)]
	// public float sb_unkn3;
	// public float re4_unkn0;

    [RszVersion(EfxVersion.DD2, EndAt = nameof(MaxWindSpeed))]
	public float WindBlendRateS;
	public float WindBlendRateR;
	public float WindBlendCurveS;
	public float WindBlendCurveR;
	public float WindBlendScale;
	public float MinWindSpeed;
	public float MaxWindSpeed;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonChainExpression, EfxVersion.RE2, EfxVersion.RERT, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonChainExpression : EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeRibbonChainExpression() : base(EfxAttributeType.TypeRibbonChainExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(17);
    public ExpressionAssignType Color;
    public ExpressionAssignType ColorAlpha;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType ColorRangeAlpha;
    public ExpressionAssignType ColorRateEmissionRateContrastRateInnerIntensityMultiplyColorRate;
    public ExpressionAssignType BackIntensityOuterIntensityMultiplyBlackRate;
    public ExpressionAssignType SizeScalar;
    [RszVersion(EfxVersion.RE8, EndAt = nameof(AlphaRate))]
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType AlphaRate;
    [RszVersion(EfxVersion.DD2, EndAt = nameof(Place2Alpha))]
    public ExpressionAssignType Width;
    public ExpressionAssignType WidthRange;
    public ExpressionAssignType HeadColor;
    public ExpressionAssignType HeadAlpha;
    public ExpressionAssignType Place1Color;
    public ExpressionAssignType Place1Alpha;
    public ExpressionAssignType Place2Color;
    public ExpressionAssignType Place2Alpha;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonChainMaterial, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonChainMaterial : EFXAttribute
{
	public EFXAttributeTypeRibbonChainMaterial() : base(EfxAttributeType.TypeRibbonChainMaterial) { }

	public uint RibbonBlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
	public uint RibbonFlags;
	public float SizeScalarS;
	public float SizeScalarR;
	public float WidthS;
	public float WidthR;
	public float ShapeDivision;
	public float TexRepeatNum;
	public float ShadowMultiplier;
	public float FadeSide;
	public float FlagsChain;
	public float LengthS;
	public float LengthR;

	public float AccelerationS;
	public float AccelerationR;
	public float FrameInfluenceS;
	public float FrameInfluenceR;
	public float VertexInfluenceS;

	public float VertexInfluenceR;
	public float BasingPointX;
	public float BasingPointY;
	public float DirectionXS;
	public float DirectionXR;
	public float DirectionYS;
	public float DirectionYR;
	public float DirectionZS;
    public float DirectionZR;
    public float BlendDirectionXS;
    public float BlendDirectionXR;
    public float BlendDirectionYS;
    public float BlendDirectionYR;
    public float BlendDirectionZS;
    public float BlendDirectionZR;
    public float AxisBlendRateS;
    public float AxisBlendRateR;
    public via.Color RibbonColorPlaceHead;
    public via.Color RibbonColorPlacePlace1;
    public via.Color RibbonColorPlacePlace2;
    public float RibbonColorPlacePlace1Ratio;
    public float RibbonColorPlacePlace2Ratio;
    public float RibbonScalePlaceHead;
    public float RibbonScalePlacePlace1;
    public float RibbonScalePlacePlace2;
    public float RibbonScalePlacePlace1Ratio;
    public float RibbonScalePlacePlace2Ratio;
    public float RibbonBlendPlaceHead;
    public float RibbonBlendPlacePlace1;
    public float RibbonBlendPlacePlace2;
    public float RibbonBlendPlacePlace1Ratio;
    public float RibbonBlendPlacePlace2Ratio;
    public float FadeByTwistMin;
    public float FadeByTwistMax;
    public float WindBlendRateS;
    public float WindBlendRateR;
    public float WindBlendCurveS;
    public float WindBlendCurveR;
    public float WindBlendScale;
    public float MinWindSpeed;
    public float MaxWindSpeed;
    public float LimitAngle;

	// REasy: the attribute's own flags word sits between the ribbon block and the material (+264 in MHWilds).
	[RszVersion(EfxVersion.MHWilds)] public uint Flags;

	[RszConstructorParams(nameof(Version)), RszSwitch(
		nameof(Version), ">=", EfxVersion.DD2, typeof(EfxMaterialStructV2),
		typeof(EfxMaterialStructV1)
	)]
	public EfxMaterialStructBase? material;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonChainMaterialClip, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonChainMaterialClip : EFXAttribute, IMaterialClipAttribute
{
    public EfxMaterialClipData MaterialClip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeTypeRibbonChainMaterialClip() : base(EfxAttributeType.TypeRibbonChainMaterialClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(6);
    public uint MaterialFlags;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public readonly EfxMaterialClipData clipData = new();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonChainMaterialExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonChainMaterialExpression : EFXAttribute, IMaterialExpressionAttribute
{
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }

	public EFXAttributeTypeRibbonChainMaterialExpression() : base(EfxAttributeType.TypeRibbonChainMaterialExpression) { }

    public uint EnableFlags;
    public int Color;
    public int ColorRange;
    public int Alpha;
    public int AlphaRange;
    public int SizeScalar;
    public int SizeScalarRange;
    public int Width;
    public int WidthRange;
    public int HeadColor;
    public int HeadAlpha;
    public int Place1Color;
    public int Place1Alpha;
    public int Place2Color;
    public int Place2Alpha;
    public uint SolverSize;
    public uint unkn1_17;
    public uint unkn1_18;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}


[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFixEnd, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFixEnd : EFXAttribute
{
	public EFXAttributeTypeRibbonFixEnd() : base(EfxAttributeType.TypeRibbonFixEnd) { }

	// re4.exe：加载器 3d91fa0（0x88 字节），初始化 3d91ab0，每帧 3d929c0。文本解析器 3d91e80 只给出
	// ReleaseInterpolation、FadeByTwistMin/Max 三个引擎名；头部名字同共用条带头部，其余名字按作用起。
	// 固定端 = 粒子出生位置（每帧经发射器矩阵换算，跟随发射器平移和旋转），另一端 = 粒子当前位置。
	public uint BlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
    [RszVersion(EfxVersion.RE4)]
	public uint Flags;
	public CenterSpread SizeScalar;
	public CenterSpread Width;
	public float TexRepeatNum;
	[RszVersion(EfxVersion.RERT)]
	public float ShadowMultiplier;
	// 同 TypeRibbonLength 在 DD2 的位置（按位置推断）。
    [RszVersion(EfxVersion.DD2)]
	public float FadeSide;
	// 位 0 = 释放时给粒子置 0x400 并冻结（疑为让粒子死亡）；&6 = 逐点颜色渐变；&0x18 = 逐点尺寸渐变。
    public uint FlagsFixEnd;
	// 疑为 BasingPoint（与 Chain / RibbonLength 同位置）；CPU 代码不读。
	public via.Range BasingPoint;
	// 释放前的帧数（60 Hz 步），在两个值之间均匀取（3d91b08、3d92959）；0 = 永不释放。
	public MinMaxI ReleaseFrame;
	// 点数：每帧加一个，直到这个数（官方 92% 为 2，即一条直线）。
	public uint ShapeDivision;
	// 释放后每帧 t += ReleaseInterpolation / 60（不乘 dt，受帧率影响），固定端侧被拉向粒子侧，t 到 1 后只剩粒子轨迹。
	public float ReleaseInterpolation;
	public via.Color ColorPlaceHead;
	public via.Color ColorPlacePlace1;
	public via.Color ColorPlacePlace2;
	public float ColorPlacePlace1Ratio;
	public float ColorPlacePlace2Ratio;
	public float ScalePlaceHead;
	public float ScalePlacePlace1;
	public float ScalePlacePlace2;
	public float ScalePlacePlace1Ratio;
	public float ScalePlacePlace2Ratio;
    [RszVersion(EfxVersion.RE3, EndAt = nameof(FadeByTwistMax))]
	public float FadeByTwistMin;
	public float FadeByTwistMax;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFixEndExpression, EfxVersion.RE8, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFixEndExpression : ReeLib.Efx.EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

    public EFXAttributeTypeRibbonFixEndExpression() : base(EfxAttributeType.TypeRibbonFixEndExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(17) { BitNameDict = new () {
		[1] = nameof(color),
		[2] = nameof(ColorAlpha),
		[14] = nameof(HeadColor),
		[16] = nameof(Place1Color),
	} };
    public ExpressionAssignType color;
    public ExpressionAssignType ColorAlpha;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType ColorRangeAlpha;
    public ExpressionAssignType ColorRateEmissionRateContrastRateInnerIntensityMultiplyColorRate;
    public ExpressionAssignType BackIntensityOuterIntensityMultiplyBlackRate;
    public ExpressionAssignType SizeScalar;
    [RszVersion(EfxVersion.RE8, EndAt = nameof(AlphaRate))]
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType AlphaRate;
    [RszVersion(EfxVersion.RE4, EndAt = nameof(Place2Alpha))]
    public ExpressionAssignType Width;
    public ExpressionAssignType WidthRange;
    public ExpressionAssignType HeadColor; // may be emissive color
    public ExpressionAssignType HeadAlpha;
    public ExpressionAssignType Place1Color; // may be emissive color
    public ExpressionAssignType Place1Alpha;
    public ExpressionAssignType Place2Color;
    public ExpressionAssignType Place2Alpha;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFixEndMaterial, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFixEndMaterial : EFXAttribute
{
	public EFXAttributeTypeRibbonFixEndMaterial() : base(EfxAttributeType.TypeRibbonFixEndMaterial) { }

	public uint RibbonBlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
	public uint RibbonFlags;
	public float SizeScalarS;
	public float SizeScalarR;
	public float WidthS;
	public float WidthR;
	public float ShapeDivision;
	public float TexRepeatNum;
	public float ShadowMultiplier;
	public float FadeSide;
	public float FlagsFixEnd;
	public float BasingPointS;
	public float	BasingPointR;

	public int ReleaseFrameS;
	public int ReleaseFrameR;
	public float ReleaseInterpolation;
    public via.Color RibbonColorPlaceHead;
    public via.Color RibbonColorPlacePlace1;
    public via.Color RibbonColorPlacePlace2;
    public float RibbonColorPlacePlace1Ratio;
    public float RibbonColorPlacePlace2Ratio;
    public float RibbonScalePlaceHead;
    public float RibbonScalePlacePlace1;
    public float RibbonScalePlacePlace2;
    public float RibbonScalePlacePlace1Ratio;
    public float RibbonScalePlacePlace2Ratio;
    public float FadeByTwistMin;
    public float FadeByTwistMax;
    public uint Flags;

	[RszConstructorParams(nameof(Version)), RszSwitch(
		nameof(Version), ">=", EfxVersion.DD2, typeof(EfxMaterialStructV2),
		typeof(EfxMaterialStructV1)
	)]
	public EfxMaterialStructBase? material;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFixEndMaterialClip, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFixEndMaterialClip : EFXAttribute, IMaterialClipAttribute
{
    public EfxMaterialClipData MaterialClip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeTypeRibbonFixEndMaterialClip() : base(EfxAttributeType.TypeRibbonFixEndMaterialClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(1);
    public uint MaterialFlags;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public readonly EfxMaterialClipData clipData = new();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFixEndMaterialExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFixEndMaterialExpression : EFXAttribute, IMaterialExpressionAttribute
{
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }

	public EFXAttributeTypeRibbonFixEndMaterialExpression() : base(EfxAttributeType.TypeRibbonFixEndMaterialExpression) { }

    public uint EnableFlags;
    public int Color;
    public int ColorRange;
    public int Alpha;
    public int AlphaRange;
    public int SizeScalar;
    public int SizeScalarRange;
    public int Width;
    public int WidthRange;
    public int HeadColor;
    public int HeadAlpha;
    public int Place1Color;
    public int Place1Alpha;
    public int Place2Color;
    public int Place2Alpha;
    public uint SolverSize;
    public uint unkn1_17;
    public uint unkn1_18;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFollow, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE3, EfxVersion.RERT, EfxVersion.RE4)]
public partial class EFXAttributeTypeRibbonFollow : EFXAttribute
{
	public EFXAttributeTypeRibbonFollow() : base(EfxAttributeType.TypeRibbonFollow) { }
    public uint BlendTypeParamsFlags;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;

	[RszVersion(EfxVersion.RE4)]
    public uint Flags;
    public CenterSpread SizeScalar;
    public CenterSpread Width;

    public float TexRepeatNum;
	[RszVersion(nameof(Version), ">=", EfxVersion.RE2, "&&", nameof(Version), "<", EfxVersion.RE8)]
	public uint unkn14_re2;
	// RE4 的这个位置是共用条带头部的 ShadowMultiplier（3e10150 读入，值 1.0f；解析器名 ShadowMultiplier），
	// 旧代码在 RE4 上把它当成 uint FadeSide（语料显示为 1065353216）。更早的版本保持原样。
	[RszVersion(EfxVersion.RE4)]
    public float ShadowMultiplier;
	[RszVersion("!=", EfxVersion.RE4)]
    public uint FadeSide;
	// re4.exe（加载器 3d787b0 读 0x8c 字节，每帧 3d79cb0）：
	// 位 0 = 定长绳模式（长度 = rnd(StretchDistance) 米）；位 1 = 历史点存在发射器局部空间（拖尾随发射器刚性移动）。
	[RszVersion('>', EfxVersion.RE8)]
    public uint FlagsFollow;
	// [RszVersion(nameof(Version), "<", EfxVersion.RE2, "||", nameof(Version), ">", EfxVersion.RE8)]

	// {s, r} 范围，单位米，每个粒子出生时 s ± r 抽样（仅定长绳模式使用）。
    public CenterSpread StretchDistance;

	// RE4 的三个计数依次是：历史点数（夹在 [2,1000]，同 TypeRibbonLength.ShapeDivision）、相邻历史点间插入的样条点数、
	// 采样间隔帧数（0 = 每帧）。旧代码把它们叫 Unkn / ShapeDivision / SplineDivision，名字整体错开一格。
	// 拖尾时长 = (ShapeDivision − 1) × IntervalFrame 帧；Life 不决定长度。RE8 起才有第三个字段。
	// 引擎里没有这三个名字的字符串；IntervalFrame 是按作用起的名字。
	[RszVersion(EfxVersion.RE3, EndAt = nameof(IntervalFrame))]
    public uint ShapeDivision;
	[RszVersion('>', EfxVersion.RE3, EndAt = nameof(IntervalFrame))]
    public uint SplineDivision;
	[RszVersion(">=", EfxVersion.RE8)]
    public uint IntervalFrame;

    [RszVersionExact(EfxVersion.RE7)]
	public float unkn_re7;
    [RszVersionExact(EfxVersion.RE7)]
	public uint unkn_re7_2;

    [RszVersion(EfxVersion.RE2, EndAt = nameof(ScalePlacePlace2Ratio))]
    public via.Color ColorPlaceHead;
    public via.Color ColorPlacePlace1;
    public via.Color ColorPlacePlace2;
    public float ColorPlacePlace1Ratio;
    public float ColorPlacePlace2Ratio;

    public float ScalePlaceHead;
    public float ScalePlacePlace1;
    public float ScalePlacePlace2;
    public float ScalePlacePlace1Ratio;
    public float ScalePlacePlace2Ratio;

    [RszVersion(EfxVersion.RE3, EndAt = nameof(FadeByTwistMax))]
    public float FadeByTwistMin;
    public float FadeByTwistMax;

    [RszVersion(EfxVersion.RE8)]
    public MinExtra GhostStretch;
}
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFollowExpression, EfxVersion.DMC5, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFollowExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeRibbonFollowExpression() : base(EfxAttributeType.TypeRibbonFollowExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(17) { BitNameDict = new () {
		[1] = nameof(color),
		[3] = nameof(ColorRange),
		[4] = nameof(ColorRangeAlpha),
	} };
	public ExpressionAssignType color;
	public ExpressionAssignType ColorAlpha;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType ColorRangeAlpha;
	public ExpressionAssignType ColorRateEmissionRateContrastRateInnerIntensityMultiplyColorRate;
	public ExpressionAssignType BackIntensityOuterIntensityMultiplyBlackRate;
	public ExpressionAssignType SizeScalar;

    [RszVersion(EfxVersion.DD2, EndAt = nameof(Place2Alpha))]
	public ExpressionAssignType SizeScalarRange;
	public ExpressionAssignType AlphaRate;
	public ExpressionAssignType Width;
	public ExpressionAssignType WidthRange;
	public ExpressionAssignType HeadColor;
	public ExpressionAssignType HeadAlpha;
	public ExpressionAssignType Place1Color;
	public ExpressionAssignType Place1Alpha;
	public ExpressionAssignType Place2Color;
	public ExpressionAssignType Place2Alpha;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFollowMaterial, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFollowMaterial : EFXAttribute
{
	public EFXAttributeTypeRibbonFollowMaterial() : base(EfxAttributeType.TypeRibbonFollowMaterial) { }

    public uint RibbonBlendTypeParamsFlags;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;

    public uint RibbonFlags;
    public via.Range SizeScalar;
    public via.Range Width;
    public float ShapeDivision;
    public float TexRepeatNum;
    public float ShadowMultiplier;



    public uint FadeSide;
    public Vector2 StretchDistance;
    public uint StretchDistanceR;
    public uint SplineDivision;
    public int IntervalFrame;
    public via.Color RibbonColorPlaceHead;
    public via.Color RibbonColorPlacePlace1;
    public via.Color RibbonColorPlacePlace2;
    public float RibbonColorPlacePlace1Ratio;
    public float RibbonColorPlacePlace2Ratio;

    public float RibbonScalePlaceHead;
    public float RibbonScalePlacePlace1;
    public float RibbonScalePlacePlace2;
    public float RibbonScalePlacePlace1Ratio;
    public float RibbonScalePlacePlace2Ratio;


    public float FadeByTwistMin;
    public float FadeByTwistMax;
    public float GhostStretchS;
    public float GhostStretchR;
    public uint Flags; // TODO recheck

    [RszConstructorParams(nameof(Version)), RszSwitch(
		nameof(Version), ">=", EfxVersion.DD2, typeof(EfxMaterialStructV2),
		typeof(EfxMaterialStructV1)
	)]
	public EfxMaterialStructBase? material;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFollowMaterialClip, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFollowMaterialClip : EFXAttribute, IMaterialClipAttribute
{
    public EfxMaterialClipData MaterialClip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeTypeRibbonFollowMaterialClip() : base(EfxAttributeType.TypeRibbonFollowMaterialClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(10);
    public uint MaterialFlags;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public readonly EfxMaterialClipData clipData = new();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFollowMaterialExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonFollowMaterialExpression : EFXAttribute, IExpressionAttribute, IMaterialExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeRibbonFollowMaterialExpression() : base(EfxAttributeType.TypeRibbonFollowMaterialExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(15);
    public ExpressionAssignType Color;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType Alpha;
    public ExpressionAssignType AlphaRange;
    public ExpressionAssignType SizeScalar;
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType Width;
    public ExpressionAssignType WidthRange;
    public ExpressionAssignType HeadColor;
    public ExpressionAssignType HeadAlpha;
    public ExpressionAssignType Place1Color;
    public ExpressionAssignType Place1Alpha;
    public ExpressionAssignType Place2Color;
    public ExpressionAssignType Place2Alpha;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

	public uint MaterialFlags;
	public uint materialExpressionCount;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonLightweight, EfxVersion.DMC5, EfxVersion.RE4)]
public partial class EFXAttributeTypeRibbonLightweight : EFXAttribute
{
	public EFXAttributeTypeRibbonLightweight() : base(EfxAttributeType.TypeRibbonLightweight) { }

	public uint BlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
	public float Flags;
	public float SizeScalarS;
	public float SizeScalarR;
    [RszVersion(EfxVersion.RERT)]
	public float WidthS;
	public float WidthR;
    [RszVersion(EfxVersion.DD2)]
	public float ShadowMultiplier;
	public int ShapeDivision;
    [RszVersion(EfxVersion.RE3, EndAt = nameof(FadeByTwistMax))]
	public float FadeByTwistMin;
	public float FadeByTwistMax;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonParticle, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonParticle : EFXAttribute
{
	public EFXAttributeTypeRibbonParticle() : base(EfxAttributeType.TypeRibbonParticle) { }

	public uint BlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
	public uint Flags;

	public float SizeScalarS;
	public float SizeScalarR;
	public float WidthS;
	public float WidthR;
	public float ShapeDivision;
	public float TexRepeatNum;
	public float ShadowMultiplier;
	public uint FadeSide;
	public uint FlagsParticle;
	public uint SplineDivision;
	public int IntervalFrame;
	public float SegmentAppearFrame;
	public float SegmentKeepFrame;
	public float SegmentVanishFrame;
	public via.Color ColorPlaceHead;
	public via.Color ColorPlacePlace1;
	public via.Color ColorPlacePlace2;
	public float ColorPlacePlace1Ratio;
	public float ColorPlacePlace2Ratio;
	public float ScalePlaceHead;
	public float ScalePlacePlace1;
	public float ScalePlacePlace2;
	public float ScalePlacePlace1Ratio;
	public float ScalePlacePlace2Ratio;
	public float FadeByTwistMin;
	public float FadeByTwistMax;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonTrail, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.RE3, EfxVersion.RERT, EfxVersion.RE4)]
public partial class EFXAttributeTypeRibbonTrail : EFXAttribute
{
	public EFXAttributeTypeRibbonTrail() : base(EfxAttributeType.TypeRibbonTrail) { }

    public uint BlendFlags;
	[RszVersionExact(EfxVersion.RE4)]
    public uint FlagsRe4;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;

	[RszVersion(">", EfxVersion.RE4)] // TODO verify which field should be gone
    public uint Flags;
    public CenterSpread Width;
	[RszVersion('<', EfxVersion.RERT)]
    public uint FlagsDmc5; // could be intervalFrame or division?
	[RszVersion(EfxVersion.RERT, EndAt = nameof(Division))]
    public float ShadowMultiplier;
    public uint Division;
    public uint IntervalFrame;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonParticleExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeRibbonParticleExpression : EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeRibbonParticleExpression() : base(EfxAttributeType.TypeRibbonParticleExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(17) { BitNameDict = new () {
		[1] = nameof(color),
	} };
    public ExpressionAssignType color;
    public ExpressionAssignType ColorAlpha;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType ColorRangeAlpha;
    public ExpressionAssignType ColorRateEmissionRateContrastRateInnerIntensityMultiplyColorRate;
    public ExpressionAssignType BackIntensityOuterIntensityMultiplyBlackRate;
    public ExpressionAssignType SizeScalar;
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType AlphaRate;
    public ExpressionAssignType Width;
    public ExpressionAssignType WidthRange;
    public ExpressionAssignType HeadColor;
    public ExpressionAssignType HeadAlpha;
    public ExpressionAssignType Place1Color;
    public ExpressionAssignType Place1Alpha;
    public ExpressionAssignType Place2Color;
    public ExpressionAssignType Place2Alpha;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}


[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuRibbonFollow, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE3, EfxVersion.RE8)]
public partial class EFXAttributeTypeGpuRibbonFollow : EFXAttribute
{
	public EFXAttributeTypeGpuRibbonFollow() : base(EfxAttributeType.TypeGpuRibbonFollow) { }
    public uint BlendTypeParamsFlags;
	[RszVersion('<', EfxVersion.RE4, EndAt = nameof(unkn4))]
	public uint unkn1;
	public uint unkn2;
	public uint unkn3;
	[RszVersion(EfxVersion.RE8)]
	public uint unkn4;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;


	// re4.exe：加载器 3d999e0 读 0x44 字节，与这里 RE4 读的字段总长一致；GPU 类型，CPU 不逐粒子模拟。
	// FollowFlags：位 0、1、10 和 (flags>>2)&0xff 分别存入不同开关，含义未追。
	// 其余名字取自 REasy（https://github.com/seifhassine/REasy，MIT）：RE4 在 ParticleNum 前多一个 BufferType，
	// 语料里 ControlPointNum 恒为 SegmentNum + 1。
	[RszVersion(EfxVersion.RE4)]
    public uint Flags;
	[RszVersionExact(EfxVersion.RE4)]
    public uint BufferType;
	[RszVersion(EfxVersion.RE4, EndAt = nameof(ControlPointNum))]
    public uint ParticleNum;
    public uint SegmentNum;
    public uint ControlPointNum;
    public via.Range SizeScalar;
	[RszVersion(EfxVersion.RE3)]
    public Vector2 StretchDistance;
	[RszVersionExact(EfxVersion.RE2, EfxVersion.DMC5)]
    public float UknDmc5;
}
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuRibbonFollowExpression, EfxVersion.RE4)]
public partial class EFXAttributeTypeGpuRibbonFollowExpression : EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

    public EFXAttributeTypeGpuRibbonFollowExpression() : base(EfxAttributeType.TypeGpuRibbonFollowExpression) { }

	// re4.exe 槽位名（B 类：引擎按名字登记槽位，bit i = 槽位 i）。运算 = op(文件原值, 表达式)，每帧重算；旋转槽按角度。 引擎别名：ColorRate = ColorRate/EmissionRate/ContrastRate/InnerIntensity/MultiplyColorRate，Intensity = BackIntensity/OuterIntensity/MultiplyBlackRate；*Range 在引擎里有的写作 *_Random。
	[RszClassInstance] public BitSet expressionBits = new BitSet(9) { BitNames = [ nameof(Color), nameof(ColorAlpha), nameof(ColorRange), nameof(ColorRangeAlpha), nameof(ColorRate), nameof(Intensity), nameof(AlphaRate), nameof(SizeScalar), nameof(SizeScalarRange) ] };
	public ExpressionAssignType Color;
	public ExpressionAssignType ColorAlpha;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType ColorRangeAlpha;
	public ExpressionAssignType ColorRate;
	public ExpressionAssignType Intensity;
	public ExpressionAssignType AlphaRate;
	public ExpressionAssignType SizeScalar;
	public ExpressionAssignType SizeScalarRange;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuRibbonLength, EfxVersion.RE8, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeTypeGpuRibbonLength : EFXAttribute
{
	public EFXAttributeTypeGpuRibbonLength() : base(EfxAttributeType.TypeGpuRibbonLength) { }
    public uint BlendTypeParamsFlags;
	[RszVersion('<', EfxVersion.RE4)]
	public uint unkn1;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;

	// re4.exe（加载器 3de32f0 读 0x6c 字节，块 3de34a0，文本解析器 3de2e60 给出引擎名）。
	// Flags：位 0 = 使用 TextureRepeatNum（否则按 1.0）；位 1 = FrontDirectionType（0 ParallelCamera，1 ToCamera）；
	// 位 2-7 另存为开关，含义未追。
	[RszVersion(EfxVersion.RE4)]
    public uint Flags;
	// RE4 在 SizeScalar 前多一个 dword（存入 attr+0x28，含义未知，语料恒 0）。
	// 旧代码没有这个字段，于是把它当成 SizeScalar.s，后面的名字整体错开一格。
	[RszVersionExact(EfxVersion.RE4)]
    public int BufferType;
    public via.Range SizeScalar;
	// 引擎名 WidthSize（旧名 Width）。
    public via.Range Width;
	// RE4：只有 Flags 位 0 置位时才使用（3de33ed），否则按 1.0。
    public float TexRepeatNum;
    public uint ParticleNum;
    public via.Range Length;
	[RszVersion('>', EfxVersion.DMC5)]
    public uint ShapeDivision;
	// 端点公式同 TypeRibbonLength：P − (1−r)·L·d 到 P + r·L·d（ribbonlengthcompute 块 061）。
    public via.Range BasingPoint;
	// 引擎名 DirX / DirY / DirZ（旧名 DirectionX/Y/Z）。
    public via.Range DirectionX;
    public via.Range DirectionY;
    public via.Range DirectionZ;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuRibbonLengthExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeGpuRibbonLengthExpression : EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeGpuRibbonLengthExpression() : base(EfxAttributeType.TypeGpuRibbonLengthExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(14) { BitNameDict = new () {
		[1] = nameof(color), // rert: moved up by 2 (xyz = 567)
		[2] = nameof(ColorAlpha),
		[3] = nameof(ColorRange),
	} };
    public ExpressionAssignType color;
    public ExpressionAssignType ColorAlpha;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType ColorRangeAlpha;
    public ExpressionAssignType ColorRateEmissionRateContrastRateInnerIntensityMultiplyColorRate;
    public ExpressionAssignType BackIntensityOuterIntensityMultiplyBlackRate;
    public ExpressionAssignType AlphaRate;
    public ExpressionAssignType SizeScalar;
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType WidthSize;
    public ExpressionAssignType WidthSizeRange;
    public ExpressionAssignType Length;
    public ExpressionAssignType LengthRange;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonParticleMaterial, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeRibbonParticleMaterial : EFXAttribute
{
	public EFXAttributeTypeRibbonParticleMaterial() : base(EfxAttributeType.TypeRibbonParticleMaterial) { }

	public uint RibbonBlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
	public uint RibbonFlags;

	public float SizeScalarS;
	public float SizeScalarR;
	public float WidthS;
	public float WidthR;
	public int ShapeDivision;
	public float TexRepeatNum;
	public float ShadowMultiplier;
	public float FadeSide;
	public uint FlagsParticle;
	public int SplineDivision;
	public int IntervalFrame;
	public float SegmentAppearFrame;
	public float SegmentKeepFrame;
	public float SegmentVanishFrame;
	public via.Color RibbonColorPlaceHead;
	public via.Color RibbonColorPlacePlace1;
	public via.Color RibbonColorPlacePlace2;
	public float RibbonColorPlacePlace1Ratio;
	public float RibbonColorPlacePlace2Ratio;
	public float RibbonScalePlaceHead;
	public float RibbonScalePlacePlace1;
	public float RibbonScalePlacePlace2;
	public float RibbonScalePlacePlace1Ratio;
	public float RibbonScalePlacePlace2Ratio;
	public float FadeByTwistMin;
	public float FadeByTwistMax;
	public uint Flags;

    [RszConstructorParams(nameof(Version)), RszSwitch(
		nameof(Version), ">=", EfxVersion.DD2, typeof(EfxMaterialStructV2),
		typeof(EfxMaterialStructV1)
	)]
	public EfxMaterialStructBase? material;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonParticleMaterialClip, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeRibbonParticleMaterialClip : EFXAttribute, IClipAttribute
{
    public EfxClipData Clip => clipData;
    public BitSet ClipBits => clipBits;

	public EFXAttributeTypeRibbonParticleMaterialClip() : base(EfxAttributeType.TypeRibbonParticleMaterialClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(1); // TODO verify clip bit count
	public uint MaterialFlags;
	[RszClassInstance] public EfxClipData clipData = new();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonParticleMaterialExpression, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeRibbonParticleMaterialExpression : EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeRibbonParticleMaterialExpression() : base(EfxAttributeType.TypeRibbonParticleMaterialExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(14);
    public ExpressionAssignType Color;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType Alpha;
    public ExpressionAssignType AlphaRange;
    public ExpressionAssignType SizeScalar;
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType Width;
    public ExpressionAssignType WidthRange;
    public ExpressionAssignType HeadColor;
    public ExpressionAssignType HeadAlpha;
    public ExpressionAssignType Place1Color;
    public ExpressionAssignType Place1Alpha;
    public ExpressionAssignType Place2Color;
    public ExpressionAssignType Place2Alpha;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

	public uint MaterialFlags;
	public uint materialExpressionCount;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}

/// <summary>TypeRibbonFollow from MHWilds on (140 bytes). Layout and names follow REasy (resources/data/efx/items.json,
/// 5571972); the Wilds corpus agrees: ShapeDivision moved in front of TexRepeatNum, FadeSide is a float and
/// the type flags come after it. RE4 and earlier use EFXAttributeTypeRibbonFollow.</summary>
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFollow, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeRibbonFollowV2 : EFXAttribute
{
	public EFXAttributeTypeRibbonFollowV2() : base(EfxAttributeType.TypeRibbonFollow) { }

    /// <summary>REasy blendTypeParams.flags: bits 0–3 blendType, 4 enableColorRange, 5 usePhysicalAlphaBlend.</summary>
    public uint BlendTypeParamsFlags;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;
    /// <summary>REasy flags: bits 0 textureRepeatFlag, 1 frontDirType, 2 particleIgnoreScale, 3–5 shadowType, 6 enableGroupColor, 7 lengthUV, 8–10 lengthUVBasePoint, 11 lengthUVLocalCoord, 12 lengthUVIgnoreJointOffset, 13 occlusionByParticleShadow, 14 quadPolygonRibbon, 15 useWorldPosition.</summary>
    public uint Flags;
    public via.Range SizeScalar;
    public via.Range Width;
    public int ShapeDivision;
    public float TexRepeatNum;
    public float ShadowMultiplier;
    public float FadeSide;
    /// <summary>REasy flagsFollow: bits 0 stretchType, 1 calculateInLocalCoordinate, 2–3 colorPlaceType, 4–5 scalePlaceType, 6 useGhost, 7 enableUpdateColorPlace.</summary>
    public uint FlagsFollow;
    public via.Range StretchDistance;
    public int SplineDivision;
    public int IntervalFrame;
    public via.Color ColorPlaceHead;
    public via.Color ColorPlacePlace1;
    public via.Color ColorPlacePlace2;
    public float ColorPlacePlace1Ratio;
    public float ColorPlacePlace2Ratio;
    public float ScalePlaceHead;
    public float ScalePlacePlace1;
    public float ScalePlacePlace2;
    public float ScalePlacePlace1Ratio;
    public float ScalePlacePlace2Ratio;
    public float FadeByTwistMin;
    public float FadeByTwistMax;
    public via.Range GhostStretch;
}

/// <summary>TypeRibbonLength from MHWilds on (164 bytes). Layout and names follow REasy (resources/data/efx/items.json,
/// 5571972); the Wilds corpus agrees: ShapeDivision moved in front of TexRepeatNum, FadeSide is a float and
/// the type flags come after it. RE4 and earlier use EFXAttributeTypeRibbonLength.</summary>
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonLength, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeRibbonLengthV2 : EFXAttribute
{
	public EFXAttributeTypeRibbonLengthV2() : base(EfxAttributeType.TypeRibbonLength) { }

    /// <summary>REasy blendTypeParams.flags: bits 0–3 blendType, 4 enableColorRange, 5 usePhysicalAlphaBlend.</summary>
    public uint BlendTypeParamsFlags;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;
    /// <summary>REasy flags: bits 0 textureRepeatFlag, 1 frontDirType, 2 particleIgnoreScale, 3–5 shadowType, 6 enableGroupColor, 7 lengthUV, 8–10 lengthUVBasePoint, 11 lengthUVLocalCoord, 12 lengthUVIgnoreJointOffset, 13 occlusionByParticleShadow, 14 quadPolygonRibbon, 15 useWorldPosition.</summary>
    public uint Flags;
    public via.Range SizeScalar;
    public via.Range Width;
    public int ShapeDivision;
    public float TexRepeatNum;
    public float ShadowMultiplier;
    public float FadeSide;
    /// <summary>REasy flagsLength: bits 0 orientDirection, 1 orientInitialFrame, 2 localCoordinate, 3 fixEnd, 4 particleIgnoreRotation, 5–6 colorPlaceType, 7–8 scalePlaceType, 9–11 rotationOrder, 12 fixEndToWorld, 13 useGhost.</summary>
    public uint FlagsLength;
    public via.Range Length;
    public via.Range BasingPoint;
    public via.Range ReleaseFixEnd;
    public via.Range DirectionX;
    public via.Range DirectionY;
    public via.Range DirectionZ;
    public via.Color ColorPlaceHead;
    public via.Color ColorPlacePlace1;
    public via.Color ColorPlacePlace2;
    public float ColorPlacePlace1Ratio;
    public float ColorPlacePlace2Ratio;
    public float ScalePlaceHead;
    public float ScalePlacePlace1;
    public float ScalePlacePlace2;
    public float ScalePlacePlace1Ratio;
    public float ScalePlacePlace2Ratio;
    public via.Range GhostStretch;
}

/// <summary>TypeRibbonChain from MHWilds on (264 bytes). Layout and names follow REasy (resources/data/efx/items.json,
/// 5571972); the Wilds corpus agrees: ShapeDivision moved in front of TexRepeatNum, FadeSide is a float and
/// the type flags come after it. RE4 and earlier use EFXAttributeTypeRibbonChain.</summary>
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonChain, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeRibbonChainV2 : EFXAttribute
{
	public EFXAttributeTypeRibbonChainV2() : base(EfxAttributeType.TypeRibbonChain) { }

    /// <summary>REasy blendTypeParams.flags: bits 0–3 blendType, 4 enableColorRange, 5 usePhysicalAlphaBlend.</summary>
    public uint BlendTypeParamsFlags;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;
    /// <summary>REasy flags: bits 0 textureRepeatFlag, 1 frontDirType, 2 particleIgnoreScale, 3–5 shadowType, 6 enableGroupColor, 7 lengthUV, 8–10 lengthUVBasePoint, 11 lengthUVLocalCoord, 12 lengthUVIgnoreJointOffset, 13 occlusionByParticleShadow, 14 quadPolygonRibbon, 15 useWorldPosition.</summary>
    public uint Flags;
    public via.Range SizeScalar;
    public via.Range Width;
    public int ShapeDivision;
    public float TexRepeatNum;
    public float ShadowMultiplier;
    public float FadeSide;
    /// <summary>REasy flagsChain: bits 0–1 orientDirection, 2 orientInitialFrame, 3 calculateInLocalCoordinate, 4 particleIgnoreRotation, 5 enableBlendAxis, 6–7 colorPlaceType, 8–9 scalePlaceType, 10–11 blendPlaceType, 12–14 rotationOrder, 15 fixEnd, 16 createTailOnParticlePos, 17 disableFrameSkip.</summary>
    public uint FlagsChain;
    public via.Range Length;
    public via.Range Acceleration;
    public via.Range FrameInfluence;
    public via.Range VertexInfluence;
    public Vector2 BasingPoint;
    public via.Range DirectionX;
    public via.Range DirectionY;
    public via.Range DirectionZ;
    public via.Range BlendDirectionX;
    public via.Range BlendDirectionY;
    public via.Range BlendDirectionZ;
    public via.Range AxisBlendRate;
    public via.Color ColorPlaceHead;
    public via.Color ColorPlacePlace1;
    public via.Color ColorPlacePlace2;
    public float ColorPlacePlace1Ratio;
    public float ColorPlacePlace2Ratio;
    public float ScalePlaceHead;
    public float ScalePlacePlace1;
    public float ScalePlacePlace2;
    public float ScalePlacePlace1Ratio;
    public float ScalePlacePlace2Ratio;
    public float BlendPlaceHead;
    public float BlendPlacePlace1;
    public float BlendPlacePlace2;
    public float BlendPlacePlace1Ratio;
    public float BlendPlacePlace2Ratio;
    public float FadeByTwistMin;
    public float FadeByTwistMax;
    public via.Range WindBlendRate;
    public via.Range WindBlendCurve;
    public float WindBlendScale;
    public float MinWindSpeed;
    public float MaxWindSpeed;
    public float LimitAngle;
}

/// <summary>TypeRibbonFixEnd from MHWilds on (136 bytes). Layout and names follow REasy (resources/data/efx/items.json,
/// 5571972); the Wilds corpus agrees: ShapeDivision moved in front of TexRepeatNum, FadeSide is a float and
/// the type flags come after it. RE4 and earlier use EFXAttributeTypeRibbonFixEnd.</summary>
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeRibbonFixEnd, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeRibbonFixEndV2 : EFXAttribute
{
	public EFXAttributeTypeRibbonFixEndV2() : base(EfxAttributeType.TypeRibbonFixEnd) { }

    /// <summary>REasy blendTypeParams.flags: bits 0–3 blendType, 4 enableColorRange, 5 usePhysicalAlphaBlend.</summary>
    public uint BlendTypeParamsFlags;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public float Intensity;
    public float EdgeBlendRange;
    public float AlphaRate;
    /// <summary>REasy flags: bits 0 textureRepeatFlag, 1 frontDirType, 2 particleIgnoreScale, 3–5 shadowType, 6 enableGroupColor, 7 lengthUV, 8–10 lengthUVBasePoint, 11 lengthUVLocalCoord, 12 lengthUVIgnoreJointOffset, 13 occlusionByParticleShadow, 14 quadPolygonRibbon, 15 useWorldPosition.</summary>
    public uint Flags;
    public via.Range SizeScalar;
    public via.Range Width;
    public int ShapeDivision;
    public float TexRepeatNum;
    public float ShadowMultiplier;
    public float FadeSide;
    /// <summary>REasy flagsFixEnd: bits 0 holdOnRelease, 1–2 colorPlaceType, 3–4 scalePlaceType, 5 enableUpdateColorPlace.</summary>
    public uint FlagsFixEnd;
    public via.Range BasingPoint;
    public via.RangeI ReleaseFrame;
    public float ReleaseInterpolation;
    public via.Color ColorPlaceHead;
    public via.Color ColorPlacePlace1;
    public via.Color ColorPlacePlace2;
    public float ColorPlacePlace1Ratio;
    public float ColorPlacePlace2Ratio;
    public float ScalePlaceHead;
    public float ScalePlacePlace1;
    public float ScalePlacePlace2;
    public float ScalePlacePlace1Ratio;
    public float ScalePlacePlace2Ratio;
    public float FadeByTwistMin;
    public float FadeByTwistMax;
}
