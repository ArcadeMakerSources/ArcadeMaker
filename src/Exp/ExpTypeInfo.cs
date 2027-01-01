using Exp.Spans;

namespace Exp;

public class ExpTypeInfo
{
    public static ExpTypeInfo Void { get; } = new();
    public static ExpTypeInfo Null { get; } = new();
    public static ExpTypeInfo Bool { get; } = new();
    public static ExpTypeInfo Char { get; } = new();
    public static ExpTypeInfo Number { get; } = new();
    public static ExpTypeInfo FuncPntr { get; } = new();
    
    public static ExpTypeInfo Unknown { get; } = new();
    
    public ExpTypeInfo() { }
}

public sealed class ObjectReturnValue : ExpTypeInfo
{
    public ClassDefSpan Def { get; }

    public ObjectReturnValue(ClassDefSpan def)
    {
        this.Def = def;
    }

    public override string ToString()
    {
        return Def.GetExpTypeName(false);
    }

    public override bool Equals(object? obj)
    {
        return obj is ObjectReturnValue o && o.Def == Def;
    }

    public override int GetHashCode() => Def.GetHashCode();
}