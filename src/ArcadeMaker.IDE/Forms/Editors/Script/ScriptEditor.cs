using ArcadeMaker.Core.Resources.Serializeables;
using ArcadeMaker.IDE.Debugging;
using ArcadeMaker.IDE.Forms.Editors.Script;
using ArcadeMaker.IDE.Items;
using ArcadeMaker.IDE.Scripting;
using Exp;
using Exp.Spans;
using System;
using System.Collections.Generic;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ArcadeMaker.IDE
{
    public partial class ScriptEditor : Form
    {
        private string classname = null;
        private readonly IContainsScript obj;
        private readonly GameObject? _gameObject;

        private List<Exp.Spans.TextSpan> Spans => scriptBox.Spans;

        public ScriptEditor(IContainsScript obj, string defaultText = "", string classname = null, GameObject? gameObject = null)
        {
            this.obj = obj;
            _gameObject = gameObject;

            InitializeComponent();
            ShowInTaskbar = false;
            if (defaultText != null)
                scriptBox.Spans.AddRange(Global.GetScriptBoxSpans(defaultText, SpansTextBox2.TabSpace));
            this.classname = classname;
            //checkTimer.Interval = 200;

            scriptBox.SelectionStartChanged += async (s, e) => await Task.Run(() => ScriptBox_SelectionStartChanged(s, e));
            scriptBox.MouseHover += async (s, e) => await Task.Run(() => ScriptBox_MouseHover(s, e));

            //expSuggestions.Sort();
            //scriptBox.OnCompletionItemShowInfo += ScriptBox_OnCompletionItemInfo;
            //scriptBox.CharAlerts.Add('.');
            //scriptBox.CharAlert += ScriptBox_CharAlert;
        }

        private void ScriptBox_MouseHover(object sender, EventArgs e)
        {
            
        }

        private string ReadInheritDoc(InheritDoc doc, Func<Relation, string> ReadRelation)
        {
            return null;
        }

        private void ScriptBox_SelectionStartChanged(object sender, int e)
        {
            
        }

        private async void ScriptEditor_Load(object sender, EventArgs e)
        {
            scriptBox.Loading = true;
            scriptBox.Enabled = false;

            string script = obj.Script;
            if (string.IsNullOrEmpty(scriptBox.Text) && !string.IsNullOrEmpty(script))
                scriptBox.Spans.AddRange(Global.GetScriptBoxSpans(script, SpansTextBox2.TabSpace));
            //await Task.Run(InitCompilation);

            // copy columns from main form's error box
            ColumnHeader[] columns = new ColumnHeader[Global.form1.errorsBox.Columns.Count];
            for (int i = 0; i < columns.Length; i++)
                columns[i] = (ColumnHeader)Global.form1.errorsBox.Columns[i].Clone();
            errorsBox.Columns.AddRange(columns);
            Debugging.Debug.OnDebugBuild += (s, errors) => errorsBox.FillErrors(errors);
            errorsBox.AttachMenu();

            scriptBox.Enabled = true;
            scriptBox.Loading = false;
            loaded = true;
        }

        public event EventHandler<string> OKClicked;
        private bool okClose = false;
        private void okBtn_Click(object sender, EventArgs e)
        {
            var handler = OKClicked;
            handler?.Invoke(this, scriptBox.Text);
            okClose = true;
            Close();
            okClose = false;
        }

        /*private bool skipTab = false;
        private void scriptBoxTab()
        {
            if (!skipTab)
            {
                int index = scriptBox.Text.GetLineColPosition(scriptBox.Caret.Line, scriptBox.Caret.Col);
                int depth = 0;
                for (int i = 0; i < index; i++)
                {
                    char c = scriptBox.Text[i];
                    if (c == '{')
                        depth++;
                    else if (c == '}')
                        depth--;
                    if (c == '\n')
                    {
                        while (scriptBox.Text[i + 1] == ' ' || scriptBox.Text[i + 1] == '\t')
                        {
                            i++;
                        }
                        if (scriptBox.Text[i + 1] == '}')
                        {
                            depth--;
                            i += 2;
                        }
                        if (i >= index)
                        {
                            string tabs = "";
                            for (int t = 0; t < depth; t++)
                                tabs += "    ";
                            skipTab = true;
                            scriptBox.Text = scriptBox.Text.Insert(index - 2, tabs);
                            skipTab = false;
                            for (int t = 0; t < depth * 4; t++)
                                scriptBox.Caret.MoveRight();
                            return;
                        }
                    }
                }
            }
        }
        */

        private void findBtn_Click(object sender, EventArgs e)
        {
            var findDialog = new SpansTextBox2SearchForm(scriptBox);
            findDialog.Owner = this;
            findDialog.Show();
        }

        private bool changes = false;
        private void scriptBox_Load(object sender, EventArgs e)
        {
            textOnClosing = null;
            textChangedTimer.Tick += textChangedTimer_Tick;
        }

        private readonly System.Windows.Forms.Timer textChangedTimer = new() { Interval = 2000 };
        private void scriptBox_TextChanged(object sender, SpansTextBox2TextChangedEventArgs e)
        {
            textChangedTimer.Stop();
            textChangedTimer.Start();

            // auto complete
            if (!e.BySuggestion)
            {
                const bool DEBUG =
#if DEBUG
                    true;
#else
                    false;
#endif
                try
                {
                    TextSpan? currSpan = scriptBox.GetSpanByCharIndex(scriptBox.SelectionStart - 1);

                    if (e is { Kind: not TextChangedKind.Remove })
                    {
                        if (currSpan?.type == SpanType.Normal || currSpan?.text is ".")
                        {
                            if (currSpan.text.Length == 1 || currSpan.DocumentLocation != _lastSuggestionsTarget?.DocumentLocation)
                            {
                                _lastSuggestionsTarget = currSpan;
                                LoadSuggestions(currSpan);
                            }
                            ShowSuggestions(currSpan);
                        }
                        else
                            scriptBox.HideSuggestions();
                    }
                    else
                    {
                        if (currSpan?.type is SpanType.Normal)
                            ShowSuggestions(currSpan);
                        else
                        {
                            _lastSuggestions = null;
                            scriptBox.HideSuggestions();
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    _ = ex;
                    System.Diagnostics.Debug.Assert(!DEBUG);
                }
            }
        }

        private AutoCompleteProvider? _autoComplete;
        private IEnumerable<AutoCompleteSuggestion>? _lastSuggestions;
        private TextSpan? _lastSuggestionsTarget;

        private void LoadSuggestions(TextSpan? currSpan)
        {
            _autoComplete ??= new(scriptBox, _gameObject);

            if (Debug.GameRunner is null)
                return;
            
            _lastSuggestions = _autoComplete.GetSuggestions(currSpan?.DocumentLocation + 1 ?? 0, new(Debug.GameRunner.Interpreter));
        }

        private void ShowSuggestions(TextSpan? triggerSpan)
        {
            if (_lastSuggestions is null) return;

            string? word = triggerSpan?.type == Exp.Spans.SpanType.Normal ? triggerSpan.text : null;
            bool isDot = triggerSpan is { type: SpanType.DotCom, text: "." };

            // if it's a word and not another kind of span, show the suggestions which contains this word
            if (isDot || word is not null)
            {
                var sugs = _lastSuggestions;
                int spanStart;
                if (triggerSpan is null)
                    spanStart = 0;
                else
                    spanStart = triggerSpan.DocumentLocation;
                if (spanStart > 0)
                    spanStart += isDot ? 2 : 1;

                int selectionIndex = -1, i = 0;
                AutoCompleteSuggestion[] matchingSugs = isDot ?
                    sugs.ToArray() :
                    sugs.Where(s =>
                    {
                        bool contains = s.ContainsQuery(word!, out bool fullMatch);
                        if (contains)
                        {
                            if (fullMatch)
                                selectionIndex = i;
                            i++;
                            return true;
                        }
                        return false;
                    }).ToArray();

                if (matchingSugs.Length == 0)
                {
                    scriptBox.HideSuggestions();
                    return;
                }

                selectionIndex = (isDot || selectionIndex < 0) ? 0 : selectionIndex;

                scriptBox.ShowSuggestions(matchingSugs, spanStart, spanStart + (isDot ? 0 : triggerSpan?.text.Length) ?? 0, selectionIndex);
            }
        }

        private async void textChangedTimer_Tick(object? sender, EventArgs e)
        {
            textChangedTimer.Stop();

            var scriptBu = obj.Script;
            obj.Script = textOnClosing ?? scriptBox.Text;

            // check errors
            await Task.Run(() =>
            {
                Debugging.Debug.TryBuild();
            });

            obj.Script = scriptBu;
        }

        private void ColorScriptEditor()
        {
            throw new NotImplementedException();
        }

        private int FindSpan(int searchFrom, char startsWith)
        {
            for (int span = searchFrom; span >= 0 && span < Spans.Count; span++)
            {
                if (Spans[span].text.Length > 0 && Spans[span].text[0] == startsWith)
                    return span;
            }

            return -1;
        }

        private int FindSpan(int charIndex)
        {
            for (int spanIndex = 0, totalCharIndex = 0; spanIndex < Spans.Count; spanIndex++)
            {
                var span = Spans[spanIndex];
                for (int i = 0; span != null && i < span.text.Length; i++, totalCharIndex++)
                {
                    if (totalCharIndex == charIndex)
                        return spanIndex;
                }
            }

            return -1;
        }

        private bool loaded = false;
        private string? textOnClosing;
        private void ScriptEditor_FormClosing(object? sender, FormClosingEventArgs e)
        {
            textOnClosing = scriptBox.Text;
            if (loaded && /*changes &&*/ !okClose)
            {
                DialogResult result = MessageBox.Show("Do you want to save changes?", "Close Code Editor", MessageBoxButtons.YesNoCancel);
                if (result == DialogResult.Yes)
                {
                    var handler = OKClicked;
                    handler?.Invoke(okBtn, scriptBox.Text);
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }

        private void ScriptEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.FormClosing -= ScriptEditor_FormClosing; // if not, causes a bug of warning box appear on closing object editor or IDE
            
            Dispose();
        }
    }
}