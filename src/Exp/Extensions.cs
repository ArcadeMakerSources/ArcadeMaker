using Exp.Operations;
using Exp.Spans;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static Exp.ExternFunc;

namespace Exp;

public static class Extensions
{
    internal static T FirstOrNull<T>(this IEnumerable<T> ts, Func<T, bool> cond = null) where T : class => cond == null ? ts.FirstOrDefault() : ts.FirstOrDefault(cond);

    public static bool IsDigit(this char c)
    {
        return c >= '0' && c <= '9';
    }

    public static T Print<T>(this T s, object plus = null)
    {
        Console.Write(s.ToString() + (plus ?? ""));
        return s;
    }

    public static T Println<T>(this T s, object plus = null)
    {
        if (s is TextSpan[] spans)
        {
            Println("[");
            foreach (var span in spans)
                span.Print(", ");
            Println("]");
        }
        else
            Console.WriteLine(s.ToString() + (plus ?? ""));
        return s;
    }

    public static T[] PackAsArray<T>(this T item, bool packNull)
    {
        if (item == null && packNull)
            return [item];
        return item == null ? null : [item];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static List<TResult> Map<T, TResult>(this IEnumerable<T> collection, Func<T, TResult> mapper) =>
        collection.Select(mapper).ToList();
    /*{
        List<TResult> ls = [];
        foreach (var item in collection)
            ls.Add(mapper(item));
        return ls;
    }*/

    public static int CountOf(this string src, char c, int startIndex = 0, int endIndex = -1, bool ignoreCase = false)
    {
        if (src.Length == 0)
            return 0;

        if (endIndex < 0)
            endIndex = src.Length - 1;
        if (startIndex < 0 || startIndex >= src.Length || endIndex < startIndex || endIndex >= src.Length)
            throw new IndexOutOfRangeException("start or end index is out of range");
        int count = 0;
        for (int i = startIndex; i <= endIndex; i++)
        {
            char cc = src[i];
            if (ignoreCase ? cc.EqualsIgnoreCase(c) : cc == c)
                count++;
        }
        return count;
    }

    public static bool EqualsIgnoreCase(this char c, char value)
    {
        return c.ToString().Equals(value.ToString(), StringComparison.CurrentCultureIgnoreCase);
    }

    public static string StartWithLowerCase(this string str)
    {
        ArgumentNullException.ThrowIfNull(str);

        if (str.Length == 0)
            return str;

        return char.ToLower(str[0]) + (str.Length >= 2 ? str.Substring(1) : "");
    }

    public static string ToString<T>(this IEnumerable<T> arr, string seperator)
    {
        string s = "";
        int len = arr.Count();
        if (arr != null)
        {
            int i = 0;
            foreach (var item in arr)
                s += item + (++i < len ? seperator : "");
        }
        return s;
    }

    internal static Instance ToExpArray(this IValue[] arr)
    {
        ArgumentNullException.ThrowIfNull(arr, nameof(arr));

        //var objs = new IValue[arr.Length];
        //Array.Copy(arr, objs, arr.Length);
        return new ArrayInstance(ClassDefSpan.ExpArrayDef, arr);
    }

    public static Instance ToExpString(this string str)
    {
        return Interpreter.StringToExpString(str);
    }

    public static BoolValue ToExp(this bool b) => b;
    public static CharValue ToExp(this char c) => c;
    public static NumberValue ToExp(this double n) => n;
    public static NumberValue ToExp(this int n) => n;

    public static bool IsString(this IValue val) => val.IsInst && val.Inst.def == ClassDefSpan.ExpStringDef;

    public static void AddRange<T>(this HashSet<T> hs, IEnumerable<T> range)
    {
        ArgumentNullException.ThrowIfNull(hs);
        ArgumentNullException.ThrowIfNull(range);

        foreach (var x in range)
            hs.Add(x);
    }

    /// <summary>
    /// Streams the values from <paramref name="collection"/> one by one, and
    /// then streams the values from <paramref name="range"/> one by one.
    /// </summary>
    public static IEnumerable<T> AppendRange<T>(this IEnumerable<T> collection, IEnumerable<T> range)
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(range);

        foreach (T x in collection)
            yield return x;

        foreach (T x in range)
            yield return x;
    }

    /// <summary>
    /// Streams the values from <paramref name="range"/> one by one, and
    /// then streams the values from <paramref name="collection"/> one by one.
    /// </summary>
    public static IEnumerable<T> PrependRange<T>(this IEnumerable<T> collection, IEnumerable<T> range)
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(range);

        foreach (T x in range)
            yield return x;

        foreach (T x in collection)
            yield return x;
    }

    public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
    {
        foreach (T obj in collection)
            action(obj);
    }

    public static void ForEach<T>(this IEnumerable<T> collection, Action<T, int> action)
    {
        int counter = 0;
        foreach (T obj in collection)
            action(obj, counter++);
    }

    public static List<T> Remove<T>(this T[] arr, Func<T, bool> where)
    {
        ArgumentNullException.ThrowIfNull(arr, nameof(arr));
        ArgumentNullException.ThrowIfNull(where, nameof(where));

        List<T> ls = [];
        foreach (var x in arr)
            if (!where(x))
                ls.Add(x);
        return ls;
    }

    internal static bool IsString(this object obj)
    {
        return obj.IsString(out var _);
    }

    internal static bool IsString(this object obj, out Instance str)
    {
        str = null;
        if (obj is Instance inst && inst.def == ClassDefSpan.ExpStringDef)
        {
            str = inst;
            return true;
        }
        return false;
    }

    internal static bool ExpStringEquals(this Instance s, Instance o)
    {
        if (s.def != ClassDefSpan.ExpStringDef || o.def != ClassDefSpan.ExpStringDef)
            return false;

        IValue?[] a = s.Vars[0].Value!.Inst.ArrayValues, b = o.Vars[0].Value!.Inst.ArrayValues;

        if (a.Length != b.Length)
            return false;

        for (int i = 0; i < a.Length; i++)
        {
            if (a[i]?.Char != b[i]?.Char)
                return false;
        }

        return true;
    }

    public static string GetExpTypeName(this object obj, bool allowNull)
    {
        if (!allowNull)
            ArgumentNullException.ThrowIfNull(obj);
        else if (obj == null)
            return "NULL";

        if (obj is IValue val and not FuncDefSpan)
        {
            if (val.IsBool)
                return ValueHelper.tbool;
            if (val.IsChar)
                return ValueHelper.tchar;
            if (val.IsNumber)
                return ValueHelper.tnum;
            if (val.IsInst)
                return ((IDefination)val.Inst.def).FullName;
            if (val.IsFunc)
                return ValueHelper.tfunc;
            if (val is SpecialValue special)
                obj = special.Value;
        }
        if (obj is IDefination def)
            return def.FullName;
        if (obj == Void.Return)
            return obj.ToString();

        return obj.GetType().GetExpTypeName();
    }

    internal static string GetExpTypeName(this Type type)
    {
        if (type == typeof(BoolValue))
            return ValueHelper.tbool;
        if (type == typeof(CharValue))
            return ValueHelper.tchar;
        if (type == typeof(NumberValue))
            return ValueHelper.tnum;
        return $"{type} (C#)";
    }

    public static string? GetSummary(this ICanSetAttr summarizable) =>
        summarizable.GetAttrInfoOf(AttributeDefSpan.SummaryAttr).FirstOrDefault()?.Vars?.First(v => v.Name == "values").Value?.Inst.ArrayValues?.First()?.ToString();

    public static void SetSummary(this ICanSetAttr summarizable, string? summary)
    {
        Instance summaryAttrInfo = new(ClassDefSpan.ExpAttrInfoDef);

        summaryAttrInfo
            .Vars
            .First(v => v.Name == "ns")
            .SetSkippingConstant(AttributeDefSpan.SummaryAttr.Namespace?.ToExpString());
        summaryAttrInfo
            .Vars
            .First(v => v.Name == "name")
            .SetSkippingConstant(AttributeDefSpan.SummaryAttr.Name.ToExpString());
        summaryAttrInfo
            .Vars
            .First(v => v.Name == "values")
            .SetSkippingConstant(new ArrayInstance(ClassDefSpan.ExpArrayDef, [summary?.ToExpString()]));

        summarizable.AttrInfo.Add(summaryAttrInfo);
    }

    /// <summary>
    /// Sets the documentation for a summarizable.
    /// </summary>
    /// <param name="summarizable"></param>
    /// <param name="documentationComment"></param>
    /// <param name="interpreter">If <see langword="null"/>, &qout;this.&quot; parameters cannot inherit the summary of their properties.</param>
    public static void SetDocumentation(this ICanSetAttr summarizable, DocCommentSpan documentationComment, Interpreter? interpreter)
    {
        summarizable.AttrInfo.Add(Interpreter.CreateAttrInfo(AttributeDefSpan.SummaryAttr, [documentationComment.Summary.ToExpString()]));

        // apply parameters / properties summaries
        if (summarizable is ClassDefSpan cls)
        {
            foreach (var propertySummary in documentationComment.ParamsSummary)
            {
                if (cls.Props.FirstOrDefault(p => p.Name == propertySummary.Key) is { } prop)
                    prop.AttrInfo.Add(Interpreter.CreateAttrInfo(AttributeDefSpan.SummaryAttr, [propertySummary.Value.ToExpString()]));
            }
        }

        // copy properties comments into their "this." parameters
        else if (summarizable is FuncDefSpan func)
        {
            foreach (var paramSummary in documentationComment.ParamsSummary)
            {
                if (func.Args.FirstOrDefault(p => p.Name == paramSummary.Key) is { } param)
                    param.AttrInfo.Add(Interpreter.CreateAttrInfo(AttributeDefSpan.SummaryAttr, [paramSummary.Value.ToExpString()]));
            }
            if (func is ConstructorDefSpan { Static: false })
            {
                foreach (var param in func.Args)
                {
                    if (func.DefinedAt.Props.FirstOrDefault(p => p.Name == param.PropertyPointerName) is { } pointerProp)
                    {
                        if (interpreter is not null && interpreter.Summaries.TryGetValue(func.DefinedAt, out var docComment))
                        {
                            if (docComment.ParamsSummary.FirstOrDefault(ps => ps.Key == pointerProp.Name) is { } propDocComment)
                                param.AttrInfo.Add(Interpreter.CreateAttrInfo(AttributeDefSpan.SummaryAttr, [propDocComment.Value.ToExpString()]));
                        }
                    }
                }
            }
        }
    }

    internal static IEnumerable<Instance> GetAttrInfoOf(this ICanSetAttr item, AttributeDefSpan attr) =>
        item.AttrInfo.Where(i => i != null && i.Vars[1].Value?.ToString() == attr.Namespace && i?.Vars[2].Value!.ToString() == attr.Name);

    internal static bool HasTag(this ICanSetAttr item, AttributeDefSpan attr, out Instance? info)
    {
        info = item?.AttrInfo?.FirstOrDefault(i => i != null && i.Vars[1].Value?.ToString() == attr.Namespace && i.Vars[2].Value!.ToString() == attr.Name);
        return info != null;
    }

    public static bool HasTag(this ICanSetAttr item, AttributeDefSpan attr) => item.HasTag(attr, out var _);

    public static IEnumerable<T> DiscludeInternalsAndPrivates<T>(this IEnumerable<T> src) => // where T : ICanSetAttr =>
        src.Where(v =>
            (v as ICanSetAttr)?.HasTag(AttributeDefSpan.InternalAttr) is not true &&
            (v as IClassMember)?.Private is not true
        );

    public static string ReadLib(string fileNameWithoutExt)
    {
        var assembly = Assembly.GetExecutingAssembly();
        string resourceName = "Exp.libs." + fileNameWithoutExt + ".txt";

        using (Stream stream = assembly.GetManifestResourceStream(resourceName))
        {
            if (stream == null)
            {
                throw new FileNotFoundException("Could not find Exp library file '" + fileNameWithoutExt + ".txt'.\nMake sure the file exists in Exp/libs and its build action is set to 'Embedded Resource'.");
            }

            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd().Replace("\r", "");
            }
        }
    }

    private static T GetArgument<T>(object[] args, int index)
    {
        if (args[index] is T value)
            return value;
        throw new ArgumentException($"Argument {index} must be of type {typeof(T).FullName}.");
    }

    public static bool IsLiterallyValidName([NotNullWhen(true)] this string? name, bool ignoreKeywords = false)
    {
        static bool IsAbcOr_(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c == '_');

        bool valid = !string.IsNullOrWhiteSpace(name) &&
                     IsAbcOr_(name[0]) &&
                     name.All(c => IsAbcOr_(c) || (c >= '0' && c <= '9')) &&
                     (ignoreKeywords || !Filter.Keywords.Contains(name));

        return valid;
    }
}