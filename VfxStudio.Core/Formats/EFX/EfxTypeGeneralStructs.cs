using System.Numerics;
using ReeLib.Efx.Enums;
using ReeLib.Efx.Structs.Common;
using ReeLib.InternalAttributes;

namespace ReeLib.Efx.Structs.Main;

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeNoDraw, EfxVersion.RE7, EfxVersion.RE2, EfxVersion.DMC5, EfxVersion.RE3, EfxVersion.RE8, EfxVersion.RERT, EfxVersion.RE4, EfxVersion.DD2)]
public partial class EFXAttributeTypeNoDraw : EFXAttribute
{
	public EFXAttributeTypeNoDraw() : base(EfxAttributeType.TypeNoDraw) { }

	// 不绘制；出生时写入粒子的旋转、尺寸、颜色，供子特效 / PtBehavior 使用（re4.exe 3d6bf40 / 3d6c0c0）。
	// Flags 位 0 = 出生时颜色在 Color 与 ColorRange 间随机。
	public uint Flags;
	public via.Color Color;
	public via.Color ColorRange;
	public RotationOrder RotationOrder;

	// 文件里是 6 个交错的 {s, r} 范围（旧代码误读为 Rotation / RotationRandom / Size / SizeRandom 四个 Vector3）。
	// 旋转为弧度，出生时 s ± r 抽样。
	public CenterSpread RotationX;
	public CenterSpread RotationY;
	public CenterSpread RotationZ;
	public CenterSpread SizeX;
	public CenterSpread SizeY;
	public CenterSpread SizeZ;
	// MHWilds 起：MonsterHunterWilds.exe 文本解析器（vtable e0fa670）把这一对读作 SizeScalar；采样方式没读，所以用 via.Range。
	[RszVersion(EfxVersion.MHWilds)]
	public via.Range SizeScalar;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.TypeNoDrawExpression, EfxVersion.RE3, EfxVersion.RE4)]
public partial class EFXAttributeTypeNoDrawExpression : EFXAttribute, IExpressionAttribute
{
	public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeTypeNoDrawExpression() : base(EfxAttributeType.TypeNoDrawExpression) { }

	// TODO bitset versioning
	// re3: 2 = alpha
	// re3rt: 3 = alpha
	// [RszClassInstance] public BitSet expressionBits = new BitSet(16) { BitNameDict = new () {
	// 	[1] = nameof(color),
	// 	[2] = nameof(colorRand),
	// 	[3] = nameof(alpha),
	// 	[4] = nameof(alphaRand),
	// } };
	[RszClassInstance] public BitSet expressionBits = new BitSet(16) { BitNameDict = new () {
		[1] = nameof(color),
		[2] = nameof(alpha),
	} };
    public ExpressionAssignType color;
	[RszVersion('>', EfxVersion.RE3)]
    public ExpressionAssignType colorRand;
    public ExpressionAssignType alpha;
	[RszVersion('>', EfxVersion.RE3)]
    public ExpressionAssignType alphaRand;
    public ExpressionAssignType SizeX;
    public ExpressionAssignType SizeXRange;
    public ExpressionAssignType SizeY;
    public ExpressionAssignType SizeYRange;
    public ExpressionAssignType SizeZ;
    public ExpressionAssignType SizeZRange;
	// Slot names from REasy (https://github.com/seifhassine/REasy, MIT); MHWilds puts SizeScalar in front of the rotations.
	[RszVersion(EfxVersion.MHWilds, EndAt = nameof(SizeScalarRange))]
    public ExpressionAssignType SizeScalar;
    public ExpressionAssignType SizeScalarRange;
    public ExpressionAssignType RotationX;
    public ExpressionAssignType RotationXRange;
    public ExpressionAssignType RotationY;
    public ExpressionAssignType RotationYRange;
    public ExpressionAssignType RotationZ;
    public ExpressionAssignType RotationZRange;

	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;

}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.UnitCulling, EfxVersion.DMC5, EfxVersion.RE3, EfxVersion.RERT)]
public partial class EFXAttributeUnitCulling : EFXAttribute
{
	public EFXAttributeUnitCulling() : base(EfxAttributeType.UnitCulling) { }

	public uint Flags;
	public Vector3 Center;
	// Size 在引擎里另有别名 Radius（同一槽）。名字取自 MonsterHunterWilds.exe 文本解析器（vtable e0fe6e0）。
	public Vector3 Size;
	public Vector3 LocalRotation;
    [RszVersion(EfxVersion.RE8)]
	public float Distance;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.UnitCullingExpression, EfxVersion.DD2)]
public partial class EFXAttributeUnitCullingExpression : EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

	public EFXAttributeUnitCullingExpression() : base(EfxAttributeType.UnitCullingExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(11) { BitNameDict = new() {
        [7] = nameof(cullingRadius),
        [11] = nameof(cullingDistance),
    } };
    public ExpressionAssignType CenterX;
    public ExpressionAssignType CenterY;
    public ExpressionAssignType CenterZ;
    public ExpressionAssignType SizeX;
    public ExpressionAssignType SizeY;
    public ExpressionAssignType SizeZ;
    public ExpressionAssignType cullingRadius;
    public ExpressionAssignType LocalRotationX;
    public ExpressionAssignType LocalRotationY;
    public ExpressionAssignType LocalRotationZ;
    public ExpressionAssignType cullingDistance;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}
