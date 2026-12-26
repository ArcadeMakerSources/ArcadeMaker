using Exp.Operations;
using Exp.Spans;
using System;
using System.Collections.Generic;

namespace Exp.Analysis;

static class ExprAnalysis
{
    public static ExpTypeInfo? TryProvingExprType(FuncDefSpan? container, IReadingOperation expr, IOperation? at = null)
    {
        return expr switch
        {
            InitOperation { Def: { } cls } init => new ObjectReturnValue(cls),

            ConstValueReadingOperation cnst => TypeOf(cnst.Read()),

            ArrayReadingOperation or ConstArrayReadingOperation => new ObjectReturnValue(ClassDefSpan.ExpArrayDef),

            OperatorResultOperation { Operator: NullCoalescingOperatorSpan } @operator => TwoOptions(@operator.Left, @operator.Right),

            PointingOrFuncCall { Next: null } pntr when !pntr.ArgLists.Any() => pntr switch
            {
                { Name: ThisWordSpan.Keyword_Const } => container is not { Static: false, Def: not null } ? null : new ObjectReturnValue(container.Def),

                { KnownPointer: { } v } when container is not null => FuncAnalysis.TryProvingLocalVarType(container, v, at),

                _ => null
            },

            _ => null
        };

        ExpTypeInfo? TwoOptions(IReadingOperation a, IReadingOperation b)
        {
            ExpTypeInfo? aresult = TryProvingExprType(container, a, at), bresult = TryProvingExprType(container, b, at);
            if (aresult == ExpTypeInfo.Null)
                return bresult;
            if (bresult == ExpTypeInfo.Null)
                return aresult;
            if (aresult?.Equals(bresult) is true)
                return aresult;
            return null;
        }

        static ExpTypeInfo? TypeOf(IValue? val) => val switch
        {
            null => ExpTypeInfo.Null,
            BoolValue => ExpTypeInfo.Bool,
            CharValue => ExpTypeInfo.Char,
            NumberValue => ExpTypeInfo.Number,
            FuncPntr => ExpTypeInfo.FuncPntr,
            Instance obj => new ObjectReturnValue(obj.def),
            Void => ExpTypeInfo.Void,
            _ => null
        };
    }
}
