using Exp.Spans;
using System;

namespace ArcadeMaker.Core.ExpSrc;

[AttributeUsage(AttributeTargets.Method)]
internal class EngineFuncAttribute(params int[] paramsCounts) : Exp.Converting.ExpFuncAttribute(paramsCounts)
{
    internal const string GameObjectReturnTypeName =
        ExpSrc.EngineNamespace +
        NamespaceSpecificationSpan.Symbol_Const +
        "GameObject";

    public bool IsNonStaticFuncOfGameObjects { get; init; }
}