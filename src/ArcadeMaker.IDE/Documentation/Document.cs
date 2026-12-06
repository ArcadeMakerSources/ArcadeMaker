using System;
using System.Collections.Generic;
using System.Text;
using Exp;
using Exp.Spans;

namespace ArcadeMaker.IDE.Documentation;

class Document
{
    public string Row { get; private set; }

    public static Document GenerateFor(ICanSetAttr item)
    {
        Document doc = new();

        doc.Row = item switch
        {
            ClassDefSpan cls => GenerateForClass(cls)
        };

        return doc;
    }

    private record ClassMembersTableRow(string Name, string Summary);

    private static string GenerateForClass(ClassDefSpan cls)
    {
        StringBuilder sb = new();

        WriteTitle(sb, cls);
        WriteSummary(sb, cls);

        // members table
        sb.AppendLine();
        sb.AppendLine("## Members:");
        WriteMembersTable();

        return sb.ToString();

        void WriteMembersTable()
        {
            const string NameCol = "Name", SummaryCol = "Summary";

            MD.Table<ClassMembersTableRow> table = new([NameCol, SummaryCol]);

            List<string> members = [], summaries = [];

            // add the functions rows. when there are any overloads, only pick the one with the fewest params,
            // and mention the number of existing overloads
            foreach (var funcOverloads in cls.Funcs.OrderBy(f => f.Args.Length).GroupBy(f => f.Name))
            {
                table.Content[NameCol].Add(new(
                    funcOverloads.Key + (funcOverloads.Count() is >= 2 and var cnt ? $" (+{cnt} overloads)": ""),
                    funcOverloads.First().GetSummary() ?? ""));
            }
        }
    }

    private static void WriteTitle(StringBuilder sb, ICanSetAttr item)
    {
        sb.AppendLine("# " + item.GetExpTypeName(false));
    }

    private static void WriteSummary(StringBuilder sb, ICanSetAttr item)
    {
        sb.AppendLine(item.GetSummary());
    }

    private static class MD
    {
        public class Table<TRow>
        {
            public Dictionary<string, List<TRow>> Content { get; } = new();

            public Table(IEnumerable<string> cols)
            {
                foreach (string col in cols)
                    Content.Add(col, []);
            }
        };
    }
}
