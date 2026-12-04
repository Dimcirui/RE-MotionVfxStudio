using ReeLib.Efx.Structs.Common;
using ReeLib.InternalAttributes;
using ReeLib.Efx.Enums;
using System.Numerics;

namespace ReeLib.Efx.Structs.Vortexel;

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.PtVortexelWind, EfxVersion.RE4, EfxVersion.MHWilds)]
public partial class EFXAttributePtVortexelWind : EFXAttribute
{
    public EFXAttributePtVortexelWind() : base(EfxAttributeType.PtVortexelWind) { }

    public via.Range TransitionRate;
    [RszVersion(EfxVersion.MHWilds)]
    public via.Range InitialTransitionRate;
    public float TransitionThreshold;
    public float MaxSpeed;
    public uint TransitionWaitFrame;
    public uint TransitionBlendFrame;
    public bool IsTransitionWaitFramePerParticle;
    public bool IsMergeGravity;
}
[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.PtVortexelWindExpression, EfxVersion.MHWilds)]
public partial class EFXAttributePtVortexelWindExpression : ReeLib.Efx.EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

    public EFXAttributePtVortexelWindExpression() : base(EfxAttributeType.PtVortexelWindExpression) { }

	// Slot names from REasy (https://github.com/seifhassine/REasy, MIT).
	[RszClassInstance] public BitSet expressionBits = new BitSet(4) { BitNames = [ nameof(TransitionRate), nameof(TransitionRateRange), nameof(TransitionThreshold), nameof(MaxSpeed) ] };
    public ExpressionAssignType TransitionRate;
    public ExpressionAssignType TransitionRateRange;
    public ExpressionAssignType TransitionThreshold;
    public ExpressionAssignType MaxSpeed;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.VortexelWindEmitter, EfxVersion.MHWilds)]
public partial class EFXAttributeVortexelWindEmitter : EFXAttribute
{
    public EFXAttributeVortexelWindEmitter() : base(EfxAttributeType.VortexelWindEmitter) { }

    public VelocityEmitType EmitType;
    public VelocityShapeType Shape;
    public VelocityShapeType Direction;
    public VelocityAttenuationType Attenuation;
    public Vector3 Axis;
    // 以下按 REasy（https://github.com/seifhassine/REasy，MIT）。
    public float CycloneSpread;
    public float CycloneUpper;
    public float Speed;
    public bool UseOcclusionRate;
    public bool UsePressureRate;
    public bool IsOutdoorWind;
    public bool AttenuatePressure;
    public float PressureX;
    public float PressureY;
    public float SizeX;
    public float SizeY;
    public float SizeZ;
    public float Radius;
    public float Length;
    public float HeadRadius;
    public float BottomRadius;
    public bool UseLife;
    public bool IsCullingDisable;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.VortexelWindEmitterExpression, EfxVersion.MHWilds)]
public partial class EFXAttributeVortexelWindEmitterExpression : ReeLib.Efx.EFXAttribute, IExpressionAttribute
{
    public EFXExpressionList? Expression { get => expressions; set => expressions = value; }
	public BitSet ExpressionBits => expressionBits;

    public EFXAttributeVortexelWindEmitterExpression() : base(EfxAttributeType.VortexelWindEmitterExpression) { }

	[RszClassInstance] public BitSet expressionBits = new BitSet(16);
    public ExpressionAssignType Speed;
    public ExpressionAssignType BoxSizeX;
    public ExpressionAssignType BoxSizeY;
    public ExpressionAssignType BoxSizeZ;
    public ExpressionAssignType Radius;
    public ExpressionAssignType Length;
    public ExpressionAssignType HeadRadius;
    public ExpressionAssignType BottomRadius;
    public ExpressionAssignType PressureMin;
    public ExpressionAssignType PressureMax;
	[RszClassInstance, RszConstructorParams(nameof(Version))] public EFXExpressionList? expressions;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.PtVortexelPhysics, EfxVersion.MHWilds)]
public partial class EFXAttributePtVortexelPhysics : EFXAttribute
{
    public EFXAttributePtVortexelPhysics() : base(EfxAttributeType.PtVortexelPhysics) { }

    public uint Flags;
    public SolidBodyShapeType Shape;
    public Vector3 Size;
    public via.Range BounceRate;
    public via.Range Friction;
    public float MassDensity;
    public float MomentBias;
    public float PenaltyKinetic;
    public via.Range RotationX;
    public via.Range RotationY;
    public via.Range RotationZ;
    public via.Range InitAngularVelocityX;
    public via.Range InitAngularVelocityY;
    public via.Range InitAngularVelocityZ;
    public via.Range AngularVelocityCoef;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.PtVortexelPhysicsSimple, EfxVersion.MHWilds)]
public partial class EFXAttributePtVortexelPhysicsSimple : EFXAttribute
{
    public EFXAttributePtVortexelPhysicsSimple() : base(EfxAttributeType.PtVortexelPhysicsSimple) { }

    public uint Flags;
    public via.Range HorizontalBounceRate;
    public via.Range VerticalBounceRate;
    public float Radius;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.PtVortexelSnap, EfxVersion.MHWilds)]
public partial class EFXAttributePtVortexelSnap : EFXAttribute
{
    public EFXAttributePtVortexelSnap() : base(EfxAttributeType.PtVortexelSnap) { }

    public uint Flags;
    public float RayDistance;
    public float RayStartOffset;
    public float RayHitOffset;
    public float FinishAngleMin;
    public float FinishAngleMax;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.VortexelCollider, EfxVersion.MHWilds)]
public partial class EFXAttributeVortexelCollider : EFXAttribute
{
    public EFXAttributeVortexelCollider() : base(EfxAttributeType.VortexelCollider) { }

    public uint Shape;
    public float SizeX;
    public float SizeY;
    public float SizeZ;
    public float Radius;
    public float Length;
    public float VelocityBias;
    public int CollisionGroup;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.VortexelIndoorMask, EfxVersion.MHWilds)]
public partial class EFXAttributeVortexelIndoorMask : EFXAttribute
{
    public EFXAttributeVortexelIndoorMask() : base(EfxAttributeType.VortexelIndoorMask) { }

    public uint Shape;
    public float SizeX;
    public float SizeY;
    public float SizeZ;
    public float Radius;
    public float Length;
}
