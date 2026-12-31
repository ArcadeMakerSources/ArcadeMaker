using System;
using Exp.Operations;
using Exp.Spans;

namespace Exp.Analysis;

static class FuncAnalysis
{
    internal static Stack<FuncDefSpan> ProvingStack { get; } = [];
    
    public static ExpTypeInfo TryProvingReturnType(FuncDefSpan func)
    {
        if (ProvingStack.Contains(func))
            return null;
        
        ProvingStack.Push(func);
        try
        {
            return _TryProvingReturnType_(func) ?? ExpTypeInfo.Unknown;
        }
        finally
        {
            ProvingStack.Pop();
        }
    }
    
    private static ExpTypeInfo? _TryProvingReturnType_(FuncDefSpan func)
    {
        ExpTypeInfo? type = ExpTypeInfo.Void;

        var result = ScanContext(func.Operations);

        return result.alwaysReturns ? type : (result.mayReturn ? null : ExpTypeInfo.Void);


        (bool mayReturn, bool alwaysReturns) ScanContext(IEnumerable<IOperation> ops)
        {
            if (type is null)
                return (true, false);

            bool may = false;
            foreach (var op in ops)
            {
                if (op is ReturnStatement ret)
                {
                    var retType = ExprAnalysis.TryProvingExprType(func, ret.Expr, ret);
                    if (retType != ExpTypeInfo.Null)
                    {
                        if (type != ExpTypeInfo.Void && (retType?.Equals(type) is false))
                        {
                            retType = null;
                        }
                        type = retType;
                    }
                    return (true, true);
                }
                else if (op is IfStatement ifs)
                {
                    var ifResult = ScanContext(ifs.InnerOperations);
                    var elseResult = ifs.Else is null ? (mayReturn: false, alwaysReturns: false) : ScanContext(ifs.Else.InnerOperations);

                    may = ifResult.mayReturn || elseResult.mayReturn;
                    bool always =
                        ifResult.alwaysReturns &&
                        elseResult.alwaysReturns;
                    if (always)
                        return (true, true);
                }
                else if (op is TryStatement trys)
                {
                    var tryResult = ScanContext(trys.InnerOperations);

                    // if there is no catch / finally, then their:
                    // mayReturn: false, so that if the try doesn't return they won't change this state;
                    // alwaysReturns: true, so that if the try always returns they won't change that
                    var catchResult = trys.Catch is not { } catchs ? (mayReturn: false, alwaysReturns: true) : ScanContext(catchs.InnerOperations);
                    var finallyResult = trys.Finally is not { } finallys ? (mayReturn: false, alwaysReturns: true) : ScanContext(finallys.InnerOperations);

                    // note: we might decide to disallow returning from within a finally block in the future;
                    // anyway, it won't be harmful to trust it as allowed here
                    if (finallyResult.alwaysReturns)
                        return (true, true);

                    may = tryResult.mayReturn || catchResult.mayReturn || finallyResult.mayReturn;
                    bool always =
                        (trys.Finally is not null && finallyResult.alwaysReturns) ||
                        (tryResult.alwaysReturns &&
                        catchResult.alwaysReturns);
                    if (always)
                        return (true, true);
                }
                else if (op is OperationWithInnerSource body &&
                        (op is IConditionalStatement or ForeachStatement or RangeLoopStatement))
                {
                    may = ScanContext(body.InnerOperations).mayReturn;
                }
            }

            return (may, false);
        }
    }

    public static ExpTypeInfo? TryProvingLocalVarType(FuncDefSpan declaringFunc, Variable v, IOperation? at = null)
    {
        var declStmt = FindDeclarationStatement(declaringFunc.Operations, out var scope, out uint opIndex);
        if (declStmt is null)
            return null;

        ExpTypeInfo? type = ExpTypeInfo.Null;
        if (declStmt.VarInitPairs.TryGetValue(v, out var initExpr) && initExpr is not null)
            type = ExprAnalysis.TryProvingExprType(declaringFunc, initExpr, at);

        if (v.Const)
            return type;

        // scan every operation until "at" or the end of the function,
        // looking for assignments of "v". variables might also be mutated
        // in expressions with the ++ and -- operators, but fortunatly these
        // operators don't change the type of the values, so it's not interesting
        bool scannedLocalFuncs = false;
        Stack<(IOperation[] scope, uint opIndex)> stack = [];
        uint i = opIndex;
    ForLoop: for (; true; i++)
        {
        LoopStart:
            while (i >= scope.Length)
            {
                if (stack.Any())
                    (scope, i) = stack.Pop();
                else
                    break ForLoop;
            }


            var op = scope[i];

            if (op is OperationWithInnerSource innerScope)
            {
                stack.Push((scope, i + 1));
                scope = innerScope.InnerOperations;
                i = 0;

                if (op is IfStatement { Else: { } elses })
                    stack.Push((elses.InnerOperations, 0));
                else if (op is TryStatement trys)
                {
                    if (trys.Catch is { } catchs)
                        stack.Push((catchs.InnerOperations, 0));
                    if (trys.Finally is { } finallys)
                        stack.Push((finallys.InnerOperations, 0));
                }
                else if (op is ForStatement loop)
                {
                    if (loop.Init is { } initOp)
                        stack.Push(([initOp], 0));
                    if (loop.Step is { } stepOp)
                        stack.Push(([stepOp], 0));
                }

                goto LoopStart;
            }
            else if (op is Assignment { Pointing.Next: null } assign && assign.Pointing.KnownPointer == v)
            {
                if (assign.Operator is not SetSymbolSpan)
                    return null;

                var exprType = ExprAnalysis.TryProvingExprType(declaringFunc, assign.Expr, op);
                if (type != ExpTypeInfo.Null && (exprType?.Equals(type) is false))
                    return null;
                if (exprType != ExpTypeInfo.Null)
                    type = exprType;
            }
            else if (op == at)
                break ForLoop;
        }

        // scan any local func
        if (!scannedLocalFuncs)
        {
            scannedLocalFuncs = true;

            List<(IOperation[] scope, uint opIndex)> localfuncs = [];
            void CollectLocalFuncs(FuncDefSpan func)
            {
                foreach (FuncDefSpan local in func.LocalFuncs)
                {
                    localfuncs.Add((local.Operations, 0u));
                    CollectLocalFuncs(local);
                }
            }
            CollectLocalFuncs(declaringFunc);
            if (localfuncs.Count >= 1)
            {
                stack.Clear();
                i = (uint)scope.Length; // so it will scan the stack
                foreach (var lf in localfuncs)
                    stack.Push(lf);
                goto ForLoop;
            }
        }

        return type;

        VariablesDeclaration? FindDeclarationStatement(IOperation[] ops, out IOperation[] scope, out uint opIndex)
        {
            var _scope = scope = ops;
            var _opIndex = opIndex = 0;

            var stmt = ops.OfType<VariablesDeclaration>().FirstOrDefault(s => { _opIndex++; return s.VarInitPairs.ContainsKey(v); });
            stmt ??= ops
                .OfType<OperationWithInnerSource>()
                .Select(s => FindDeclarationStatement(s.InnerOperations, out _scope, out _opIndex))
                .FirstOrDefault(s => s is not null);

            scope = _scope;
            opIndex = _opIndex;

            return stmt;
        }
    }
}
