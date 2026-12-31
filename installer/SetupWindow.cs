// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

internal static partial class Setup
{
    enum Msg
    {
        Name, Language, Install, Update, Remove, Restore, Exit, Ready, Managed, Base,
        Busy, Installed, Removed, Restored, Close, Warning, Loss, Backup, Alternative,
        Cancel, Confirm, Missing, Custom, Damaged, Failed, Verify, Changed, Unexpected,
        CloseInstall, CloseUpdate, QuitWarning, QuitLoss, QuitDetails, QuitAlternative, QuitAccept, Closing, CloseFailed,
        Unsupported, Retry, Match, Fetching, Offline
    }

    sealed class Language
    {
        public string Code;
        public bool Rtl { get { return Code == "ar"; } }
        public readonly Dictionary<Msg, string> Text = new Dictionary<Msg, string>();
        public string this[Msg key] { get { return Text[key]; } }
        public override string ToString() { return this[Msg.Name]; }
    }

    static readonly List<Language> Languages = new List<Language>();
    static Language Current;

    static Language ForCulture(string iso)
    {
        return Languages.FirstOrDefault(l => l.Code.Split('-')[0] == iso) ?? Languages[0];
    }

    static void LoadLanguages()
    {
        Language language = null;
        using (var input = Assembly.GetExecutingAssembly().GetManifestResourceStream("Languages.ini"))
        using (var reader = new StreamReader(input, Encoding.UTF8))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (String.IsNullOrWhiteSpace(line)) continue;
                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    language = new Language { Code = line.Substring(1, line.Length - 2) };
                    Languages.Add(language);
                    continue;
                }
                int pos = line.IndexOf('=');
                var key = (Msg)Enum.Parse(typeof(Msg), line.Substring(0, pos));
                language.Text.Add(key, line.Substring(pos + 1).Trim());
            }
        }
        Current = ForCulture(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
    }

    static Msg ErrorKey(Exception ex)
    {
        var problem = ex as SetupProblem;
        return problem == null ? Msg.Unexpected : problem.Key;
    }

    static readonly Color Ink = Color.FromArgb(26, 35, 58);
    static readonly Color Blue = Color.FromArgb(67, 77, 194);
    static readonly Color Red = Color.FromArgb(186, 27, 41);
    static readonly Color Tint = Color.FromArgb(255, 237, 238);
    static Font Face(float size, bool bold = false)
    {
        return new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
    }

    static Label Caption(int x, int y, int w, int h, float size, Color color, bool bold = false)
    {
        return new Label {
            Bounds = new Rectangle(x, y, w, h), AutoSize = false, Font = Face(size, bold),
            ForeColor = color, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false
        };
    }

    static Button Choice(int x, int y, int w, Color color)
    {
        var button = new Button {
            Bounds = new Rectangle(x, y, w, 46), FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false, BackColor = color, Font = Face(15, true),
            ForeColor = color == Color.White ? Ink : Color.White, UseMnemonic = false,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = color == Color.White ? 1 : 0;
        button.FlatAppearance.BorderColor = Color.FromArgb(173, 181, 203);
        return button;
    }

    static void Style(Form form, int height)
    {
        form.Text = Title;
        form.Font = Face(15);
        form.BackColor = Color.White;
        form.AutoScaleMode = AutoScaleMode.None;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.ClientSize = new Size(580, height);
        form.MaximizeBox = form.MinimizeBox = false;
    }

    static void Direction(Form form, Language language)
    {
        form.RightToLeftLayout = language.Rtl;
        form.RightToLeft = language.Rtl ? RightToLeft.Yes : RightToLeft.No;
    }

    // No OS-supplied Yes/No labels. Both choices use the selected language.
    sealed class SafetyPrompt : Form
    {
        public readonly Button CancelChoice = Choice(24, 340, 176, Color.White);
        public readonly Button ConfirmChoice = Choice(212, 340, 344, Red);

        public SafetyPrompt(Language language, bool pluginActive, bool quitting = false)
        {
            Style(this, 410);
            StartPosition = FormStartPosition.CenterParent;
            var warning = Caption(0, 0, 580, 78, 19, Color.White, true);
            warning.BackColor = Red;
            warning.Padding = new Padding(24, 0, 24, 0);
            warning.Text = language[quitting ? Msg.QuitWarning : Msg.Warning];
            Text = language[quitting ? Msg.QuitWarning : Msg.Restore];
            var loss = Caption(24, 86, 532, 65, 16, Red, true);
            loss.Text = language[quitting ? Msg.QuitLoss : Msg.Loss];
            var backup = Caption(24, 154, 532, 104, 15, Ink);
            backup.Text = language[quitting ? Msg.QuitDetails : Msg.Backup];
            var alternative = Caption(24, 264, 532, 60, 15, Ink);
            alternative.Padding = new Padding(12, 0, 12, 0);
            alternative.Text = language[quitting ? Msg.QuitAlternative : Msg.Alternative];
            alternative.BackColor = Tint;
            alternative.Visible = quitting || pluginActive;
            if (!quitting && !pluginActive)
            {
                ClientSize = new Size(580, 342);
                CancelChoice.Top = ConfirmChoice.Top = 272;
            }
            CancelChoice.Text = language[Msg.Cancel];
            CancelChoice.DialogResult = DialogResult.Cancel;
            ConfirmChoice.Text = language[quitting ? Msg.QuitAccept : Msg.Confirm];
            ConfirmChoice.DialogResult = DialogResult.OK;
            Controls.AddRange(new Control[] { warning, loss, backup, alternative, CancelChoice, ConfirmChoice });
            AcceptButton = CancelButton = CancelChoice;
            ActiveControl = CancelChoice;
            Direction(this, language);
        }
    }

    sealed class SetupForm : Form
    {
        readonly ComboBox picker = new ComboBox {
            Bounds = new Rectangle(346, 38, 210, 30), DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Face(16), IntegralHeight = true, MaxDropDownItems = 8, TabIndex = 0
        };
        readonly Label languageLabel = Caption(346, 10, 210, 25, 14, Ink);
        readonly Label versions = Caption(24, 85, 532, 40, 14, Blue, true);
        readonly Label info = Caption(24, 132, 532, 96, 15, Ink);
        readonly Plan plan;
        public readonly Button Go = Choice(24, 247, 532, Blue);
        public readonly Button Remove = Choice(24, 304, 532, Color.White);
        public readonly Button Restore = Choice(24, 361, 532, Red);
        readonly Button close = Choice(24, 247, 532, Ink);
        readonly State state;
        readonly Timer timer = new Timer { Interval = 900 };
        bool busy, running, closing, fetching;
        Msg? feedProblem;
        Msg? result;
        bool error;

        public SetupForm(State state, Msg? problem, Plan detected = null)
        {
            this.state = state;
            plan = detected;
            result = problem;
            error = problem.HasValue;
            Style(this, 431);
            StartPosition = FormStartPosition.CenterScreen;
            var heading = Caption(22, 10, 314, 44, 26, Ink, true);
            heading.Text = "VcChatNotifier";
            var version = Caption(24, 51, 310, 24, 14, Blue, true);
            version.Text = "Discord Stable   ·   Windows x64   ·   v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            info.Padding = new Padding(14, 3, 14, 3);
            Controls.AddRange(new Control[] { heading, version, languageLabel, picker, versions, info, Go, Remove, Restore, close });
            picker.Items.AddRange(Languages.Cast<object>().ToArray());
            picker.SelectedItem = Current;
            picker.SelectedIndexChanged += (sender, e) => { SelectLanguage((Language)picker.SelectedItem); };
            close.Click += (sender, e) => Close();
            FormClosing += (sender, e) => { if (busy && !fetching) e.Cancel = true; };
            timer.Tick += (sender, e) => { CheckClient(); };
            SelectLanguage(Current);
        }

        void CheckClient()
        {
            bool active = Running();
            if (active == running) return;
            running = active;
            Render();
        }

        void SelectLanguage(Language language)
        {
            if (language == null) return;
            Current = language;
            Direction(this, language);
            picker.AccessibleName = languageLabel.Text = language[Msg.Language];
            Remove.Text = language[Msg.Remove];
            Restore.Text = language[Msg.Restore];
            close.Text = language[Msg.Close];
            Render();
        }

        void Render()
        {
            bool finished = result.HasValue;
            bool managed = state == State.Plugin;
            bool unsupported = plan != null && !plan.Supported && state != State.Custom;
            // Version numbers and Git hashes always read left-to-right, including on RTL forms.
            versions.RightToLeft = RightToLeft.No;
            versions.TextAlign = Current.Rtl ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            versions.Text = plan == null ? "" : plan.Summary + (plan.Supported && plan.Origin != null ? "   ·   " + Current[Msg.Match] : "");
            versions.ForeColor = (unsupported || state == State.Custom) ? Red : Color.FromArgb(16, 101, 79);
            Go.Text = Current[feedProblem.HasValue ? Msg.Retry : running ? (managed ? Msg.CloseUpdate : Msg.CloseInstall)
                : (managed ? Msg.Update : Msg.Install)];
            var prompt = fetching ? Msg.Fetching : closing ? Msg.Closing : busy ? Msg.Busy : feedProblem.HasValue ? feedProblem.Value : unsupported ? Msg.Unsupported : running ? Msg.Exit : managed ? Msg.Managed :
                state == State.Plain ? Msg.Ready : Msg.Base;
            info.Text = Current[result ?? prompt];
            info.ForeColor = error || feedProblem.HasValue ? Red : Ink;
            info.BackColor = error || feedProblem.HasValue ? Tint : Color.FromArgb(239, 242, 255);
            Go.Enabled = !busy && (!unsupported || ValidId(plan.RevisionId));
            Remove.Enabled = Restore.Enabled = !busy;
            picker.Enabled = !busy;
            Go.Visible = !finished;
            Remove.Visible = !finished && managed;
            Restore.Visible = !finished && state != State.Plain;
            Restore.Top = managed ? 361 : 304;
            close.Visible = finished;
            ClientSize = new Size(580, finished || state == State.Plain ? 317 : managed ? 431 : 374);
        }

        // Check compatibility before asking to interrupt an active call.
        async Task Fetch()
        {
            fetching = busy = true;
            feedProblem = null;
            Render();
            try { await Task.Run(() => Prepare(plan)); }
            catch (Exception ex) { feedProblem = ErrorKey(ex); }
            finally { fetching = busy = false; if (!IsDisposed) Render(); }
        }

        public void Connect(string home, string standard, string discord)
        {
            if (result.HasValue) return;
            CheckClient();
            timer.Start();
            if (plan.Fresh || (!plan.Supported && ValidId(plan.RevisionId)))
                Shown += async (sender, e) => { await Fetch(); };
            EventHandler run = async (sender, e) => {
                if (busy || result.HasValue) return;
                Action action = sender == Restore ? Action.RestoreDiscord :
                    sender == Remove ? Action.RemovePlugin : Action.Install;
                if (action == Action.Install && !plan.Supported)
                {
                    await Fetch();
                    if (IsDisposed || !plan.Supported) return;
                }
                if (action == Action.RestoreDiscord)
                {
                    using (var dialog = new SafetyPrompt(Current, state == State.Plugin))
                        if (dialog.ShowDialog(this) != DialogResult.OK) return;
                }
                // Authorize only this action. Cancel never calls the process or installer code.
                bool closeFirst = Running();
                if (closeFirst)
                {
                    using (var dialog = new SafetyPrompt(Current, state == State.Plugin, true))
                        if (dialog.ShowDialog(this) != DialogResult.OK) return;
                }
                timer.Stop();
                busy = true;
                closing = closeFirst;
                Render();
                try
                {
                    if (closeFirst)
                    {
                        await Task.Run(() => CloseApprovedDiscord(discord));
                        closing = running = false;
                        Render();
                    }
                    await Task.Run(() => Apply(home, standard, discord, action, false, plan.Identity));
                    result = action == Action.RestoreDiscord ? Msg.Restored :
                        action == Action.RemovePlugin ? Msg.Removed : Msg.Installed;
                }
                catch (Exception ex) { error = true; result = ErrorKey(ex); }
                finally { closing = busy = false; Render(); }
            };
            Go.Click += run;
            Remove.Click += run;
            Restore.Click += run;
        }

        public void TryLanguage(Language language)
        {
            picker.SelectedItem = language;
            Require(info.Text == language[Msg.Managed] && Go.Text == language[Msg.Update]
                && Remove.Text == language[Msg.Remove] && Restore.Text == language[Msg.Restore]
                && Restore.BackColor == Red && RightToLeftLayout == language.Rtl, "Incorrect setup language.");
            running = true;
            Render();
            Require(Go.Text == language[Msg.CloseUpdate] && Go.Enabled && Remove.Enabled && Restore.Enabled,
                "Actions must be available while Discord runs.");
            Fits(Go);
            running = false;
            foreach (Msg key in Enum.GetValues(typeof(Msg)))
            {
                result = key;
                Render();
                Require(info.Text == language[key], "Incorrect status language.");
                if (key != Msg.Warning && key != Msg.Loss && key != Msg.Backup && key != Msg.Alternative)
                    Fits(info);
            }
            result = null;
            Render();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }
    }

    static void Window(string home, string discord)
    {
        var standard = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vencord");
        State state = State.Plain;
        Plan detected = null;
        Msg? error = null;
        try
        {
            string resources = Resources(discord);
            Require(resources != null && File.Exists(Path.Combine(Path.GetDirectoryName(resources), "Discord.exe")), Msg.Missing);
            detected = Inspect(home, standard, discord);
            state = detected.State;
            Require(state != State.Custom, Msg.Custom);
        }
        catch (Exception ex) { error = ErrorKey(ex); }
        using (var form = new SetupForm(state, error, detected))
        {
            form.Connect(home, standard, discord);
            Application.Run(form);
        }
    }

    static void Fits(Control control)
    {
        int width = control.Width - control.Padding.Horizontal - 6;
        var flags = TextFormatFlags.NoPrefix | (control is Button ? TextFormatFlags.SingleLine : TextFormatFlags.WordBreak);
        Size size = TextRenderer.MeasureText(control.Text, control.Font, new Size(width, Int32.MaxValue), flags);
        Require(size.Height <= control.Height - control.Padding.Vertical && size.Width <= width,
            "Text does not fit in " + Current.Code + ": " + control.Text);
    }

    static void TestLanguages()
    {
        var original = Current;
        Require(String.Join(",", Languages.Select(l => l.Code)) == "en,ar,es,fr,de,tr,pt-BR,ru", "Unexpected language list.");
        Require(ForCulture("ja").Code == "en", "Fallback must be English.");
        var example = new Plan { State = State.Plugin, Detected = Previous, RevisionId = Latest, Origin = "fixture", DiscordVersion = "1.0.9275" };
        using (var form = new SetupForm(State.Plugin, null, example))
        {
            foreach (var lang in Languages)
            {
                Require(ForCulture(lang.Code.Split('-')[0]) == lang, "Wrong locale mapping.");
                foreach (Msg key in Enum.GetValues(typeof(Msg)))
                    Require(!String.IsNullOrWhiteSpace(lang[key]), "Missing translation.");
                form.TryLanguage(lang);
                foreach (Control c in form.Controls) if (!(c is ComboBox)) Fits(c);
                using (var quit = new SafetyPrompt(lang, true, true))
                {
                    Require(quit.CancelButton == quit.CancelChoice && quit.AcceptButton == quit.CancelChoice
                        && quit.ConfirmChoice.Text == lang[Msg.QuitAccept] && quit.Text == lang[Msg.QuitWarning]
                        && quit.CancelChoice.DialogResult == DialogResult.Cancel, "Unsafe shutdown prompt.");
                    foreach (Control c in quit.Controls) Fits(c);
                }
                using (var prompt = new SafetyPrompt(lang, true))
                {
                    Require(prompt.CancelButton == prompt.CancelChoice && prompt.AcceptButton == prompt.CancelChoice
                        && prompt.CancelChoice.DialogResult == DialogResult.Cancel && prompt.ConfirmChoice.BackColor == Red
                        && prompt.ConfirmChoice.Text == lang[Msg.Confirm] && prompt.Text == lang[Msg.Restore]
                        && prompt.RightToLeftLayout == lang.Rtl, "Unsafe restore prompt.");
                    foreach (Control c in prompt.Controls) Fits(c);
                }
            }
        }
        Current = original;
    }
}
