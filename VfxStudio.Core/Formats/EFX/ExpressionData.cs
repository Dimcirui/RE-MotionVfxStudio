using ReeLib.Common;
using ReeLib.InternalAttributes;

namespace ReeLib.Efx.Structs.Common;

public abstract partial class EFXExpressionDataBase : BaseModel
{
}

public enum ExpressionComponentStorageType
{
	Float = 0,
	BinaryOperator = 1,
	UnaryOperator = 2,
	Function = 3,
	ParameterHash = 4,
}

[RszGenerate, RszAutoReadWrite]
public partial class EFXExpressionDataFloat : EFXExpressionDataBase
{
    public float value;
    public override string ToString() => value.ToString();
}

[RszGenerate, RszAutoReadWrite]
public partial class EFXExpressionDataBinaryOperator : EFXExpressionDataBase
{
    public BinaryExpressionOperator value;
    public override string ToString() => value.ToString();
}
[RszGenerate, RszAutoReadWrite]
public partial class EFXExpressionDataUnaryOperator : EFXExpressionDataBase
{
    public UnaryExpressionOperator value;
    public override string ToString() => value.ToString();
}
[RszGenerate, RszAutoReadWrite]
public partial class EFXExpressionDataFunction : EFXExpressionDataBase
{
    public EfxExpressionFunction value;
    public override string ToString() => value.ToString();
}

[RszGenerate, RszAutoReadWrite]
public partial class EFXExpressionDataParameterHash : EFXExpressionDataBase
{
    public uint parameterHash;
    public override string ToString() => parameterHash.ToString();
}

[RszGenerate, RszAutoReadWrite]
public partial class EFXExpressionData : BaseModel
{
	public ExpressionComponentStorageType type;
	[RszSwitch(
		nameof(type), "==", ExpressionComponentStorageType.Float, typeof(EFXExpressionDataFloat),
		nameof(type), "==", ExpressionComponentStorageType.BinaryOperator, typeof(EFXExpressionDataBinaryOperator),
		nameof(type), "==", ExpressionComponentStorageType.UnaryOperator, typeof(EFXExpressionDataUnaryOperator),
		nameof(type), "==", ExpressionComponentStorageType.Function, typeof(EFXExpressionDataFunction),
		nameof(type), "==", ExpressionComponentStorageType.ParameterHash, typeof(EFXExpressionDataParameterHash)
	)]
	public EFXExpressionDataBase data = null!;

    public EFXExpressionData(float value) {
		data = new EFXExpressionDataFloat() { value = value };
		type = ExpressionComponentStorageType.Float;
	}

    public EFXExpressionData(EFXExpressionDataBase data)
    {
        this.data = data;
		type = data switch {
			EFXExpressionDataFloat => ExpressionComponentStorageType.Float,
			EFXExpressionDataBinaryOperator => ExpressionComponentStorageType.BinaryOperator,
			EFXExpressionDataUnaryOperator => ExpressionComponentStorageType.UnaryOperator,
			EFXExpressionDataFunction => ExpressionComponentStorageType.Function,
			EFXExpressionDataParameterHash => ExpressionComponentStorageType.ParameterHash,
			_ => ExpressionComponentStorageType.Float,
		};
    }

    public EFXExpressionData()
    {
    }

    public override string ToString() => data.ToString() ?? nameof(EFXExpressionData);
}

/// <summary>via.eq.StringTokenType (REasy enums).</summary>
public enum ExpressionStringTokenType : uint
{
	Constant = 0,
	Variable = 1,
}

/// <summary>One token of a string solver: a text constant or a variable hash.</summary>
public sealed record EFXExpressionStringToken(ExpressionStringTokenType Type, string? Text, uint Variable)
{
	public override string ToString() => Type == ExpressionStringTokenType.Constant ? $"\"{Text}\"" : $"var:{Variable}";
}

public struct EFXExpressionParameterName
{
	public uint parameterNameHash;
	public float constantValue; // default value for External, constant value for Constant
	public ExpressionParameterSource source;

    public readonly string? GetName(IExpressionParameterSource paramSource)
    {
		switch (source) {
			case ExpressionParameterSource.Parameter:
				return paramSource.FindParameterByHash(parameterNameHash)?.name;
			case ExpressionParameterSource.External:
			case ExpressionParameterSource.Constant:
				return EfxExpressionTreeUtils.KnownExternalHashes.GetValueOrDefault(parameterNameHash);
			default:
				return null;
		}
    }

    public override string ToString() => source is ExpressionParameterSource.Constant or ExpressionParameterSource.External
		? $"{source}:{parameterNameHash}={constantValue}"
		: $"{source}:{parameterNameHash}";
}

[RszGenerate, RszVersionedObject(typeof(EfxVersion))]
public partial class EFXExpressionObject : BaseModel
{
	[RszIgnore] public EfxVersion Version;

	public EFXExpressionObject() { }
	public EFXExpressionObject(EfxVersion version) { Version = version; }

	[RszArraySizeField(nameof(parameters))] public int parameterCount;
	[RszArraySizeField(nameof(components))] public int componentsCount;

	/// <summary>Solver flags (REasy: via.eq solver header). Bit 0 = solverType: set for a string solver, whose
	/// tokens are <see cref="stringTokens"/> instead of parameters and components (MHWilds on).</summary>
	[RszVersion(EfxVersion.DD2)] public int SolverFlags;

	[RszList(nameof(parameterCount))]
	public List<EFXExpressionParameterName>? parameters;

	[RszClassInstance, RszList(nameof(componentsCount))]
	public List<EFXExpressionData> components = new();

	/// <summary>Tokens of a string solver (<see cref="IsStringSolver"/>); null otherwise.</summary>
	[RszIgnore] public List<EFXExpressionStringToken>? stringTokens;

	[RszIgnore] public EFXExpressionTree? expressionTree;

	public bool IsStringSolver => Version >= EfxVersion.MHWilds && (SolverFlags & 1) != 0;

	protected override bool DoRead(FileHandler handler)
	{
		if (Version < EfxVersion.MHWilds) return DefaultRead(handler);
		handler.Read(ref parameterCount);
		handler.Read(ref componentsCount);
		handler.Read(ref SolverFlags);
		if (!IsStringSolver) {
			parameters = new();
			for (int i = 0; i < parameterCount; ++i) parameters.Add(handler.Read<EFXExpressionParameterName>());
			components = new();
			for (int i = 0; i < componentsCount; ++i) { var item = new EFXExpressionData(); item.Read(handler); components.Add(item); }
			return true;
		}
		// String solver (REasy equation.py): componentsCount tokens, each a u32 kind, then a byte-length-prefixed
		// UTF-16 text (Constant) or a u32 variable hash (Variable). parameterCount = distinct variables used.
		parameters = null;
		components = new();
		stringTokens = new();
		for (int i = 0; i < componentsCount; ++i) {
			var kind = (ExpressionStringTokenType)handler.Read<uint>();
			if (kind == ExpressionStringTokenType.Constant) {
				var size = handler.Read<int>();
				var bytes = new byte[Math.Max(size, 0)];
				if (size > 0) handler.ReadBytes(bytes, size);
				var text = System.Text.Encoding.Unicode.GetString(bytes);
				stringTokens.Add(new EFXExpressionStringToken(kind, text.TrimEnd('\0'), 0));
			} else if (kind == ExpressionStringTokenType.Variable) {
				stringTokens.Add(new EFXExpressionStringToken(kind, null, handler.Read<uint>()));
			} else {
				throw new InvalidDataException($"String solver token type {(uint)kind} is neither Constant nor Variable");
			}
		}
		return true;
	}

	protected override bool DoWrite(FileHandler handler)
	{
		if (!IsStringSolver) return DefaultWrite(handler);
		var tokens = stringTokens ?? new();
		parameterCount = tokens.Where(t => t.Type == ExpressionStringTokenType.Variable).Select(t => t.Variable).Distinct().Count();
		componentsCount = tokens.Count;
		handler.Write(ref parameterCount);
		handler.Write(ref componentsCount);
		handler.Write(ref SolverFlags);
		foreach (var token in tokens) {
			handler.Write((uint)token.Type);
			if (token.Type == ExpressionStringTokenType.Constant) {
				var data = System.Text.Encoding.Unicode.GetBytes((token.Text ?? "") + "\0");
				handler.Write(data.Length);
				handler.WriteBytes(data);
			} else {
				handler.Write(token.Variable);
			}
		}
		return true;
	}

	public List<EFXExpressionData> Components => components;
	public List<EFXExpressionParameterName> Parameters {
		get => parameters ??= new();
		set => parameters = value is List<EFXExpressionParameterName> arr ? arr : value?.ToList() ?? new();
	}

	public override EFXExpressionObject Clone()
	{
		var clone = new EFXExpressionObject(Version);
		clone.components.AddRange(components.Select(c => new EFXExpressionData() { data = (EFXExpressionDataBase)c.data.Clone(), type = c.type }));
		clone.parameters = parameters?.ToList();
		clone.SolverFlags = SolverFlags;
		clone.stringTokens = stringTokens?.ToList();
		return clone;
    }
}

[RszGenerate, RszVersionedObject(typeof(EfxVersion))]
public partial class EFXMaterialExpression : EFXExpressionObject
{
    public EFXMaterialExpression() { }
    public EFXMaterialExpression(EfxVersion version) : base (version) { }

    public uint unkn1;
	public uint unkn2;
	public uint mdfPropertyHash;
	/// <summary>
	/// Represents which component of the value this expression targets (e.g. 0/1/2 for the X/Y/Z of a Vector3 property)
	/// </summary>
	public uint propertyComponentIndex;
	[RszVersion(EfxVersion.RE4)]
	public UndeterminedFieldType unkn5;

    protected override bool DoRead(FileHandler handler) => DefaultRead(handler) && base.DoRead(handler);
    protected override bool DoWrite(FileHandler handler) => DefaultWrite(handler) && base.DoWrite(handler);

	public static new IEnumerable<(string name, Type type)> GetFieldList(EfxVersion Version)
	{
		foreach (var field in GetFieldListDefault(Version)) {
			yield return field;
		}

		foreach (var basefield in EFXExpressionObject.GetFieldList(Version)) {
			yield return basefield;
		}
	}

	public override EFXMaterialExpression Clone()
	{
		var clone = new EFXMaterialExpression(Version);
		clone.unkn1 = unkn1;
		clone.unkn2 = unkn2;
		clone.mdfPropertyHash = mdfPropertyHash;
		clone.propertyComponentIndex = propertyComponentIndex;
		clone.unkn5 = unkn5;
		clone.components.AddRange(components.Select(c => new EFXExpressionData() { data = (EFXExpressionDataBase)c.data.Clone(), type = c.type }));
		clone.parameters = parameters?.ToList();
		clone.SolverFlags = SolverFlags;
		clone.stringTokens = stringTokens?.ToList();
		return clone;
    }
}

[RszGenerate, RszAutoReadWrite]
public abstract partial class EFXExpressionContainer : BaseModel
{
	[RszByteSizeField("")] public uint solverSize;

	public List<EFXExpressionTree>? ParsedExpressions { get; set; }

	public abstract IEnumerable<EFXExpressionObject> Expressions { get; }
	public virtual int ExpressionCount => Expressions.Count();
	public abstract void AddExpression(EFXExpressionObject obj);

	public override EFXExpressionContainer Clone()
	{
		var clone = (EFXExpressionContainer)Activator.CreateInstance(GetType())!;
		clone.solverSize = solverSize;
		clone.ParsedExpressions = ParsedExpressions == null ? null : new List<EFXExpressionTree>(ParsedExpressions.Select(ex => new EFXExpressionTree() {
			parameters = ex.parameters.ToList(),
			root = ex.root.DeepClone<ExpressionAtom>()
		}));
		return clone;
    }
}

[RszGenerate]
public partial class EFXExpressionList : EFXExpressionContainer
{
	[RszIgnore] public EfxVersion Version;

	public EFXExpressionList() { }
	public EFXExpressionList(EfxVersion version) { Version = version; }

	[RszClassInstance, RszList] public List<EFXExpressionObject> expressions = new();

	public override int ExpressionCount => expressions.Count;
	public override IEnumerable<EFXExpressionObject> Expressions => expressions;
	public override void AddExpression(EFXExpressionObject obj) => expressions.Add(obj);

	protected override bool DoRead(FileHandler handler)
	{
		handler.Read(ref solverSize);
		var end = handler.Tell() + solverSize;
		while (handler.Tell() < end) {
			var expr = new EFXExpressionObject(Version);
			expr.Read(handler);
			expressions.Add(expr);
		}
		return true;
	}

	protected override bool DoWrite(FileHandler handler)
	{
		handler.Write(ref solverSize);
		expressions.Write(handler);
		handler.Write(Start, (uint)(handler.Tell() - Start) - 4);
		return true;
	}

	public override EFXExpressionList Clone()
	{
		var clone = (EFXExpressionList)base.Clone();
		clone.Version = Version;
		clone.expressions.AddRange(expressions.Select(e => e.Clone()));
		return clone;
    }

    public override string ToString()
    {
		var exprs = ParsedExpressions ?? EfxExpressionTreeUtils.ReconstructExpressionTreeList(Expressions, new EfxFile(new FileHandler()));
        return string.Join(" | ", exprs.Select(e => e.ToString()));
    }
}

[RszGenerate]
public partial class EFXMaterialExpressionList : EFXExpressionContainer
{
	[RszArraySizeField(nameof(indices))] public int indexCount;
	[RszClassInstance, RszList(nameof(solverSize))]
	public List<EFXMaterialExpression> expressions = new();
	[RszFixedSizeArray(nameof(indexCount))] public uint[]? indices;

    public override int ExpressionCount => expressions.Count;
    public override IEnumerable<EFXExpressionObject> Expressions => expressions;
	public override void AddExpression(EFXExpressionObject obj) => expressions.Add((EFXMaterialExpression)obj);
	// convenience method to simplify codegen
	public int Length => expressions.Count;

	[RszIgnore] public EfxVersion Version;

    public EFXMaterialExpressionList() { }
    public EFXMaterialExpressionList(EfxVersion version) { Version = version; }

    protected override bool DoRead(FileHandler handler)
    {
		handler.Read(ref solverSize);
		handler.Read(ref indexCount);
		var end = handler.Tell() + solverSize;
		while (handler.Tell() < end) {
			var expr = new EFXMaterialExpression(Version);
			expr.Read(handler);
			expressions.Add(expr);
		}
		if (indices == null || indices.Length != indexCount) indices = new uint[indexCount];
		handler.ReadArray(indices);
		return true;
    }

    protected override bool DoWrite(FileHandler handler)
    {
		indices ??= Array.Empty<uint>();
		indexCount = indices.Length;

		handler.Write(ref solverSize);
		handler.Write(indexCount);
		var expressionStart = handler.Tell();
		expressions.Write(handler);
		handler.Write(Start, (uint)(handler.Tell() - expressionStart));
		handler.WriteArray(indices);
		return true;
    }

	public override EFXMaterialExpressionList Clone()
	{
		var clone = (EFXMaterialExpressionList)base.Clone();
		clone.Version = Version;
		clone.expressions.AddRange(expressions.Select(e => e.Clone()));
		return clone;
    }
}
