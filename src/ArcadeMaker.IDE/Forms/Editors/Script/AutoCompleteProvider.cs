using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using ArcadeMaker.Core.ExpSrc;
using ArcadeMaker.Core.Models;
using ArcadeMaker.IDE.Debugging;
using ArcadeMaker.IDE.Items;
using Exp;
using Exp.Spans;

namespace ArcadeMaker.IDE.Forms.Editors.Script;

class AutoCompleteProvider
{
    private readonly SpansTextBox2 _doc;
    private readonly GameObject? _gameObject;
    private readonly HashSet<string> _usings = [];

    // all engine funcs and properties:
    private static readonly List<AutoCompleteSuggestion> _engineStaticFuncsSuggestions =
    [..
        Core.ExpSrc.ExpSrc.AllExternFuncsAndProperties
            .Where(extrn => extrn is ExternEngineFunc { Static: true })
            .Select(extrn => new AutoCompleteSuggestion(extrn)).ToArray()
    ];
    private static readonly List<AutoCompleteSuggestion> _engineInstMembersSuggestions =
    [..
        Core.ExpSrc.ExpSrc.AllExternFuncsAndProperties
            .Where(extrn => extrn is ExternEngineProperty or ExternEngineFunc { Static: false })
            .Select(extrn => new AutoCompleteSuggestion(extrn)).ToArray()
    ];
    private static readonly ObjectModel _gameObjectModel = new("GameObject", null, [], []);

    static AutoCompleteProvider()
    {
        Debugging.Debug.OnDebugBuild += AddInstanceFuncsToPreviewGameObjectModel;

        static void AddInstanceFuncsToPreviewGameObjectModel(object? s, HashSet<ProjectError> _)
        {
            if (ExpSrc.GameObjectInstanceFuncs is null)
                return;

            Debug.OnDebugBuild -= AddInstanceFuncsToPreviewGameObjectModel;

            FuncDefSpan[] funcs = new FuncDefSpan[ExpSrc.GameObjectInstanceFuncs.Sum(info => info.Overloads.Length)];
            int i = -1;
            foreach (ExternFunc info in ExpSrc.GameObjectInstanceFuncs)
            {
                foreach (var overload in info.Overloads)
                {
                    i++;

                    var @params = overload.ParamsAndSummaries
                        .Select(pas =>
                        {
                            ArgumentSpan param = new(pas.Key.name, !pas.Key.nullable);
                            param.SetSummary(pas.Value);
                            return param;
                        });

                    FuncDefSpan func = funcs[i] = new(info.Name, [.. @params], [], _gameObjectModel.Class)
                    {
                        ProvenType = info.ReturnType
                    };
                    func.SetSummary(overload.Summary);
                }
            }

            _gameObjectModel.Class.Funcs = _gameObjectModel.Class.Funcs.Concat(funcs).ToArray();
        }
    }

    public AutoCompleteProvider(SpansTextBox2 document, GameObject? gameObject)
    {
        _doc = document;
        _gameObject = gameObject;
    }

    private void UpdateUsings()
    {
        _usings.Clear();
        _usings.AddRange(ArcadeMaker.Core.ExpSrc.ExpSrc.GlobalUsings);
        ScriptDocument doc = ScriptDocument.FromCode(_doc.Spans.ToArray(), "futile");
        if (doc.Namespace is not null)
            _usings.Add(doc.Namespace);
        else
            _usings.Add(ExpSrc.GameNamespace);
        _usings.AddRange(doc.Usings);
    }

    public IEnumerable<AutoCompleteSuggestion> GetSuggestions(int cursor, InterpreterState interpreter)
    {
        TextSpan[] spans = _doc.Spans.ToArray();
        IEnumerable<AutoCompleteSuggestion> suggestions = [];

        List<TextSpan> expr = ReadExprBeforeCaret(spans, cursor);

        UpdateUsings();
        suggestions = FindAllPossibilities(expr, interpreter);

        return suggestions.OrderBy(s => s.DisplayText);
    }

    private List<TextSpan> ReadExprBeforeCaret(TextSpan[] spans, int cursor)
    {
        List<TextSpan> exprSpans = [];

        int spanIndex = GetSpanIndex(spans, cursor);
        bool startsOnDot = spans.ElementAtOrDefault(spanIndex) is { type: SpanType.DotCom, text: "." };
        if (!startsOnDot)
            spanIndex--;
        bool end = false, prevWasWord = true;
        for (; !end && spanIndex >= 0; spanIndex--)
        {
            TextSpan span = spans[spanIndex];


            // skip non-code spans (spaces and comments)
            if (span.type is SpanType.Comment or SpanType.MultiLineComment or SpanType.Space)
                continue;

            // arg list
            else if (span is { type: SpanType.Brace, text: ")" })
            {
                if (prevWasWord || ReadArgList(spanIndex, out int openerIndex) is not { } ls)
                    break;
                else
                    exprSpans.InsertRange(0, ls);
                spanIndex = openerIndex;
                continue;
            }

            // "new" keyword -> read & break
            else if (span.type == SpanType.Normal && span.text == InstInitSpan.Keyword)
                end = true;

            // @ -> read & break
            else if (span.type == SpanType.Tag)
            {
                if (!prevWasWord)
                    break;
                end = true;
            }

            // question mark -> read
            else if (span is { type: SpanType.Symbol, text: "?" })
            {
                if (prevWasWord)
                    break;
            }

            else if (span is { type: SpanType.DotCom, text: "." })
            {
                if (prevWasWord)
                    prevWasWord = false;
                else
                    break;
            }

            // :: -> read
            else if (span is { type: SpanType.DotCom, text: NamespaceSpecificationSpan.Symbol_Const })
            {
                if (!prevWasWord)
                    break;
                prevWasWord = false;
            }

            // non-keyword word -> read
            else if (span.type is SpanType.Normal)
            {
                if (prevWasWord || Filter.Keywords.Except([ThisWordSpan.Keyword_Const]).Contains(span.text))
                    break;
                prevWasWord = true;
            }

            else break;

            exprSpans.Insert(0, span);
        }

        // only reads the brackets and the commas of the list, so "(1, true, null)" becomes "(,,,)"*.
        // returns null for endless lists.
        // *on the first arg a futile comma is added, bc it's not prepended by a comma
        List<TextSpan>? ReadArgList(int listEnd, out int openerIndex)
        {
            openerIndex = -1;
            List<TextSpan> onlyBraketsAndCommas = [spans[listEnd]];
            int openers = 1, arrayOpeners = 0, bodyOpeners = 0;
            bool firstArg = true;
            for (int i = listEnd - 1; i >= 0; i--)
            {
                if (spans[i] is { type: SpanType.Brace, text: "(" } opener)
                {
                    if (--openers == 0)
                    {
                        openerIndex = i;
                        onlyBraketsAndCommas.Insert(0, opener);
                        return onlyBraketsAndCommas;
                    }
                }

                if (firstArg && spans[i].type is not SpanType.Space and not SpanType.Comment and not SpanType.MultiLineComment)
                {
                    // because when 1 argument is passed there are no commas, we'll add a futile comma for the first arg
                    firstArg = false;
                    onlyBraketsAndCommas.Insert(0, new(-1) { type = SpanType.DotCom, text = "," });
                }

                if (spans[i] is { type: SpanType.Brace } brace)
                {
                    if (brace.text == ")")
                        openers++;
                    else if (brace.text == "]")
                        arrayOpeners++;
                    else if (brace.text == "[")
                        arrayOpeners--;
                    else if (brace.text == "}")
                        bodyOpeners++;
                    else if (brace.text == "{")
                        bodyOpeners--;
                }
                else if (openers == 1 && arrayOpeners <= 0 && bodyOpeners <= 0 && spans[i] is { type: SpanType.DotCom, text: "," } comma)
                {
                    onlyBraketsAndCommas.Insert(0, comma);
                }
            }

            return null;
        }

        return exprSpans;
    }

    private IEnumerable<AutoCompleteSuggestion> FindAllPossibilities(List<TextSpan> expr, InterpreterState interpreter)
    {
        if (expr.Count == 0)
            return GetSuggestionsForEmptyExpr(interpreter);

        string? nsFilter = null;

        // ns:: ...
        if (expr.Count == 2 && expr[0] is { type: SpanType.Normal } nsSpec && expr[1] is { type: SpanType.DotCom, text: NamespaceSpecificationSpan.Symbol_Const })
        {
            bool isEngineNs = nsSpec.text == ExpSrc.EngineNamespace;
            var q = DiscludeFuncOverloads(interpreter.Definations.DiscludeInternalsAndPrivates().Where(d => d.Namespace == nsSpec.text), d => false, out var funcs, isEngineNs, false)
                .Select(DefToSug).AppendRange(funcs);
            return q;
        }

        // new ...
        else if (expr[0] is { type: SpanType.Normal } word && word.text == InstInitSpan.Keyword)
        {
            // check for ns filter
            if (expr.Count == 3 && expr[1].type is SpanType.Normal && expr[2] is { type: SpanType.DotCom, text: NamespaceSpecificationSpan.Symbol_Const }) // new ns ::
            {
                nsFilter = expr[1].text;
            }

            // skip invalid "new" expressions
            else if (expr.Count >= 2)
            {
                return [];
            }
            
            // prepare the query
            IEnumerable<ClassDefSpan> classes = interpreter.Definations
                .OfType<ClassDefSpan>()
                .DiscludeInternalsAndPrivates();
            if (nsFilter is not null)
                classes = classes.Where(c => c.Namespace == nsFilter);
            IEnumerable<ConstructorDefSpan> ctors = classes
                .SelectMany(cls => cls.Funcs.OfType<ConstructorDefSpan>().Where(ctor => !ctor.Static))
                .DiscludeInternalsAndPrivates();

            var sugs = GetOverloadsWithFewestParams(ctors, insertNs: ctor => nsFilter is null && ctor.Def?.Namespace is { } ns && !_usings.Contains(ns));
            if (nsFilter is null)
                sugs = sugs.AppendRange(GetNamespacesSuggestions(interpreter));
            return sugs;
        }
        else if (expr[0] is { type: SpanType.Tag })
        {
            // check for ns filter
            if (expr.Count == 3 && expr[1].type is SpanType.Normal && expr[2] is { type: SpanType.DotCom, text: NamespaceSpecificationSpan.Symbol_Const })
                nsFilter = expr[1].text;
            else if (expr.Count != 1)
                return [];

            IEnumerable<AttributeDefSpan> src =
                interpreter.Definations.OfType<AttributeDefSpan>().DiscludeInternalsAndPrivates();

            if (nsFilter is not null)
                src = src.Where(a => a.Namespace == nsFilter);

            return src.Select(a => DefToSug(a, nsFilter is null && a.Namespace is { } ns && !_usings.Contains(ns)));
        }
        else
        {
            // an expression that ends with .
            if (expr[0] is { type: SpanType.Normal } i0span && expr.Last() is { type: SpanType.DotCom, text: "." })
            {
            //    // parse full class name
            //    string clsName;
            //    if (expr.Count == 2)
            //        clsName = i0span.text;
            //    else if (expr.Count == 4 && expr[1] is { type: SpanType.DotCom, text: NamespaceSpecificationSpan.Symbol_Const } && expr[2] is { type: SpanType.Normal } clsNameSpan)
            //    {
            //        nsFilter = i0span.text;
            //        clsName = clsNameSpan.text;
            //    }
            //    else goto EndIf;

            //    // check if it's a known class name
            //    IDefination? clsdef = null;
            //    if (nsFilter is not null)
            //    {
            //        clsdef = interpreter.GetDef(nsFilter, clsName);
            //    }
            //    else
            //    {
            //        IEnumerable<IDefination> matchingDefs = GetUsedDefsByName(clsName, interpreter);
            //        int count = matchingDefs.Count();

            //        if (count != 1)
            //        {
            //            // it is an unknown def / ambigous error, do not suggest anything
            //            return [];
            //        }

            //        clsdef = matchingDefs.First();
            //    }

            //    if (clsdef is not ClassDefSpan cls)
            //        return [];

            //    return cls.Vars.DiscludeInternalsAndPrivates()
            //        .Select(p => ClassMemberToSug((IClassMember)p, cls))
            //        .PrependRange(GetOverloadsWithFewestParams(cls.Funcs.DiscludeInternalsAndPrivates().Where(f => f is { Static: true } and not ConstructorDefSpan), insertNs => false));

            //EndIf:
                return GetSuggestionsForExpr(expr, interpreter);
            }
        }

        return [];
    }


    private IEnumerable<AutoCompleteSuggestion> GetSuggestionsForEmptyExpr(InterpreterState interpreter)
    {
        return
            // all namespaces
            GetNamespacesSuggestions(interpreter)

            // all definitions
            .AppendRange(DiscludeFuncOverloads(interpreter.Definations.DiscludeInternalsAndPrivates(), InsertNs, out var funcs, engineStatics: true, engineNonStatics: _gameObject is not null)
            .Select(d => DefToSug(d, InsertNs(d))))
            .AppendRange(funcs)

            // game object extra properties
            .AppendRange(_gameObject is null || _gameObjectModel?.Class is null ? [] : _gameObject.ExtraProperties.Select(p => ClassMemberToSug(new ClassStaticVar(p.Name, null, _gameObjectModel.Class, cons: p.Constant), _gameObjectModel.Class)))

            // all keywords
            .AppendRange(Filter.Keywords.Select(kw => new AutoCompleteSuggestion("", kw)
            { DisplayTextColor = AutoCompleteSuggestion.Colors.Keyword, Description = $"{kw} keyword" }));


        bool InsertNs(IDefination d) => d.Namespace is not null && !_usings.Contains(d.Namespace);
    }


    private IEnumerable<AutoCompleteSuggestion> GetSuggestionsForExpr(List<TextSpan> expr, InterpreterState interpreter)
    {
        int cursor = 0;

        // check ns filter
        string? nsFilter = expr.ElementAtOrDefault(1) is
            { type: SpanType.DotCom, text: NamespaceSpecificationSpan.Symbol_Const } ?
            expr[0].text : null;
        if (nsFilter is not null)
            cursor += 2;

        // get first def name
        string? nextName = expr.ElementAtOrDefault(cursor)?.text;
        if (nextName is null)
            return [];
        cursor++;

        IEnumerable<IClassMember> source = null!; // the source of funcs and props for the next node
        ClassDefSpan? srcCls = null; // the class that the source was taken from. null if it's it's a top level function
        bool first = true;

        // until the end of the expr, get the next source using the next name and the args count
        for (; cursor < expr.Count; cursor++)
        {
            int argsCount = CheckArgList(); // -1 if there's no list. advances "cursor"
            bool thereIsArgList = argsCount >= 0;

            if (first)
            {
                first = false;

                // if it's the first node:
                // if it's a class name, set the source to this class before continuing.
                // if it's a top level func, set the source to all top level funcs.
                IEnumerable<IDefination> possibleDefs = nsFilter is null ?
                        GetUsedDefsByName(nextName, interpreter) :
                        interpreter.Definations.Where(d => d.Namespace == nsFilter && d.Name == nextName);
                if (!thereIsArgList)
                {
                    if (nsFilter is null && nextName is Exp.Spans.ThisWordSpan.Keyword_Const)
                    {
                        if (_gameObject is not null)
                        {
                            source = GetSourceFromClass(_gameObjectModel.Class, false);
                            srcCls = _gameObjectModel.Class;
                            
                            if (++cursor >= expr.Count)
                                goto Return;
                        }
                        return [];
                    }
                    else if (possibleDefs.Count() == 1 && possibleDefs.First() is ClassDefSpan cls)
                    {
                        source = GetSourceFromClass(cls, true);
                        srcCls = cls;

                        if (expr.ElementAtOrDefault(cursor) is not { type: SpanType.DotCom, text: "." })
                            return [];

                        if (++cursor >= expr.Count)
                            goto Return;

                        if (expr[cursor] is not { type: SpanType.Normal } memberName)
                            return [];
                        nextName = memberName.text;
                        cursor++;
                        argsCount = CheckArgList();
                        thereIsArgList = argsCount >= 0;
                    }
                    else return [];
                }
                else
                    source = possibleDefs.OfType<FuncDefSpan>();
            }

            IClassMember? member = source.FirstOrDefault(m => m.Name == nextName && (thereIsArgList ? (m is FuncDefSpan f && f.Args.Length == argsCount) : m is not FuncDefSpan));
            if (member is null)
                return [];

            if (srcCls?.ToString == member)
            {
                source = GetSourceFromClass(ClassDefSpan.ExpStringDef, statics: false);
                srcCls = ClassDefSpan.ExpStringDef;
            }
            else if (member.ProvenType is ObjectReturnValue type)
            {
                source = GetSourceFromClass(type.Def, statics: false);
                srcCls = type.Def;
            }
            else if (member.ProvenType == ExpSrc.GameObjectTypeInfo)
            {
                ClassDefSpan cls = _gameObjectModel.Class;
                source = GetSourceFromClass(cls, statics: false);
                srcCls = cls;
            }
            else
            {
                return [];
            }

            if (expr.ElementAtOrDefault(cursor) is { type: SpanType.Symbol, text: "?" })
                cursor++;
            if (expr.ElementAtOrDefault(cursor) is not { type: SpanType.DotCom, text: "." })
                return [];
            cursor++;
            if (cursor >= expr.Count)
                break;
            if (expr.ElementAtOrDefault(cursor) is { type: SpanType.Normal } word)
                nextName = word.text;
            else
                return [];
        }

    Return:
        return GetOverloadsWithFewestParams(source.OfType<FuncDefSpan>(), _ => false)
            .AppendRange(source.Where(m => m is not FuncDefSpan)
            .DiscludeInternalsAndPrivates()
            .Select(m => ClassMemberToSug(m, srcCls!)));

        // if an arg list begins at "cursor", returns the args count & moves "cursor" to after the list closer.
        // otherwise, returns -1
        int CheckArgList()
        {
            if (expr[cursor] is not { type: SpanType.Brace, text: "(" })
                return -1;

            int argsCount = 0;
            for (int i = cursor + 1; i < expr.Count; i++)
            {
                if (expr[i] is { type: SpanType.DotCom, text: "," })
                    argsCount++;
                else if (expr[i] is { type: SpanType.Brace, text: ")" })
                {
                    cursor = i + 1;
                    return argsCount;
                }
                else break;
            }

            return -1;
        }

        IEnumerable<IClassMember> GetSourceFromClass(ClassDefSpan cls, bool statics)
        {
            var q = 
            (statics ? cls.Vars.OfType<IClassMember>() : cls.Props)
            .AppendRange(cls.Funcs.Where(f => f.Static == statics && f is not ConstructorDefSpan)).DiscludeInternalsAndPrivates();
            
            if (cls == _gameObjectModel.Class && !statics && _gameObject is not null)
            {
                q = q.Concat(_gameObject.ExtraProperties.Select(p => new ClassStaticVar(p.Name, null, _gameObjectModel.Class, cons: p.Constant)));
            }

            return q;
        }
    }

    private IEnumerable<IDefination> GetUsedDefs(InterpreterState interpreter) =>
        interpreter.Definations.DiscludeInternalsAndPrivates().Where(d => d.Namespace is null || _usings.Contains(d.Namespace));
    private IEnumerable<IDefination> GetUsedDefsByName(string name, InterpreterState interpreter) =>
        GetUsedDefs(interpreter).Where(d => d.Name == name);
        
    private static int GetSpanIndex(TextSpan[] spans, int cursor)
    {
        int i = 0, spanIndex = 0;
        foreach (TextSpan span in spans)
        {
            i += span.text.Length;
            if (i > cursor)
                break;
            spanIndex++;
        }
        return spanIndex;
    }

    private static IEnumerable<AutoCompleteSuggestion> GetNamespacesSuggestions(InterpreterState interpreter) =>
        interpreter.AllNamespaces.Select(ns => new AutoCompleteSuggestion("", ns)
        { Description = NamespaceWordSpan.Keyword + " " + ns });

    private static AutoCompleteSuggestion DefToSug(IDefination def) => DefToSug(def, false);

    private static AutoCompleteSuggestion DefToSug(IDefination def, bool insertNs, string?[]? overloadsDescriptions = null)
    {
        Color col = def switch
        {
            ClassDefSpan or ExternClassDefSpan or ConstructorDefSpan => AutoCompleteSuggestion.Colors.Class,
            FuncDefSpan => AutoCompleteSuggestion.Colors.Func,
            AttributeDefSpan => AutoCompleteSuggestion.Colors.Attr,
            _ => AutoCompleteSuggestion.Colors.Prop,
        };

        string displayText = def.Name;
        string? ns = def.Namespace, insertionText = insertNs ? def.GetExpTypeName(false) : def.Name;
        int paramListStart = -1;
        if (def is FuncDefSpan fn)
        {
            ns = fn.Def?.Namespace ?? fn.Namespace;
            var asCtor = fn as ConstructorDefSpan;
            displayText = (asCtor?.Def?.Name ?? fn.Name);
            paramListStart = displayText.Length;
            displayText += fn.GetParamsSignature();
            insertionText =
                (insertNs && ns is not null ? ns + NamespaceSpecificationSpan.Symbol_Const : "") +
                (asCtor?.Def?.Name ?? fn.Name);
        }

        string? desc = def switch
        {
            FuncDefSpan func => GetDesc(func),

            AttributeDefSpan attr => GetDesc(attr),

            ClassDefSpan cls => GetDesc(cls),

            ExternClassDefSpan cls => GetDesc(cls),

            _ => def.GetExpTypeName(true)
        };

        return new((insertNs ? ns : null) ?? "", displayText, insertionText)
        {
            DisplayTextColor = col,
            Description = desc,
            OverloadsDescriptions = overloadsDescriptions,
            CharIndexToDiscludeTheSearchFrom = paramListStart
        };
    }

    private static AutoCompleteSuggestion ClassMemberToSug(IClassMember member, ClassDefSpan declaringClass)
    {
        if (member is FuncDefSpan fn)
            return DefToSug(fn);

        bool @const = (member as ClassStaticVar)?.Const ?? (member as Property)?.Const ??
            throw new ArgumentException($"Unexpected argument type: {member?.GetType().ToString() ?? "null"}.", nameof(member));

        return new("", member.Name)
        {
            DisplayTextColor = AutoCompleteSuggestion.Colors.Prop,
            Description = $"{(@const ? ConstWordSpan.Keyword : SetWordSpan.Keyword)} {declaringClass.GetExpTypeName(false)}.{member.Name}" + // example: var std::Bar.foo
                          (((ICanSetAttr)member).GetSummary() is { } sum && !string.IsNullOrWhiteSpace(sum) ? $"\n\n{sum}" : "") //                      Controls something terrible.
        };
    }

    private static IEnumerable<T> DiscludeFuncOverloads<T>(IEnumerable<T> src, Func<FuncDefSpan, bool> insertNs, out IEnumerable<AutoCompleteSuggestion> funcs, bool engineStatics, bool engineNonStatics)
    {
        funcs =
            GetOverloadsWithFewestParams(src.OfType<FuncDefSpan>().Where(f => f.Namespace != ExpSrc.EngineNamespace), insertNs);

        if (engineStatics)
            funcs = funcs.AppendRange(_engineStaticFuncsSuggestions);
        if (engineNonStatics)
            funcs = funcs.AppendRange(_engineInstMembersSuggestions);

        return src.Where(item => item is not FuncDefSpan);
    }

    /// <summary>
    /// Returns the overload with the fewest parameters count from each group of overloads.
    /// </summary>
    private static IEnumerable<AutoCompleteSuggestion> GetOverloadsWithFewestParams(IEnumerable<FuncDefSpan> src, Func<FuncDefSpan, bool> insertNs)
    {
        foreach (var nsGroup in src.DiscludeInternalsAndPrivates().OrderBy(f => f.Args.Length).GroupBy(f => f.Namespace))
        {
            foreach (var _overloads in nsGroup.GroupBy(f => f.Name))
            {
                var overloads = _overloads.ToArray();
                FuncDefSpan first = overloads[0];
                bool insertNsResult = insertNs(first);
                yield return DefToSug(first, insertNsResult, overloads.Length == 1 ? null : overloads.TakeLast(overloads.Length - 1).Select(GetDesc).ToArray());
            }
        }
    }

    private static string GetDesc(FuncDefSpan func)
    {
        StringBuilder sb = new();
        if (func is ConstructorDefSpan)
            sb.Append(func.Def!.GetExpTypeName(false) + '.' + ConstructorDefSpan.Keyword_Const + func.GetParamsSignature());
        else
            sb.Append(FuncDefSpan.Keyword_Const + ' ' + func.GetSignature(true));

        //if (func.Def?.Name is { } defname)
        //    sb.AppendJoin(null, defname, ".");
        //sb.AppendJoin(null, func.Name, func.GetParamsSignature());
        if (func.GetSummary() is { } sum && !string.IsNullOrWhiteSpace(sum))
            sb.AppendJoin(null, "\n\n", sum);
        if (func.Args.Length >= 1)
        {
            sb.Append("\n\nParameters:");
            foreach (var p in func.Args)
            {
                sb.AppendJoin(null, "\n   ", p.Name, p.NotNull ? "" : "?", ": ", p.GetSummary());
            }
        }

        return sb.ToString();
    }

    private static string GetDesc(AttributeDefSpan attr)
    {
        StringBuilder sb = GetDesc(attr, AttributeDefSpan.Keyword);

        sb.Append("\n\n");
        if (attr.Params.Length == 0)
        {
            sb.Append("This attribute is parameterless.");
        }
        else
        {
            sb.Append("Parameters:");
            foreach (var p in attr.Params)
                sb.Append("\n   ").Append(p.Name).Append(": ").Append(p.GetPrintableTypeName());
        }

        return sb.ToString();
    }

    private static string GetDesc(ClassDefSpan cls)
    {
        StringBuilder sb = GetDesc(cls, ClassDefSpan.Keyword);
        return sb.ToString();
    }

    private static string GetDesc(ExternClassDefSpan cls)
    {
        StringBuilder sb = GetDesc(cls, $"{ExternClassDefSpan.Keyword_Const} {ClassDefSpan.Const_Keyword}");
        return sb.ToString();
    }

    private static StringBuilder GetDesc(IDefination def, string prefix)
    {
        StringBuilder sb = new(prefix);

        sb.Append(' ').Append(def.GetExpTypeName(false));
        if ((def as ICanSetAttr)?.GetSummary() is { } sum && !string.IsNullOrWhiteSpace(sum))
            sb.Append("\n\n").Append(sum);

        return sb;
    }
}

readonly struct InterpreterState
{
    public ImmutableArray<IDefination> Definations { get; }

    public ImmutableHashSet<string> AllNamespaces { get; }

    public InterpreterState(Interpreter interpreter)
    {
        Definations = [.. interpreter.definations];
        AllNamespaces = [.. interpreter.AllNamespaces];
    }
}