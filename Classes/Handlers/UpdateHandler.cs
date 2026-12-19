using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace tb_vol_scroll.Classes.Handlers
{
    public enum UpdateStatus { Available, Current, NoReleases, Failed }

    public sealed class UpdateCheckResult
    {
        public UpdateStatus Status { get; private set; }
        public string LatestVersion { get; private set; }

        public UpdateCheckResult(UpdateStatus status, string latestVersion = null)
        {
            Status = status;
            LatestVersion = latestVersion;
        }
    }

    public static class UpdateHandler
    {
        public const string ReleasesUrl = "https://github.com/shrill3713/tb-vol-scroll-2/releases";
        private const string ReleasesApiUrl = "https://api.github.com/repos/shrill3713/tb-vol-scroll-2/releases/latest";

        [DataContract]
        private sealed class Release
        {
            [DataMember(Name = "tag_name", IsRequired = true)] public string Tag { get; set; }
            [DataMember(Name = "draft", IsRequired = true)] public bool Draft { get; set; }
            [DataMember(Name = "prerelease", IsRequired = true)] public bool Prerelease { get; set; }
        }

        // Shared with the cross-platform checks; compare versions numerically, never lexically.
        internal static UpdateCheckResult ParseRelease(string json, Version current)
        {
            try
            {
                Release release;
                using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                    release = (Release)new DataContractJsonSerializer(typeof(Release)).ReadObject(stream);
                Version latest;
                if (release == null || release.Draft || release.Prerelease ||
                    string.IsNullOrWhiteSpace(release.Tag) ||
                    !Version.TryParse(release.Tag.TrimStart('v', 'V'), out latest))
                    return new UpdateCheckResult(UpdateStatus.Failed);
                latest = NormalizeVersion(latest);
                return new UpdateCheckResult(latest > NormalizeVersion(current)
                    ? UpdateStatus.Available : UpdateStatus.Current, latest.ToString(3));
            }
            catch (Exception ex) when (ex is SerializationException || ex is ArgumentException || ex is System.Xml.XmlException)
            {
                return new UpdateCheckResult(UpdateStatus.Failed);
            }
        }

        private static Version NormalizeVersion(Version version)
        {
            return new Version(version.Major, version.Minor, Math.Max(0, version.Build), Math.Max(0, version.Revision));
        }

        public static async Task<UpdateCheckResult> CheckForUpdates()
        {
            try
            {
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
                {
                    var version = new Version(typeof(UpdateHandler).Assembly.GetCustomAttribute<AssemblyFileVersionAttribute>().Version);
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("tb-vol-scroll-2/" + version.ToString(3));
                    using (var response = await client.GetAsync(ReleasesApiUrl).ConfigureAwait(false))
                    {
                        if (response.StatusCode == HttpStatusCode.NotFound)
                            return new UpdateCheckResult(UpdateStatus.NoReleases);
                        if (!response.IsSuccessStatusCode)
                            return new UpdateCheckResult(UpdateStatus.Failed);
                        return ParseRelease(await response.Content.ReadAsStringAsync().ConfigureAwait(false), version);
                    }
                }
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                return new UpdateCheckResult(UpdateStatus.Failed);
            }
        }
    }
}
