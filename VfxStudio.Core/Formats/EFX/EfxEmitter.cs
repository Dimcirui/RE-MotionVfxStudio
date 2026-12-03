using ReeLib.Efx.Structs.Common;
using ReeLib.Efx.Enums;
using ReeLib.InternalAttributes;
using System.Numerics;
using System.Drawing;
using ReeLib.via;

namespace ReeLib.Efx.Structs.Transforms;

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterColor, EfxVersion.RE4)]
public partial class EFXAttributeEmitterColor : EFXAttribute
{
	public EFXAttributeEmitterColor() : base(EfxAttributeType.EmitterColor) { }

	public EmitterColorOperator ColorOperator;
	public EmitterColorOperator AlphaOperator;
	public via.Color Color;

    public override string ToString() => $"EmitterColor: {Color}";
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterColorClip, EfxVersion.RE4)]
public partial class EFXAttributeEmitterColorClip : EFXAttribute, IClipAttribute
{
    public EfxClipData Clip => clipData;
    public BitSet ClipBits => clipBits;

	public EFXAttributeEmitterColorClip() : base(EfxAttributeType.EmitterColorClip) { }

    /// <summary>
    /// This flag tells us which color channels have a clip:
    /// 1 = R, 2 = G, 4 = B, 8 = A
    /// </summary>
	// public uint colorClipBits;
	[RszClassInstance] public BitSet clipBits = new BitSet(4) { BitNames = ["R", "G", "B", "A"] };
	public uint unkn1;
	[RszClassInstance] public EfxClipData clipData = new();

    public override string ToString() => $"PtColorClip: {clipBits}";
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterPriority, EfxVersion.DMC5, EfxVersion.RE4)]
public partial class EFXAttributeEmitterPriority : EFXAttribute
{
	public EFXAttributeEmitterPriority() : base(EfxAttributeType.EmitterPriority) { }

}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterShape2D, EfxVersion.DMC5, EfxVersion.RE4)]
public partial class EFXAttributeEmitterShape2D : EFXAttribute
{
	public EFXAttributeEmitterShape2D() : base(EfxAttributeType.EmitterShape2D) { }

	public via.Range RangeX;
    public via.Range RangeY;
	public Shape2DType ShapeType;
	public uint RangeDivideNum;
	public AxisXYZ DivideAxis;
	public float LocalRotation;

}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterShape2DExpression, EfxVersion.RE4)]
public partial class EFXAttributeEmitterShape2DExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeEmitterShape2DExpression() : base(EfxAttributeType.EmitterShape2DExpression) { }

	// re4.exe 槽位（A 类：引擎没有槽位名，按 applier 写回的宿主字段命名，bit i = 槽位 i）。运算 = op(文件原值, 表达式)，每帧重算；
	[RszClassInstance] public BitSet expressionBits = new BitSet(5) { BitNames = [ nameof(RangeX), nameof(RangeXRange), nameof(RangeY), nameof(RangeYRange), nameof(RangeDivideNum) ] };
	public ExpressionAssignType RangeX;
	public ExpressionAssignType RangeXRange;
	public ExpressionAssignType RangeY;
	public ExpressionAssignType RangeYRange;
	public ExpressionAssignType RangeDivideNum;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterShape3D, EfxVersion.RERT, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeEmitterShape3D : EFXAttribute
{
	public EFXAttributeEmitterShape3D() : base(EfxAttributeType.EmitterShape3D) { }

    public InnerOuter RangeX;
    public InnerOuter RangeY;
    public InnerOuter RangeZ;
    public Shape3DType ShapeType;
	public uint RangeDivideNum;
	public AxisXYZ RangeDivideAxis;
	[RszVersion(">", EfxVersion.RE3, EndAt = nameof(RangeDivideVerticalNum))]
	public uint RangeDivideHorizontalNum;
	public uint RangeDivideVerticalNum;
    public Vector3 LocalRotation;

    public RotationOrder RotationOrder;
	[RszVersion(EfxVersion.RE2, EndAt = nameof(ScaleVertical))]
    public RotationCorrectType RotationCorrect;

    [RszVersion(EfxVersion.RE4, EndAt = nameof(DivideEquidistantRecalcEveryFrameData))]
    public bool DivideEquidistant;
    public bool DivideEquidistantCalcOuterCurveData;
    public bool DivideEquidistantRecalcEveryFrameData;

	[RszVersion('>', EfxVersion.RE3)]
    public bool UseExtension;

    public StartSpan ScaleHorizontal;//Cylinder angle on cylinder shape
    public StartSpan ScaleVertical;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterShape3DExpression, EfxVersion.RE7, EfxVersion.DMC5, EfxVersion.RE3, EfxVersion.RE4)]
public partial class EFXAttributeEmitterShape3DExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeEmitterShape3DExpression() : base(EfxAttributeType.EmitterShape3DExpression) { }

	// re4.exe 槽位（A 类：引擎没有槽位名，按 applier 写回的宿主字段命名，bit i = 槽位 i）。运算 = op(文件原值, 表达式)，每帧重算；
	[RszClassInstance] public BitSet expressionBits = new BitSet(9) { BitNames = [ nameof(RangeX), nameof(RangeXRange), nameof(RangeY), nameof(RangeYRange), nameof(RangeZ), nameof(RangeZRange), nameof(RangeDivideNum), nameof(RangeDivideHorizontalNum), nameof(RangeDivideVerticalNum) ] };
	public ExpressionAssignType RangeX;
	public ExpressionAssignType RangeXRange;
	public ExpressionAssignType RangeY;
	public ExpressionAssignType RangeYRange;
	public ExpressionAssignType RangeZ;
	public ExpressionAssignType RangeZRange;
	[RszVersion(EfxVersion.RE2)]
	public ExpressionAssignType RangeDivideNum;
	[RszVersion('>', EfxVersion.RE3, EndAt = nameof(RangeDivideVerticalNum))]
	public ExpressionAssignType RangeDivideHorizontalNum;
	public ExpressionAssignType RangeDivideVerticalNum;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.ScreenSpaceEmitter, EfxVersion.RE8, EfxVersion.RE4)]
public partial class EFXAttributeScreenSpaceEmitter : EFXAttribute
{
	public EFXAttributeScreenSpaceEmitter() : base(EfxAttributeType.ScreenSpaceEmitter) { }

    public uint Flags;
    public int Mask;
}


[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.MeshEmitter, EfxVersion.DMC5, EfxVersion.RE4)]
public partial class EFXAttributeMeshEmitter : EFXAttribute
{
    public EFXAttributeMeshEmitter() : base(EfxAttributeType.MeshEmitter) { }

	public uint Flags;
	public float YNormalRange;
	public int PartsNumber;
	public int ClusterNumber;

	public RotationOrder RotationOrder;
	public Vector3 LocalScale;
    public Vector3 LocalRotation;
    public uint ColorUTilingCount;
    public uint ColorVTilingCount;
    public Vector2 ColorUVOffset;
    public uint MaskUTilingCount;
    public uint MaskVTilingCount;
    public Vector2 MaskUVOffset;

	public float EmissionThreshold;
	[RszVersion('>', EfxVersion.RERT, EndAt = nameof(TriangleFilter))]
	public float EmissionVertexColorThreshold;
	public uint EmissionVertexColorChannel;
	public uint EmissionMaskMapColorChannel;
	public uint ParticleNum;
	public uint LodIndex;
	public float TriangleFilter;

    [RszStringLengthField(nameof(DynamicColorMapPath))] public int DynamicColorMapNameLength;
    [RszStringLengthField(nameof(MeshPath))] public int MeshPathLength;
    [RszStringLengthField(nameof(MeshMirrorPath))] public int MeshMirrorPathLength;
	[RszVersion('>', EfxVersion.DMC5), RszStringLengthField(nameof(ColorMapPath))] public int ColorMapPathLength;
    [RszStringLengthField(nameof(MaskMapPath))] public int MaskMapPathLength;
	[RszVersion(EfxVersion.DD2), RszStringLengthField(nameof(TargetGameObjectName))] public int TargetGameObjectNameLength;
	[RszInlineWString(nameof(DynamicColorMapNameLength))] public string? DynamicColorMapPath; // mapName: NormalRoughnessMap
	[RszInlineWString(nameof(MeshPathLength))] public string? MeshPath;
	[RszInlineWString(nameof(MeshMirrorPathLength))] public string? MeshMirrorPath;
	[RszVersion('>', EfxVersion.DMC5), RszInlineWString(nameof(ColorMapPathLength))]
	public string? ColorMapPath;
	[RszInlineWString(nameof(MaskMapPathLength))] public string? MaskMapPath; // note: might be a path to something else; RE4 doesn't use this one at all

	[RszVersion(EfxVersion.DD2), RszInlineWString(nameof(TargetGameObjectNameLength))]
	public string? TargetGameObjectName;

    public override string ToString() => !string.IsNullOrEmpty(MeshPath) ? MeshPath : type.ToString();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.MeshEmitter, EfxVersion.MHWilds)]
public partial class EFXAttributeMeshEmitterV2 : EFXAttribute
{
    public EFXAttributeMeshEmitterV2() : base(EfxAttributeType.MeshEmitter) { }

	public uint Flags;
	public float YNormalRange;
	public int PartsNumber;
	public int ClusterNumber;

	public RotationOrder RotationOrder;
	public Vector3 LocalScale;
    public Vector3 LocalRotation;

	public float EmissionThreshold;
	public float EmissionVertexColorThreshold;
	public uint EmissionVertexColorChannel;
	public uint EmissionMaskMapColorChannel;
	public uint ParticleNum;
	public uint LodIndex;
	public float TriangleFilter;

    public uint ColorUTilingCount;
    public uint ColorVTilingCount;
    public Vector2 ColorUVOffset;
    public uint MaskUTilingCount;
    public uint MaskVTilingCount;
    public Vector2 MaskUVOffset;

	[RszInlineWString(ByteSize = true)] public string? DynamicColorMapPath;
	[RszInlineWString(ByteSize = true)] public string? MeshPath;
	[RszInlineWString(ByteSize = true)] public string? MeshMirrorPath;
	[RszInlineWString(ByteSize = true)] public string? ColorMapPath;
	[RszInlineWString(ByteSize = true)] public string? MaskMapPath;
	[RszInlineWString(ByteSize = true)] public string? TargetGameObjectName;

    public override string ToString() => !string.IsNullOrEmpty(MeshPath) ? MeshPath : type.ToString();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.MeshEmitterClip, EfxVersion.DMC5)]
public partial class EFXAttributeMeshEmitterClip : ReeLib.Efx.EFXAttribute, IClipAttribute
{
    public EfxClipData Clip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeMeshEmitterClip() : base(EfxAttributeType.MeshEmitterClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(9);
    public uint unkn1;
	[RszClassInstance] public EfxClipData clipData = new();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.MeshEmitterExpression, EfxVersion.DMC5)]
public partial class EFXAttributeMeshEmitterExpression : ReeLib.Efx.EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

    public EFXAttributeMeshEmitterExpression() : base(EfxAttributeType.MeshEmitterExpression) { }

	// Slots and their order per version from REasy (resources/data/efx/items.json): 16 up to RERT, 20 from SF6 / RE4,
	// 25 from MHWilds (UseMaskUVIndex and EmissionMaskMapColorChannel come in between). Bit i = the i-th slot present.
	[RszClassInstance] public BitSet expressionBits = new BitSet(25) { BitNames = [ nameof(YNormalRange), nameof(LocalScaleX), nameof(LocalScaleY), nameof(LocalScaleZ), nameof(LocalRotationX), nameof(LocalRotationY), nameof(LocalRotationZ), nameof(ColorUTilingCount), nameof(ColorVTilingCount), nameof(ColorUOffset), nameof(ColorVOffset), nameof(MaskUTilingCount), nameof(MaskVTilingCount), nameof(MaskUOffset), nameof(MaskVOffset), nameof(UseMaskUVIndex), nameof(EmissionThreshold), nameof(EmissionVertexColorThreshold), nameof(EmissionVertexColorChannel), nameof(EmissionMaskMapColorChannel), nameof(MeshPartNumber), nameof(MeshClusterNumber), nameof(MeshPartName), nameof(MeshClusterName), nameof(TargetGameObjectName) ] };
	public ExpressionAssignType YNormalRange;
	public ExpressionAssignType LocalScaleX;
	public ExpressionAssignType LocalScaleY;
	public ExpressionAssignType LocalScaleZ;
	public ExpressionAssignType LocalRotationX;
	public ExpressionAssignType LocalRotationY;
	public ExpressionAssignType LocalRotationZ;
	public ExpressionAssignType ColorUTilingCount;
	public ExpressionAssignType ColorVTilingCount;
	public ExpressionAssignType ColorUOffset;
	public ExpressionAssignType ColorVOffset;
	public ExpressionAssignType MaskUTilingCount;
	public ExpressionAssignType MaskVTilingCount;
	public ExpressionAssignType MaskUOffset;
	public ExpressionAssignType MaskVOffset;
	[RszVersion(EfxVersion.MHWilds)] public ExpressionAssignType UseMaskUVIndex;
	public ExpressionAssignType EmissionThreshold;
	[RszVersion(EfxVersion.SF6, EndAt = nameof(EmissionVertexColorChannel))] public ExpressionAssignType EmissionVertexColorThreshold;
	public ExpressionAssignType EmissionVertexColorChannel;
	[RszVersion(EfxVersion.MHWilds)] public ExpressionAssignType EmissionMaskMapColorChannel;
	[RszVersion(EfxVersion.SF6, EndAt = nameof(MeshClusterNumber))] public ExpressionAssignType MeshPartNumber;
	public ExpressionAssignType MeshClusterNumber;
	[RszVersion(EfxVersion.MHWilds, EndAt = nameof(TargetGameObjectName))] public ExpressionAssignType MeshPartName;
	public ExpressionAssignType MeshClusterName;
	public ExpressionAssignType TargetGameObjectName;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterHSV, EfxVersion.MHWilds)]
public partial class EFXAttributeEmitterHSV : EFXAttribute
{
	public EFXAttributeEmitterHSV() : base(EfxAttributeType.EmitterHSV) { }

	public uint Flags;
	public uint Hue;
	public via.Color color;
	public via.RangeI Range1;
	public via.RangeI Range2;
	public via.RangeI Range3;
	public Int4 Group1;
	public Int4 Group2;
	public Int4 Group3; // TODO verify if these are actually color and ranges
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.EmitterHSVExpression, EfxVersion.MHWilds)]
public partial class EFXAttributeEmitterHSVExpression : ReeLib.Efx.EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

    public EFXAttributeEmitterHSVExpression() : base(EfxAttributeType.EmitterHSVExpression) { }

	// Layout from REasy (https://github.com/seifhassine/REasy, MIT): a flags word, then the enable bits and 20 slots.
	public uint Flags;
	[RszClassInstance] public BitSet expressionBits = new BitSet(20) { BitNames = [ nameof(Hue), nameof(Saturate), nameof(Value), nameof(Alpha), nameof(EdgeOuterHue), nameof(EdgeOuterSaturate), nameof(EdgeOuterValue), nameof(EdgeOuterAlpha), nameof(HeadHue), nameof(HeadSaturate), nameof(HeadValue), nameof(HeadAlpha), nameof(Place1Hue), nameof(Place1Saturate), nameof(Place1Value), nameof(Place1Alpha), nameof(Place2Hue), nameof(Place2Saturate), nameof(Place2Value), nameof(Place2Alpha) ] };
    public ExpressionAssignType Hue;
    public ExpressionAssignType Saturate;
    public ExpressionAssignType Value;
    public ExpressionAssignType Alpha;
    public ExpressionAssignType EdgeOuterHue;
    public ExpressionAssignType EdgeOuterSaturate;
    public ExpressionAssignType EdgeOuterValue;
    public ExpressionAssignType EdgeOuterAlpha;
    public ExpressionAssignType HeadHue;
    public ExpressionAssignType HeadSaturate;
    public ExpressionAssignType HeadValue;
    public ExpressionAssignType HeadAlpha;
    public ExpressionAssignType Place1Hue;
    public ExpressionAssignType Place1Saturate;
    public ExpressionAssignType Place1Value;
    public ExpressionAssignType Place1Alpha;
    public ExpressionAssignType Place2Hue;
    public ExpressionAssignType Place2Saturate;
    public ExpressionAssignType Place2Value;
    public ExpressionAssignType Place2Alpha;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.PointCloudEmitter, EfxVersion.MHWilds)]
public partial class EFXAttributePointCloudEmitter : EFXAttribute
{
	public EFXAttributePointCloudEmitter() : base(EfxAttributeType.PointCloudEmitter) { }

	public uint Flags;
	public int PointListID;
}
