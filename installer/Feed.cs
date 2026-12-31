// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;
using System.Threading;

internal static partial class Setup
{
    // The feed carries only the Vencord files. The CLI always comes from the EXE.
    const string FeedRepo = "codex981/VcChatNotifier";
    const string Api = "https://api.github.com/repos/";
    static readonly string[] Assets = {
        "patcher.js", "patcher.js.map", "patcher.js.LEGAL.txt", "preload.js", "preload.js.map",
        "renderer.js", "renderer.js.map", "renderer.js.LEGAL.txt", "renderer.css", "renderer.css.map"
    };

    [DataContract]
    sealed class ReleaseInfo
    {
        [DataMember] public string tag_name { get; set; }
        [DataMember] public string name { get; set; }
        [DataMember] public bool draft { get; set; }
        [DataMember] public AssetInfo[] assets { get; set; }
    }

    [DataContract]
    sealed class AssetInfo
    {
        [DataMember] public string name { get; set; }
        [DataMember] public string digest { get; set; }
        [DataMember] public long size { get; set; }
        [DataMember] public string state { get; set; }
    }

    sealed class Bundle
    {
        public string Id;
        public byte[] Data;
        public string Digest;
    }
    // Valid only during this installer process. Reopening setup rechecks GitHub.
    static Bundle online;

    static bool ValidId(string id)
    {
        return id != null && Regex.IsMatch(id, @"\A[a-f0-9]{7}\z");
    }

    // In fixture mode, exercise the online path even for an embedded revision.
    static bool testWithoutEmbedded;
    static bool IsEmbedded(string id) { return !testWithoutEmbedded && (id == Latest || id == Previous); }

    static bool IsOnline(string id) { return online != null && online.Id == id; }

    static byte[] Download(string address, int limit)
    {
        // DNS and upstream errors can be brief. Never retry a missing package,
        // mismatched digest, invalid archive or failed compatibility check.
        for (int attempt = 0; ; attempt++)
        {
            try { return DownloadOnce(address, limit); }
            catch (HttpRequestException) { if (attempt != 0) throw; }
            catch (WebException) { if (attempt != 0) throw; }
            catch (IOException) { if (attempt != 0) throw; }
            Thread.Sleep(900);
        }
    }

    static byte[] DownloadOnce(string address, int limit)
    {
        var uri = new Uri(address);
        using (var handler = new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false, UseDefaultCredentials = false })
        using (var client = new HttpClient(handler))
        using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(limit < 1024 * 1024 ? 12 : 75)))
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd("VcChatNotifier-Setup/0.1");
            for (int i = 0; i < 4; i++)
            {
                Require(uri.Scheme == "https" && uri.IsDefaultPort && uri.UserInfo == "" &&
                    (uri.Host == "api.github.com" || uri.Host == "github.com" ||
                    uri.Host == "release-assets.githubusercontent.com" || uri.Host == "objects.githubusercontent.com"), Msg.Damaged);
                using (var response = client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, timeout.Token).GetAwaiter().GetResult())
                {
                    if ((int)response.StatusCode >= 300 && (int)response.StatusCode <= 399 && response.Headers.Location != null)
                    {
                        uri = new Uri(uri, response.Headers.Location);
                        continue;
                    }
                    if (response.StatusCode == HttpStatusCode.NotFound) throw new SetupProblem(Msg.Unsupported);
                    if ((int)response.StatusCode >= 500) throw new HttpRequestException("GitHub unavailable.");
                    Require(response.StatusCode == HttpStatusCode.OK, Msg.Offline);
                    Require((response.Content.Headers.ContentLength ?? 0) <= limit, Msg.Damaged);
                    using (var stream = response.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                    using (var cancel = timeout.Token.Register(() => stream.Dispose()))
                    using (var result = new MemoryStream())
                    {
                        var buffer = new byte[32768];
                        int n;
                        while ((n = stream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            Require(result.Length + n <= limit, Msg.Damaged);
                            result.Write(buffer, 0, n);
                        }
                        return result.ToArray();
                    }
                }
            }
        }
        throw new SetupProblem(Msg.Offline);
    }

    static ReleaseInfo Release(string repo, string tag)
    {
        using (var stream = new MemoryStream(Download(Api + repo + "/releases/tags/" + tag, 512 * 1024)))
        {
            var release = (ReleaseInfo)new DataContractJsonSerializer(typeof(ReleaseInfo)).ReadObject(stream);
            Require(release != null && !release.draft && release.tag_name == tag && release.assets != null, Msg.Damaged);
            return release;
        }
    }

    static string Header(ZipArchive zip, string name)
    {
        using (var reader = new StreamReader(zip.GetEntry(name).Open()))
            return reader.ReadLine();
    }

    static Bundle ValidateBundle(string id, byte[] data, string digest, string origin)
    {
        Require(ValidId(id) && digest != null && Regex.IsMatch(digest, @"\A[A-Fa-f0-9]{64}\z"), Msg.Damaged);
        using (var stream = new MemoryStream(data, false))
        {
            Require(Hash(stream) == digest.ToUpperInvariant(), Msg.Damaged);
            stream.Position = 0;
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                var expected = Assets.Concat(Assets.Select(n => "stock-" + n)).Concat(new[] { "LICENSE" }).ToArray();
                Require(zip.Entries.Count == expected.Length && expected.All(n => zip.GetEntry(n) != null)
                    && zip.Entries.All(e => e.Length > 0 && e.Length <= 48 * 1024 * 1024)
                    && zip.Entries.Sum(e => e.Length) <= 96 * 1024 * 1024, Msg.Damaged);
                foreach (var file in new[] { "patcher.js", "renderer.js" })
                {
                    Require(Regex.IsMatch(Header(zip, file) ?? "", @"\A// Vencord " + id + @"[a-f0-9]{33}\z") &&
                        Header(zip, "stock-" + file) == "// Vencord " + id, Msg.Damaged);
                }
                if (origin != null)
                    foreach (var file in new[] { "patcher.js", "preload.js", "renderer.js", "renderer.css" })
                        using (var stock = zip.GetEntry("stock-" + file).Open())
                            Require(Hash(stock) == FileHash(Path.Combine(origin, "dist", file)), Msg.Custom);
                using (var reader = new StreamReader(zip.GetEntry("renderer.js").Open()))
                {
                    string js = reader.ReadToEnd();
                    Require(js.Contains("name:\"VcChatNotifier\"") && js.Contains("Updater Disabled: true") &&
                        Regex.Matches(js, "userPlugin:!0").Count == 1, Msg.Damaged);
                }
            }
        }
        return new Bundle { Id = id, Data = data, Digest = digest.ToUpperInvariant() };
    }

    static Bundle FetchBundle(string id, string origin)
    {
        Require(ValidId(id), Msg.Unsupported);
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        string tag = "compat-v1-" + id;
        string name = "vc-" + id + ".zip";
        var asset = Release(FeedRepo, tag).assets.SingleOrDefault(a => a.name == name);
        Require(asset != null && asset.state == "uploaded" && asset.digest != null &&
            Regex.IsMatch(asset.digest, @"\Asha256:[0-9a-f]{64}\z") && asset.size > 0 && asset.size <= 24 * 1024 * 1024, Msg.Damaged);
        var data = Download("https://github.com/" + FeedRepo + "/releases/download/" + tag + "/" + name, (int)asset.size);
        Require(data.Length == asset.size, Msg.Damaged);
        return ValidateBundle(id, data, asset.digest.Substring(7), origin);
    }

    static void Prepare(Plan plan)
    {
        if (plan.Fresh)
        {
            // Existing Vencord installations always use their exact revision.
            // A clean machine can use the latest tested official release instead.
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                var release = Release("Vendicated/Vencord", "devbuild");
                string id = Regex.Match(release.name ?? "", @"\ADevBuild ([0-9a-f]{7})\z").Groups[1].Value;
                if (ValidId(id) && !IsEmbedded(id))
                {
                    online = FetchBundle(id, null);
                    plan.RevisionId = id;
                }
            }
            catch (SetupProblem ex)
            {
                if (ex.Key != Msg.Unsupported && ex.Key != Msg.Offline) throw;
            }
            catch (HttpRequestException) { }
            catch (OperationCanceledException) { }
            catch (IOException) { }
            catch (WebException) { }
            return;
        }
        if (plan.State == State.Custom || plan.Supported) return;
        Require(ValidId(plan.RevisionId), Msg.Unsupported);
        try { online = FetchBundle(plan.RevisionId, plan.Origin); }
        catch (SetupProblem) { throw; }
        catch (InvalidDataException) { throw new SetupProblem(Msg.Damaged); }
        catch (Exception ex)
        {
            if (ex is HttpRequestException || ex is OperationCanceledException || ex is IOException || ex is WebException)
                throw new SetupProblem(Msg.Offline);
            throw new SetupProblem(Msg.Damaged);
        }
    }

    // Both entry points use only generated files, never a live Discord path.
    static void TestFeed(string id, bool network)
    {
        Require(ValidId(id), Msg.Unsupported);
        testWithoutEmbedded = true;
        if (network)
        {
            var plan = new Plan { RevisionId = id, State = State.Standard };
            Require(!plan.Supported, "Test must use the remote feed.");
            Prepare(plan);
            Require(plan.Supported, "New revision did not become available.");
        }
        else
        {
            using (var resource = typeof(Setup).Assembly.GetManifestResourceStream("payload.zip"))
            using (var buffer = new MemoryStream())
            {
                resource.CopyTo(buffer);
                byte[] data = buffer.ToArray();
                bool blocked = false;
                try { ValidateBundle(id, data, new string('0', 64), null); }
                catch (SetupProblem ex) { blocked = ex.Key == Msg.Damaged; }
                Require(blocked, "Tampered feed accepted.");
                blocked = false;
                try { ValidateBundle(id == "abcdef0" ? "abcd123" : "abcdef0", data, Package.Hash, null); }
                catch (SetupProblem ex) { blocked = ex.Key == Msg.Damaged; }
                Require(blocked, "Mismatched feed accepted.");
                online = ValidateBundle(id, data, Package.Hash, null);
            }
        }
        string dir = Path.Combine(Path.GetTempPath(), "vc-feed-" + Guid.NewGuid().ToString("N"));
        string discord = Path.Combine(dir, "Test Discord");
        string home = Path.Combine(dir, "Test Build");
        string resources = Path.Combine(discord, "app-1.0.9275", "resources");
        Directory.CreateDirectory(resources);
        try
        {
            File.WriteAllText(Path.Combine(resources, "app.asar"), "fixture");
            string absent = Path.Combine(dir, "No Vencord");
            Apply(home, absent, discord, Action.Install, true);
            var saved = online;
            online = null;
            Apply(home, absent, discord, Action.RemovePlugin, true);
            var withoutPlugin = Inspect(home, absent, discord);
            Require(withoutPlugin.State == State.Fallback && withoutPlugin.Detected == id, "Missing offline stock copy.");
            Apply(home, absent, discord, Action.RestoreDiscord, true);
            online = saved;
            string standard = Unpack(home, true, id);
            File.WriteAllText(Path.Combine(standard, "fixture.css"), "fixture-theme");
            File.WriteAllText(Path.Combine(standard, "fixture.json"), "fixture-settings");
            ValidateBundle(id, online.Data, online.Digest, standard);
            InvokeCli(Unpack(home, false, id), standard, discord, false, true);
            TestStockCycle(home, standard, discord, id);
            Apply(home, standard, discord, Action.Install, true);
            online = null;
            Apply(home, standard, discord, Action.RemovePlugin, true);
            Require(PointsTo(Loader(resources), standard), "Offline removal failed.");
        }
        finally { online = null; testWithoutEmbedded = false; Directory.Delete(dir, true); }
    }
}
