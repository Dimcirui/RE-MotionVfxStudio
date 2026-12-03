using ReeLib.InternalAttributes;

namespace ReeLib.Efx.Structs.Unknowns;

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.UnknownRERT_233, EfxVersion.RERT)]
public partial class EFXAttributeUnknownRERT_233 : EFXAttribute
{
	public EFXAttributeUnknownRERT_233() : base(EfxAttributeType.UnknownRERT_233) { }

	public uint ukn0;
	public uint hash1;
	public uint hash2;
	public UndeterminedFieldType ukn3;
	public int ukn4;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.UnknownRE4_197, EfxVersion.RE4)]
public partial class EFXAttributeUnknownRE4_197 : EFXAttribute
{
	public EFXAttributeUnknownRE4_197() : base(EfxAttributeType.UnknownRE4_197) { }

    // re4.exe 文本解析器（slot 18，内层 3df5340）里的名字：Speed、UseOcclusionRate、UsePressureRate、AttenuatePressure、
    // PressureMin、PressureMax、Size、Length、Radius、HeadRadius、BottomRadius、UseLife。原生标记实验只定位到 Speed，
    // 其余在语料的 2 个实例里受标志控制或是打包的字节，没落到块里。
    public int EmitType;
    public int Shape;
    public int Direction;
    public int Attenuation;
    public float AxisX;
    public float AxisY;
    public float AxisZ;
    public float Speed;
    public byte UseOcclusionRate;
    public byte UsePressureRate;
    public byte AttenuatePressure;
    public float PressureX;
    public float PressureY;
    public float SizeX;
    public float SizeY;
    public float SizeZ;
    public float Radius;
    public float Length;
    public float HeadRadius;
    public float BottomRadius;
    public byte UseLife;
}

[RszGenerate, RszAutoReadWrite, RszVersionedObject(typeof(EfxVersion)), EfxStruct(EfxAttributeType.UnknownDD2_250, EfxVersion.DD2)]
public partial class EFXAttributeUnknownDD2_250 : EFXAttribute
{
	public EFXAttributeUnknownDD2_250() : base(EfxAttributeType.UnknownDD2_250) { }
}
