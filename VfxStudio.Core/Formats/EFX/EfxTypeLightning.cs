using ReeLib.Efx.Structs.Common;
using ReeLib.InternalAttributes;

namespace ReeLib.Efx.Structs.Main;

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeLightning3D, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.DMC5)]
public partial class EFXAttributeTypeLightning3DV1 : ReeLib.Efx.EFXAttribute, IBoneRelationAttribute
{
    public EFXAttributeTypeLightning3DV1() : base(EfxAttributeType.TypeLightning3D) { }

	// MHR: The unknBitFlag values change between base game and sunbreak, even on files that have no changes. Game will crash when value is set wrong.
	// DMC5: likely determines some nested struct type (shape?), as the value types are sometimes int and sometimes float: vfx\effectediter\efd_cutscene\efd_cs_mission01\efd_m01_100\efd_03_cs_m01_100_00_021.efx.1769672
	// DD2: seems irrelevant to struct type - values 0, 1, 16, 17, 18
	public uint unknBitFlag;
	public via.Color color1;
	public via.Color color2;
	public float unkn1;
	[RszVersionExact(EfxVersion.DMC5, EndAt = nameof(unkn2_3))]
	public UndeterminedFieldType unkn2_1;
	public UndeterminedFieldType unkn2_2;
	public UndeterminedFieldType unkn2_3;

    public float unkn2_4;
	public float unkn2_5;
	public float unkn2_6;
	[RszVersionExact(EfxVersion.DMC5)]
	public float unkn2_7;
	public ByteSet flags;
	public uint unkn2_9; // either int or float (DMC5) [3, 0.1]
	public uint unkn2_10; // either int or float (DMC5) [5, 0.12]
	public uint unkn2_11; // either int or float (DMC5) [1, 0.3]
	public float unkn2_12;
	public float unkn2_13;
	public float unkn2_14;
	public float unkn2_15;
	public float unkn2_16;
	public float unkn2_17;
	public UndeterminedFieldType unkn2_18;
	public float unkn2_19;
	public UndeterminedFieldType unkn2_20;
	public float unkn2_21;
	public UndeterminedFieldType unkn2_22;
	public float unkn2_23;
	public float unkn2_24;
	public float unkn2_25;
	public UndeterminedFieldType unkn2_26;
	public float unkn2_27;
	public UndeterminedFieldType unkn2_28;
	public float unkn2_29;
	public UndeterminedFieldType unkn2_30;
	public float unkn2_31;
	public UndeterminedFieldType unkn2_32;
	public UndeterminedFieldType unkn2_33;
	public float unkn2_34;
	public UndeterminedFieldType unkn2_35;
	public UndeterminedFieldType unkn2_36;
	public UndeterminedFieldType unkn2_37;
	public float unkn2_38;
	public UndeterminedFieldType unkn2_39;
	public float unkn2_40;
	public float unkn2_41;
	public float unkn2_42;
	public float unkn2_43;
	public float unkn2_44;
	public float unkn2_45;
	public float unkn2_46;
	public float unkn2_47;
	public float unkn2_48;
	public uint unkn2_49;
	public UndeterminedFieldType unkn2_50;
	public UndeterminedFieldType unkn2_51;
	public UndeterminedFieldType unkn2_52;
	public UndeterminedFieldType unkn2_53;
	public UndeterminedFieldType unkn2_54;
	public uint unkn2_55;
	[RszVersion(EfxVersion.DD2, EndAt = nameof(unkn2_72))]
	public float dd2_unkn;
	public float dd2_unkn2;
	public float dd2_unkn3;
	public float dd2_unkn4;
	public float dd2_unkn5;
	public float unkn2_64;
	public float unkn2_65;
	public float unkn2_66;
	public float unkn2_67;
	public float unkn2_68;
	public float unkn2_69;
	public float unkn2_70;
	public float unkn2_71;
	public float unkn2_71_1;
	public float unkn2_71_2;
	public float unkn2_71_3;
	public uint unkn2_71_4;
	public float unkn2_71_5;
	public float unkn2_71_6;
	public float unkn2_71_7;
	public uint unkn2_71_8;
	public float unkn2_71_9;
	public float unkn2_72;
	[RszInlineWString(ByteSize = true)] public string? boneName;

    public string? ParentBone { get; set; }

	public override string ToString() => !string.IsNullOrEmpty(boneName) ? boneName : type.ToString();
}
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeLightning3D, EfxVersion.RE8, EfxVersion.MHRiseSB, EfxVersion.DD2)]
public partial class EFXAttributeTypeLightning3D : EFXAttribute, IBoneRelationAttribute
{
	public EFXAttributeTypeLightning3D() : base(EfxAttributeType.TypeLightning3D) { }

	public uint BlendTypeParamsFlags;
	public via.Color color0;
	public via.Color color1;
	public float BlendTypeParamsColorRate;
	public float BlendTypeParamsIntensity;
	public float BlendTypeParamsEdgeBlendRange;
	public float BlendTypeParamsAlphaRate;
	[RszVersion(EfxVersion.RERT)]
	// 176 => SubSectionDivideNumS is float, else int; it's not a flag bit because both 168 and 8 on their own are ints
	public ByteSet Flags;

    public float ShadowMultiplier;
	public float RingRadiusS;
	public float RingRadiusR;
	public float RingStartAngleS;
	public float RingStartAngleR;

	// this section types seem to change - likely some dynamic struct based on something
	public float RingCircleRangeS;
	public float RingCircleRangeR;
	public int DivisionBufferNum;
	public int SectionDivideNumS;
	public int SectionDivideNumR;
	public int SubSectionDivideNumS;
	public int SubSectionDivideNumR;

	public float SectionSinScaleS;
	public float SectionSinScaleR;
	public float SectionCosScaleS;
	public float SectionCosScaleR;
	public float SectionHeightScaleS;
	public float SectionHeightScaleR;
	public float SubSectionSinScaleS;
	public float SubSectionSinScaleR;
	public float SubSectionCosScaleS;
	public float SubSectionCosScaleR;
	public float SubSectionHeightScaleS;
	public float SubSectionHeightScaleR;
	public float AttractPosS;
	public float AttractPosR;
	public float AttractAngleS;
	public float AttractAngleR;
	public float AttractRateS;
	public float AttractRateR;
	public float InitialWidthS;
	public float InitialWidthR;
	public float BetweenWidthS;
	public float BetweenWidthR;
	public float TerminalWidthS;
	public float TerminalWidthR;
	public float WidthScaleS;
	public float WidthScaleR;
	public float InitialPositionX;
	public float InitialPositionY;
	public float InitialPositionZ;
	public float AddVelocityS;
	public float AddVelocityR;
	public float AddVelocityCoefS;
	public float AddVelocityCoefR;
	public int RotationOrder;
	public float RotationXS;
	public float RotationXR;
	public float RotationYS;
	public float RotationYR;
	public float RotationZS;
	public float RotationZR;
	[RszVersion(EfxVersion.RE3, EndAt = nameof(InitialShapeRotationOrder))]
	public float EdgeFadePosition;
	public float EdgeFadeRate;
	public float TextureRepeatNum;
	public float FadeByTwistMin;
	public float FadeByTwistMax;
	public float InitialShapeRangeXS;
	public float InitialShapeRangeXR;
	public float InitialShapeRangeYS;
	[RszVersion(EfxVersion.DD2)]
	public float InitialShapeRangeYR;
	public float InitialShapeRangeZS;
	public float InitialShapeRangeZR;
	public int InitialShapeShapeType;
	public float InitialShapeRangeDivideNum;
	public float InitialShapeDivideAxis;
	public float InitialShapeLocalRotationX;
	public float InitialShapeLocalRotationY;

	public float InitialShapeLocalRotationZ;
	public float InitialShapeRotationOrder;
	[RszInlineWString(ByteSize = true)] public string? boneName;

    public string? ParentBone { get; set; }

    public override string ToString() => !string.IsNullOrEmpty(boneName) ? boneName : type.ToString();
}
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeLightning3DExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeLightning3DExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeLightning3DExpression() : base(EfxAttributeType.TypeLightning3DExpression) { }

	// NOTE: may need to add a dynamic size constructor call for pre-DD2 if it was ever present there
	[RszClassInstance] public BitSet expressionBits = new BitSet(48) { BitNameDict = new () {
		[1] = nameof(color),
		[7] = nameof(terminalPosX),
		[8] = nameof(terminalPosY),
		[9] = nameof(terminalPosZ),
	} };
	public ExpressionAssignType color;
	public ExpressionAssignType ColorAlpha;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType ColorRangeAlpha;
	public ExpressionAssignType ColorRateEmissionRateContrastRateInnerIntensityMultiplyColorRate;
	public ExpressionAssignType BackIntensityOuterIntensityMultiplyBlackRate;
	public ExpressionAssignType terminalPosX;
	public ExpressionAssignType terminalPosY;
	public ExpressionAssignType terminalPosZ;
	public ExpressionAssignType InitialWidth;
	public ExpressionAssignType InitialWidthRange;
	public ExpressionAssignType BetweenWidth;
	public ExpressionAssignType BetweenWidthRange;
	public ExpressionAssignType TerminalWidth;
	public ExpressionAssignType TerminalWidthRange;
	public ExpressionAssignType WidthScale;
	public ExpressionAssignType WidthScaleRange;
	public ExpressionAssignType AddVelocity;
	public ExpressionAssignType AddVelocityRange;
	public ExpressionAssignType AddVelocityCoef;
	public ExpressionAssignType AddVelocityCoefRange;
	public ExpressionAssignType RotationX;
	public ExpressionAssignType RotationXRange;
	public ExpressionAssignType RotationY;
	public ExpressionAssignType RotationYRange;
	public ExpressionAssignType RotationZ;
	public ExpressionAssignType RotationZRange;
	public ExpressionAssignType RingRadius;

	[RszVersion(EfxVersion.DD2, EndAt = nameof(TextureRepeatNum))]
	public ExpressionAssignType RingRadiusRange;
    public ExpressionAssignType RingStartAngle;
    public ExpressionAssignType RingStartAngleRange;
    public ExpressionAssignType SectionDivideNum;
    public ExpressionAssignType SectionDivideNumRange;
    public ExpressionAssignType SectionSinScale;
    public ExpressionAssignType SectionSinScaleRange;
    public ExpressionAssignType SectionCosScale;
    public ExpressionAssignType SectionCosScaleRange;
    public ExpressionAssignType SectionHeightScale;
    public ExpressionAssignType SectionHeightScaleRange;
    public ExpressionAssignType SubSectionDivideNum;
    public ExpressionAssignType SubSectionDivideNumRange;
    public ExpressionAssignType SubSectionSinScale;
    public ExpressionAssignType SubSectionSinScaleRange;
    public ExpressionAssignType SubSectionCosScale;
    public ExpressionAssignType SubSectionCosScaleRange;
    public ExpressionAssignType SubSectionHeightScale;
    public ExpressionAssignType SubSectionHeightScaleRange;
    public ExpressionAssignType TextureRepeatNum;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeLightning3DMaterial, EfxVersion.DD2)]
public partial class EFXAttributeTypeLightning3DMaterial : EFXAttribute
{
	public EFXAttributeTypeLightning3DMaterial() : base(EfxAttributeType.TypeLightning3DMaterial) { }

	public uint Flags;
	public via.Color color0;
	public via.Color color1;
	public float RingRadiusS;
	public float RingRadiusR;
	public float RingStartAngleS;
	public float RingStartAngleR;
	[RszVersion(EfxVersion.RERT)]
	public float RingCircleRangeS;

    public float RingCircleRangeR;
	public int DivisionBufferNum;
	public uint unkn2_6;
	public uint unkn2_7;
	public uint unkn2_8;
	public uint unkn2_9;
	public float SectionSinScaleS;
	public float SectionSinScaleR;
	public float SectionCosScaleS;
	public float SectionCosScaleR;
	public float SectionHeightScaleS;
	public float SectionHeightScaleR;
	public float SubSectionSinScaleS;
	public float SubSectionSinScaleR;
	public float SubSectionCosScaleS;
	public float SubSectionCosScaleR;
	public float SubSectionHeightScaleS;
	public float SubSectionHeightScaleR;
	public float AttractPosS;
	public float AttractPosR;
	public float AttractAngleS;
	public float AttractAngleR;
	public float AttractRateS;
	public float AttractRateR;
	public float InitialWidthS;
	public float InitialWidthR;
	public float BetweenWidthS;
	public float BetweenWidthR;
	public float TerminalWidthS;
	public float TerminalWidthR;
	public float WidthScaleS;
	public float WidthScaleR;
	public float InitialPositionX;
	public float InitialPositionY;
	public float InitialPositionZ;
	public float AddVelocityS;
	public float AddVelocityR;
	public float AddVelocityCoefS;
	public float AddVelocityCoefR;
	public uint dd2_extra1;
	public float RotationXS;
	public float RotationXR;
	public float RotationYS;
	public float RotationYR;
	public float RotationZS;
	public float RotationZR;
	public float EdgeFadePosition;
	public float EdgeFadeRate;
	public float TextureRepeatNum;
	public float FadeByTwistMin;
	public float FadeByTwistMax;
	public float RangeXS;
	public float RangeXR;
	public float RangeYS;
	public float RangeYR;
	public float RangeZS;
	public float RangeZR;
	public int InitialShapeType;
	public float RangeDivideNum;
	public float DivideAxis;
	public float LocalRotationX;
	public float LocalRotationY;
	public float LocalRotationZ;
	public float InitialShapeRotationOrder;

	[RszConstructorParams(nameof(Version)), RszSwitch(
		nameof(Version), ">=", EfxVersion.DD2, typeof(EfxMaterialStructV2),
		typeof(EfxMaterialStructV1)
	)]
	public EfxMaterialStructBase? material;
	[RszInlineWString] public string? uknString;

    public override string ToString() => !string.IsNullOrEmpty(uknString) ? uknString : type.ToString();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeLightning3DMaterialClip, EfxVersion.DD2)]
public partial class EFXAttributeTypeLightning3DMaterialClip : EFXAttribute
{
	public EFXAttributeTypeLightning3DMaterialClip() : base(EfxAttributeType.TypeLightning3DMaterialClip) { }

	public int Flags;
	public uint MaterialFlags;
	public int Loop;
	public float MaxFrame;
	public int PropertyNum;
	public int KeyNum;
	public int InterpolatorNum;
	public int PropertySize;
	public uint subSize1;
	public int InterpolatorSize;
	public int ParameterNum;
	public uint subSize2;

	[RszFixedSizeArray(nameof(subSize2), "* 2")] public int[]? sub1;
	[RszFixedSizeArray(nameof(subSize1), "/ 4")] public int[]? sub2;
	[RszFixedSizeArray(nameof(subSize2), "* 4")] public int[]? sub3;
	[RszFixedSizeArray(nameof(subSize2))] public int[]? sub4;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeLightning3DMaterialExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeLightning3DMaterialExpression : EFXAttribute, IExpressionAttribute, IMaterialExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }

	public EFXAttributeTypeLightning3DMaterialExpression() : base(EfxAttributeType.TypeLightning3DMaterialExpression) { }

	public BitSet ExpressionBits => expressionBits;
	[RszClassInstance] public BitSet expressionBits = new BitSet(44) { BitNameDict = new () {
		[1] = nameof(terminalPosX),
		[2] = nameof(terminalPosY),
		[3] = nameof(terminalPosZ),
	} };
	public ExpressionAssignType terminalPosX;
	public ExpressionAssignType terminalPosY;
	public ExpressionAssignType terminalPosZ;
	public ExpressionAssignType InitialWidth;
	public ExpressionAssignType InitialWidthRange;
	public ExpressionAssignType BetweenWidth;
	public ExpressionAssignType BetweenWidthRange;
	public ExpressionAssignType TerminalWidth;
	public ExpressionAssignType TerminalWidthRange;
    public ExpressionAssignType WidthScale;
    public ExpressionAssignType WidthScaleRange;
    public ExpressionAssignType AddVelocity;
    public ExpressionAssignType AddVelocityRange;
    public ExpressionAssignType AddVelocityCoef;
    public ExpressionAssignType AddVelocityCoefRange;
    public ExpressionAssignType RotationX;
    public ExpressionAssignType RotationXRange;
    public ExpressionAssignType RotationY;
    public ExpressionAssignType RotationYRange;
    public ExpressionAssignType RotationZ;
    public ExpressionAssignType RotationZRange;
    public ExpressionAssignType RingRadius;
    public ExpressionAssignType RingRadiusRange;
    public ExpressionAssignType RingStartAngle;
    public ExpressionAssignType RingStartAngleRange;
    public ExpressionAssignType SectionDivideNum;
    public ExpressionAssignType SectionDivideNumRange;
    public ExpressionAssignType SectionSinScale;
    public ExpressionAssignType SectionSinScaleRange;
    public ExpressionAssignType SectionCosScale;
    public ExpressionAssignType SectionCosScaleRange;
    public ExpressionAssignType SectionHeightScale;
    public ExpressionAssignType SectionHeightScaleRange;
    public ExpressionAssignType SubSectionDivideNum;
    public ExpressionAssignType SubSectionDivideNumRange;
    public ExpressionAssignType SubSectionSinScale;
    public ExpressionAssignType SubSectionSinScaleRange;
    public ExpressionAssignType SubSectionCosScale;
    public ExpressionAssignType SubSectionCosScaleRange;
    public ExpressionAssignType SubSectionHeightScale;
    public ExpressionAssignType SubSectionHeightScaleRange;
    public ExpressionAssignType TextureRepeatNum;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

	public uint MaterialFlags;
	public uint materialExpressionCount;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuLightning3D, EfxVersion.DD2)]
public partial class EFXAttributeTypeGpuLightning3D : EFXAttribute
{
	public EFXAttributeTypeGpuLightning3D() : base(EfxAttributeType.TypeGpuLightning3D) { }

	public uint BlendTypeParamsFlags;
	public via.Color color1;
	public via.Color color2;
	public float BlendTypeParamsColorRate;
	public float BlendTypeParamsIntensity;
	public float BlendTypeParamsEdgeBlendRange;
	public float BlendTypeParamsAlphaRate;
	public float Flags;
	public int ParticleNum;
	public int DivideNum;
	public float FractalSinScaleS;
	public float FractalSinScaleR;
	public float FractalCosScaleS;
	public float FractalCosScaleR;
	public float FractalHeightScaleS;
	public float FractalHeightScaleR;
	public float InitialWidthS;
	public float InitialWidthR;
	public float BetweenWidthS;
	public float BetweenWidthR;
	public float TerminalWidthS;
	public float TerminalWidthR;
	public float WidthScaleS;
	public float WidthScaleR;
	public float InitialPositionX;
	public float InitialPositionY;
	public float InitialPositionZ;
	public float SecondPositionX;
	public float SecondPositionY;
	public float SecondPositionZ;
	public float ThirdPositionX;
	public float ThirdPositionY;
	public float ThirdPositionZ;
	public float AddVelocityS;
	public float AddVelocityR;
	public float AddVelocityCoefS;
	public float AddVelocityCoefR;
	public float EdgeFadePosition;
	public float EdgeFadeRate;
	public float TextureRepeatNum;
	public uint unkn38;
	public uint unkn39;
	public float MoveFrameS;
	public float MoveFrameR;
	public int LightningPoolNum;

	public float InitialShapeRangeXS;
	public float InitialShapeRangeXR;
	public float InitialShapeRangeYS;
	public float InitialShapeRangeYR;
	public float InitialShapeRangeZS;
	public float InitialShapeRangeZR;
	public int InitialShapeInitialShapeType;
	public int InitialShapeRangeDivideNum;
	public int InitialShapeDivideAxis;
	public float InitialShapeLocalRotationX;
	public float InitialShapeLocalRotationY;
	public float InitialShapeLocalRotationZ;
	public int InitialShapeRotationOrder;

	public float SecondShapeRangeXS;
	public float SecondShapeRangeXR;
	public float SecondShapeRangeYS;
	public float SecondShapeRangeYR;
	public float SecondShapeRangeZS;
	public float SecondShapeRangeZR;
	public int SecondShapeInitialShapeType;
	public int SecondShapeRangeDivideNum;
	public int SecondShapeDivideAxis;
	public float SecondShapeLocalRotationX;
	public float SecondShapeLocalRotationY;
	public float SecondShapeLocalRotationZ;
	public int SecondShapeRotationOrder;

	public float ThirdShapeRangeXS;
	public float ThirdShapeRangeXR;
	public float ThirdShapeRangeYS;
	public float ThirdShapeRangeYR;
	public float ThirdShapeRangeZS;
	public float ThirdShapeRangeZR;
	public int ThirdShapeInitialShapeType;
	public int ThirdShapeRangeDivideNum;
	public int ThirdShapeDivideAxis;
	public float ThirdShapeLocalRotationX;
	public float ThirdShapeLocalRotationY;
	public float ThirdShapeLocalRotationZ;
	public int ThirdShapeRotationOrder;

	public uint str1Len;
	public uint str2Len;
	public uint str3Len;
	[RszInlineWString(-1)] public string? str1;
	[RszInlineWString(-1)] public string? str2;
	[RszInlineWString(-1)] public string? str3;

	public override string ToString() => !string.IsNullOrEmpty(str1) ? str1 : type.ToString();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeLightningExpensive, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeLightningExpensive : EFXAttribute
{
	public EFXAttributeTypeLightningExpensive() : base(EfxAttributeType.TypeLightningExpensive) { }

	// Layout and names from REasy (resources/data/efx/items.json); the two names follow only when Flags bit 14 / 15 is set.
	/// <summary>REasy blendTypeParams.flags: bits 0–3 blendType, 4 enableColorRange, 5 usePhysicalAlphaBlend.</summary>
	public uint BlendTypeParamsFlags;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public float Intensity;
	public float EdgeBlendRange;
	public float AlphaRate;
	/// <summary>REasy flags: bits 0 enableGroupColor, 1–2 colorPlaceType, 3–4 scalePlaceType, 5 frontDirectionType, 6 enableAppearAnimation, 7 enableVanishAnimation, 8 ignoreRotation, 9 ignoreScale, 10 repeatTexture, 11 useLengthUV, 12 lengthUVBasePoint, 13 lengthUVCoord, 14 overrideLayer, 15 overrideMask, 16 useWorldPosition.</summary>
	public uint Flags;
	public float ShadowMultiplier;
	public int LightningType;
	public int ShadowType;
	public via.Range UniformScale;
	public via.Range Length;
	public via.Range Width;
	public via.RangeI DivNum;
	public via.Range CurveWidth;
	public via.Range CurveWidthCoef;
	public via.Range FadeSharpness;
	public float TextureRepeatNum;
	public via.Range HNoiseAmp;
	public via.Range VNoiseAmp;
	public via.Range NoiseFrequency;
	public via.Range DivergenceAngle;
	public via.RangeI SectionNum;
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
	[RszConditional("(Flags & (1u << 14)) != 0"), RszInlineWString(ByteSize = true)] public string? LayerName;
	[RszConditional("(Flags & (1u << 15)) != 0"), RszInlineWString(ByteSize = true)] public string? MaskName;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.PtLightningBranchAction, EfxVersion.MHWilds)]
public partial class EFXAttributePtLightningBranchAction : EFXAttribute
{
	public EFXAttributePtLightningBranchAction() : base(EfxAttributeType.PtLightningBranchAction) { }

	public uint Flags;
	public float SpawnPositionRangeS;
	public float SpawnPositionRangeR;
	public int SpawnActionNumS;
	public int SpawnActionNumR;
	public float InvokeAlphaThreshold;
	public uint unkn6;
}
