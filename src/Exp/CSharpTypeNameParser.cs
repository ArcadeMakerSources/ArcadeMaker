using System;
using System.Collections.Generic;
using System.Reflection;
using Exp.Spans;

namespace Exp;

record CSharpTypeName(string Name, CSharpTypeName[]? TypeParams)
{
    internal class ParseException(string message) : Exception(message);
    internal class ResolveException(string message, Exception? innerException = null) : Exception(message, innerException);

    public Type Resolve()
    {
        string reflectionName = GetNameRespectingKeywords();
        if (TypeParams is { Length: >= 1 })
            reflectionName += "`" + TypeParams.Length;

        Type? type = null;
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (Type t in assembly.GetTypes())
            {
                if (t.FullName == reflectionName)
                {
                    type = t;
                    goto SerachEnds;
                }
            }
        }

    SerachEnds:
        if (type is null)
            throw new ResolveException($"Type \"{Name}<..{TypeParams?.Length ?? 0}>\" not found.");

        if (TypeParams is { Length: >= 1 })
        {
            try
            {
                type = type.MakeGenericType(TypeParams.Select(t => t.Resolve()).ToArray());
            }
            catch (Exception ex)
            {
                throw new ResolveException("Failed to make generic type: " + ex.Message, ex);
            }
        }

        return type;
    }

    private string GetNameRespectingKeywords()
    {
        return Name switch
        {
            "bool" => "System.Boolean",
            "byte" => "System.Byte",
            "sbyte" => "System.SByte",
            "char" => "System.Char",
            "decimal" => "System.Decimal",
            "double" => "System.Double",
            "float" => "System.Single",
            "int" => "System.Int32",
            "uint" => "System.UInt32",
            "nint" => "System.IntPtr",
            "nuint" => "System.UIntPtr",
            "long" => "System.Int64",
            "ulong" => "System.UInt64",
            "short" => "System.Int16",
            "ushort" => "System.UInt16",
            "object" => "System.Object",
            "string" => "System.String",

            _ => Name
        };
    }

}

static class CSharpTypeNameParser
{
    public static CSharpTypeName Parse(string text)
    {
        TextSpan[] spans = Spanner.GetTextSpans(text).Where(s => s.type != SpanType.Space).ToArray();
        return Parse(spans, mustReadAll: true, out _);
    }

    private static CSharpTypeName Parse(TextSpan[] spans, bool mustReadAll, out int spansRead, int start = 0)
    {
        string name = "";

        bool lastWasDot = true;
        CSharpTypeName[]? typeParams = null;

        spansRead = 0;
        int i = -1;
        foreach (TextSpan span in spans)
        {
            if (++i < start)
                continue;
            spansRead++;

            switch (span.type)
            {
                case SpanType.Normal:
                    if (!lastWasDot)
                        Error("A namespace or type name was expected.");
                    name += span.text;
                    break;

                case SpanType.DotCom:
                    if (span.text == ",")
                    {
                        if (mustReadAll || lastWasDot)
                            Error("Unexpected ,");
                        spansRead--;
                        goto Return;
                    }
                    if (lastWasDot || span.text != ".")
                        Error($"Unexpected \"{span.text}\".");
                    name += '.';
                    break;

                case SpanType.Symbol:
                    if (lastWasDot)
                        Error($"Unexpected \"{span.text}\".");
                    if (span.text == "<")
                    {
                        // parse type parameter
                        typeParams = ParseTypeParameters(spans, i, out int p_spansRead);
                        i += p_spansRead;
                        spansRead += p_spansRead - 1;

                        if (mustReadAll && i == spans.Length - 1)
                            Error($"End of name was expected where \"{span.text}\" received.");

                        return new(name, typeParams);
                    }
                    if (mustReadAll)
                        Error("Unexpected symbol: " + span.text);
                    spansRead--;
                    goto Return;
                default:
                    Error($"Unexpected symbol / word: \"{span.text}\".");
                    break;
            }

            lastWasDot = span.type == SpanType.DotCom && span.text == ".";
        }

        if (lastWasDot)
            Error("A namespace or type name was expected.");

    Return:
        return new(name, null);
    }

    private static CSharpTypeName[] ParseTypeParameters(TextSpan[] spans, int openerBracketSpanIndex, out int spansRead)
    {
        if (openerBracketSpanIndex == spans.Length - 1)
            Error("Type parameter was expected.");

        List<CSharpTypeName> typeParams = [];
        int i = openerBracketSpanIndex;

        do
        {
            typeParams.Add(Parse(spans, mustReadAll: false, out int p_spansRead, ++i));
            i += p_spansRead;
        } while (spans.ElementAtOrDefault(i) is { type: SpanType.DotCom, text: "," });

        if (spans.ElementAtOrDefault(i) is not { type: SpanType.Symbol, text: ">" })
            Error("Symbol > was expected.");

        spansRead = i + 1 - openerBracketSpanIndex;

        return typeParams.ToArray();
    }

    private static void Error(string message) => throw new CSharpTypeName.ParseException(message);
}
