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

            OperatorResultOperation { Operator: NullCoalescingOperatorSpan } op => OperatorResultType(op.Operator, TryProvingExprType(container, op.Left, at), TryProvingExprType(container, op.Right, at)),

            PointingOrFuncCall { Next: null } pntr => pntr switch
            {
                { Name: ThisWordSpan.Keyword_Const } => container is not { Static: false, Def: not null } ? null : new ObjectReturnValue(container.Def),

                { KnownPointer: { } v } when !pntr.ArgLists.Any() && container is not null => FuncAnalysis.TryProvingLocalVarType(container, v, at),
                
                { KnownFunc: { } f } when pntr.ArgLists.Count() == 1 => (f.ProvenType == ExpTypeInfo.Unknown ? null : f.ProvenType) ?? FuncAnalysis.TryProvingReturnType(f),
                
                _ => null
            },

            _ => null
        };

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
    
    private static ExpTypeInfo OperatorResultType(OperatorSpan op, ExpTypeInfo? left, ExpTypeInfo? right)
    {
        return op switch
        {
            EqualsOperatorSpan or NotEqualsOperatorSpan or
            AndOperatorSpan or OrOperatorSpan or GreaterThanOperatorSpan
            or LowerThanOperatorSpan or EqualsOrGreaterOperatorSpan
            or EqualsOrLowerOperatorSpan => ExpTypeInfo.Bool,
            
            PlusOperatorSpan or SetPlusOperatorSpan => Plus(),
            
            NullCoalescingOperatorSpan => TwoOptions(),
            
            _ => null
        };
        
        ExpTypeInfo? Plus()
        {
            if (left == ExpTypeInfo.Number && right == left)
                return left;
            if (left == ExpTypeInfo.Char && right == left)
                return left;
            if ((left is ObjectReturnValue leftCls && leftCls.Def == ClassDefSpan.ExpStringDef) ||
                (right is ObjectReturnValue rightCls && rightCls.Def == ClassDefSpan.ExpStringDef))
                return new ObjectReturnValue(ClassDefSpan.ExpStringDef);
            return null;
        }
        
        ExpTypeInfo? TwoOptions()
        {
            var (a, b) = (left, right);
            
            if (a == ExpTypeInfo.Null)
                return b;
            if (b == ExpTypeInfo.Null)
                return a;
            if (a?.Equals(b) is true)
                return a;
            return null;
        }
    }
}
