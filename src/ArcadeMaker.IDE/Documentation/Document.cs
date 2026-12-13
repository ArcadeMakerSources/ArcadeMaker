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

    private const string DocDirName = "doc";
    private const string LibDirName = "libraries";

    public Document(string row)
    {
        Row = row;
    }

    public static string LibrariesDocDirectory =>
        Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.Parent!.Parent!.FullName, DocDirName, LibDirName);

    private static string GetPathOf(IDefination def, char seperator, string? ns = null)
    {
        if (def is IClassMember { Def: not null } member and not FuncDefSpan)
            def = member.Def;

        bool isInternal = IsDefInternal(def);
        ClassDefSpan? definingCls = (def as IClassMember)?.Def;

        StringBuilder sb = new(seperator + (ns ?? def.Namespace ?? "global") + seperator);

        if (IsInternal(definingCls) || (isInternal && definingCls is null))
            sb.Append("internal" + seperator);

        if ((def as ClassDefSpan ?? definingCls) is { } cls)
            sb.Append(cls.Name + seperator);

        if (def is FuncDefSpan { Def: { } clsOfFunc })
        {
            sb.Append("funcs" + seperator);
            if (isInternal && !IsInternal(clsOfFunc))
                sb.Append("internal" + seperator);
            sb.Append(clsOfFunc.Name + '.');
        }

        sb.Append(def is ConstructorDefSpan ? "constructor" : def.Name);

        sb.Append(".md");

        return sb.ToString();
    }

    private static string GetFilePathOf(IDefination def, string? ns = null) =>
        LibrariesDocDirectory + Path.DirectorySeparatorChar + GetPathOf(def, Path.DirectorySeparatorChar, ns);

    private static string GetLinkOf(IDefination def, string? ns = null) => $"/{DocDirName}/{LibDirName}" + GetPathOf(def, '/', ns);

    public void Save(string filename)
    {
        string dir = Path.GetDirectoryName(filename)!;
        var dirInfo = Directory.CreateDirectory(dir);
        if ((dirInfo.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
            dirInfo.Attributes &= ~FileAttributes.ReadOnly;
        File.WriteAllText(filename, Row);
    }

    public static void GenerateAll(Interpreter interpreter, Dictionary<string, string>? customDirectoryNames = null)
    {
        foreach (var defsPerNs in interpreter.definations.GroupBy(GetNsOf))
        {
            var docLibDir = LibrariesDocDirectory;

            foreach (var overloads in defsPerNs.OfType<FuncDefSpan>().GroupBy(f => f.Name))
            {
                // skip definitions with invalid file names / special names, which we don't want to document anyway
                if (!IsValidFileName(overloads.Key))
                    continue;
                
                string overloadsDoc = GenerateForFunc(overloads, defsPerNs.Key);
                SaveDoc(new(overloadsDoc), GetFilePathOf(overloads.First(), defsPerNs.Key));
            }

            foreach (var def in defsPerNs.Where(d => d is not FuncDefSpan))
            {
                // skip definitions with invalid file names / special names, which we don't want to document anyway
                if (!IsValidFileName(def.Name))
                    continue;

                if (def is ICanSetAttr summarizable)
                {
                    // for classes, generate member functions
                    if (def is ClassDefSpan cls)
                    {
                        foreach (var overloads in cls.Funcs
                            .Where(f => !f.Private && f is not ConstructorDefSpan { Static: true })
                            .GroupBy(f => f.Name))
                        {
                            bool isCtor = overloads.First() is ConstructorDefSpan;

                            string overloadsDoc = GenerateForFunc(overloads, defsPerNs.Key);
                            SaveDoc(new(overloadsDoc), GetFilePathOf(overloads.First(), defsPerNs.Key));
                        }
                    }

                    var doc = GenerateFor(summarizable, defsPerNs.Key);
                    SaveDoc(doc, GetFilePathOf(def, defsPerNs.Key));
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

        string GetNsOf(IDefination def)
        {
            string? result = def.Namespace;
            if (customDirectoryNames is not null && customDirectoryNames.TryGetValue(def.FullName, out string? customLibDir))
                result = customLibDir;
            return result ?? "global";
        }
    }

    public static Document GenerateFor(ICanSetAttr item, string? customNs)
    {
        string row = item switch
        {
            ClassDefSpan cls => GenerateForClass(cls, customNs),
            FuncDefSpan func => GenerateForFunc([func], customNs),
            AttributeDefSpan attr => GenerateForAttr(attr),
            _ => $"The document could not be generated (unexpected summarizable item: {item.GetType().Name})"
        };

        return new(row);
    }

    /// <summary>
    /// Generates one document for all of the overloads of a function.
    /// </summary>
    /// <param name="funcs">All overloads of a function.</param>
    private static string GenerateForFunc(IEnumerable<FuncDefSpan> funcs, string? customNs = null)
    {
        FuncDefSpan previewFunc =
            funcs.FirstOrDefault() ??
            throw new ArgumentException("The array must contain at least 1 function.", paramName: nameof(funcs));
        bool isCtor = previewFunc is ConstructorDefSpan;

        StringBuilder sb = new();

        // header
        if (previewFunc.Def is not { } definingClass)
        {
            WriteTitle(sb, previewFunc);
            WriteNamespace(sb, previewFunc);
        }
        else
        {
            string parentTitle =
                isCtor ?
                "Constructor Of" :
                $"{(previewFunc.Static ? "Static" : "Instance")} Function Of";

            if (isCtor)
                sb.AppendLine("# " + MD.Escape(definingClass.Name) + " Constructor");
            else
                sb.AppendLine("# " + MD.Escape($"{definingClass.Name}.{previewFunc.Name} (Function)"));
            sb.AppendLine($"**{parentTitle}:** [{definingClass.GetExpTypeName(false)}]({GetLinkOf(definingClass, customNs)})");
        }

        // overloads
        int overloadsCount = funcs.Count();
        sb.AppendLine();
        foreach (FuncDefSpan func in funcs.OrderBy(f => f.Args.Length))
        {
            sb.AppendLine("### " + MD.Escape(isCtor ? (ConstructorDefSpan.Keyword + func.GetParamsSignature()) : func.GetSignature(false)));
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
                    sb.AppendLine($"_This {(overloadsCount >= 2 ? "overload" : "function")} is parameterless._");
                    return;
                }

                const string NameCol = "Name", NullableCol = "Nullable", SummaryCol = "Description";

                MD.Table table = new(NameCol, NullableCol, SummaryCol);

                // add the functions rows. when there are any overloads, only pick the one with the fewest params,
                // and mention the number of existing overloads
                foreach (var param in func.Args)
                {
                    table.Add(NameCol, MD.Escape(param.Name));
                    table.Add(NullableCol, param.NotNull ? "No" : "Yes");
                    table.Add(SummaryCol, MD.Escape(param.GetSummary() ?? ""));
                }

                table.Write(sb);
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

    private static string GenerateForClass(ClassDefSpan cls, string? customNs)
    {
        StringBuilder sb = new();

        WriteTitle(sb, cls);
        WriteNamespace(sb, cls);
        WriteSummary(sb, cls);

        string? ctorLink =
            cls.Funcs.FirstOrDefault(f => f is ConstructorDefSpan { Static: false, Private: false } && !IsInternal(f)) is { } ctor ?
            GetLinkOf(ctor, customNs) :
            null;

        // members table
        sb.AppendLine();
        if (ctorLink is null)
            sb.AppendLine("## Constructors:");
        else
            sb.AppendLine($"## [Constructors]({ctorLink}):");
        WriteCtorsTable();
        sb.AppendLine();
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

            bool wasAny = false;

            // add the functions rows. when there are any overloads, only pick the one with the fewest params,
            // and mention the number of existing overloads
            foreach (var funcOverloads in cls.Funcs
                .Where(f => f.Static == statics && !f.Private && !IsInternal(f) && f is not ConstructorDefSpan)
                .OrderBy(f => f.Args.Length)
                .GroupBy(f => f.Name))
            {
                string fname =
                    funcOverloads.First().GetSignature(false) +
                    (funcOverloads.Count() is >= 2 and var cnt ? $" (+{cnt - 1} overloads)" : "");
                string link = GetLinkOf(funcOverloads.First(), customNs);

                table.Add(NameCol, $"[{FuncDefSpan.Keyword_Const} {fname}]({link})");
                table.Add(SummaryCol, MD.Escape(funcOverloads.First().GetSummary() ?? ""));
                wasAny = true;
            }

            // add the properties rows
            if (statics)
            {
                foreach (Variable prop in cls.Vars.Where(p => !p.Private && !IsInternal(p as ICanSetAttr)).OrderBy(p => p.Name))
                {
                    table.Add(NameCol, $"`{(prop.Const ? ConstWordSpan.Keyword : SetWordSpan.Keyword)} {prop.Name}`");
                    table.Add(SummaryCol, MD.Escape((prop as ICanSetAttr)?.GetSummary() ?? ""));
                    wasAny = true;
                }
            }
            else
            {
                foreach (Property prop in cls.Props.Where(p => !p.Private && !IsInternal(p)).OrderBy(p => p.Name))
                {
                    table.Add(NameCol, $"`{(prop.Const ? ConstWordSpan.Keyword : SetWordSpan.Keyword)} {prop.Name}`");
                    table.Add(SummaryCol, MD.Escape(prop.GetSummary() ?? ""));
                    wasAny = true;
                }
            }

            if (wasAny)
                table.Write(sb);
            else
                sb.AppendLine($"_This class does not define public {(statics ? "static" : "instance")} members._");
        }

        void WriteCtorsTable()
        {
            const string SignatureCol = "Signature", SummaryCol = "Summary";

            MD.Table table = new(SignatureCol, SummaryCol);

            // are there any ctors, even private ones?
            bool hasAny = cls.Funcs.Any(f => f is ConstructorDefSpan { Static: false });
            bool tableEmpty = true;

            if (hasAny)
            {
                foreach (var ctor in cls.Funcs
                    .OfType<ConstructorDefSpan>()
                    .Where(c => !c.Private && !IsInternal(c))
                    .OrderBy(c => c.Args.Length))
                {
                    table.Add(SignatureCol, '`' + ConstructorDefSpan.Keyword + ctor.GetParamsSignature() + '`');
                    table.Add(SummaryCol, ctor.GetSummary() ?? "");
                    tableEmpty = false;
                }
            }
            else
            {
                table.Add(SignatureCol, ConstructorDefSpan.Keyword + "()");
                table.Add(SummaryCol, "(Default constructor).");
                tableEmpty = false;
            }

            if (tableEmpty)
            {
                sb.Append("_This class does not define public constructors._");
            }
            else
            {
                table.Write(sb);
            }

            sb.AppendLine();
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
                sb.AppendLine("_This attribute is parameterless._");
                return;
            }

            const string NameCol = "Name", TypeCol = "Type";

            MD.Table table = new(NameCol, TypeCol);

            foreach (var param in attr.Params)
            {
                table.Add(NameCol, MD.Escape(param.Name));
                table.Add(TypeCol, '`' + param.GetPrintableTypeName() + '`');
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
        public static string Escape(string text, bool skipBacktics = true)
        {
            if (text.Length == 0)
                return text;

            const string specials = "\\*_{}[]()#+-.!";
            const string specialsWithBackstick = $"{specials}`";

            StringBuilder sb = new(text);

            int i = 0;
            bool insideCodeSnippet = false;
            foreach (char c in text)
            {
                if (skipBacktics)
                {
                    if (c == '`')
                        insideCodeSnippet = !insideCodeSnippet;
                }

                if (!insideCodeSnippet)
                {
                    if ((skipBacktics ? specials : specialsWithBackstick).Contains(c))
                    {
                        sb.Insert(i, '\\');
                        i++; // we must update the index to keep sync with the original string
                    }
                }
                i++;
            }

            return sb.ToString();
        }

        public class Table
        {
            private Dictionary<string, List<string>> Content { get; } = new();

            public void Add(string col, string value) =>
                Content[col].Add(value.Replace('\n', ' '));

            public int RowsCount => Content.Count >= 1 ? Content.First().Value.Count : 0;

            /// <summary>
            /// Inits a new table with the given column names.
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
                sb.AppendJoin('|', Content.Keys.Select(_ => "---------"));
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

    private static bool IsInternal(ICanSetAttr? taggable) => taggable?.HasTag(AttributeDefSpan.InternalAttr) is true;

    private static bool IsDefInternal(IDefination def) => IsInternal(def as ICanSetAttr);
}
