using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace PWTrilogyPatcher.CustomMara;

public enum LaunchOptionsStatus
{
    Applied,
    AlreadySet,
    SteamRunningSkipped,
    ConfigNotFound,
    AppSectionNotFound,
    Error
}

public static class SteamUtils
{
    private const string NativeLinuxMarker = "PWAAT.x86_64";

    // https://github.com/TraduSquare/Mara/blob/b3518f380786b1cd5a14e7b60168c42bdce1623c/Mara.Lib/Common/Steam/SteamUtils.cs#L34
    public static string GetSteamPath()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var paths = new[]
            {
                ".steam",
                ".steam/steam",
                ".steam/root",
                ".local/share/Steam",
                ".var/app/com.valvesoftware.Steam/.local/share/Steam",
                ".var/app/com.valvesoftware.Steam/.steam",
                ".var/app/com.valvesoftware.Steam/.steam/steam",
                ".var/app/com.valvesoftware.Steam/.steam/root"
            };

            var steamPaths = paths
                .Select(path => Path.Join(home, path))
                .Where(steamPath => Directory.Exists(Path.Join(steamPath, "appcache")) ||
                                    Directory.Exists(Path.Join(steamPath, "userdata")));

            if (steamPaths.Any())
            {
                return steamPaths.First().Replace('\\', Path.DirectorySeparatorChar);
            }

            return string.Empty;
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            var key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Valve\\Steam") ??
                      RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)
                          .OpenSubKey("SOFTWARE\\Valve\\Steam");

            if (key != null && key.GetValue("SteamPath") is string steamPath)
            {
                return steamPath.Replace('/', Path.DirectorySeparatorChar);
            }

            return string.Empty;
        }

        throw new PlatformNotSupportedException();
    }

    // https://github.com/TraduSquare/Mara/blob/b3518f380786b1cd5a14e7b60168c42bdce1623c/Mara.Lib/Common/Steam/Api/LibraryFolders.cs#L11
    // https://github.com/TraduSquare/Mara/blob/b3518f380786b1cd5a14e7b60168c42bdce1623c/Mara.Lib/Common/Steam/SteamUtils.cs#L77
    public static string GetSteamGamePath(string steamPath)
    {
        var libraryfolders = Path.Combine(steamPath, "config", "libraryfolders.vdf");

        if (File.Exists(libraryfolders))
        {
            var txt = File.ReadAllLines(libraryfolders);

            foreach (var s in txt)
            {
                if (s.Contains("\"path\""))
                {
                    var library = s.Replace("\t\t\"path\"\t\t\"", "")
                                   .Replace("\"", "")
                                   .Replace("\\\\", "\\")
                                   .Replace('\\', Path.DirectorySeparatorChar)
                                   .Trim();

                    var tmpPath = Path.Combine(library, "steamapps", "common", "Phoenix Wright Ace Attorney Trilogy");
                    if (Directory.Exists(tmpPath))
                    {
                        return tmpPath;
                    }
                }
            }
        }

        return string.Empty;
    }

    // Modeled after https://github.com/Fincer/steam-launchoptions:
    // Steam holds localconfig.vdf in memory and overwrites edits on exit if running.
    public static bool IsSteamRunning()
    {
        try
        {
            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    string name = proc.ProcessName;
                    if (string.Equals(name, "steam", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(name, "steamwebhelper", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                catch
                {
                    // Ignore inaccessible system processes
                }
                finally
                {
                    proc.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SteamUtils] Error checking running Steam processes: {ex.Message}");
        }

        return false;
    }

    public static LaunchOptionsStatus SetSteamLaunchOptions(string steamPath, string appId, string options, bool allowWhenSteamRunning = false)
    {
        return UpdateAllLocalConfigs(steamPath, appId, options, clearOnlyIfNativeMarker: false, allowWhenSteamRunning);
    }

    public static LaunchOptionsStatus ClearSteamLaunchOptions(string steamPath, string appId, bool allowWhenSteamRunning = false)
    {
        return UpdateAllLocalConfigs(steamPath, appId, null, clearOnlyIfNativeMarker: true, allowWhenSteamRunning);
    }

    private static LaunchOptionsStatus UpdateAllLocalConfigs(
        string steamPath,
        string appId,
        string? options,
        bool clearOnlyIfNativeMarker,
        bool allowWhenSteamRunning)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(steamPath))
            {
                return LaunchOptionsStatus.ConfigNotFound;
            }

            var userdataDir = Path.Combine(steamPath, "userdata");
            if (!Directory.Exists(userdataDir))
            {
                return LaunchOptionsStatus.ConfigNotFound;
            }

            var configs = Directory.GetDirectories(userdataDir)
                .Select(d => Path.Combine(d, "config", "localconfig.vdf"))
                .Where(File.Exists)
                .ToList();

            if (configs.Count == 0)
            {
                return LaunchOptionsStatus.ConfigNotFound;
            }

            var pendingWrites = new List<(string ConfigPath, string UpdatedContent)>();
            bool anyMatched = false;

            foreach (var localConfig in configs)
            {
                var content = File.ReadAllText(localConfig);
                var updated = UpdateVdfLaunchOptions(content, appId, options, clearOnlyIfNativeMarker, out bool foundAppsSection);
                if (foundAppsSection)
                {
                    anyMatched = true;
                }

                if (!string.Equals(updated, content, StringComparison.Ordinal))
                {
                    pendingWrites.Add((localConfig, updated));
                }
            }

            if (pendingWrites.Count == 0)
            {
                return anyMatched ? LaunchOptionsStatus.AlreadySet : LaunchOptionsStatus.AppSectionNotFound;
            }

            if (!allowWhenSteamRunning && IsSteamRunning())
            {
                return LaunchOptionsStatus.SteamRunningSkipped;
            }

            foreach (var (configPath, updatedContent) in pendingWrites)
            {
                File.Copy(configPath, configPath + ".bak", true);
                File.WriteAllText(configPath, updatedContent);
            }

            return LaunchOptionsStatus.Applied;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SteamUtils] Error updating launch options: {ex.Message}");
            return LaunchOptionsStatus.Error;
        }
    }

    public static bool IsFlatpakSteam(string? steamPath)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(steamPath) &&
            steamPath.Contains("com.valvesoftware.Steam", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return string.Equals(Environment.GetEnvironmentVariable("FLATPAK_ID"), "com.valvesoftware.Steam", StringComparison.OrdinalIgnoreCase);
    }

    private static string? FindNativeSteamExecutable(string? steamPath)
    {
        var pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (!string.IsNullOrWhiteSpace(pathEnv))
        {
            foreach (var dir in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
            {
                var candidate = Path.Combine(dir, "steam");
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        if (File.Exists("/usr/bin/steam"))
        {
            return "/usr/bin/steam";
        }

        if (!string.IsNullOrWhiteSpace(steamPath))
        {
            var steamSh = Path.Combine(steamPath, "steam.sh");
            if (File.Exists(steamSh))
            {
                return steamSh;
            }
        }

        return null;
    }

    public static async Task<bool> ShutdownSteamAsync(string? steamPath, TimeSpan timeout)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return !IsSteamRunning();
        }

        if (!IsSteamRunning())
        {
            return true;
        }

        bool isFlatpak = IsFlatpakSteam(steamPath);
        try
        {
            if (isFlatpak)
            {
                TryRunDetached("flatpak", "run com.valvesoftware.Steam -shutdown");
            }
            else
            {
                var steamExe = FindNativeSteamExecutable(steamPath);
                if (!string.IsNullOrEmpty(steamExe))
                {
                    TryRunDetached(steamExe, "-shutdown");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SteamUtils] Error requesting graceful Steam shutdown: {ex.Message}");
        }

        var startTime = DateTime.UtcNow;
        var gracefulLimit = TimeSpan.FromSeconds(Math.Min(4.5, timeout.TotalSeconds * 0.5));
        while (DateTime.UtcNow - startTime < gracefulLimit)
        {
            if (!IsSteamRunning())
            {
                return true;
            }
            await Task.Delay(250);
        }

        // Force-terminate remaining Steam processes cleanly if graceful shutdown took too long
        try
        {
            if (isFlatpak)
            {
                using var killProc = Process.Start(new ProcessStartInfo("flatpak", "kill com.valvesoftware.Steam")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
                if (killProc != null)
                {
                    await killProc.WaitForExitAsync();
                }
            }

            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    string name = proc.ProcessName;
                    if (string.Equals(name, "steam", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(name, "steamwebhelper", StringComparison.OrdinalIgnoreCase))
                    {
                        proc.Kill(entireProcessTree: true);
                    }
                }
                catch
                {
                    // Ignore already-exited processes
                }
                finally
                {
                    proc.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SteamUtils] Error terminating Steam processes: {ex.Message}");
        }

        while (DateTime.UtcNow - startTime < timeout)
        {
            if (!IsSteamRunning())
            {
                return true;
            }
            await Task.Delay(200);
        }

        return !IsSteamRunning();
    }

    public static bool LaunchSteamClient(string? steamPath)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return false;
        }

        try
        {
            if (IsFlatpakSteam(steamPath))
            {
                return StartDetachedLinuxCommand("flatpak run com.valvesoftware.Steam");
            }

            var steamExe = FindNativeSteamExecutable(steamPath) ?? "steam";
            return StartDetachedLinuxCommand($"\"{EscapeShellArg(steamExe)}\"");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SteamUtils] Error launching Steam client: {ex.Message}");
            return false;
        }
    }

    public static void LaunchGame(
        bool isSteamPlatform,
        bool isLinuxNativeTarget,
        string gameContentPath,
        LaunchOptionsStatus? launchOptionsStatus,
        string? steamPath)
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                if (isSteamPlatform &&
                    (!isLinuxNativeTarget ||
                     launchOptionsStatus == LaunchOptionsStatus.Applied ||
                     launchOptionsStatus == LaunchOptionsStatus.AlreadySet))
                {
                    const string steamUri = "steam://rungameid/787480";
                    if (IsFlatpakSteam(steamPath) &&
                        StartDetachedLinuxCommand($"flatpak run com.valvesoftware.Steam \"{steamUri}\""))
                    {
                        return;
                    }

                    var steamExe = FindNativeSteamExecutable(steamPath);
                    if (!string.IsNullOrEmpty(steamExe) &&
                        StartDetachedLinuxCommand($"\"{EscapeShellArg(steamExe)}\" \"{steamUri}\""))
                    {
                        return;
                    }

                    if (StartDetachedLinuxCommand($"xdg-open \"{steamUri}\""))
                    {
                        return;
                    }
                }

                string nativeBin = Path.Combine(gameContentPath, NativeLinuxMarker);
                if (File.Exists(nativeBin))
                {
                    Process.Start(new ProcessStartInfo(nativeBin)
                    {
                        WorkingDirectory = gameContentPath,
                        UseShellExecute = false
                    });
                    return;
                }
            }
            else
            {
                if (isSteamPlatform)
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo("steam://rungameid/787480") { UseShellExecute = true });
                        return;
                    }
                    catch
                    {
                        // Fallback to direct executable below
                    }
                }

                string winExe = Path.Combine(gameContentPath, "PWAAT.exe");
                if (File.Exists(winExe))
                {
                    Process.Start(new ProcessStartInfo(winExe)
                    {
                        WorkingDirectory = gameContentPath,
                        UseShellExecute = true
                    });
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SteamUtils] Error launching game: {ex.Message}");
        }
    }

    private static void TryRunDetached(string fileName, string arguments)
    {
        try
        {
            Process.Start(new ProcessStartInfo(fileName, arguments)
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            });
        }
        catch
        {
            // Ignore launch failures during shutdown attempt
        }
    }

    private static bool StartDetachedLinuxCommand(string shellCommand)
    {
        try
        {
            string wrapped = $"nohup {shellCommand} </dev/null >/dev/null 2>&1 &";
            var psi = new ProcessStartInfo("/bin/sh")
            {
                UseShellExecute = false,
                CreateNoWindow = true
            };
            psi.ArgumentList.Add("-c");
            psi.ArgumentList.Add(wrapped);
            Process.Start(psi);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SteamUtils] Failed detached launch ({shellCommand}): {ex.Message}");
            return false;
        }
    }

    private static string EscapeShellArg(string value)
    {
        return value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("$", "\\$").Replace("`", "\\`");
    }

    // Traverses VDF strictly along Software -> Valve -> Steam -> Apps -> <appId>
    // so matching appIds in unrelated sections (e.g. apptickets) are never modified.
    public static string UpdateVdfLaunchOptions(
        string text,
        string appId,
        string? newOpt,
        bool clearOnlyIfNativeMarker,
        out bool foundAppsSection)
    {
        string newline = text.Contains("\r\n") ? "\r\n" : "\n";
        var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        var result = new List<string>(lines.Length + 6);

        var sectionStack = new Stack<string>();
        string? pendingSectionKey = null;

        bool insideApps = false;
        int appsDepth = -1;
        bool insideTargetApp = false;
        int targetAppDepth = -1;

        bool targetAppSeen = false;
        bool launchOptionsHandled = false;
        string appDirectChildIndent = string.Empty;
        string appsDirectChildIndent = string.Empty;
        foundAppsSection = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            string trimmed = line.Trim();

            if (trimmed == "{")
            {
                string key = pendingSectionKey ?? string.Empty;
                pendingSectionKey = null;
                sectionStack.Push(key);
                int depth = sectionStack.Count;

                if (!insideApps && IsAppsSectionPath(sectionStack))
                {
                    insideApps = true;
                    appsDepth = depth;
                    foundAppsSection = true;
                    appsDirectChildIndent = GetLeadingTabs(line) + "\t";
                }
                else if (insideApps && depth == appsDepth + 1 && string.Equals(key, appId, StringComparison.OrdinalIgnoreCase))
                {
                    insideTargetApp = true;
                    targetAppDepth = depth;
                    targetAppSeen = true;
                    launchOptionsHandled = false;
                    appDirectChildIndent = GetLeadingTabs(line) + "\t";
                }

                result.Add(line);
                continue;
            }

            if (trimmed == "}")
            {
                int closingDepth = sectionStack.Count;

                if (insideTargetApp && closingDepth == targetAppDepth)
                {
                    if (!launchOptionsHandled && !string.IsNullOrEmpty(newOpt))
                    {
                        string escaped = EscapeVdfValue(newOpt);
                        result.Add($"{appDirectChildIndent}\"LaunchOptions\"\t\t\"{escaped}\"");
                    }
                    insideTargetApp = false;
                    targetAppDepth = -1;
                }
                else if (insideApps && closingDepth == appsDepth)
                {
                    if (!targetAppSeen && !string.IsNullOrEmpty(newOpt))
                    {
                        string escaped = EscapeVdfValue(newOpt);
                        result.Add($"{appsDirectChildIndent}\"{appId}\"");
                        result.Add($"{appsDirectChildIndent}{{");
                        result.Add($"{appsDirectChildIndent}\t\"LaunchOptions\"\t\t\"{escaped}\"");
                        result.Add($"{appsDirectChildIndent}}}");
                        targetAppSeen = true;
                    }
                    insideApps = false;
                    appsDepth = -1;
                }

                if (sectionStack.Count > 0)
                {
                    sectionStack.Pop();
                }
                pendingSectionKey = null;
                result.Add(line);
                continue;
            }

            // Key-value pair on the same line: "Key"   "Value"
            if (TryParseKeyValueLine(trimmed, out string keyName, out string existingValue))
            {
                pendingSectionKey = null;

                if (insideTargetApp && sectionStack.Count == targetAppDepth &&
                    string.Equals(keyName, "LaunchOptions", StringComparison.OrdinalIgnoreCase))
                {
                    launchOptionsHandled = true;
                    string indent = GetLeadingTabs(line);
                    if (string.IsNullOrEmpty(indent))
                    {
                        indent = appDirectChildIndent;
                    }

                    if (!string.IsNullOrEmpty(newOpt))
                    {
                        string escaped = EscapeVdfValue(newOpt);
                        result.Add($"{indent}\"LaunchOptions\"\t\t\"{escaped}\"");
                        continue;
                    }

                    if (clearOnlyIfNativeMarker &&
                        !existingValue.Contains(NativeLinuxMarker, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(line);
                    }
                    continue;
                }

                if (insideTargetApp && sectionStack.Count == targetAppDepth && string.IsNullOrEmpty(appDirectChildIndent))
                {
                    appDirectChildIndent = GetLeadingTabs(line);
                }

                result.Add(line);
                continue;
            }

            // Single section key token line: "SectionName"
            if (TryParseQuotedToken(trimmed, out string sectionName))
            {
                pendingSectionKey = sectionName;
            }
            else
            {
                pendingSectionKey = null;
            }

            result.Add(line);
        }

        return string.Join(newline, result);
    }

    private static bool IsAppsSectionPath(Stack<string> stack)
    {
        if (stack.Count < 5)
        {
            return false;
        }

        // Stack enumerates from top (most recent) to bottom
        var items = stack.ToArray();
        return string.Equals(items[0], "Apps", StringComparison.OrdinalIgnoreCase) &&
               string.Equals(items[1], "Steam", StringComparison.OrdinalIgnoreCase) &&
               string.Equals(items[2], "Valve", StringComparison.OrdinalIgnoreCase) &&
               string.Equals(items[3], "Software", StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryParseQuotedToken(string trimmedLine, out string token)
    {
        token = string.Empty;
        if (trimmedLine.Length < 2 || trimmedLine[0] != '"' || trimmedLine[^1] != '"')
        {
            return false;
        }

        // Ensure there are no intermediate unescaped quotes (which would indicate a key-value pair)
        for (int i = 1; i < trimmedLine.Length - 1; i++)
        {
            if (trimmedLine[i] == '\\' && i + 1 < trimmedLine.Length - 1)
            {
                i++;
                continue;
            }
            if (trimmedLine[i] == '"')
            {
                return false;
            }
        }

        token = trimmedLine[1..^1];
        return true;
    }

    private static bool TryParseKeyValueLine(string trimmedLine, out string key, out string val)
    {
        key = string.Empty;
        val = string.Empty;
        if (trimmedLine.Length < 4 || trimmedLine[0] != '"')
        {
            return false;
        }

        int idx = 1;
        var keyBuilder = new System.Text.StringBuilder();
        bool keyClosed = false;
        while (idx < trimmedLine.Length)
        {
            char c = trimmedLine[idx++];
            if (c == '\\' && idx < trimmedLine.Length)
            {
                keyBuilder.Append(trimmedLine[idx++]);
                continue;
            }
            if (c == '"')
            {
                keyClosed = true;
                break;
            }
            keyBuilder.Append(c);
        }

        if (!keyClosed)
        {
            return false;
        }

        while (idx < trimmedLine.Length && char.IsWhiteSpace(trimmedLine[idx]))
        {
            idx++;
        }

        if (idx >= trimmedLine.Length || trimmedLine[idx] != '"')
        {
            return false;
        }

        idx++;
        var valBuilder = new System.Text.StringBuilder();
        bool valClosed = false;
        while (idx < trimmedLine.Length)
        {
            char c = trimmedLine[idx++];
            if (c == '\\' && idx < trimmedLine.Length)
            {
                valBuilder.Append(trimmedLine[idx++]);
                continue;
            }
            if (c == '"')
            {
                valClosed = true;
                break;
            }
            valBuilder.Append(c);
        }

        if (!valClosed)
        {
            return false;
        }

        key = keyBuilder.ToString();
        val = valBuilder.ToString();
        return true;
    }

    private static string GetLeadingTabs(string line)
    {
        int count = 0;
        while (count < line.Length && (line[count] == '\t' || line[count] == ' '))
        {
            count++;
        }
        return line.Substring(0, count);
    }

    private static string EscapeVdfValue(string value)
    {
        return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}
