using Exp.Operations;
using Exp.Spans;
using System;
using System.Collections.Generic;

namespace Exp;

public partial class Interpreter
{
    internal Dictionary<IOperation, Span> OperationsSpanPair { get; } = [];
    private List<Span> readOps_codeRecord = null;

    internal IOperation[] ReadOperations(Span[]? spans, IVarSystem vs, out Span[] src, bool @throw = false, bool breakAfter1 = false)
    {
        bool deleteRecord = readOps_codeRecord == null;
        readOps_codeRecord ??= [];

        IOperation? prevOperation = null;
        List<IOperation> operations = [];

        void action()
        {
            while (ReadWord() is WordSpan word)
            {
                lastSpan = word;
                IOperation operation;
                if (word is IfConditionSpan @if)
                {
                    // it's an if condition
                    var stmt = new IfStatement(this, @if, ReadReadingOperation(@if.Condition), ReadOperations(@if.InnerSource, @if));

                    // check else statement
                    if (Spoiler() is ElseConditionSpan)
                    {
                        var els = Read<ElseConditionSpan>();
                        stmt.Else = new ElseStatement(this, els, ReadOperations(els.InnerSource, els));
                    }

                    operation = stmt;
                }
                else if (word is ElseConditionSpan @else)
                {
                    Error("Else statement must follow an if statement.");
                    operation = Operation.Error;
                }
                else if (word is ILoopContext loop)
                {
                    // it's a loop
                    Variable counter = null;
                    if (loop.Counter != null)
                        loop.Vars.Add(counter = new(loop.Counter, 0d.ToExp(), loop as Span, cons: true));

                    if (loop is WhileConditionSpan @while)
                        operation = new WhileStatement(@while, ReadReadingOperation(@while.Condition), ReadOperations(@while.InnerSource, @while), counter);
                    else if (loop is ForLoopSpan @for)
                    {
                        IOperation[] init = ReadOperations(@for.InitExe, @for), step = ReadOperations(@for.StepExe, @for);
                        if (step.Length == 1 && step[0] is VariablesDeclaration)
                            Error($"Variable declaration as the iteration statement of a {ForLoopSpan.ItemName} is forbidden.");
                        if (init.Length >= 2)
                            Error("Init code of a for loop can only contain 1 operation.");
                        if (step.Length >= 2)
                            Error("Step code of a for loop can only contain 1 operation.");
                        ErrIfInvalidOp(init.FirstOrDefault(), "init statement");
                        ErrIfInvalidOp(step.FirstOrDefault(), "iteration statement");
                        void ErrIfInvalidOp(IOperation? op, string name)
                        {
                            if (op is null) return;
                            if (!(op is PointingOrFuncCall or VariablesDeclaration or Assignment))
                                Error("Only function call or variable assignment is allowed as the " + name + " of a for loop.", @for);
                        }
                        operation = new ForStatement(@for, init.FirstOrNull(), ReadReadingOperation(@for.Condition), step.FirstOrNull(), ReadOperations(@for.InnerSource, @for), counter);
                    }
                    else if (loop is ForEachLoopSpan fe)
                    {
                        var var = new Variable(fe.VarName, null, fe, cons: fe.ConstVar);
                        fe.Vars.Add(var);
                        operation = new ForeachStatement(fe, var, ReadReadingOperation(fe.ArrReadText), ReadOperations(fe.InnerSource, fe), counter);
                    }
                    else if (loop is RangeLoopSpan range)
                    {
                        var var = new Variable(range.VarName, null, range, cons: range.ConstVar);
                        range.Vars.Add(var);
                        var fromOp = range.FromReadText == null ? null : ReadReadingOperation(range.FromReadText);
                        operation = new RangeLoopStatement(range, var, fromOp, ReadReadingOperation(range.ToReadText), ReadOperations(range.InnerSource, range), counter);
                    }
                    else
                        throw new Exception("Unexpected loop type.");
                }
                else if (word is BreakWordSpan or ContinueWordSpan)
                {
                    // check if the next word is a loop's ID. find the right loop anyway
                    var next = Spoiler();
                    ILoopContext? chosenLoop = null;
                    var span = word.Container;

                    var id = next?.FullText;

                    while (span is Span container)
                    {
                        if (container is ILoopContext loop1)
                        {
                            if (loop1.Id == id)
                            {
                                ReadSpan(); // bc the ID reading was with Spoiler()
                                chosenLoop = loop1;
                                break;
                            }
                            chosenLoop ??= loop1;
                        }
                        span = span.Container;
                    }


                    if (chosenLoop == null)
                        Error("No enclosing loop out of which to break or continue (or given loop's ID was not found).");

                    // create the operation
                    if (word is BreakWordSpan bword)
                        operation = new BreakStatement(bword, chosenLoop);
                    else
                        operation = new ContinueStatement(word as ContinueWordSpan, chosenLoop);
                }
                else if (word is ReturnWordSpan ret)
                {
                    // find the func
                    FuncDefSpan func = null;
                    Span span = word.Container;
                    while (true)
                    {
                        if (span is FuncDefSpan fn)
                        {
                            func = fn;
                            break;
                        }
                        if (span == null)
                        {
                            Error("No enclosing function out of which to return.", ret);
                            break;
                        }
                        span = span.Container;
                    }

                    operation = new ReturnStatement(func, ReadReadingOperation(), ret);
                }
                else if (word is TryWordSpan trw)
                {
                    var tryBody = ReadOperations(trw.InnerSource, trw);
                    CatchStatement catc = null;
                    FinallyStatement finaly = null;

                    CatchWordSpan cw = trw.Catch;
                    FinallyWordSpan fw = trw.Finally;

                    if (cw?.VarName != null)
                        cw.Vars.Add(new Variable(cw.VarName, null, null));

                    if (cw != null)
                    {
                        IReadingOperation? readWhen = null;
                        if (cw.When?.Condition != null)
                            readWhen = ReadReadingOperation(cw.When.Condition);
                        catc = new CatchStatement(ReadOperations(cw.InnerSource, cw), readWhen, cw);
                    }
                    if (fw != null)
                    {
                        finaly = new FinallyStatement(ReadOperations(fw.InnerSource, fw), fw);
                    }

                    operation = new TryStatement(trw, tryBody, catc, finaly);
                }
                else if (word is ThrowWordSpan throwWord)
                {
                    operation = new Throwing(ReadReadingOperation(), throwWord);
                }
                else if (word is SetWordSpan or ConstWordSpan)
                {
                    // it's a variable declaration
                    Dictionary<string, IReadingOperation> decs = [];
                    while (true)
                    {
                        string? name = ReadWord()?.Text;
                        ValidateLocalNameLegallity(name, vs, errLocMark: word);
                        if (name is null)
                        {
                            operation = Operation.Error;
                            goto GetOutOfCaseVarDec;
                        }
                        var next = Spoiler();
                        IReadingOperation? val = null;
                        if (next is SetSymbolSpan)
                        {
                            ReadSpan();
                            val = ReadReadingOperation();
                            next = Spoiler();
                        }

                        if (!decs.TryAdd(name, val))
                            Error($"Duplicate variable declaration '{name}'.");

                        if (next is CommaSpan)
                        {
                            ReadSpan();
                            continue;
                        }
                        break;
                    }

                    Dictionary<Variable, IReadingOperation> vars = [];
                    foreach (var var in decs)
                    {
                        var v = new Variable(var.Key, null, word, cons: word is ConstWordSpan);
                        vs.Vars.Add(v);
                        vars.Add(v, var.Value);
                    }

                    operation = new VariablesDeclaration(vars);
                GetOutOfCaseVarDec:;
                }
                else if (word is PrintWordSpan)
                {
                    var val = ReadReadingOperation();
                    operation = Operation.Custom(() => Print(val?.Read()?.ToString() ?? "NULL"));
                }
                else if (word is FuncDefSpan func && vs is IContext)
                {
                    // if a function is declared inside a context, create it as function pointer
                    func.Operations = ReadOperations(func.InnerSource, func);
                    ValidateLocalNameLegallity(func.Name, vs, func.Args.Length, func);

                    // this way we get FuncPntr with Instance property set:
                    PointingOrFuncCall funcPntrReader = GetPointingOrFuncCallForLocalFunc(func);

                    if (func.Container is not null)
                        FindParentContext<FuncDefSpan>(func.Container)?.LocalFuncs.Add(func);

                    // functions are created with Static = true by default
                    if (func.IsDeclaredInsideInstanceFunc(out var _))
                        func.Static = false;

                    // create a VariableDeclaration operation for the FuncPntr
                    Variable pointer = new(func.Name, null, func, false, true);
                    func.Name = $"localfunc{localFuncsCounter++}.{func.Name}";
                    vs.Vars.Add(pointer);
                    operation = new VariablesDeclaration(new() { [pointer] = funcPntrReader });
                }
                //else if (word.GetType().Name != "WordSpan") { operation = Operation.Custom(() => { }); }
                else if (word is IDefination or NamespaceWordSpan or UsingWordSpan or ExternClassDefSpan)
                    continue;
                else
                {
                    // first word is a named item, so it'll be an assignment or function call
                    var pointingOrFuncCall = ReadPointingOrFuncCall(out bool isCall, isOp: true, word);

                    if (pointingOrFuncCall == null) // error was occoured and is already logged
                        operation = Operation.Error;
                    else
                    {
                        if (!isCall)
                        {
                            var spoiler = Spoiler();
                            if (spoiler is OperatorSpan { Action: true } opertor) // then it's an assignment
                            {
                                // check if the variable is a known constant, so we can make an error already at build time
                                bool isConstPropPntr = IsConstPropPntr(pointingOrFuncCall, vs, opertor, out var funcctx, out bool hasInitializer);
                                if (isConstPropPntr)
                                {
                                    if (funcctx is not ConstructorDefSpan)
                                        Error("The value of a constant property can only be set from within a constructor of the defining class.", opertor);
                                    else if (hasInitializer)
                                        Error("Constant properties with initializers cannot be set anywhere else.", opertor);
                                }
                                else if (pointingOrFuncCall.Next == null && pointingOrFuncCall.Known is Variable { Const: true } var)
                                    Error($"This variable ('{pointingOrFuncCall.Name}') is marked as constant and cannot be reset.", spoiler);

                                // create the operation
                                ReadSpan();
                                var right = opertor.TwoSides ? ReadReadingOperation() : null;
                                operation = isConstPropPntr ?
                                    new Assignment.SkippingConstant(pointingOrFuncCall, opertor, right) :
                                    new Assignment(pointingOrFuncCall, opertor, right);
                            }
                            else
                            {
                                Error($"An action operator was expected, but {spoiler} was read.");
                                operation = Operation.Error;
                            }
                        }
                        else
                        {
                            // it's a function call

                            // try finding some invalid states
                            if (pointingOrFuncCall.KnownFunc is { } kfunc)
                            {
                                // error if it's a read-only function
                                if (pointingOrFuncCall.Next == null && kfunc.ReadOnly == true)
                                    Error($"The value returned by {pointingOrFuncCall.KnownFunc?.GetExpTypeName(false)} must be used because it's marked as read-only.");

                                // error if a null literal is passed as an argument to a non-nullable paramerter
                                IReadingOperation[]? args = pointingOrFuncCall.ArgLists.FirstOrDefault();
                                if (args != null)
                                    ErrorIfLiteralNullPassedToNonNullableParam(kfunc, args, word);
                            }
                            // it's not a known function; if it's not a known function *pointer* as well,
                            // and it's the first node in the expression, then what is it? it's an error!
                            else if (pointingOrFuncCall.Next == null && pointingOrFuncCall.Known == null)
                            {
                                // if it's an instance property name, it can still be a function pointer, but .Known would be false
                                ClassDefSpan? cls = FindParentContext<FuncDefSpan>(word)?.DefinedAt;
                                if (cls?.Props.Any(p => p.Name == pointingOrFuncCall.Name) is not true)
                                    Error($"Unknown function {pointingOrFuncCall.Name}(..{pointingOrFuncCall.ArgLists.FirstOrDefault()?.Length.ToString() ?? "?"})", word);
                            }
                            operation = new Invocation(pointingOrFuncCall);
                        }
                    }
                }

                OperationsSpanPair.Add(operation, word);

                operations.Add(operation);
                prevOperation = operation;

                if (breakAfter1)
                    break;
            }
        }


        if (spans != null)
            SwitchSpans(spans, action);
        else
            action();

        // delete spans which are children of other spans in the record
        foreach (var span in readOps_codeRecord.ToArray())
        {
            if (span is IContext context)
                readOps_codeRecord.RemoveAll(s => context.InnerSource.Contains(s));
            if (span is ConditionSpan condition)
                readOps_codeRecord.RemoveAll(s => condition.Condition.Contains(s));
            if (span is CatchWordSpan catc)
                readOps_codeRecord.RemoveAll(s => false);
            if (span is WhenWordSpan when)
                readOps_codeRecord.RemoveAll(s => when.Condition.Contains(s));
        }
        src = [.. readOps_codeRecord];

        if (deleteRecord)
            readOps_codeRecord = null;

        return operations.ToArray();
    }

    internal IOperation[] ReadOperations(Span[]? spans, IVarSystem vs, bool @throw = false) =>
        ReadOperations(spans, vs, out var _, @throw);

    private IOperation ReadOperation(Span[]? spans, IVarSystem vs, out Span[] src)
    {
        var ops = ReadOperations(spans, vs, out src, breakAfter1: true);

        if (ops == null || ops.Length == 0 || ops.Length >= 2)
        {
            Error($"1 Operation was expected, but {ops?.Length ?? 0} read.");
            return new Throwing(ConstValueReadingOperation.For("Execution reached a syntax error.".ToExpString()), spans?.LastOrDefault());
        }
        return ops[0];
    }

    private bool IsConstPropPntr(PointingOrFuncCall pnt, IVarSystem vs, Span mark, out FuncDefSpan? funcctx, out bool hasInitializer)
    {
        hasInitializer = false;

        // return if it's not inside a class func
        ClassDefSpan? cls = null;
        funcctx = FindParentContext<FuncDefSpan>(mark);
        if (funcctx is not null)
        {
            cls = funcctx.DefinedAt;
        }
        if (cls is null)
            return false;

        if (funcctx is { Static: false })
        {
            // check if it's setting a constant instance property
            if (pnt.Name == ThisWordSpan.Keyword)
            {
                if (pnt.Next is null) return false;
                pnt = pnt.Next;
            }

            if (pnt.Known is null && pnt.Next is null && cls.Props.Any(p => p.Const && p.Name == pnt.Name))
                return true;
        }
        else
        {
            // check if it's setting a constant static property
            if
            (
                pnt.Next is null &&
                pnt.Known is ClassStaticVar { Const: true } prop &&
                cls.Vars.Contains(prop)
            )
            {
                hasInitializer = prop.InitValueCode is { Length: >= 1 };
                return true;
            }
        }

        return false;
    }
}
