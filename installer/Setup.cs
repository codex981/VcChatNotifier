// SPDX-License-Identifier: GPL-3.0-or-later
// A per-user wrapper around the unmodified official Vencord Installer CLI.
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("VcChatNotifier Setup")]
[assembly: AssemblyProduct("VcChatNotifier")]
[assembly: AssemblyVersion("0.1.4.0")]

internal static partial class Setup
{
    const string Cli = "VencordInstallerCli.exe";
    const string CliHash = "289B1EE0131F7FC07F335B00113C5A88086E0F6039670F068F0580257A18AD48";
    const string Title = "VcChatNotifier 0.1.4";

    static string Hash(Stream input)
    {
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(input)).Replace("-", "");
    }

    static string FileHash(string path)
    {
        using (var input = File.OpenRead(path)) return Hash(input);
    }

    sealed class SetupProblem : InvalidOperationException
    {
        public readonly Msg Key;
        public SetupProblem(Msg key) : base(Current[key]) { Key = key; }
    }

    static void Require(bool ok, Msg key)
    {
        if (!ok) throw new SetupProblem(key);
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
        Require(File.Exists(main), Msg.Missing);
        if (!File.Exists(Path.Combine(resources, "_app.asar"))) return "";
        Require(new FileInfo(main).Length < 16384, Msg.Custom);
        string code = Encoding.UTF8.GetString(File.ReadAllBytes(main)).Replace(@"\\", @"\").Replace('/', '\\');
        Require(code.Contains("patcher.js"), Msg.Custom);
        return code.Replace(@"\u0026", "&").Replace(@"\u003c", "<").Replace(@"\u003e", ">");
    }

    // Each payload contains the plugin build and the corresponding stock files.
    // The two hashes come from independent, pinned Windows builds.
    const string Latest = "39263b0";
    const string Previous = "6955774";
    static string Unpack(string home, bool stock = false, string revision = Latest, string stockId = null)
    {
        bool fromFeed = IsOnline(revision);
        Require(fromFeed || revision == Latest || revision == Previous, Msg.Unsupported);
        bool old = revision == Previous;
        using (var bytes = fromFeed ? new MemoryStream(online.Data, false) :
            Assembly.GetExecutingAssembly().GetManifestResourceStream(old ? "previous.zip" : "payload.zip"))
        {
            string digest = Hash(bytes);
            Require(digest == (fromFeed ? online.Digest : old ? Package.Previous : Package.Hash), Msg.Damaged);
            bytes.Position = 0;
            if (stockId != null)
            {
                using (var key = new MemoryStream(Encoding.ASCII.GetBytes(digest + stockId))) digest = Hash(key);
            }
            string root = stock ? Path.Combine(home, "Vencord", Guid.NewGuid().ToString("N"))
                : Path.Combine(home, digest.Substring(0, 16));
            Directory.CreateDirectory(Path.Combine(root, "dist"));
            using (var zip = new ZipArchive(bytes, ZipArchiveMode.Read))
            {
                foreach (var item in zip.Entries)
                {
                    Require(item.Name == item.FullName && item.Name != "." && item.Name != ".." &&
                        item.Name.IndexOfAny(Path.GetInvalidFileNameChars()) == -1, Msg.Damaged);
                    bool baseAsset = item.Name.StartsWith("stock-", StringComparison.Ordinal);
                    if (stock != baseAsset && item.Name != "LICENSE") continue;
                    string name = baseAsset ? item.Name.Substring(6) : item.Name;
                    string file = Path.Combine(root, "dist", name);
                    string expected;
                    using (var stream = item.Open()) expected = Hash(stream);
                    if (!File.Exists(file))
                    {
                        using (var dest = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                        using (var stream = item.Open()) stream.CopyTo(dest);
                    }
                    Require(FileHash(file) == expected, Msg.Damaged);
                }
            }
            if (!stock) ExtractCli(root);
            foreach (string name in new[] { "patcher.js", "renderer.js", "preload.js", "renderer.css" })
                Require(File.Exists(Path.Combine(root, "dist", name)), Msg.Damaged);
            return root;
        }
    }

    // Only the pinned local installer is permitted to change the loader.
    static void ExtractCli(string root)
    {
        string path = Path.Combine(root, Cli);
        Directory.CreateDirectory(root);
        if (!File.Exists(path))
        {
            using (var input = Assembly.GetExecutingAssembly().GetManifestResourceStream(Cli))
            {
                Require(input != null && Hash(input) == CliHash, Msg.Damaged);
                input.Position = 0;
                using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    input.CopyTo(output);
            }
        }
        Require(FileHash(path) == CliHash, Msg.Damaged);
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

    static string Revision(string root)
    {
        if (String.IsNullOrEmpty(root) || !File.Exists(Patcher(root))) return null;
        return ReadRevision(Patcher(root));
    }

    static string ReadRevision(string path)
    {
        using (var stream = new StreamReader(path))
        {
            var header = stream.ReadLine() ?? "";
            var match = Regex.Match(header, @"^// Vencord ([a-f0-9]{7})[a-f0-9]{0,33}$", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value.ToLowerInvariant() : null;
        }
    }

    static string Describe(string id)
    {
        if (id == Latest) return "1.15.23 (" + Latest + ")";
        if (id == Previous) return "1.15.22 (" + Previous + ")";
        return id ?? "—";
    }

    static string FindBuild(string home, string loader, bool fallback)
    {
        string parent = fallback ? Path.Combine(home, "Vencord") : home;
        if (!Directory.Exists(parent)) return null;
        return Directory.GetDirectories(parent).FirstOrDefault(p => PointsTo(loader, p));
    }

    // Remember only an opaque ID for an installer-created stock build.
    // Never use a user-provided path as a destination or copy any profile.
    static string FallbackOrigin(string home, string active)
    {
        if (active == null) return null;
        string marker = Path.Combine(active, "original-stock.id");
        if (!File.Exists(marker)) return null;
        string id = File.ReadAllText(marker).Trim();
        Require(Regex.IsMatch(id, @"^[a-fA-F0-9]{32}$"), Msg.Changed);
        string root = Path.Combine(home, "Vencord", id);
        Require(IsStock(root), Msg.Changed);
        return root;
    }

    sealed class Plan
    {
        public State State;
        public string DiscordVersion;
        public string Detected;
        public string RevisionId;
        public string Origin;
        public bool Fresh { get { return State == State.Plain && Origin == null; } }
        public bool Supported { get { return IsEmbedded(RevisionId) || IsOnline(RevisionId); } }
        public string Summary
        {
            get
            {
                return "Discord " + DiscordVersion + "     ·     Vencord " + Describe(Detected) +
                    (Supported && Detected != RevisionId ? "  →  " + Describe(RevisionId) : "");
            }
        }

        public string Identity
        {
            get { return String.Join("|", State.ToString(), DiscordVersion, Detected, RevisionId, Origin); }
        }
    }

    static Plan Inspect(string home, string standard, string discord)
    {
        string resources = Resources(discord);
        Require(resources != null, Msg.Missing);
        string versionDir = Path.GetDirectoryName(resources);
        string version = Path.GetFileName(versionDir).Substring(4);
        var exe = Path.Combine(versionDir, "Discord.exe");
        if (File.Exists(exe))
        {
            string product = FileVersionInfo.GetVersionInfo(exe).ProductVersion;
            if (!String.IsNullOrEmpty(product)) version = product;
        }
        var plan = new Plan { DiscordVersion = version, State = Detect(resources, home, standard) };
        string loader = Loader(resources);
        bool hasStock = IsStock(standard);
        if (plan.State == State.Standard && !hasStock) plan.State = State.Custom;
        if (plan.State == State.Custom) return plan;

        string active = null;
        if (plan.State == State.Plugin) active = FindBuild(home, loader, false);
        if (plan.State == State.Fallback) active = FindBuild(home, loader, true);
        if (plan.State == State.Standard) active = standard;
        plan.Detected = Revision(active);
        if (plan.State == State.Fallback)
        {
            Require(active != null && IsStock(active), Msg.Custom);
            plan.Origin = active;
        }
        else if (plan.State == State.Plugin) plan.Origin = FallbackOrigin(home, active);
        if (plan.Origin == null && hasStock) plan.Origin = standard;
        if (plan.Origin != null)
        {
            plan.RevisionId = Revision(plan.Origin);
            // An interrupted external repair can leave a mixed pair of builds.
            // Detect it before asking to close Discord or changing the loader.
            if (ReadRevision(Path.Combine(plan.Origin, "dist", "renderer.js")) != plan.RevisionId)
                plan.RevisionId = null;
        }
        else plan.RevisionId = plan.Fresh && online != null ? online.Id : plan.Detected ?? Latest;
        return plan;
    }

    static void CheckInventory(string standard, string root)
    {
        string previous = File.ReadAllText(Path.Combine(standard, "dist", "renderer.js"));
        string packaged = File.ReadAllText(Path.Combine(root, "dist", "renderer.js"));
        var original = Regex.Matches(previous, "folderName:\"[^\"]+\",userPlugin:!1");
        Require(original.Count > 0 && original.Count == Regex.Matches(previous, "userPlugin:!1").Count &&
            original.Cast<Match>().All(entry => packaged.Contains(entry.Value)),
            Msg.Custom);
    }

    static bool Running()
    {
        var list = Process.GetProcessesByName("Discord");
        foreach (var process in list) process.Dispose();
        return list.Length != 0;
    }

    static void CheckClosed(bool running)
    {
        Require(!running, Msg.CloseFailed);
    }

    static bool StableExecutable(string discord, string file)
    {
        if (String.IsNullOrEmpty(file)) return false;
        string folder = Path.GetDirectoryName(file);
        return String.Equals(Path.GetFileName(file), "Discord.exe", StringComparison.OrdinalIgnoreCase)
            && Regex.IsMatch(Path.GetFileName(folder), @"^app-[0-9]+(\.[0-9]+)+$")
            && String.Equals(Path.GetDirectoryName(folder), discord, StringComparison.OrdinalIgnoreCase);
    }

    // A process name alone is never enough. Check the path and Windows session
    // before the graceful close and again before any forced exit.
    static void StopClients(Process[] clients, Func<string, bool> allowed, int graceMs)
    {
        int session;
        using (var current = Process.GetCurrentProcess()) session = current.SessionId;
        Func<Process, bool> verified = p =>
        {
            if (p.HasExited) return false;
            try { return p.SessionId == session && allowed(p.MainModule.FileName); }
            catch (System.ComponentModel.Win32Exception) { if (p.HasExited) return false; throw; }
            catch (InvalidOperationException) { if (p.HasExited) return false; throw; }
        };

        foreach (var p in clients)
            if (verified(p) && p.MainWindowHandle != IntPtr.Zero) p.CloseMainWindow();

        var watch = Stopwatch.StartNew();
        while (watch.ElapsedMilliseconds < graceMs && clients.Any(p => !p.HasExited))
            Thread.Sleep(100);

        foreach (var p in clients)
        {
            if (!verified(p)) continue;
            try { p.Kill(); }
            catch (InvalidOperationException) { if (!p.HasExited) throw; }
            catch (System.ComponentModel.Win32Exception) { if (!p.HasExited) throw; }
        }
        foreach (var p in clients)
            if (verified(p)) Require(p.WaitForExit(4000), Msg.CloseFailed);
    }

    static void CloseApprovedDiscord(string discord)
    {
        var clients = Process.GetProcessesByName("Discord");
        try
        {
            StopClients(clients, file => StableExecutable(discord, file), 5000);
            CheckClosed(Running());
        }
        catch (Exception) { throw new SetupProblem(Msg.CloseFailed); }
        finally { foreach (var p in clients) p.Dispose(); }
    }

    // The only process stopped in this test is our own short-lived child.
    static void TestShutdown()
    {
        const string root = @"C:\Fixture\Discord";
        Require(StableExecutable(root, root + @"\app-1.0.9275\Discord.exe"), "Stable client not recognized.");
        foreach (var file in new[] { @"C:\Fixture\DiscordPTB\app-1.0.1\Discord.exe",
            root + @"\app-1.0.1\Other.exe", root + @"\unrelated\Discord.exe",
            root + @"\app-1.0.1\subdir\Discord.exe" })
            Require(!StableExecutable(root, file), "Unsafe shutdown target.");
        string self = Assembly.GetExecutingAssembly().Location;
        var start = new ProcessStartInfo(self, "--self-test-wait") { UseShellExecute = false, CreateNoWindow = true };
        using (var child = Process.Start(start))
        {
            StopClients(new[] { child }, file => StableExecutable(root, file), 0);
            Require(!child.HasExited, "An unrelated executable was closed.");
            StopClients(new[] { child }, file => String.Equals(file, self, StringComparison.OrdinalIgnoreCase), 150);
            Require(child.WaitForExit(3000), "The test child did not exit.");
        }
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
            Require(p.ExitCode == 0, Msg.Failed);
        }
        var resources = Resources(discord);
        if (restore)
            Require(Loader(resources) == "", Msg.Verify);
        else
            Require(PointsTo(Loader(resources), target), Msg.Verify);
    }

    static void Apply(string home, string standard, string discord, Action action, bool fixture, string expectedIdentity = null)
    {
        if (!fixture) CheckClosed(Running());
        var plan = Inspect(home, standard, discord);
        Require(expectedIdentity == null || expectedIdentity == plan.Identity, Msg.Changed);
        Require(plan.State != State.Custom, Msg.Custom);
        Require(action != Action.RemovePlugin || plan.State == State.Plugin, Msg.Changed);
        Require(action != Action.RestoreDiscord || plan.State != State.Plain, Msg.Changed);
        if (action == Action.Install) Require(plan.Supported, Msg.Unsupported);

        // The original installation and profile stay in place. Only the loader
        // switches, after validating the selected build against that installation.
        string revision = plan.Supported ? plan.RevisionId : Latest;
        string stockId = plan.Origin != null && plan.Origin != standard ? Path.GetFileName(plan.Origin) : null;
        string root;
        if (action == Action.Install)
        {
            if (IsOnline(revision)) ValidateBundle(revision, online.Data, online.Digest, plan.Origin);
            // A first online install needs its matching plugin-free files even
            // when the computer is offline at removal time.
            if (plan.Fresh && IsOnline(revision))
                stockId = Path.GetFileName(Unpack(home, true, revision));
            root = Unpack(home, false, revision, stockId);
        }
        else
        {
            root = Path.Combine(home, "Installer", CliHash.Substring(0, 16));
            ExtractCli(root);
        }
        string target = root;
        if (action == Action.RemovePlugin)
        {
            // Return to the same installation even if it was updated externally.
            // Comparing it against another Vencord release could block removal.
            target = plan.Origin ?? Unpack(home, true, revision);
            Require(IsStock(target), Msg.Damaged);
        }
        else if (action == Action.Install)
        {
            Require(Revision(root) == plan.RevisionId, Msg.Damaged);
            if (plan.Origin != null) CheckInventory(plan.Origin, root);
            if (stockId != null) File.WriteAllText(Path.Combine(root, "original-stock.id"), stockId);
        }
        Require(plan.Identity == Inspect(home, standard, discord).Identity, Msg.Changed);
        InvokeCli(root, target, discord, action == Action.RestoreDiscord, fixture);
    }

    // Only called with isolated test directories. Never fingerprint user data.
    static string FixtureFingerprint(string root)
    {
        return String.Join("|", Directory.GetFiles(root, "*", SearchOption.AllDirectories)
            .OrderBy(p => p, StringComparer.Ordinal).Select(p => p.Substring(root.Length) + ":" + FileHash(p)));
    }

    static void TestStockCycle(string home, string standard, string discord, string revision)
    {
        var original = Inspect(home, standard, discord);
        Require(original.State == State.Standard && original.DiscordVersion == "1.0.9275"
            && original.Detected == revision && original.RevisionId == revision && original.Supported,
            "Incorrect host or Vencord detection.");
        var resources = Resources(discord);
        string loader = FileHash(Path.Combine(resources, "app.asar"));
        string baseline = FixtureFingerprint(standard);
        Apply(home, standard, discord, Action.Install, true, original.Identity);
        var installed = Inspect(home, standard, discord);
        Require(installed.State == State.Plugin && installed.Detected == revision, "Wrong plugin build.");
        var active = FindBuild(home, Loader(resources), false);
        CheckInventory(standard, active);
        CheckInventory(active, standard);
        Require(File.ReadAllText(Path.Combine(active, "dist", "renderer.js")).Contains("name:\"VcChatNotifier\""),
            "Plugin missing.");
        Require(FixtureFingerprint(standard) == baseline, "Install touched original files.");
        Apply(home, standard, discord, Action.Install, true, installed.Identity);
        Apply(home, standard, discord, Action.RemovePlugin, true);
        Require(Detect(resources, home, standard) == State.Standard && FileHash(Path.Combine(resources, "app.asar")) == loader,
            "Original loader not restored.");
        Require(FixtureFingerprint(standard) == baseline, "Repair or removal modified original files.");
    }

    static void Test()
    {
        string dir = Path.Combine(Path.GetTempPath(), "vc-" + Guid.NewGuid().ToString("N").Substring(0, 16));
        string discord = Path.Combine(dir, "Test Discord");
        string home = Path.Combine(dir, "Test build");
        string standard = Path.Combine(dir, "Standard");
        string resources = Path.Combine(discord, "app-1.0.9275", "resources");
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
            Apply(home, standard, discord, Action.RemovePlugin, true);
            Require(PointsTo(Loader(resources), vanilla), "Standalone fallback was not preserved.");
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
            TestStockCycle(home, standard, discord, Latest);
            Require(Detect(resources, home, standard) == State.Standard, "Original Vencord was not restored.");
            Require(FileHash(Patcher(standard)) == hash && File.ReadAllText(theme) == "fixture-theme"
                && File.ReadAllText(prefs) == "fixture-preferences", "Profile or existing Vencord changed.");
            string legacy = Path.Combine(home, "0123456789ABCDEF");
            Directory.CreateDirectory(Path.Combine(legacy, "dist"));
            InvokeCli(root, legacy, discord, false, true);
            Apply(home, standard, discord, Action.RemovePlugin, true);
            Require(Detect(resources, home, standard) == State.Standard, "Legacy removal failed.");
            // Reproduce the original failure: an external Vencord repair upgrades
            // 6955774 to 39263b0, including a renamed plugin and an added plugin.
            string older = Unpack(home, true, Previous);
            InvokeCli(root, older, discord, false, true);
            TestStockCycle(home, older, discord, Previous);
            Apply(home, older, discord, Action.Install, true);
            var stale = Inspect(home, older, discord);
            InvokeCli(root, standard, discord, false, true);
            blocked = false;
            try { Apply(home, standard, discord, Action.Install, true, stale.Identity); }
            catch (SetupProblem ex) { blocked = ex.Key == Msg.Changed; }
            Require(blocked && PointsTo(Loader(resources), standard), "A stale setup choice was applied.");
            TestStockCycle(home, standard, discord, Latest);
            File.WriteAllText(Patcher(older), "// Vencord " + Latest);
            InvokeCli(root, older, discord, false, true);
            Require(!Inspect(home, older, discord).Supported, "Mixed revisions passed preflight.");
            File.WriteAllText(Patcher(older), "// Vencord abcdef0");
            File.WriteAllText(Path.Combine(older, "dist", "renderer.js"), "// Vencord abcdef0\n// Standalone: true\nuserPlugin:!1");
            InvokeCli(root, older, discord, false, true);
            blocked = false;
            try { Apply(home, older, discord, Action.Install, true); }
            catch (SetupProblem ex) { blocked = ex.Key == Msg.Unsupported; }
            Require(blocked && PointsTo(Loader(resources), older), "Unexpected revision was replaced.");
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

    [STAThread]
    static int Main(string[] args)
    {
        bool test = args.Length == 1 && args[0] == "--self-test";
        try
        {
            LoadLanguages();
            if (args.Length == 1 && args[0] == "--self-test-wait") { Thread.Sleep(12000); return 0; }
            if (test) { TestLanguages(); TestShutdown(); Test(); TestFeed(Latest, false); return 0; }
            if (args.Length == 2 && (args[0] == "--self-test-feed" || args[0] == "--self-test-online"))
            {
                TestFeed(args[1], args[0] == "--self-test-online");
                return 0;
            }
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
                        Msg.Missing);
                    string standard = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vencord");
                    var plan = Inspect(home, standard, discord);
                    Prepare(plan);
                    Apply(home, standard, discord, Action.Install, false, plan.Identity);
                }
                else Window(home, discord);
                GC.KeepAlive(guard);
            }
            return 0;
        }
        catch (Exception ex)
        {
            if (args.Length > 0) Console.Error.WriteLine(ex.Message);
            else MessageBox.Show(Current[ErrorKey(ex)], Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
