using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Exp;
using Exp.Spans;

namespace ArcadeMaker.IDE.Documentation;

class Document
{
    public string Row { get; }

    public Document(string row)
    {
        Row = row;
    }

    public void Save(string filename)
    {
        string dir = Path.GetDirectoryName(filename)!;
        var dirInfo = Directory.CreateDirectory(dir);
        if ((dirInfo.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
            dirInfo.Attributes &= ~FileAttributes.ReadOnly;
        File.WriteAllText(filename, Row);
    }

    public static void GenerateAll(Interpreter interpreter)
    {
        foreach (var defsPerNs in interpreter.definations.GroupBy(d => d.Namespace))
        {
            var mainDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.Parent!.Parent;
            string nsDir = Path.Combine(mainDir!.FullName, "doc", "libraries", defsPerNs.Key ?? "global");

            foreach (var overloads in defsPerNs.OfType<FuncDefSpan>().GroupBy(f => f.Name))
            {
                // skip definitions with invalid file names / special names, which we don't want to document anyway
                if (!IsValidFileName(overloads.Key))
                    continue;

                string overloadsDoc = GenerateForFunc(overloads);
                SaveDoc(new(overloadsDoc), Path.Combine(nsDir, $"{overloads.Key}.md"));
            }

            foreach (var def in defsPerNs.Where(d => d is not FuncDefSpan))
            {
                // skip definitions with invalid file names / special names, which we don't want to document anyway
                if (!IsValidFileName(def.Name))
                    continue;

                if (def is ICanSetAttr summarizable)
                {
                    string file = Path.Combine(nsDir, def.Name);

                    // for classes, generate member functions
                    if (def is ClassDefSpan cls)
                    {
                        foreach (var overloads in cls.Funcs.GroupBy(f => f.Name))
                        {
                            string overloadsDoc = GenerateForFunc(overloads);
                            SaveDoc(new(overloadsDoc), Path.Combine(file, $"{cls.Name}.{overloads.Key}.md"));
                        }
                        file = Path.Combine(file, cls.Name + ".md");
                    }
                    else
                        file += ".md";

                    var doc = GenerateFor(summarizable);
                    SaveDoc(doc, file);
                }
            }
        }

        static void SaveDoc(Document doc, string file)
        {
            try
            {
                doc.Save(file);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Assert(false);
            }
        }

        static bool IsValidFileName(string fname) =>
            !string.IsNullOrWhiteSpace(fname) && !fname.ContainsAny(Path.GetInvalidFileNameChars());
    }

    public static Document GenerateFor(ICanSetAttr item)
    {
        string row = item switch
        {
            ClassDefSpan cls => GenerateForClass(cls),
            FuncDefSpan func => GenerateForFunc(func),
            AttributeDefSpan attr => GenerateForAttr(attr),
            _ => $"The document could not be generated (unexpected summarizable item: {item.GetType().Name})"
        };

        return new(row);
    }

    /// <summary>
    /// Generates one document for all of the overloads of a function.
    /// </summary>
    /// <param name="funcs">All overloads of a function.</param>
    private static string GenerateForFunc(params IEnumerable<FuncDefSpan> funcs)
    {
        FuncDefSpan previewFunc =
            funcs.FirstOrDefault() ??
            throw new ArgumentException("The array must contain at least 1 function.", paramName: nameof(funcs));

        StringBuilder sb = new();

        // header
        if (previewFunc.Def is not { } definingClass)
        {
            WriteTitle(sb, previewFunc);
            WriteNamespace(sb, previewFunc);
        }
        else
        {
            sb.AppendLine("# " + MD.Escape($"{definingClass.Name}.{previewFunc.Name} (Function)"));
            sb.AppendLine($"**{(previewFunc.Static ? "Static" : "Instance")} Function Of:** `{MD.Escape(previewFunc.Def.GetExpTypeName(false))}`");
        }

        // overloads
        int overloadsCount = funcs.Count();
        sb.AppendLine();
        foreach (FuncDefSpan func in funcs.OrderBy(f => f.Args.Length))
        {
            sb.AppendLine("## " + MD.Escape(func.GetSignature(false)));
            WriteSummary(sb, func);

            // parameters
            sb.AppendLine();
            sb.AppendLine("**Parameters:**");
            WriteParamsTable();
            sb.AppendLine();

            void WriteParamsTable()
            {
                if (func.Args.Length == 0)
                {
                    sb.AppendLine($"_This {(overloadsCount >= 2 ? "overload" : "function")} does not take any argument._");
                    return;
                }

                const string NameCol = "Name", NullableCol = "Nullable", SummaryCol = "Description";

                MD.Table table = new(NameCol, NullableCol, SummaryCol);

                // add the functions rows. when there are any overloads, only pick the one with the fewest params,
                // and mention the number of existing overloads
                foreach (var param in func.Args)
                {
                    table.Content[NameCol].Add(MD.Escape(param.Name));
                    table.Content[NullableCol].Add(param.NotNull ? "No" : "Yes");
                    table.Content[SummaryCol].Add(MD.Escape(param.GetSummary() ?? ""));
                }

                table.Write(sb);
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

    private static string GenerateForClass(ClassDefSpan cls)
    {
        StringBuilder sb = new();

        WriteTitle(sb, cls);
        WriteNamespace(sb, cls);
        WriteSummary(sb, cls);

        // members table
        sb.AppendLine();
        sb.AppendLine("## Instance Members:");
        WriteMembersTable(false);
        sb.AppendLine();
        sb.AppendLine();
        sb.AppendLine("## Static Members:");
        WriteMembersTable(true);

        return sb.ToString();

        void WriteMembersTable(bool statics)
        {
            const string NameCol = "Name", SummaryCol = "Summary";

            MD.Table table = new(NameCol, SummaryCol);

            // add the functions rows. when there are any overloads, only pick the one with the fewest params,
            // and mention the number of existing overloads
            foreach (var funcOverloads in cls.Funcs
                .Where(f => f.Static == statics)
                .OrderBy(f => f.Args.Length)
                .GroupBy(f => f.Name))
            {
                string fname =
                    funcOverloads.First().GetSignature(false) +
                    (funcOverloads.Count() is >= 2 and var cnt ? $" (+{cnt - 1} overloads)" : "");
                table.Content[NameCol].Add(MD.Escape(fname));
                table.Content[SummaryCol].Add(MD.Escape(funcOverloads.First().GetSummary() ?? ""));
            }

            // add the properties rows
            if (statics)
            {
                foreach (Variable prop in cls.Vars.OrderBy(p => p.Name))
                {
                    table.Content[NameCol].Add(MD.Escape(prop.Name));
                    table.Content[SummaryCol].Add(MD.Escape((prop as ICanSetAttr)?.GetSummary() ?? ""));
                }
            }
            else
            {
                foreach (Property prop in cls.Props.OrderBy(p => p.Name))
                {
                    table.Content[NameCol].Add(MD.Escape(prop.Name));
                    table.Content[SummaryCol].Add(MD.Escape(prop.GetSummary() ?? ""));
                }
            }

            table.Write(sb);
        }
    }

    private static string GenerateForAttr(AttributeDefSpan attr)
    {
        StringBuilder sb = new();

        WriteTitle(sb, attr);
        WriteNamespace(sb, attr);
        WriteSummary(sb, attr);

        // parameters
        sb.AppendLine();
        sb.AppendLine("## Parameters:");
        WriteParamsTable();

        void WriteParamsTable()
        {
            if (attr.Params.Length == 0)
            {
                sb.AppendLine("_This attribute does not take any argument._");
                return;
            }

            const string NameCol = "Name", TypeCol = "Type";

            MD.Table table = new(NameCol, TypeCol);

            // add the functions rows. when there are any overloads, only pick the one with the fewest params,
            // and mention the number of existing overloads
            foreach (var param in attr.Params)
            {
                table.Content[NameCol].Add(MD.Escape(param.Name));
                table.Content[TypeCol].Add(MD.Escape(param.GetPrintableTypeName()));
            }

            table.Write(sb);
        }

        return sb.ToString();
    }

    private static void WriteTitle(StringBuilder sb, IDefination item)
    {
        string? expItemType = (item as IExpItem)?.GetItemName();
        sb.AppendLine("# " + MD.Escape($"{item.Name}{(expItemType is null ? "" : $" ({expItemType})")}"));
    }

    private static void WriteNamespace(StringBuilder sb, IDefination item)
    {
        sb.Append("**Namespace:** `");
        sb.Append(MD.Escape(item.Namespace ?? "<No Namespace>"));
        sb.AppendLine("`");
        sb.AppendLine();
    }

    private static void WriteSummary(StringBuilder sb, ICanSetAttr item)
    {
        sb.AppendLine(MD.Escape(item.GetSummary() ?? ""));
    }

    private static class MD
    {
        public static string Escape(string text)
        {
            if (text.Length == 0)
                return text;

            const string specials = "\\`*_{}[]()#+-.!";

            StringBuilder sb = new(text);

            int i = 0;
            foreach (char c in text)
            {
                if (specials.Contains(c))
                {
                    sb.Insert(i, '\\');
                    i++; // we must update the index to keep sync with the original string
                }
                i++;
            }

            return sb.ToString();
        }

        public class Table
        {
            public Dictionary<string, List<string>> Content { get; } = new();

            /// <summary>
            /// Inits a new table with the given column names.
            /// To add a new row, add a value to the end of each column,
            /// e.g. <code>table["name"].Add("Ben"); table["age"].Add("22");</code>
            /// </summary>
            public Table(params IEnumerable<string> cols)
            {
                foreach (string col in cols)
                    Content.Add(col, []);
            }

            public void Write(StringBuilder sb)
            {
                if (Content.Keys.Count == 0)
                    return;

                // column names
                Seperator();
                sb.AppendJoin('|', Content.Keys);
                Seperator();
                sb.AppendLine();

                // dashes
                Seperator();
                sb.AppendJoin('|', Content.Keys.Select(_ => "------"));
                Seperator();
                sb.AppendLine();

                // rows
                for (int row = 0, total = Content[Content.Keys.First()].Count; row < total; row++)
                {
                    Seperator();
                    foreach (var pair in Content)
                    {
                        sb.Append(pair.Value[row] + '|');
                    }
                    sb.AppendLine();
                }

                void Seperator() => sb.Append('|');
            }
        };
    }
}
