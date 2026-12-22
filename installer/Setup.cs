// SPDX-License-Identifier: GPL-3.0-or-later
// A per-user wrapper around the unmodified official Vencord Installer CLI.
using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: AssemblyTitle("VcChatNotifier Setup")]
[assembly: AssemblyProduct("VcChatNotifier")]
[assembly: AssemblyVersion("0.1.1.0")]

internal static class Setup
{
    const string Cli = "VencordInstallerCli.exe";
    const string CliHash = "289B1EE0131F7FC07F335B00113C5A88086E0F6039670F068F0580257A18AD48";
    const string Title = "VcChatNotifier 0.1.1";
    static readonly bool Arabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
    static string L(string en, string ar) { return Arabic ? ar : en; }

    static string Hash(Stream input)
    {
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(input)).Replace("-", "");
    }

    static string FileHash(string path)
    {
        using (var input = File.OpenRead(path)) return Hash(input);
    }

    static void Require(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    static string Resources(string discord)
    {
        if (!Directory.Exists(discord)) return null;
        // Match the pinned Windows installer's selection of the resources directory.
        return Directory.GetDirectories(discord, "app-*")
            .Select(d => Path.Combine(d, "resources")).Where(Directory.Exists)
            .OrderBy(d => d, StringComparer.Ordinal).LastOrDefault();
    }

    static string Loader(string resources)
    {
        var main = Path.Combine(resources, "app.asar");
        Require(File.Exists(main), L("Discord's app.asar is missing. Repair Discord first.", "أصلح تثبيت Discord أولاً."));
        if (!File.Exists(Path.Combine(resources, "_app.asar"))) return "";
        Require(new FileInfo(main).Length < 16384, "Unrecognized Discord modification. Restore the original client first.");
        string code = Encoding.UTF8.GetString(File.ReadAllBytes(main)).Replace(@"\\", @"\").Replace('/', '\\');
        Require(code.Contains("patcher.js"), "Unrecognized Discord modification. Restore the original client first.");
        return code.Replace(@"\u0026", "&").Replace(@"\u003c", "<").Replace(@"\u003e", ">");
    }

    static string Unpack(string home, bool stock = false)
    {
        using (var bytes = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
        {
            string digest = Hash(bytes);
            Require(digest == Package.Hash, "Damaged installer. Download it again from Releases.");
            bytes.Position = 0;
            string root = stock ? Path.Combine(home, "Vencord", Guid.NewGuid().ToString("N"))
                : Path.Combine(home, digest.Substring(0, 16));
            Directory.CreateDirectory(Path.Combine(root, "dist"));
            using (var zip = new ZipArchive(bytes, ZipArchiveMode.Read))
            {
                foreach (var item in zip.Entries)
                {
                    Require(item.Name == item.FullName && item.Name != "." && item.Name != ".." &&
                        item.Name.IndexOfAny(Path.GetInvalidFileNameChars()) == -1, "Unexpected file in package.");
                    bool baseAsset = item.Name.StartsWith("stock-", StringComparison.Ordinal);
                    if (stock != baseAsset && item.Name != "LICENSE") continue;
                    string name = baseAsset ? item.Name.Substring(6) : item.Name;
                    string file = Path.Combine(name == Cli ? root : Path.Combine(root, "dist"), name);
                    string expected;
                    using (var stream = item.Open()) expected = Hash(stream);
                    if (item.Name == Cli) Require(expected == CliHash, "Unexpected Vencord Installer version.");
                    if (!File.Exists(file))
                    {
                        using (var dest = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                        using (var stream = item.Open()) stream.CopyTo(dest);
                    }
                    Require(FileHash(file) == expected, "File verification failed for " + item.Name);
                }
            }
            if (!stock) Require(FileHash(Path.Combine(root, Cli)) == CliHash, "Installer verification failed.");
            foreach (string name in new[] { "patcher.js", "renderer.js", "preload.js", "renderer.css" })
                Require(File.Exists(Path.Combine(root, "dist", name)), "Incomplete Vencord package.");
            return root;
        }
    }

    enum Action { Install, RemovePlugin, RestoreDiscord }
    enum State { Plain, Plugin, Standard, Fallback, Custom }

    static string Patcher(string root) { return Path.Combine(root, "dist", "patcher.js"); }
    static bool PointsTo(string loader, string root)
    {
        return loader.IndexOf("require(\"" + Patcher(root) + "\")", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static State Detect(string resources, string home, string standard)
    {
        string code = Loader(resources);
        if (code.Length == 0) return State.Plain;
        if (PointsTo(code, standard)) return State.Standard;
        string prefix = Regex.Escape("require(\"" + home + "\\");
        string suffix = Regex.Escape("\\dist\\patcher.js\")");
        if (Regex.IsMatch(code, prefix + "[a-f0-9]{16}" + suffix, RegexOptions.IgnoreCase)) return State.Plugin;
        if (Regex.IsMatch(code, prefix + @"Vencord\\[a-f0-9]{32}" + suffix, RegexOptions.IgnoreCase)) return State.Fallback;
        return State.Custom;
    }

    // Check only program files. Never read a Vencord settings file, theme or account.
    static bool IsStock(string standard)
    {
        string dist = Path.Combine(standard, "dist");
        if (!File.Exists(Path.Combine(dist, "renderer.js")) || !File.Exists(Patcher(standard))
            || !File.Exists(Path.Combine(dist, "preload.js")) || !File.Exists(Path.Combine(dist, "renderer.css")))
            return false;
        string js = File.ReadAllText(Path.Combine(dist, "renderer.js"));
        return js.Contains("// Standalone: true") && js.Contains("userPlugin:!1")
            && !js.Contains("userPlugin:!0") && !js.Contains("src/userplugins/");
    }

    static void CheckInventory(string standard, string root)
    {
        string previous = File.ReadAllText(Path.Combine(standard, "dist", "renderer.js"));
        string packaged = File.ReadAllText(Path.Combine(root, "dist", "renderer.js"));
        var original = Regex.Matches(previous, "folderName:\"[^\"]+\",userPlugin:!1");
        Require(original.Count > 0 && original.Count == Regex.Matches(previous, "userPlugin:!1").Count &&
            original.Cast<Match>().All(entry => packaged.Contains(entry.Value)),
            L("This build would omit existing plugins. Use the manual installation guide.",
              "هذه النسخة لا تشمل كل إضافاتك. استخدم دليل التثبيت اليدوي."));
    }

    static bool Running()
    {
        var list = Process.GetProcessesByName("Discord");
        foreach (var process in list) process.Dispose();
        return list.Length != 0;
    }

    static void CheckClosed(bool running)
    {
        Require(!running, L("Quit Discord from the system tray, then retry.",
            "أغلق Discord من أيقونته بجوار الساعة ثم أعد المحاولة."));
    }

    static void InvokeCli(string root, string target, string discord, bool restore, bool fixture)
    {
        // The upstream CLI restarts running clients with its own environment. Never
        // let Discord inherit the per-build path as its settings and themes folder.
        if (!fixture) CheckClosed(Running());
        var start = new ProcessStartInfo(Path.Combine(root, Cli),
            (restore ? "-uninstall" : "-install") + " -location \"" + discord + "\"")
        {
            UseShellExecute = false,
            WorkingDirectory = root,
            CreateNoWindow = true
        };
        start.EnvironmentVariables["VENCORD_DEV_INSTALL"] = "1";
        start.EnvironmentVariables["VENCORD_USER_DATA_DIR"] = target;
        if (fixture) start.EnvironmentVariables["LOCALAPPDATA"] = Path.GetDirectoryName(discord);
        using (var p = Process.Start(start))
        {
            p.WaitForExit();
            Require(p.ExitCode == 0, L("Vencord Installer failed. Quit Discord from the tray and retry.",
                "فشل التثبيت. أغلق Discord من جوار الساعة ثم أعد المحاولة."));
        }
        var resources = Resources(discord);
        if (restore)
            Require(Loader(resources) == "", "Could not verify full removal.");
        else
            Require(PointsTo(Loader(resources), target), "Could not verify the new Vencord path.");
    }

    static void Apply(string home, string standard, string discord, Action action, bool fixture)
    {
        if (!fixture) CheckClosed(Running());
        string resources = Resources(discord);
        Require(resources != null, "Discord Stable was not found.");
        State state = Detect(resources, home, standard);
        Require(state != State.Custom, L("Existing custom build protected. Use the manual guide.",
            "نسخة Vencord المخصصة محمية. استخدم دليل التثبيت اليدوي."));
        Require(action != Action.RemovePlugin || state == State.Plugin, "No managed plugin found.");
        Require(action != Action.RestoreDiscord || state != State.Plain, "Discord is already unmodified.");
        bool standardAvailable = IsStock(standard);
        Require(state != State.Standard || standardAvailable, "Unrecognized Vencord build. Setup made no changes.");
        string root = Unpack(home);
        string target = root;
        if (action == Action.RemovePlugin)
        {
            // Keep the original stock installation, including its updater. For a
            // fresh install or legacy 0.1.0, there might be no prior Vencord.
            target = standardAvailable ? standard : Unpack(home, true);
            Require(IsStock(target), "No verified standalone Vencord build is available.");
            CheckInventory(root, target);
        }
        else if (action == Action.Install)
        {
            if (standardAvailable) CheckInventory(standard, root);
            if (state == State.Fallback)
            {
                string fallback = Directory.GetDirectories(Path.Combine(home, "Vencord"))
                    .Single(dir => PointsTo(Loader(resources), dir));
                Require(IsStock(fallback), "Modified standalone build. Use the manual guide.");
                CheckInventory(fallback, root);
            }
        }
        InvokeCli(root, target, discord, action == Action.RestoreDiscord, fixture);
    }

    static void Test()
    {
        string dir = Path.Combine(Path.GetTempPath(), "vc-" + Guid.NewGuid().ToString("N").Substring(0, 16));
        string discord = Path.Combine(dir, "Test Discord");
        string home = Path.Combine(dir, "Test build");
        string standard = Path.Combine(dir, "Standard");
        string resources = Path.Combine(discord, "app-1.0.1", "resources");
        Directory.CreateDirectory(resources);
        try
        {
            string original = Path.Combine(resources, "app.asar");
            File.WriteAllText(original, "fixture");
            bool blocked = false;
            try { CheckClosed(true); } catch (InvalidOperationException) { blocked = true; }
            Require(blocked, "Running-client protection failed.");
            CheckClosed(false);
            Apply(home, standard, discord, Action.Install, true);
            Require(Detect(resources, home, standard) == State.Plugin, "Install failed.");
            Apply(home, standard, discord, Action.Install, true);
            Require(File.ReadAllText(Path.Combine(resources, "_app.asar")) == "fixture", "Backup mismatch.");
            Apply(home, standard, discord, Action.RemovePlugin, true);
            Require(Detect(resources, home, standard) == State.Fallback, "Plugin-only fallback failed.");
            string vanilla = Directory.GetDirectories(Path.Combine(home, "Vencord")).Single();
            Require(IsStock(vanilla), "Expected plugin-free Vencord.");
            Apply(home, standard, discord, Action.Install, true);
            Apply(home, standard, discord, Action.RestoreDiscord, true);
            Require(File.ReadAllText(original) == "fixture", "Restore failed.");

            // Simulate a machine with the official Vencord distribution already present.
            Directory.Move(vanilla, standard);
            string theme = Path.Combine(standard, "themes", "fixture.css");
            string prefs = Path.Combine(standard, "settings", "fixture.json");
            Directory.CreateDirectory(Path.GetDirectoryName(theme));
            Directory.CreateDirectory(Path.GetDirectoryName(prefs));
            File.WriteAllText(theme, "fixture-theme");
            File.WriteAllText(prefs, "fixture-preferences");
            string hash = FileHash(Patcher(standard));
            string root = Unpack(home);
            InvokeCli(root, standard, discord, false, true);
            Require(Detect(resources, home, standard) == State.Standard, "Stock loader not recognized.");
            Apply(home, standard, discord, Action.Install, true);
            Apply(home, standard, discord, Action.RemovePlugin, true);
            Require(Detect(resources, home, standard) == State.Standard, "Original Vencord was not restored.");
            Require(FileHash(Patcher(standard)) == hash && File.ReadAllText(theme) == "fixture-theme"
                && File.ReadAllText(prefs) == "fixture-preferences", "Profile or existing Vencord changed.");
            string legacy = Path.Combine(home, "0123456789ABCDEF");
            Directory.CreateDirectory(Path.Combine(legacy, "dist"));
            InvokeCli(root, legacy, discord, false, true);
            Apply(home, standard, discord, Action.RemovePlugin, true);
            Require(Detect(resources, home, standard) == State.Standard, "Legacy removal failed.");
            string other = Path.Combine(dir, "Another build");
            Directory.CreateDirectory(Path.Combine(other, "dist"));
            InvokeCli(root, other, discord, false, true);
            blocked = false;
            try { Apply(home, standard, discord, Action.Install, true); }
            catch (InvalidOperationException) { blocked = true; }
            Require(blocked && PointsTo(Loader(resources), other), "Custom build was not protected.");
        }
        finally { Directory.Delete(dir, true); }
    }

    static void Window(string home, string discord)
    {
        var resources = Resources(discord);
        Require(resources != null && File.Exists(Path.Combine(Path.GetDirectoryName(resources), "Discord.exe")),
            L("Install Discord Stable for Windows and run it once before setup.",
                "ثبّت Discord Stable لويندوز وافتحه مرة واحدة قبل التثبيت."));
        string standard = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vencord");
        State state = Detect(resources, home, standard);
        Require(state != State.Custom, L("Your custom Vencord build was left intact. Use the manual installation guide.",
            "تركنا نسختك المخصّصة كما هي. استخدم دليل التثبيت اليدوي للحفاظ على إضافاتك."));
        bool ours = state == State.Plugin;
        var form = new Form {
            Text = Title, StartPosition = FormStartPosition.CenterScreen,
            Font = new Font("Segoe UI", 10), ClientSize = new Size(514, 352),
            BackColor = Color.White, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, AutoScaleMode = AutoScaleMode.Dpi,
            RightToLeft = Arabic ? RightToLeft.Yes : RightToLeft.No, RightToLeftLayout = Arabic
        };
        var heading = new Label { Text = "VcChatNotifier", Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(69, 80, 200), Bounds = new Rectangle(24, 16, 458, 45) };
        var info = new Label { Bounds = new Rectangle(26, 66, 462, 90) };
        var go = new Button { Bounds = new Rectangle(26, 161, 462, 45), BackColor = Color.FromArgb(69, 80, 200),
            ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Text = ours ? L("Update / repair", "تحديث أو إصلاح") : L("Install", "تثبيت") };
        var remove = new Button { Bounds = new Rectangle(26, 215, 462, 44), Visible = ours,
            Text = L("Uninstall this plugin", "إزالة هذه الإضافة فقط") };
        var undo = new Button { Bounds = new Rectangle(26, 269, 462, 44), Visible = state != State.Plain,
            ForeColor = Color.FromArgb(163, 37, 49),
            Text = L("Restore original Discord", "استعادة Discord الأصلي") };
        var timer = new System.Windows.Forms.Timer { Interval = 900 };
        EventHandler refresh = (s, e) => {
            bool running = Running();
            go.Enabled = remove.Enabled = undo.Enabled = !running;
            info.Text = running
                ? L("Right-click Discord near the Windows clock and select Quit Discord. Leave this window open. The buttons will unlock automatically.",
                    "انقر بزر الفأرة الأيمن على Discord بجوار الساعة واختر Quit Discord. ستُفعّل الأزرار تلقائيًا بعد إغلاقه.")
                : L("Your settings and themes stay in place. Uninstall this plugin keeps Vencord. Restore original Discord removes Vencord too.",
                    "تبقى إعداداتك وثيماتك محفوظة. إزالة الإضافة فقط تُبقي Vencord. استعادة Discord الأصلي تزيل Vencord أيضًا.");
        };
        timer.Tick += refresh;
        refresh(null, EventArgs.Empty);
        timer.Start();
        bool busy = false;
        form.FormClosing += (s, e) => { if (busy) e.Cancel = true; };
        EventHandler run = async (s, e) => {
            Action action = s == undo ? Action.RestoreDiscord : s == remove ? Action.RemovePlugin : Action.Install;
            if (action == Action.RestoreDiscord && MessageBox.Show(form,
                    L("Warning: back up Vencord first.\n\nYou will lose access to ALL Vencord plugins, themes, settings and custom CSS in Discord. Setup leaves their files on disk, but without a backup you may be unable to recover your customizations.\n\nChoose No, then use Vencord Settings → Backup & Restore in Discord. To remove only VcChatNotifier, choose Uninstall this plugin instead.\n\nRestore original Discord anyway?",
                      "تحذير: انسخ إعدادات Vencord احتياطيًا أولًا.\n\nستفقد الوصول إلى جميع إضافات Vencord وثيماته وإعداداته وتخصيصات CSS داخل Discord. تبقى الملفات على الجهاز، لكن قد يتعذر استرجاع تخصيصاتك دون نسخة احتياطية.\n\nاختر «لا» ثم افتح Backup & Restore من إعدادات Vencord في Discord. إذا أردت إزالة VcChatNotifier وحدها فاختر «إزالة هذه الإضافة فقط».\n\nهل تريد استعادة Discord الأصلي رغم ذلك؟"),
                    Title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, Arabic ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : (MessageBoxOptions)0) != DialogResult.Yes) return;
            timer.Stop();
            go.Enabled = remove.Enabled = undo.Enabled = false;
            busy = true;
            info.Text = L("Keep Discord closed while setup finishes.", "أبقِ Discord مغلقًا حتى انتهاء العملية.");
            try
            {
                await Task.Run(() => Apply(home, standard, discord, action, false));
                info.Text = action == Action.RestoreDiscord ? L("Original Discord restored. Open Discord normally.", "تمت استعادة Discord الأصلي. افتحه كالمعتاد.") :
                    action == Action.RemovePlugin ? L("VcChatNotifier removed. Vencord is still installed. Open Discord normally.",
                    "أُزيلت الإضافة فقط. بقي Vencord مثبتًا. افتح Discord كالمعتاد.") :
                    L("Installed. Open Discord normally to use your usual settings and themes.",
                    "تم التثبيت. افتح Discord كالمعتاد لاستخدام إعداداتك وثيماتك.");
            }
            catch (Exception ex) { info.Text = ex.Message; }
            finally
            {
                busy = false;
                go.Visible = remove.Visible = undo.Visible = false;
                var close = new Button { Bounds = go.Bounds, Text = L("Close", "إغلاق") };
                close.Click += (sender, args) => form.Close();
                form.Controls.Add(close);
            }
        };
        go.Click += run;
        remove.Click += run;
        undo.Click += run;
        form.Controls.AddRange(new Control[] { heading, info, go, remove, undo });
        try { Application.Run(form); } finally { timer.Dispose(); }
    }

    [STAThread]
    static int Main(string[] args)
    {
        bool test = args.Length == 1 && args[0] == "--self-test";
        try
        {
            if (test) { Test(); return 0; }
            bool install = args.Length == 1 && args[0] == "--install";
            if (args.Length != 0 && !install) return 2;
            Application.EnableVisualStyles();
            bool first;
            using (var guard = new Mutex(true, @"Local\VcChatNotifierSetup", out first))
            {
                if (!first) return 2;
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string home = Path.Combine(local, "VcChatNotifier");
                string discord = Path.Combine(local, "Discord");
                if (install)
                {
                    string resources = Resources(discord);
                    Require(resources != null && File.Exists(Path.Combine(Path.GetDirectoryName(resources), "Discord.exe")),
                        "Discord Stable is missing.");
                    Apply(home, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vencord"),
                        discord, Action.Install, false);
                }
                else Window(home, discord);
                GC.KeepAlive(guard);
            }
            return 0;
        }
        catch (Exception ex)
        {
            if (args.Length > 0) Console.Error.WriteLine(ex.Message);
            else MessageBox.Show(ex.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
