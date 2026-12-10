using Exp.Spans;
using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using Exp.Operations;
using System.Diagnostics.CodeAnalysis;

namespace Exp.Converting;

public static class Convert
{
    public static ExternFunc ToFunc(MethodInfo method, string? ns = null, bool allowNotMakred = false)
    {
        if (!method.CanBeConvertedToExpFunc(out var attr, out var error, allowNotMakred))
            throw new Exception(error);

        // create Func<...> from methodInfo
        var invoker = (Func<Instance?, IValue?[], IValue?>)Delegate.CreateDelegate(typeof(Func<Instance?, IValue?[], IValue?>), null, method);
        string invokerName = attr?.CustomName ?? method.Name.StartWithLowerCase();

        int[] prmsCounts = attr?.ParamsCounts ?? [];
        if (prmsCounts.Length == 0 && attr is not null) // empty [EngineFunc] tag.
            prmsCounts = [0];

        var overloads = new ExternFunc.Overload[prmsCounts.Length];

        uint i = 0;
        foreach (var _ in overloads)
        {
            var prms = new KeyValuePair<(string name, bool nullable), string?>[prmsCounts[i]];
            for (int p = 0; p < prms.Length; p++)
                prms[p] = new(($"p{p + 1}", true), null);
            overloads[i++] = new(Summary: null, prms);
        }
        return new(invoker, overloads, invokerName, ns ?? attr?.Namespace);
    }

    public static ClassDefSpan ToClass<T>(Interpreter interpreter) where T : Instance, IConvertable
    {
        Type type = typeof(T);

        List<Property> instanceProps = [];
        List<ClassStaticVar> staticProps = [];
        List<ConstructorDefSpan> ctors = [];
        const BindingFlags bindingFlags = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public;

        // get all properties of type Variable
        foreach (var property in type.GetProperties(bindingFlags))
        {
            // make sure its type is exp variable
            Type pType = property.PropertyType;
            if (pType != typeof(Variable) && !pType.IsSubclassOf(typeof(Variable)))
                continue;

            string name = property.Name.StartWithLowerCase();

            // create static var / instance property
            if (property.IsStatic)
                staticProps.Add(new(name, null, null, null));
            else
                instanceProps.Add(new(null, false, name, false));
        }

        // create the class
        ClassDefSpan cls = new(type.Name, [.. instanceProps], [.. ctors]) { Namespace = T.Namespace };
        cls.Vars.AddRange(staticProps);
        instanceProps.ForEach(p => p.Def = cls);
        staticProps.ForEach(p => p.Def = cls);

        // inject funcs with this signature: IValue(Instance?, IValue?[])
        foreach (var method in type.GetMethods(bindingFlags))
        {
            if (method.CanBeConvertedToExpFunc(out var attr, out var error))
                interpreter.AddExternFunc(ToFunc(method), cls, attr is ExpClassFuncAttribute { Static: true });
            else if (attr != null) // if it's not marked [ExpFunc], just ignore this method
                throw new Exception(error);
        }


        // get methods with [ExpCtor] attr
        foreach (var ctorInfo in type.GetMethods(bindingFlags))
        {
            // make sure it's marked as [ExpCtor]
            if (ctorInfo.GetCustomAttribute<ExpCtorAttribute>() is not { } attr)
                continue;

            // make sure it's matching this signature: ctor(IValue?[])
            if (ctorInfo.GetParameters() is not { Length: 2 } param || param[0].ParameterType != typeof(Instance) || param[1].ParameterType != typeof(IValue?[]))
                continue;

            foreach (int paramOption in attr.ParamOptions)
            {
                // create the delegate
                var _delegate = (Func<Instance?, IValue?[], IValue?>)Delegate.CreateDelegate(typeof(Func<Instance?, IValue?[], IValue?>), null, ctorInfo);

                // create the ctor
                var prms = new ArgumentSpan[paramOption];
                for (uint i = 0; i < prms.Length; i++)
                    prms[i] = new("p" + (i + 1));
                ConstructorDefSpan ctor = new(prms, [], cls, interpreter) { OverridesInit = true };
                ctor.Operations = [new ReturnStatement(ctor, new ExternFuncInvocationOperation(ctor, new(_delegate, null!, ctor.Name)), null)];
                cls.Funcs = [.. cls.Funcs.Append(ctor)];
            }
        }

        // if no constructors were defined, define a private ctor
        if (!cls.Funcs.OfType<ConstructorDefSpan>().Any())
            cls.Funcs = [.. cls.Funcs.Append(new ConstructorDefSpan([], [], cls, interpreter) { Private = true })];

        //type.GetProperty(nameof(IConvertable.Class), BindingFlags.Public | BindingFlags.Static).SetValue(null, cls);
        T.Class = cls;
        return cls;
    }

    private static bool CanBeConvertedToExpFunc(this MethodInfo method, out ExpFuncAttribute? attr, out string? invalidReason, bool allowNotMarked = false)
    {
        invalidReason = null;
        attr = null;

        // make sure that the method is marked as [ExpFunc]
        if (!allowNotMarked)
        {
            if (method.GetCustomAttribute<ExpFuncAttribute>() is not { } _attr)
            {
                invalidReason = $"The method must be marked with the [{nameof(ExpFuncAttribute)}] attribute.";
                return false;
            }
            attr = _attr;
        }

        // make sure that the method's signature matches this: IValue(Instance?, IValue?[])
        if (
            method.ReturnType != typeof(IValue) &&
            !method.ReturnType.GetInterfaces().Contains(typeof(IValue)) ||
            method.ContainsGenericParameters ||
            method.GetParameters() is not { Length: 2 } mParams ||
            mParams[0].ParameterType != typeof(Instance) ||
            mParams[1].ParameterType != typeof(IValue[])
            )
        {
            invalidReason = $"Method signature must match this: {nameof(IValue)}({nameof(Instance)}?, {nameof(IValue)}?[])";
            return false;
        }

        return true;
    }

    public static T ThrowIfNull<T>(this T? val, Interpreter? interpreter = null) where T : IValue
    {
        if (val is null)
        {
            interpreter ??= Interpreter.Activated;
            interpreter.ThrowRuntime("Argument was null", RuntimeException.ARGUMENT_NULL);
        }

        return val;
    }

    extension(PropertyInfo propertyInfo)
    {
        public bool IsStatic => (propertyInfo.GetMethod ?? propertyInfo.SetMethod)?.IsStatic ?? false;
    }
}