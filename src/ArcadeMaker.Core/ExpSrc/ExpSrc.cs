using ArcadeMaker.Core.Exceptions;
using ArcadeMaker.Core.Math;
using ArcadeMaker.Core.Models;
using ArcadeMaker.Core.Runtime;
using Exp;
using Exp.Converting;
using Exp.Spans;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ArcadeMaker.Core.ExpSrc
{
    public static class ExpSrc
    {
        public const string EngineNamespace = "ArcadeMaker";
        public const string GameNamespace = "game";

        public const string CURRENT_VIEW_INDEX_ARG_NAME = "currentViewIndex";

        public static HashSet<string> GlobalUsings { get; } = ["std", EngineNamespace];

        public static ExpTypeInfo GameObjectTypeInfo { get; } = new();

        public static List<ExternFunc>? GameObjectInstanceFuncs { get; private set; } = null;

        internal static void CreatePropertiesInitializers<T>(GameRunner<T> runner) where T : IGame
        {
            List<ExpError> InitializersErrors = [];

            foreach (ObjectModel model in runner.Game.Objects)
            {
                if (model.ExtraProperties.Length == 0)
                    continue;

                // create a script that initializes the property for an instance.
                // don't add new lines between and after usings, so that the line number of an error in the
                // property initializer will match the property index
                string initializerScript = $"using {Interpreter.STD_NAMESPACE} using {EngineNamespace} using {GameNamespace} ";

                foreach (var extrap in model.ExtraProperties)
                {
                    initializerScript += $"{extrap.Name} = {extrap.InitValueCode} /* */\n"; // add /* */ to prevent issues with properties with code that ends with a comment
                }

                // create the initializer script document
                InstanceScriptDocument initializerDoc = new(model.Name + ".PropertiesInitializer", model.Class, isCtor: true, initializerScript);
                initializerDoc.Runner?.Private = true;
                initializerDoc.TryPrepare(runner.Interpreter, out var errors);
                InitializersErrors.AddRange(errors);

                //// if create event is not set, create it (UPDATE: now we save it to ObjectModel.PropertiesInitializer)
                //var createEv = model.GetEvent(ObjectEvent.EventType.Create);
                //if (createEv == null)
                //{
                //    createEv = new(ObjectEvent.EventType.Create, []);
                //    createEv.CreateDocs(model.Class);
                //    model.Events.Add(createEv);
                //    model.CreateEvent = createEv;
                //}

                // save
                model.PropertiesInitializer = initializerDoc;
            }

            if (InitializersErrors.Count > 0)
                throw new BuildFailureException(InitializersErrors);
        }

        public static List<ScriptDocument> GetScripts()
        {
            List<ScriptDocument> docs = [];

            // get all embedded resources in ExpSrc with .txt extension
            //Assembly currentAssembly = typeof(ExpSrc).Assembly;
            //foreach (var res in currentAssembly.GetManifestResourceNames().Where(name => name.EndsWith(".txt")))
            //{
            //    using var stream = currentAssembly.GetManifestResourceStream(res);
            //    if (stream == null)
            //        continue;
            //    using StreamReader reader = new(stream);
            //    docs.Add(ScriptDocument.FromString(reader.ReadToEnd(), res));
            //}
            
            // get the types of all the enums that should be copied to the interpreter
            List<Type> enums = [];
            enums.AddRange(GetEnums());

            // convert them to Exp code
            docs.AddRange(enums.Select(e => ScriptDocument.FromString(GetEnumCode(e), e.Name + ".exp")));

            return docs;

            static string GetEnumCode(Type type) // converts an enum type to a string of Exp code that defines the same enum
            {
                string code = $"namespace {EngineNamespace}:\n\nenum {type.Name}\n{{\n";

                string[] names = Enum.GetNames(type);
                int i = 0;
                foreach (var name in names)
                {
                    code += $"    {name.StartWithLowerCase()} = {(type.GetEnumUnderlyingType() == typeof(uint) ? (uint)Enum.Parse(type, name) : (int)Enum.Parse(type, name))}{(i++ < names.Length - 1 ? "," : "")}\n";
                }

                code += "}";
                return code;
            }
        }

        /// <summary>
        /// Adds all of the classes that implement <see cref="Exp.Converting.IConvertable"/> in this assembly.
        /// </summary>
        /// <exception cref="LoadingException"></exception>
        internal static void AddClassesToInterpreter(Interpreter interpreter)
        {
            // iterate on all classes in this assembly
            foreach (var cls in typeof(IGame).Assembly.GetTypes())
            {
                // if the class does not implement IConvertable, continue
                if (!cls.GetInterfaces().Contains(typeof(IConvertable)))
                    continue;

                // get MethodInfo for Convert.ToClass<cls>(...)
                MethodInfo converter = typeof(Exp.Converting.Convert).GetMethod(nameof(Exp.Converting.Convert.ToClass), genericParameterCount: 1, [typeof(Interpreter)])!;
                MethodInfo constructedConverter = converter.MakeGenericMethod(cls);

                // get the class
                ClassDefSpan classDef;
                try
                {
                    classDef = (ClassDefSpan)constructedConverter.Invoke(null, [interpreter])!;
                }
                catch (Exception ex)
                {
                    throw new LoadingException($"Could not convert class '{cls.Name}' to Exp class. An inner exception is attached.", ex);
                }
                interpreter.definations.Add(classDef);
            }
        }

        internal static void AddFuncsToInterpreter<T>(GameRunner<T> runner) where T : IGame
        {
            bool initGameObjectInstFuncsList = GameObjectInstanceFuncs is null;
            GameObjectInstanceFuncs ??= [];

            List<ExternFunc> funcs = [];
            var objClasses = runner.Game.Objects.Map(model => model.Class);

            // static classes to add
            //ClassDefSpan instanceStaticClass = new("Instance", [], []) { Namespace = EngineNamespace };
            //instanceStaticClass.Funcs = instanceStaticClass.Funcs.Append(new ConstructorDefSpan([], [], instanceStaticClass, runner.Interpreter) { Private = true }).ToArray();
            ClassDefSpan spritesStaticClass = new("Sprites", [], []) { Namespace = GameNamespace };
            spritesStaticClass.Funcs = spritesStaticClass.Funcs.Append(new ConstructorDefSpan([], [], spritesStaticClass, runner.Interpreter) { Private = true }).ToArray();
            spritesStaticClass.Vars.AddRange(runner.Game.Sprites.Map(s => new ClassStaticVar(s.Name, s.ID.ToExp(), spritesStaticClass, cons: true)));
            spritesStaticClass.SetSummary("Contains the IDs of the game sprites.");
            ClassDefSpan soundsStaticClass = new("Sounds", [], []) { Namespace = GameNamespace };
            soundsStaticClass.Funcs = soundsStaticClass.Funcs.Append(new ConstructorDefSpan([], [], soundsStaticClass, runner.Interpreter) { Private = true }).ToArray();
            soundsStaticClass.Vars.AddRange(runner.Game.Sounds.Map(s => new ClassStaticVar(s.Name, s.ID.ToExp(), soundsStaticClass, cons: true)));
            soundsStaticClass.SetSummary("Contains the IDs of the game sounds.");
            ClassDefSpan pathsStaticClass = new("Paths", [], []) { Namespace = GameNamespace };
            pathsStaticClass.Funcs = pathsStaticClass.Funcs.Append(new ConstructorDefSpan([], [], pathsStaticClass, runner.Interpreter) { Private = true }).ToArray();
            pathsStaticClass.Vars.AddRange(runner.Game.Paths.Map(p => new ClassStaticVar(p.Name, p.ID.ToExp(), pathsStaticClass, cons: true)));
            pathsStaticClass.SetSummary("Contains the IDs of the game paths.");
            ClassDefSpan roomsStaticClass = new("Rooms", [], []) { Namespace = GameNamespace };
            roomsStaticClass.Funcs = roomsStaticClass.Funcs.Append(new ConstructorDefSpan([], [], roomsStaticClass, runner.Interpreter) { Private = true }).ToArray();
            roomsStaticClass.Vars.AddRange(runner.Game.Rooms.Map(r => new ClassStaticVar(r.Name, r.ID.ToExp(), roomsStaticClass, cons: true)));
            roomsStaticClass.SetSummary("Contains the IDs of the game rooms.");
            ClassDefSpan fontsStaticClass = new("Fonts", [], []) { Namespace = GameNamespace };
            fontsStaticClass.Funcs = fontsStaticClass.Funcs.Append(new ConstructorDefSpan([], [], fontsStaticClass, runner.Interpreter) { Private = true }).ToArray();
            fontsStaticClass.Vars.AddRange(runner.Game.FontsData.Map(f => new ClassStaticVar(f.Name, f.ID.ToExp(), fontsStaticClass, cons: true)));
            fontsStaticClass.SetSummary("Contains the IDs of the game fonts.");
            runner.Interpreter.definations.AddRange([spritesStaticClass/*, instanceStaticClass*/, soundsStaticClass, pathsStaticClass, roomsStaticClass, fontsStaticClass, SoundPlaybackInstance.Class]);

            // add all methods with [EngineFunc] attribute
            void AddMarkedFuncs(object? instance, Type? type = null)
            {
                foreach (var methodInfo in (type ?? instance?.GetType() ?? throw new ArgumentNullException()).GetMethods())
                {
                    var attr = methodInfo.GetCustomAttribute<EngineFuncAttribute>();
                    
                    if (attr != null)
                    {
                        string? summary = XmlDocReader.GetMethodSummary(methodInfo);

                        int[] overloadsPrmsCounts = attr.ParamsCounts;
                        if (overloadsPrmsCounts.Length == 0)
                            overloadsPrmsCounts = [0];
                        ExternFunc.Overload[] overloads = new ExternFunc.Overload[overloadsPrmsCounts.Length];
                        ParamAttribute[] paramsData = methodInfo.GetCustomAttributes<ParamAttribute>().ToArray();
                        for (uint i = 0; i < overloads.Length; i++)
                        {
                            var prms = new KeyValuePair<(string name, bool nullable), string?>[overloadsPrmsCounts[i]];
                            for (uint p = 0; p < prms.Length; p++)
                            {
                                prms[p] = p < paramsData.Length ?
                                    new((paramsData[p].Name, paramsData[p].Nullable), paramsData[p].Description) :
                                    new(($"p{p + 1}", true), null);
                            }

                            overloads[i] = new(summary, prms);
                        }

                        ExpTypeInfo? retType = null;
                        if (attr.ReturnType == EngineFuncAttribute.GameObjectReturnTypeName)
                            retType = GameObjectTypeInfo;
                        else if (attr.ReturnType is not null)
                        {
                            string? ns = null;
                            string[] splitted = attr.ReturnType.Split(NamespaceSpecificationSpan.Symbol_Const);
                            if (splitted.Length <= 2 && splitted.Length > 0)
                            {
                                if (splitted.Length == 2)
                                    ns = splitted[0];
                                var cls = runner.Interpreter.GetDef<ClassDefSpan>(ns, splitted.Last());
                                if (cls is not null)
                                    retType = new ObjectReturnValue(cls);
                            }
                        }

                        // create Func<...> from methodInfo
                        var invoker = (Func<Exp.Instance?, IValue?[], IValue?>)Delegate.CreateDelegate(typeof(Func<Exp.Instance?, IValue?[], IValue?>), instance, methodInfo);
                        string invokerName = attr.CustomName ?? methodInfo.Name.StartWithLowerCase();

                        // add to interpreter
                        if (attr.IsNonStaticFuncOfGameObjects)
                        {
                            ExternFunc finfo = new(invoker, overloads, invokerName) { ReturnType = retType };
                            if (initGameObjectInstFuncsList)
                                GameObjectInstanceFuncs?.Add(finfo); // it shouldn't be null, but lets not take the risk
                            objClasses.ForEach(objCls => runner.Interpreter.AddExternFunc(finfo, objCls));
                        }
                        else
                            runner.Interpreter.AddExternFunc(new(invoker, overloads, invokerName, EngineNamespace) { ReturnType = retType });
                    }
                }
            }
            AddMarkedFuncs(runner.Game, typeof(IGame));
            AddMarkedFuncs(runner);
            AddMarkedFuncs(null, typeof(Formulas));

            // manually add non-static functions that cannot be marked with [EngineFunc]
            if (!SoundPlaybackInstance.PauseAndResumeFuncsWereAddedToClass)
            {
                SoundPlaybackInstance.PauseAndResumeFuncsWereAddedToClass = true;
                runner.Interpreter.AddExternFunc(new(runner.Game.PauseSound, [new("Pauses the playback.", [])], "pause"), SoundPlaybackInstance.Class);
                runner.Interpreter.AddExternFunc(new(runner.Game.ResumeSound, [new("Resumes the playback.", [])], "resume"), SoundPlaybackInstance.Class);
            }

            // add "all()" functions and "i" / "first" getters
            foreach (var cls in objClasses)
            {
                IValue? All(Exp.Instance? _, IValue?[] args)
                {
                    if (runner.Game.CurrentRoom == null)
                        return new ArrayInstance(ClassDefSpan.ExpArrayDef, []);

                    List<Exp.Instance> all = [];

                    foreach (var inst in runner.Game.CurrentRoom.Instances)
                    {
                        if (inst.Model.Class == cls)
                            all.Add(inst);
                    }

                    return new ArrayInstance(ClassDefSpan.ExpArrayDef, [.. all]);
                }

                IValue? GetSingleInst()
                {
                    if (runner.Game.CurrentRoom == null)
                        return null;

                    Runtime.Instance? i = null;

                    foreach (var inst in runner.Game.CurrentRoom.Instances)
                    {
                        if (inst.Model.Class == cls)
                        {
                            if (i == null)
                                i = inst;
                            else
                                runner.Interpreter.ThrowRuntime($"There is more than 1 instance of object '{cls.Name}' in current room.", RuntimeException.INVALID_OPERATION);
                        }
                    }

                    return i;
                }

                runner.Interpreter.AddExternFunc(new(All, [new("Gets all active instances of this object in the room.", [])], "all" /* name must be specified for local functions! */), cls, true);
                cls.Vars.Add(new CustomVariable("i", GetSingleInst, null, false));
                cls.Vars.Add(new CustomVariable("first", () => runner.Game.CurrentRoom?.Instances.FirstOrDefault(i => i.Model.Class == cls), null, false));
            }
        }

        public static InstanceScriptDocument CreateInstanceScriptDocument(string name, ClassDefSpan def, string script, params string[] args)
        {
            InstanceScriptDocument doc = new(name, def, false, script, args);
            doc.Namespace = GameNamespace;
            doc.Usings.AddRange(GlobalUsings);
            return doc;
        }

        public static IEnumerable<Type> GetEnums(Assembly? assembly = null)
        {
            List<Type> types = [];

            // get all enums in this assembly marked with [ExpEnum]
            foreach (var type in (assembly ?? typeof(ExpSrc).Assembly).GetTypes())
            {
                if (type.IsEnum && type.GetCustomAttribute<ExpEnumAttribute>() != null)
                    types.Add(type);
            }

            return types;
        }

        public static List<ExternEngineItem> AllExternFuncsAndProperties { get => field ??= GetAllExternFuncsAndProperties(); }
        private static List<ExternEngineItem> GetAllExternFuncsAndProperties()
        {
            List<ExternEngineItem> all = [];

            void AddMarkedFuncs(object? instance, Type? type = null)
            {
                Type finalType = type ?? instance?.GetType() ?? throw new ArgumentNullException();

                // methods
                foreach (var methodInfo in finalType.GetMethods())
                {
                    var attr = methodInfo.GetCustomAttribute<EngineFuncAttribute>();
                    if (attr != null)
                        all.Add(new ExternEngineFunc(attr.CustomName ?? methodInfo.Name.StartWithLowerCase(), XmlDocReader.GetMethodSummary(methodInfo), !attr.IsNonStaticFuncOfGameObjects, methodInfo));
                }

                // properties
                foreach (var propertyInfo in finalType.GetProperties())
                {
                    var attr = propertyInfo.GetCustomAttribute<ExpPropertyAttribute>();
                    if (attr != null)
                        all.Add(new ExternEngineProperty(propertyInfo.Name.StartWithLowerCase(), "", propertyInfo));
                }
            }

            AddMarkedFuncs(null, typeof(IGame));
            AddMarkedFuncs(null, typeof(GameRunner<>));
            AddMarkedFuncs(null, typeof(Runtime.Instance));

            return all;
        }
    }
}
