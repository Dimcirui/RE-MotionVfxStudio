using ReeLib.Efx.Enums;
using ReeLib.Efx.Structs.Common;
using ReeLib.InternalAttributes;

namespace ReeLib.Efx.Structs.Main;

[RszGenerate, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeMesh, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE3)]
public partial class EFXAttributeTypeMesh : ReeLib.Efx.EFXAttribute
{
    public EFXAttributeTypeMesh() : base(EfxAttributeType.TypeMesh) { }

    public uint ukn1;
    public uint overriddenHashCount;
    public via.Color color1;
    public via.Color color2;
    public float unkn2;
    [RszVersion(EfxVersion.RE2)]
    public uint frameCount;
    public uint startingFrameMin;
    public uint startingFrameMax;
    public float animationSpeedMin;
    public float animationSpeedMax;
    public uint animationMode;
    public uint unkn13;
    public uint unkn14;
    public float rotationX;
    public float rotationXVariation;
    public float rotationY;
    public float rotationYVariation;
    public float rotationZ;
    public float rotationZVariation;
    public float scaleX;
    public float scaleXVariation;
    public float scaleY;
    public float scaleYVariation;
    public float scaleZ;
    public float scaleZVariation;
    public float scaleMultiplier;
    public float scaleMultiplierVariation;
    uint ukn3;

    [RszVersion(EfxVersion.RE2, EndAt = nameof(texCount))]
    uint ukn4;
    public uint texCount;

    [RszStringLengthField(nameof(meshPath))] public int meshPathLength;
    [RszStringLengthField(nameof(mdfPath))] public int mdfPathLength;
    public int texPathBlockLength;
    [RszClassInstance, RszList(nameof(overriddenHashCount)), RszConstructorParams(nameof(Version))]
    public List<MdfProperty> properties = new();

    [RszInlineWString(nameof(meshPathLength))] public string? meshPath;
    [RszInlineWString(nameof(mdfPathLength))] public string? mdfPath;

    [RszVersion(EfxVersion.RE2)]
	[RszInlineWString, RszList(nameof(texCount))] public string[]? texPaths;

    public override string ToString() => meshPath ?? GetType().Name;

    protected override bool DoRead(FileHandler handler)
    {
        DefaultRead(handler);
        foreach (var p in properties) {
            if (p.parameterType == MaterialParameterType.Texture && p.TextureValue.textureIndex < texPaths?.Length) {
                p.texturePath = texPaths![p.TextureValue.textureIndex];
            }
        }
        return true;
    }

    protected override bool DoWrite(FileHandler handler)
    {
        texPathBlockLength = 0;
        var pathlist = new List<string>();
        foreach (var p in properties) {
            if (p.parameterType == MaterialParameterType.Texture) {
                p.TextureValue = p.TextureValue with { pathLength = (p.texturePath!).Length + 1, textureIndex = pathlist.Count };
                pathlist.Add(p.texturePath);
                texPathBlockLength += p.TextureValue.pathLength;
            }
        }
        texPaths = pathlist.ToArray();
        return DefaultWrite(handler);
    }
}

[RszGenerate, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeMesh, EfxVersion.RE8, EfxVersion.RERT, EfxVersion.RE4, EfxVersion.DD2, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeMeshV2 : EFXAttribute
{
    public EFXAttributeTypeMeshV2() : base(EfxAttributeType.TypeMesh) { }

    public uint Flags;
    [RszVersion(EfxVersion.RE4)]
	public uint Flags2;
    [RszVersion(EfxVersion.MHWilds)]
    public float ShadowMultiplier;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public via.Color EmissiveColor;
    public float EmissiveRate;
    // 以下语义来自 re4.exe（vtable 7a0c3a8，逐粒子 3d30b60）。字段名以文本解析器 3d29810 的引擎名为准。
    // Flags：位 1 = 让 FrontAxis 对准飞行方向（3d313b0）；位 8-9 = 2 位渲染对象状态（语料 256 = 值 1）；
    // 位 24 = 按顺序轮流取段而不是随机。
    // MaxPartsNum = 网格序列长度（循环/结束的边界）。
    public uint MaxPartsNum;
    // 段号取 [r, s)：r = 起始段（含），s = 结束段（不含）；位 24 关时在其中随机取。
    public MinMaxExclusiveI PartsStartNo;
    // 在 [s, r] 内均匀取值（不是 s±r），单位：段/帧；PlaySpeedCoef 每帧 powf(coef, dt·60)。
    public MinMax PlaySpeed;
    public CenterSpread PlaySpeedCoef;
    // 0 暂停、1 循环、2 播完粒子死亡、3 播完停在最后一段。
    public PlayType PlayType;
    public PlayOrder PlayOrder;
    public RotationOrder RotationOrder;
    // 弧度，出生时 s ± r 抽样。
    public CenterSpread RotationX;
    public CenterSpread RotationY;
    public CenterSpread RotationZ;
    // 各轴尺寸倍率（旧名 ScaleX/Y/Z）。
    public CenterSpread SizeX;
    public CenterSpread SizeY;
    public CenterSpread SizeZ;
    // 统一尺寸，写入粒子尺寸槽（ScaleAnim 作用于它；旧名 ScaleMultiplier）。
    public CenterSpread SizeScalar;
    // 0 X、1 Y、2 Z（默认 Z）；Flags 位 1 开启时对准飞行方向。
    public AxisXYZ FrontAxis;
    public uint cbSize;
    [RszVersion(EfxVersion.RE4)]
    public int OrientDirectionUpVector;
    [RszVersion(EfxVersion.DD2)]
    public float DirectionSmoothness;
    [RszArraySizeField(nameof(texPaths))] public int TextureNum;
    [RszVersion(EfxVersion.DD2)]
    public int BufferNum;
    [RszInlineWString(ByteSize = true)] public string? MeshPath;
    [RszInlineWString(ByteSize = true)] public string? MirrorMeshPath;
    [RszInlineWString(ByteSize = true)] public string? MaterialPath;

	[RszByteSizeField(nameof(properties))] public int propertiesDataSize;
	[RszClassInstance, RszList(nameof(propertiesDataSize), '/', 32), RszConstructorParams(nameof(Version))]
	public List<MdfProperty> properties = new();

	public int texPathBlockLength;
	[RszInlineWString, RszList(nameof(TextureNum))] public string[]? texPaths;

    protected override bool DoRead(FileHandler handler)
    {
        DefaultRead(handler);
        foreach (var p in properties) {
            if (p.parameterType == MaterialParameterType.Texture && p.TextureValue.textureIndex < texPaths?.Length) {
                p.texturePath = texPaths![p.TextureValue.textureIndex];
            }
        }
        DataInterpretationException.DebugWarnIf(texPaths?.Length != properties.Count(p => p.parameterType == MaterialParameterType.Texture));
        return true;
    }

    protected override bool DoWrite(FileHandler handler)
    {
        texPathBlockLength = 0;
        var pathlist = new List<string>();
        foreach (var p in properties) {
            if (p.parameterType == MaterialParameterType.Texture) {
                p.TextureValue = p.TextureValue with { pathLength = (p.texturePath!).Length + 1, textureIndex = pathlist.Count };
                pathlist.Add(p.texturePath);
                texPathBlockLength += p.TextureValue.pathLength * 2;
            }
        }
        texPaths = pathlist.ToArray();
        // The reader takes the entry count from this byte size; DefaultWrite does not recompute it, so a table that
        // gained or lost entries would be read back with the old count.
        propertiesDataSize = properties.Count * MdfProperty.GetSize(Version);
        return DefaultWrite(handler);
    }

    public override string ToString() => MeshPath ?? GetType().Name;
}


[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeMeshClip, EfxVersion.RE3, EfxVersion.RERT, EfxVersion.RE4)]
public partial class EFXAttributeTypeMeshClip : EFXAttribute, IMaterialClipAttribute
{
    public EfxMaterialClipData MaterialClip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeTypeMeshClip() : base(EfxAttributeType.TypeMeshClip) { }

	/// <summary>
	/// Always 0 pre-RE4
	/// </summary>
	[RszClassInstance] public BitSet clipBits = new BitSet(13);

	[RszVersion("<=", EfxVersion.DMC5), RszArraySizeField(nameof(clipData))] public int mdfPropertyCount;
	[RszVersion(nameof(Version), ">=", EfxVersion.RE3, "&&", nameof(Version), "<=", EfxVersion.RERT), RszArraySizeField(nameof(clipData), DoubleSize = true)] // else if
	public int mdfPropertyCountDouble;
	[RszVersion(EfxVersion.RE4)] public uint UserData; // else

	[RszClassInstance, RszConstructorParams(nameof(Version))] public readonly EfxMaterialClipData clipData = new();
}

[RszGenerate, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeMeshExpression, EfxVersion.RE7, EfxVersion.RERT, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeTypeMeshExpression : EFXAttribute, IExpressionAttribute, IMaterialExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }
	public BitSet ExpressionBits => expressionBits;

    public EFXAttributeTypeMeshExpression() : base(EfxAttributeType.TypeMeshExpression) { }

	[RszVersion(nameof(Version), ">=", EfxVersion.RE2, "&&", nameof(Version), "<", EfxVersion.RE4, EndAt = nameof(matExpressionSize))]
    [RszArraySizeField(nameof(materialExpressionsList))] public int matExpressionCount;
    [RszByteSizeField(nameof(materialExpressionsList))] public uint matExpressionSize;

	[RszVersion(nameof(Version), ">=", EfxVersion.RE3, "&&", nameof(Version), "<", EfxVersion.RE4)]
    public int indicesCount;

	// re4.exe 槽位名（B 类：引擎按名字登记槽位，bit i = 槽位 i）。运算 = op(文件原值, 表达式)，每帧重算；旋转槽按角度。 引擎别名：ColorRate = ColorRate/EmissionRate/ContrastRate/InnerIntensity/MultiplyColorRate，Intensity = BackIntensity/OuterIntensity/MultiplyBlackRate；*Range 在引擎里有的写作 *_Random。
	[RszClassInstance] public BitSet expressionBits = new BitSet(25) { BitNames = [ nameof(Color), nameof(ColorRange), nameof(Alpha), nameof(AlphaRange), nameof(ColorRate), nameof(PlaySpeed), nameof(PlaySpeedRange), nameof(PlaySpeedCoef), nameof(PlaySpeedCoefRange), nameof(RotationX), nameof(RotationXRange), nameof(RotationY), nameof(RotationYRange), nameof(RotationZ), nameof(RotationZRange), nameof(SizeScalar), nameof(SizeScalarRange), nameof(SizeX), nameof(SizeXRange), nameof(SizeY), nameof(SizeYRange), nameof(SizeZ), nameof(SizeZRange), nameof(PartStartNo), nameof(PartStartNoRange) ] };
    public ExpressionAssignType Color;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType Alpha;
    public ExpressionAssignType AlphaRange;
    public ExpressionAssignType ColorRate;
    public ExpressionAssignType PlaySpeed;
    public ExpressionAssignType PlaySpeedRange;
    public ExpressionAssignType PlaySpeedCoef;
    public ExpressionAssignType PlaySpeedCoefRange;
    public ExpressionAssignType RotationX;
    public ExpressionAssignType RotationXRange;
    public ExpressionAssignType RotationY;
    public ExpressionAssignType RotationYRange;
    public ExpressionAssignType RotationZ;
    public ExpressionAssignType RotationZRange;
    public ExpressionAssignType SizeScalar;
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType SizeX;
    public ExpressionAssignType SizeXRange;
    public ExpressionAssignType SizeY;
    public ExpressionAssignType SizeYRange;
	[RszVersion(">", EfxVersion.RE3, EndAt = nameof(SizeZ))]
    public ExpressionAssignType SizeZ;
	[RszVersion(EfxVersion.RE8)]
    public ExpressionAssignType SizeZRange;
	[RszVersion(EfxVersion.RE4, EndAt = nameof(PartStartNoRange))]
    public ExpressionAssignType PartStartNo;
    public ExpressionAssignType PartStartNoRange;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

	// the pre-RE4 struct here was retarded, so we need some manual finessing to make it behave nicely
	// it's manually handled for pre-RE4 to give us identical code everwhere else despite having separate size fields
	[RszVersion(EfxVersion.RE4, EndAt = nameof(materialExpressions))]
    [RszArraySizeField(nameof(materialExpressions))] public int materialExpressionsCount;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;

	[RszList(nameof(matExpressionCount)), RszClassInstance, RszVersion(nameof(Version), ">=", EfxVersion.RE2, "&&", nameof(Version), '<', EfxVersion.RE4)]
	[RszIgnore]
	public List<EFXMaterialExpression>? materialExpressionsList;
	[RszFixedSizeArray(nameof(indicesCount)), RszVersion(nameof(Version), ">=", EfxVersion.RE3, "&&", nameof(Version), "<", EfxVersion.RE4)]
	[RszIgnore]
	public uint[]? materialIndices;

    protected override bool DoRead(FileHandler handler)
    {
        DefaultRead(handler);

		if (Version >= EfxVersion.RE2 && Version < EfxVersion.RE4) {
			materialExpressionsList ??= new();
			for (int i = 0; i < matExpressionCount; ++i) {
				var item = new EFXMaterialExpression(Version);
				item.Read(handler);
				materialExpressionsList.Add(item);
			}
			materialExpressions ??= new EFXMaterialExpressionList(Version) {
				solverSize = matExpressionSize,
			};
			materialExpressions.expressions = materialExpressionsList;

			if (Version >= EfxVersion.RE3) {
				materialIndices = handler.ReadArray<uint>((int)(indicesCount));
				materialExpressions ??= new EFXMaterialExpressionList(Version);
				materialExpressions.indices = materialIndices;
				materialExpressions.indexCount = indicesCount;
			}
		}

		return true;
    }

    protected override bool DoWrite(FileHandler handler)
    {
		if (Version >= EfxVersion.RE2 && Version < EfxVersion.RE4) {
			if (materialExpressions == null) {// TODO verify works
				// prob nothing to do here
			} else {
				materialExpressionsList = materialExpressions.expressions;
				matExpressionCount = materialExpressions.ExpressionCount;

				if (Version >= EfxVersion.RE3) {
					materialIndices = materialExpressions.indices;
				}
			}
		}
		var start = handler.Tell();
		indicesCount = materialExpressions?.indices?.Length ?? 0;
		DefaultWrite(handler);

		if (Version >= EfxVersion.RE2 && Version < EfxVersion.RE4 && materialExpressionsList != null) {
			var arrayStart = handler.Tell();
			materialExpressionsList?.Write(handler);
			var arrayEnd = handler.Tell();
			matExpressionSize = (uint)(arrayEnd - arrayStart);
			handler.Write(start + sizeof(uint), matExpressionSize);
		}

		if (Version >= EfxVersion.RE3 && Version < EfxVersion.RE4) {
			materialIndices ??= new uint[indicesCount];
			handler.WriteArray(materialIndices);
		}

		return true;
    }

	public static IEnumerable<(string name, Type type)> GetFieldList(EfxVersion Version)
	{
		foreach (var f in GetFieldListDefault(Version)) yield return f;

		if (Version >= EfxVersion.RE2 && Version < EfxVersion.RE4) { // end at: materialExpressionsList
			yield return (nameof(materialExpressionsList), typeof(List<EFXMaterialExpression>));
		}

		if (Version >= EfxVersion.RE3 && Version < EfxVersion.RE4) { // end at: indices
			yield return (nameof(materialIndices), typeof(uint[]));
		}
	}
}


[RszGenerate, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuMesh, EfxVersion.RE8, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeTypeGpuMesh : EFXAttribute
{
    public EFXAttributeTypeGpuMesh() : base(EfxAttributeType.TypeGpuMesh) { }
    //TODO Fix this for older games
    // re4.exe（vtable 7a15d20，加载器 3dbb1a0，常量缓冲 3dbc5f0）：GPU 类型，CPU 只把范围交给计算着色器。
    // 字段名以文本解析器 3dba660 为准（RotationX/Y/Z、SizeX/Y/Z、SizeScalar、PlaySpeed、PlaySpeedCoef、Color、ColorRange）。
    // Flags：位 2-3 = 与 Mesh 位 8-9 相同的 2 位渲染状态（语料 0x08000004 = 位 2 + 位 27）。
    public uint Flags;
    // 头部各字段按 REasy（https://github.com/seifhassine/REasy，MIT）：RE8–RE4 为 bufferType、particleNum、cbSize；
    // MHWilds 为 meshAttribute、shadowMultiplier、particleNum、cbSize。DD2（REasy 未收）只有两个字，沿用 ParticleNum、cbSize。
	[RszVersion('<', EfxVersion.DD2)]
    public uint BufferType;
	[RszVersion(EfxVersion.MHWilds, EndAt = nameof(ShadowMultiplier))]
    public uint MeshAttribute;
    public float ShadowMultiplier;
    public uint ParticleNum;
    public uint cbSize;
    public via.Color Color;
    public via.Color ColorRange;
    public float ColorRate;
    public uint MaxPartsNum;
    [RszVersion(EfxVersion.RE4)]
    public via.RangeI PartsStartNo;
	[RszVersion(EfxVersion.RE4, EndAt = nameof(PlaySpeedCoef))] // TODO verify
    public via.Range PlaySpeed;
    public via.Range PlaySpeedCoef;
	[RszVersion(EfxVersion.RE4, EndAt = nameof(RotationOrder))]
    public PlayType PlayType;
    public PlayOrder PlayOrder;
    public RotationOrder RotationOrder;
    public via.Range RotationX;
    public via.Range RotationY;
    public via.Range RotationZ;
    // 引擎名 SizeX/Y/Z、SizeScalar（旧名 ScaleX/Y/Z、ScaleMultiplier）；SizeScalar 可选乘发射器缩放。
    public via.Range SizeX;
    public via.Range SizeY;
    public via.Range SizeZ;
    public via.Range SizeScalar;
	[RszVersion(EfxVersion.RE4)]
    public AxisXYZ OrientDirectionUpVector;
    [RszVersion(EfxVersion.DD2)]
    public float DirectionSmoothness;

    [RszArraySizeField(nameof(texturePaths))] public int TextureNum;
    [RszVersion(EfxVersion.DD2)]
    public uint BufferNum;
    [RszInlineWString(ByteSize = true)] public string? MeshPath;
    [RszInlineWString(ByteSize = true)] public string? MirrorMeshPath;
    [RszInlineWString(ByteSize = true)] public string? MaterialPath;
    [RszByteSizeField(nameof(unknData))] public uint unknDataSize;
    [RszFixedSizeArray(nameof(unknDataSize))] public byte[]? unknData;

    public int texBlockLength;
    [RszList(nameof(TextureNum)), RszInlineWString] public string[]? texturePaths;

    protected override bool DoRead(FileHandler handler)
    {
		DefaultRead(handler);
        return true;
    }

    protected override bool DoWrite(FileHandler handler)
    {
		texBlockLength = texturePaths?.Sum(t => (t.Length + 1) * 2) ?? 2;
		DefaultWrite(handler);
		return true;
    }

    public override string ToString() => !string.IsNullOrEmpty(MeshPath) ? MeshPath : type.ToString();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuMeshClip, EfxVersion.DD2, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeGpuMeshClip : EFXAttribute, IMaterialClipAttribute
{
    public EfxMaterialClipData MaterialClip => clipData;
    public BitSet ClipBits => clipBits;

	public EFXAttributeTypeGpuMeshClip() : base(EfxAttributeType.TypeGpuMeshClip) { }

	[RszClassInstance] public BitSet clipBits = new BitSet(5);
    public uint UserData;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public readonly EfxMaterialClipData clipData = new();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuMeshExpression, EfxVersion.RE8)]
public partial class EFXAttributeTypeGpuMeshExpression : EFXAttribute, IExpressionAttribute, IMaterialExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeGpuMeshExpression() : base(EfxAttributeType.TypeGpuMeshExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(19) { BitNameDict = new () {
		[1] = nameof(color),
		[2] = nameof(ColorRange),
		[3] = nameof(alpha),
		[4] = nameof(AlphaRange),
		[12] = nameof(SizeScalar),
		[13] = nameof(SizeScalarRange),
	} };
	public ExpressionAssignType color;
	public ExpressionAssignType ColorRange;
	public ExpressionAssignType alpha;
	public ExpressionAssignType AlphaRange;
	public ExpressionAssignType ColorRate;
	public ExpressionAssignType RotationX;
	public ExpressionAssignType RotationXRange;
	public ExpressionAssignType RotationY;
	public ExpressionAssignType RotationYRange;
	public ExpressionAssignType RotationZ;
	public ExpressionAssignType RotationZRange;
	public ExpressionAssignType SizeScalar;
	public ExpressionAssignType SizeScalarRange;
	public ExpressionAssignType SizeX;
	public ExpressionAssignType SizeXRange;
	public ExpressionAssignType SizeY;
	public ExpressionAssignType SizeYRange;
	public ExpressionAssignType SizeZ;
	public ExpressionAssignType SizeZRange;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

    [RszVersion(EfxVersion.RERT, EndAt = nameof(materialExpressions))]
	public uint materialPropertyCount;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuMeshTrail, EfxVersion.RE8)]
public partial class EFXAttributeTypeGpuMeshTrail : EFXAttribute
{
	public EFXAttributeTypeGpuMeshTrail() : base(EfxAttributeType.TypeGpuMeshTrail) { }

	public uint unkn0;
    public uint unkn1;
    public uint unkn2;
	[RszVersion('<', EfxVersion.DD2)]
    public uint unkn3;
    public via.Color color0;
    public via.Color color1;
    public float unkn4;
    public uint unkn5;
	[RszVersion(EfxVersion.DD2)]
    public uint dd2_unkn1;
    public UndeterminedFieldType unkn6;
    public UndeterminedFieldType unkn7;
    public float unkn8;
    public UndeterminedFieldType unkn9;
    public UndeterminedFieldType unkn10;
    public UndeterminedFieldType unkn11;
    public float unkn12;
    public UndeterminedFieldType unkn13;
    public float unkn14;
    public UndeterminedFieldType unkn15;
    public float unkn16;
    public UndeterminedFieldType unkn17;
    public float unkn18;
	[RszVersion(EfxVersion.DD2)]
    public uint dd2_unkn2;
    public UndeterminedFieldType unkn19;
    public UndeterminedFieldType unkn20;
    public UndeterminedFieldType unkn21;
    public uint unkn22_count;
    public UndeterminedFieldType unkn23;
    public uint unkn24;
    public UndeterminedFieldType unkn25;
    public UndeterminedFieldType unkn26;
    public UndeterminedFieldType unkn27;
    public UndeterminedFieldType unkn28;
    public UndeterminedFieldType unkn29;
    public float unkn30;
    public float unkn31;
    public UndeterminedFieldType unkn32;
    public UndeterminedFieldType unkn33;
    public UndeterminedFieldType unkn34;
    public UndeterminedFieldType unkn35;
    public uint unkn36;
    public uint unkn37;
    public UndeterminedFieldType unkn38;
    public float unkn39;
    public float unkn40;
    public uint unkn41; // "rest" array length?
    public UndeterminedFieldType unkn42;
	[RszInlineWString(ByteSize = true)] public string? meshPath;
	[RszInlineWString(ByteSize = true)] public string? uknPath;
	[RszInlineWString(ByteSize = true)] public string? mdfPath;

    public uint dataSize;
	// [RszFixedSizeArray(nameof(dataSize), '/', 4)] public uint[]? data;
    public uint texBlockLength;
	// [RszInlineWString, RszList(nameof(texCount))] public string[]? texPaths;

    public override string ToString() => !string.IsNullOrEmpty(meshPath) ? meshPath : type.ToString();
}

[RszGenerate, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuMeshTrail, EfxVersion.DD2, EfxVersion.MHWilds)]
public partial class EFXAttributeTypeGpuMeshTrailV2 : EFXAttribute
{
	public EFXAttributeTypeGpuMeshTrailV2() : base(EfxAttributeType.TypeGpuMeshTrail) { }

	public uint Flags;
	public uint MeshAttribute;
    [RszVersion(EfxVersion.MHWilds)]
    public float ShadowMultiplier;
    [RszVersion(EfxVersion.MHWilds)]
    public int ParticleNum;
	public int CbSize;
	public via.Color Color;
	public via.Color ColorRange;
	public float ColorRate;
	public int MaxPartsNum;
	public int PartsStartNoS;
	public int PartsStartNoR;
	public float PlaySpeedS;
	public float PlaySpeedR;
	public float PlaySpeedCoefS;
	public float PlaySpeedCoefR;
	public int PlayType;
	public int PlayOrder;
	public int RotationOrder;
	public float RotationXS;
	public float RotationXR;
	public float RotationYS;
	public float RotationYR;
	public float RotationZS;
	public float RotationZR;
	public float SizeXS;
	public float SizeXR;
	public float SizeYS;
	public float SizeYR;
	public float SizeZS;
	public float SizeZR;
	public float SizeScalarS;
	public float SizeScalarR;
	public int OrientDirectionUpVector;
	public float DirectionSmoothness;

    [RszVersion(EfxVersion.MHWilds, EndAt = nameof(StretchDistance))] // note: most likely same 4 fields / substruct moved from unkn33-unkn36
    public uint AxisPacked;
    public int TransPlaceType;
    public int ControlPointNum;
    public float StretchDistance;
	/// <summary>REasy: intervalFrame. Up to DD2 the texture paths below were counted with this word.</summary>
	public uint IntervalFrame;
	public int ReleaseFrameX;
    [RszVersionExact(EfxVersion.DD2, EndAt = nameof(unkn36))]
	public uint unkn33;
	public uint unkn34;
	public uint unkn35;
	public float unkn36;

	public int ReleaseFrameY;
	public float RemoveSectionPerFrame;

    [RszVersion(EfxVersion.MHWilds)]
    public float TransPlace1Ratio;

    [RszVersion(EfxVersion.MHWilds)]
    public float TransPlace2Ratio;
    [RszVersionExact(EfxVersion.DD2)]
	public uint unkn39;
	public float TrailRotationS;
	public float TrailRotationR;
	public float HeadRotationS;
	public float HeadRotationR;
	public float Place1Rotation;
	public float Place2Rotation;
	public float TailRotationS;
	public float TailRotationR;
	public float TrailScaleS;
	public float TrailScaleR;
	public float HeadScaleS;
	public float HeadScaleR;
	public float Place1Scale;
	public float Place2Scale;
    [RszVersion(EfxVersion.MHWilds)]
    public float TailScaleS;
    [RszVersion(EfxVersion.MHWilds)]
    public float TailScaleR;
	public float HeadDirectionOffsetS;
	public float HeadDirectionOffsetR;
    [RszVersion(EfxVersion.MHWilds)]
    public float TailDirectionOffsetS;
    [RszVersion(EfxVersion.MHWilds)]
    public float TailDirectionOffsetR;
    [RszVersion(EfxVersion.MHWilds)]
    public int TextureNum;
	public int BufferNum;
	[RszInlineWString(ByteSize = true)] public string? meshPath;
	[RszInlineWString(ByteSize = true)] public string? unkPath;
	[RszInlineWString(ByteSize = true)] public string? mdfPath;
	[RszByteSizeField(nameof(properties))] public int propertiesDataSize;
	[RszClassInstance, RszList(nameof(propertiesDataSize), '/', 32), RszConstructorParams(nameof(Version))]
	public List<MdfProperty> properties = new();
	public uint texBlockLength;
	[RszInlineWString, RszList(nameof(TexturePathCount))] public string[]? texPaths;
	/// <summary>MHWilds counts the texture paths with TextureNum (REasy); DD2 keeps the old count.</summary>
	private int TexturePathCount => Version >= EfxVersion.MHWilds ? TextureNum : (int)IntervalFrame;

    protected override bool DoRead(FileHandler handler) => DefaultRead(handler);
    protected override bool DoWrite(FileHandler handler)
    {
        propertiesDataSize = properties.Count * MdfProperty.GetSize(Version);
        return DefaultWrite(handler);
    }

    public override string ToString() => !string.IsNullOrEmpty(meshPath) ? meshPath : type.ToString();
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuMeshTrailClip, EfxVersion.DD2)]
public partial class EFXAttributeTypeGpuMeshTrailClip : EFXAttribute, IMaterialClipAttribute
{
    public EfxMaterialClipData MaterialClip => clipData;
    public BitSet ClipBits => clipBits;

    public EFXAttributeTypeGpuMeshTrailClip() : base(EfxAttributeType.TypeGpuMeshTrailClip) { }

	/// <summary>
	/// Marks what is clipped with this attributes.
	/// Bit: 0x4: unknown non-mdf property
	/// Bits 0x0f0000 (and possibly all bits after as well): up to 4 mdf properties
	/// </summary>
	[RszClassInstance] public BitSet clipBits = new BitSet(23) { BitNameDict = new() {
		[17] = "MdfProperty1",
		[18] = "MdfProperty2",
		[19] = "MdfProperty3",
		[20] = "MdfProperty4",
		[21] = "MdfProperty5",
		[22] = "MdfProperty6",
		[23] = "MdfProperty7",
	}};
    public uint UserData;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public readonly EfxMaterialClipData clipData = new();
}


[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeGpuMeshTrailExpression, EfxVersion.DD2)]
public partial class EFXAttributeTypeGpuMeshTrailExpression : EFXAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
    public EFXMaterialExpressionList? MaterialExpressions { get => materialExpressions; set => materialExpressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeGpuMeshTrailExpression() : base(EfxAttributeType.TypeGpuMeshTrailExpression) { }

	// DD2 has the first 20 slots, Wilds adds the last 6 (REasy layout). Bit i is the i-th slot of the file's version.
	[RszClassInstance] public BitSet expressionBits = new BitSet(26);
    public ExpressionAssignType Color;
    public ExpressionAssignType ColorRange;
    public ExpressionAssignType Alpha;
    public ExpressionAssignType AlphaRange;
    public ExpressionAssignType TransPlace1Ratio;
    public ExpressionAssignType TransPlace2Ratio;
    public ExpressionAssignType TrailRotation;
    public ExpressionAssignType TrailRotationRandom;
    public ExpressionAssignType HeadRotation;
    public ExpressionAssignType HeadRotationRandom;
    public ExpressionAssignType Place1Rotation;
    public ExpressionAssignType Place2Rotation;
    public ExpressionAssignType TailRotation;
    public ExpressionAssignType TailRotationRandom;
    public ExpressionAssignType TrailScale;
    public ExpressionAssignType TrailScaleRandom;
    public ExpressionAssignType HeadScale;
    public ExpressionAssignType HeadScaleRandom;
    public ExpressionAssignType Place1Scale;
    public ExpressionAssignType Place2Scale;
    [RszVersion(EfxVersion.MHWilds)] public ExpressionAssignType TailScale;
    [RszVersion(EfxVersion.MHWilds)] public ExpressionAssignType TailScaleRandom;
    [RszVersion(EfxVersion.MHWilds)] public ExpressionAssignType HeadDirectionOffsetX;
    [RszVersion(EfxVersion.MHWilds)] public ExpressionAssignType HeadDirectionOffsetY;
    [RszVersion(EfxVersion.MHWilds)] public ExpressionAssignType TailDirectionOffsetX;
    [RszVersion(EfxVersion.MHWilds)] public ExpressionAssignType TailDirectionOffsetY;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
	public int materialExpressionCount;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXMaterialExpressionList? materialExpressions;
}
