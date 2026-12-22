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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: AssemblyTitle("VcChatNotifier Setup")]
[assembly: AssemblyProduct("VcChatNotifier")]
[assembly: AssemblyVersion("0.1.0.0")]

internal static class Setup
{
    const string Cli = "VencordInstallerCli.exe";
    const string CliHash = "289B1EE0131F7FC07F335B00113C5A88086E0F6039670F068F0580257A18AD48";
    const string Title = "VcChatNotifier 0.1.0";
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
        return code;
    }

    static bool IsOurs(string resources, string home)
    {
        return Loader(resources).IndexOf(home + @"\", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static string Unpack(string home)
    {
        using (var bytes = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
        {
            string digest = Hash(bytes);
            Require(digest == Package.Hash, "Damaged installer. Download it again from Releases.");
            bytes.Position = 0;
            string root = Path.Combine(home, digest.Substring(0, 16));
            Directory.CreateDirectory(Path.Combine(root, "dist"));
            using (var zip = new ZipArchive(bytes, ZipArchiveMode.Read))
            {
                foreach (var item in zip.Entries)
                {
                    Require(item.Name == item.FullName && item.Name != "." && item.Name != ".." &&
                        item.Name.IndexOfAny(Path.GetInvalidFileNameChars()) == -1, "Unexpected file in package.");
                    string file = Path.Combine(item.Name == Cli ? root : Path.Combine(root, "dist"), item.Name);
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
            Require(FileHash(Path.Combine(root, Cli)) == CliHash, "Installer verification failed.");
            foreach (string name in new[] { "patcher.js", "renderer.js", "preload.js", "renderer.css" })
                Require(File.Exists(Path.Combine(root, "dist", name)), "Incomplete Vencord package.");
            return root;
        }
    }

    static void Apply(string home, string discord, bool remove, bool fixture)
    {
        var resources = Resources(discord);
        Require(resources != null, "Discord Stable was not found.");
        var ours = IsOurs(resources, home);
        Require(!remove || ours, "This Discord installation is not managed by VcChatNotifier.");
        var root = Unpack(home);
        var start = new ProcessStartInfo(Path.Combine(root, Cli),
            (remove ? "-uninstall" : "-install") + " -location \"" + discord + "\"")
        {
            UseShellExecute = false,
            WorkingDirectory = root,
            CreateNoWindow = true
        };
        // Same environment as Vencord's scripts/runInstaller.mjs, scoped to this child.
        start.EnvironmentVariables["VENCORD_DEV_INSTALL"] = "1";
        start.EnvironmentVariables["VENCORD_USER_DATA_DIR"] = root;
        if (fixture) start.EnvironmentVariables["LOCALAPPDATA"] = Path.GetDirectoryName(discord);
        using (var p = Process.Start(start))
        {
            p.WaitForExit();
            Require(p.ExitCode == 0, L("Vencord Installer failed. Quit Discord from the tray and retry.",
                "فشل التثبيت. أغلق Discord من جوار الساعة ثم أعد المحاولة."));
        }
        if (remove)
            Require(!File.Exists(Path.Combine(resources, "_app.asar")) &&
                File.Exists(Path.Combine(resources, "app.asar")), "Could not verify removal.");
        else
            Require(Loader(resources).IndexOf(Path.Combine(root, "dist", "patcher.js"),
                StringComparison.OrdinalIgnoreCase) >= 0, "Could not verify the new Vencord path.");
    }

    // No user-supplied target. Exercise the real CLI on a disposable mock file only.
    static void Test()
    {
        string dir = Path.Combine(Path.GetTempPath(), "VcChatNotifier-test-" + Guid.NewGuid().ToString("N"));
        string discord = Path.Combine(dir, "Test Discord");
        string home = Path.Combine(dir, "Test build");
        string resources = Path.Combine(discord, "app-1.0.1", "resources");
        Directory.CreateDirectory(resources);
        try
        {
            string original = Path.Combine(resources, "app.asar");
            File.WriteAllText(original, "fixture");
            Require(!IsOurs(resources, home), "False detection.");
            Apply(home, discord, false, true);
            Require(IsOurs(resources, home), "Install failed.");
            Apply(home, discord, false, true);
            Require(File.ReadAllText(Path.Combine(resources, "_app.asar")) == "fixture", "Backup mismatch.");
            Apply(home, discord, true, true);
            Require(File.ReadAllText(original) == "fixture", "Restore failed.");
        }
        finally { Directory.Delete(dir, true); }
    }

    static void Window(string home, string discord)
    {
        var resources = Resources(discord);
        Require(resources != null && File.Exists(Path.Combine(Path.GetDirectoryName(resources), "Discord.exe")),
            L("Install Discord Stable for Windows and run it once before setup.",
                "ثبّت Discord Stable لويندوز وافتحه مرة واحدة قبل التثبيت."));
        bool ours = IsOurs(resources, home);
        var form = new Form {
            Text = Title, StartPosition = FormStartPosition.CenterScreen,
            Font = new Font("Segoe UI", 10), ClientSize = new Size(500, 274),
            BackColor = Color.White, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, AutoScaleMode = AutoScaleMode.Dpi,
            RightToLeft = Arabic ? RightToLeft.Yes : RightToLeft.No, RightToLeftLayout = Arabic
        };
        var heading = new Label { Text = "VcChatNotifier", Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(69, 80, 200), Bounds = new Rectangle(24, 18, 450, 48) };
        var info = new Label { Bounds = new Rectangle(26, 76, 446, 116),
            Text = L("Install a custom Vencord build on Discord Stable for Windows. It replaces the active build. Other custom plugins will be unavailable.\n\nFinish any call first. Discord will restart if running.",
                "سيتم ربط Discord Stable بنسخة Vencord تتضمن الإضافة. لن تعمل إضافاتك المخصصة الأخرى ضمن هذه النسخة.\n\nأنه مكالمتك أولاً. سيعاد تشغيل Discord إذا كان مفتوحًا.") };
        var go = new Button { Bounds = new Rectangle(26, 205, 208, 44), BackColor = Color.FromArgb(69, 80, 200),
            ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Text = ours ? L("Update / repair", "تحديث أو إصلاح") : L("Install", "تثبيت") };
        var undo = new Button { Bounds = new Rectangle(246, 205, 228, 44), Visible = ours,
            Text = L("Restore original Discord", "استعادة Discord الأصلي") };
        bool busy = false;
        form.FormClosing += (s, e) => { if (busy) e.Cancel = true; };
        EventHandler run = async (s, e) => {
            bool remove = s == undo;
            go.Enabled = undo.Enabled = false;
            busy = true;
            info.Text = L("Working… Please wait.", "جارٍ التنفيذ… انتظر قليلًا.");
            try
            {
                await Task.Run(() => Apply(home, discord, remove, false));
                info.Text = remove ? L("Original Discord restored.", "تمت استعادة Discord الأصلي.") :
                    L("Installed. Open Discord if needed. If you previously switched the plugin off, enable VcChatNotifier under Vencord Settings → Plugins.",
                      "اكتمل التثبيت. افتح Discord إذا لزم الأمر. إذا عطّلت الإضافة سابقًا، فعّلها ضمن Vencord Settings ثم Plugins.");
            }
            catch (Exception ex) { info.Text = ex.Message; }
            finally
            {
                busy = false;
                go.Visible = undo.Visible = false;
                var close = new Button { Bounds = go.Bounds, Text = L("Close", "إغلاق") };
                close.Click += (sender, args) => form.Close();
                form.Controls.Add(close);
            }
        };
        go.Click += run;
        undo.Click += run;
        form.Controls.AddRange(new Control[] { heading, info, go, undo });
        Application.Run(form);
    }

    [STAThread]
    static int Main(string[] args)
    {
        bool test = args.Length == 1 && args[0] == "--self-test";
        try
        {
            if (test) { Test(); return 0; }
            if (args.Length != 0) return 2;
            Application.EnableVisualStyles();
            bool first;
            using (var guard = new Mutex(true, @"Local\VcChatNotifierSetup", out first))
            {
                if (!first) return 2;
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                Window(Path.Combine(local, "VcChatNotifier"), Path.Combine(local, "Discord"));
                GC.KeepAlive(guard);
            }
            return 0;
        }
        catch (Exception ex)
        {
            if (test) Console.Error.WriteLine(ex.Message);
            else MessageBox.Show(ex.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
