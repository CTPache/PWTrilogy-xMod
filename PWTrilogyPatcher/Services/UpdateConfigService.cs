using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;

namespace PWTrilogyPatcher.Services;

/// <summary>
/// Resolves update endpoint URLs from CLI arguments, runtime config files, compile-time environment
/// metadata (PWAAT_UPDATE_URL), or runtime environment variables with zero hardcoded URLs.
/// </summary>
public static class UpdateConfigService
{
    public const string UpdateUrlFileName = "update_url.txt";

    public static string? ResolveConfiguredUrl(string? gameDir = null)
    {
        if (!string.IsNullOrWhiteSpace(App.UpdateUrlOverride))
        {
            return App.UpdateUrlOverride.Trim();
        }

        string[] candidates = new[]
        {
            !string.IsNullOrWhiteSpace(gameDir) ? Path.Combine(gameDir, UpdateUrlFileName) : string.Empty,
            Path.Combine(Directory.GetCurrentDirectory(), UpdateUrlFileName),
            Path.Combine(AppContext.BaseDirectory, UpdateUrlFileName),
        };

        foreach (var path in candidates)
        {
            var val = TryReadFirstLine(path);
            if (!string.IsNullOrEmpty(val))
            {
                return val;
            }
        }

        var compileTimeAttr = typeof(UpdateConfigService).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => string.Equals(a.Key, "PWAAT_UPDATE_URL", StringComparison.Ordinal));
        if (!string.IsNullOrWhiteSpace(compileTimeAttr?.Value))
        {
            return compileTimeAttr.Value.Trim();
        }

        var envUrl = Environment.GetEnvironmentVariable("PWAAT_UPDATE_URL");
        if (!string.IsNullOrWhiteSpace(envUrl))
        {
            return envUrl.Trim();
        }

        return null;
    }

    public static string ResolveReleaseApiUrl(string configuredUrl)
    {
        var url = configuredUrl.Trim().TrimEnd('/');
        if (url.EndsWith("/releases/latest", StringComparison.OrdinalIgnoreCase) ||
            url.Contains("/releases/tags/", StringComparison.OrdinalIgnoreCase) ||
            url.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            return url;
        }

        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            var host = uri.Host.ToLowerInvariant();
            var path = uri.AbsolutePath.Trim('/');
            var segments = string.IsNullOrEmpty(path) ? Array.Empty<string>() : path.Split('/');

            if ((host == "github.com" || host == "www.github.com") && segments.Length >= 2)
            {
                return $"https://api.github.com/repos/{segments[0]}/{segments[1]}/releases/latest";
            }

            if (host == "api.github.com" && segments.Length == 3 && string.Equals(segments[0], "repos", StringComparison.OrdinalIgnoreCase))
            {
                return url + "/releases/latest";
            }
        }

        return url + "/releases/latest";
    }

    public static async Task<string> ResolvePatchAssetDownloadUrlAsync(string configuredUrl, string assetFileName)
    {
        if (configuredUrl.EndsWith($"/download/{assetFileName}", StringComparison.OrdinalIgnoreCase) ||
            configuredUrl.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        {
            return configuredUrl;
        }

        var apiUrl = ResolveReleaseApiUrl(configuredUrl);
        using var client = new HttpClient();
        client.Timeout = TimeSpan.FromSeconds(15);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("PWTrilogy-xMod-Patcher");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

        var jsonText = await client.GetStringAsync(apiUrl);
        var root = JObject.Parse(jsonText);
        var assets = root["assets"] as JArray;
        if (assets != null)
        {
            foreach (var token in assets)
            {
                var name = token?["name"]?.ToString();
                var dl = token?["browser_download_url"]?.ToString();
                if (!string.IsNullOrWhiteSpace(name) &&
                    string.Equals(name, assetFileName, StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(dl))
                {
                    return dl;
                }
            }
        }

        throw new InvalidOperationException($"Asset '{assetFileName}' not found in release metadata at '{apiUrl}'.");
    }

    private static string? TryReadFirstLine(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return null;
        }

        foreach (var raw in File.ReadAllLines(path))
        {
            var trimmed = raw.Trim();
            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith('#'))
            {
                continue;
            }
            return trimmed;
        }

        return null;
    }
}
