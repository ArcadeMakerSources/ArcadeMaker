using ArcadeMaker.Core;
using ArcadeMaker.Core.ExpSrc;
using ArcadeMaker.Core.Models;
using ArcadeMaker.Core.Runtime;
using ArcadeMaker.IDE.Items;
using Exp;
using Exp.Spans;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArcadeMaker.IDE.Debugging;

internal static class Debug
{
    internal static GameRunner<FutileGame>? GameRunner { get; private set; }
    internal static event EventHandler<HashSet<ProjectError>>? OnDebugBuild;

    internal static bool CurrentlyBuilding { get; private set; } = false;
    internal static bool GameRunning { get; set; } = false;

    internal static bool TryBuild((GameObject? obj, Exp.Spans.DocCommentSpan? doc) extraGameObject = default)
    {
        if (CurrentlyBuilding || GameRunning)
            return false;
        CurrentlyBuilding = true;

        HashSet<ProjectError> errors = [];
        try
        {
            if (Environment.isGameRunning)
            {
                return true;
            }

            var futileGame = new FutileGame();
            IEnumerable<GameObject> allGameObjs = Environment.Project.items.OfType<GameObject>();
            if (extraGameObject.obj is not null)
                allGameObjs = allGameObjs.Append(extraGameObject.obj);
            Exp.Spans.ClassDefSpan? extraGameObject_class = null;
            futileGame.Objects.AddRange(allGameObjs.Select(go =>
            {
                ObjectModel model = new(go.name, null,
                [.. go.Events.Map(e => { e.Docs?.Clear(); return e; })] // clear the documents that were created on prev debug build
                , [.. go.ExtraProperties]);

                if (go == extraGameObject.obj && extraGameObject.doc is not null)
                {
                    extraGameObject_class = model.Class;
                }

                return model;
            }));

            // (now done at ObjectModel ctor):
            //futileGame.Objects.ForEach(model =>
            //{
            //    model.Events.Create?.ForEach(script => script?.Def = model.Class);
            //    model.Events.Step?.ForEach(script => script?.Def = model.Class);
            //    model.Events.Draw?.ForEach(script => script?.Def = model.Class);
            //});
            futileGame.Sprites.AddRange(Environment.Project.items.OfType<GameSprite>().Map(s => new Core.Resources.Sprite(s.name, null, 0, 0, 0, null)));
            futileGame.FontsData.AddRange(Environment.Project.items.OfType<GameFont>().Map(r => new Core.Resources.Serializeables.GameFont() { Name = r.name }));
            futileGame.Sounds.AddRange(Environment.Project.items.OfType<GameSound>().Map(s => new Core.Resources.Sound(s.name, "", 0, 0, 0, Core.Resources.Sound.Types.SoundEffect)));
            futileGame.Scripts.AddRange(Environment.Project.items.OfType<GameScript>().Map(script => { var doc = ScriptDocument.FromString(script.Script, script.name); doc.Namespace ??= ExpSrc.GameNamespace; doc.Usings.AddRange(ExpSrc.GlobalUsings); return doc; }));
            futileGame.Paths.AddRange(Environment.Project.items.OfType<GamePath>().Map(p => new Core.Resources.Path(p.name, 0, 0, [])));
            futileGame.Rooms.AddRange(Environment.Project.items.OfType<GameRoom>().Map(r =>
            {
                List<RoomInitMap.Item> roomInsts = [];
                foreach (var inst in r.objects)
                {
                    roomInsts.Add(new(inst.x, inst.y, inst.imageIndex, futileGame.Objects.First(model => model.Name == inst.obj.name), inst.Script, r.name));
                }
                return new RoomModel(r.name, "", 0, 0, default, new([.. roomInsts]));
            }));

            Interpreter.ParseDocumentationComments = true; // TODO: delete this one day (we use it for auto-completion items descriptions)
            Interpreter.TryProvingMembersTypes = true;
            GameRunner = new(futileGame);
            GameRunner.Setup(removeEmptyEvents: false, (extraGameObject_class, extraGameObject.doc));
            Interpreter.ParseDocumentationComments = false;
            Interpreter.TryProvingMembersTypes = false;

            // catch errors in event scripts
            futileGame.Objects.ForEach(model =>
            {
                model.Events.ForEach(e => e.Docs?.ForEach(script => { ExpError[] errors = null!; script?.TryPrepare(GameRunner.Interpreter, out errors); CatchErrors(errors?.Map(e => new ProjectError(e)) ?? []); }));
            });

            // catch errors in room-instances creation-codes
            futileGame.Rooms.ForEach(room =>
            {
                room.InitMap.Items.ForEach(i => { ExpError[] errors = null!; i.CreationCodeDoc?.TryPrepare(GameRunner.Interpreter, out errors); CatchErrors(errors?.Map(e => new ProjectError(e)) ?? []); });
            });

            // validate object events:
            foreach (var obj in Environment.Project.items.OfType<GameObject>())
            {
                // collision events
                foreach (var colEv in obj.Events.OfType<CollisionEvent>())
                {
                    if (Environment.Project.GetItem<GameObject>(colEv.Param) == null)
                    {
                        Solutions.RemoveCollisionWithDeletedObjectsSolution allSolution = new(colEv.Param);
                        Solutions.RemoveCollisionWithDeletedObjectsSolution specificSolution = new(colEv.Param, obj);
                        CatchErrors(new ProjectError(ProjectError.Source_Engine, $"Object '{obj.name}' subscribes a collision event with an object that does not exist anymore ('{colEv.Param}').", obj.name + ".Events", 0, allSolution, specificSolution));
                    }
                }
            }
        }
        catch (BuildFailureException ex)
        {
            CatchErrors(ex.Errors.Select(e => new ProjectError(e)));
        }
        catch (Exception ex)
        {
            System.Diagnostics.StackTrace stackTrace = new(ex, true);
            System.Diagnostics.StackFrame? frame = stackTrace.GetFrame(0);

            string sourceFile = frame?.GetFileName() ?? "<Unknown>";
            int line = frame?.GetFileLineNumber() ?? 0;

            CatchErrors([new("Debugger", $"Uncaught build exception: {ex.Message}.", "[Project Source Code] " + sourceFile, line, [])]);
        }
        finally
        {
            CurrentlyBuilding = false;
        }

        void CatchErrors(params IEnumerable<ProjectError> ex)
        {
            errors.AddRange(ex ?? []);
        }

        OnDebugBuild?.Invoke(Environment.Project, errors);

        return errors.Count == 0;
    }

    internal static void FillErrors(this ListView errorsBox, IEnumerable<ProjectError> errors)
    {
        errorsBox.InvokeIfRequired(errorsBox.Items.Clear);

        foreach (var err in errors)
        {
            ListViewItem errItem = new(err.In) { Tag = err };
            errItem.SubItems.Add(err.Message);
            errItem.SubItems.Add(err.File);
            errItem.SubItems.Add(err.Line >= 1 ? err.Line.ToString() : "");
            errorsBox.InvokeIfRequired(() => errorsBox.Items.Add(errItem));
        }
    }

    private static ContextMenuStrip? errorsMenu;
    internal static void AttachMenu(this ListView errorsBox)
    {
        errorsBox.MouseClick += (s, e) =>
        {
            if (e.Button != MouseButtons.Right || errorsBox.SelectedItems.Count == 0)
                return;

            // get the error instance
            ProjectError error = (ProjectError)errorsBox.SelectedItems[0].Tag!;

            // create solve menu
            ToolStripMenuItem solveMenu = new("Solve");
            foreach (var solution in error.Solutions)
            {
                ToolStripMenuItem solveBtn = new(solution.ButtonText);
                solveBtn.Click += (ss, ee) => solution.Apply();
                solveMenu.DropDownItems.Add(solveBtn);
            }
            solveMenu.Enabled = solveMenu.DropDownItems.Count >= 1;

            // create copy button
            ToolStripMenuItem copyBtn = new("Copy");
            copyBtn.Click += (s, e) => Clipboard.SetText(error.Message);

            // create the main menu
            errorsMenu?.Dispose();
            errorsMenu = new();
            errorsMenu.Items.AddRange([solveMenu, copyBtn]);

            // show main menu
            errorsMenu.Show(errorsBox, e.Location);
        };
    }

    internal static void InvokeIfRequired(this Control control, Action action)
    {
        if (control.InvokeRequired)
        {
            try
            {
                control.Invoke(action);
            }
            catch (System.ComponentModel.InvalidAsynchronousStateException ex)
            {
                _ = ex;
            }
        }
        else
            action();
    }
}