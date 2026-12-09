using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using PWTrilogyPatcher.CustomMara;
using PWTrilogyPatcher.Services;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace PWTrilogyPatcher.ViewModels;

public enum PatcherStatus
{
    NoFolder,
    InvalidFolder,
    ValidFolder,
    Downloading,
    Patching,
    PatchError,
    PatchSuccess
}

public enum GamePlatform
{
    Steam,
    Xbox
}

public partial class PatcherViewModel : ViewModelBase
{
    public const string LinuxSteamLaunchCommand = "sh -c 'exec ./PWAAT.x86_64' -- %command%";

    public string PathWatermark => LocalizationService.Instance.PathWatermark;
    public string VersionLabel => LocalizationService.Instance.VersionLabel;
    public string[] TargetVersions => LocalizationService.Instance.TargetVersions;
    public string PatchButtonText => LocalizationService.Instance.BtnPatch;
    public string BackButtonText => LocalizationService.Instance.BtnBack;
    public string YesButtonText => LocalizationService.Instance.BtnYes;
    public string NoButtonText => LocalizationService.Instance.BtnNo;
    public string LaunchCommandText => LinuxSteamLaunchCommand;
    public string CopyButtonText => _copiedCommand ? LocalizationService.Instance.BtnCopied : LocalizationService.Instance.BtnCopy;
    public bool ShowLaunchCommandCopy =>
        PatcherStatus == PatcherStatus.PatchSuccess &&
        TargetPlatform == TargetPlatform.Linux;
    public bool ShowPostPatchBackButton => CanPatch && !IsPromptingConfirmation;

    private static bool didForcedUpdate = false;
    private bool detectedPath = false;

    public PatcherStatus PatcherStatus
    {
        get => patcherStatus;
        set
        {
            patcherStatus = value;
            if (_navigateToMain != null)
            {
                LocalizationService.Instance.LanguageChanged -= RefreshLocalizedStrings;
                _navigateToMain.Invoke();
                return;
            }

            UpdateStatusMessage();
        }
    }

    private void UpdateStatusMessage()
    {
        switch (patcherStatus)
        {
            default:
            case PatcherStatus.NoFolder:
                Status = LocalizationService.Instance.StatusNoFolder;
                break;
            case PatcherStatus.InvalidFolder:
                Status = LocalizationService.Instance.StatusInvalidFolder;
                break;
            case PatcherStatus.ValidFolder:
                Status = $"{LocalizationService.Instance.GetStatusPlatformDetected(GetPlatformString())}{Environment.NewLine}{LocalizationService.Instance.StatusReadyToPatch}";
                break;
            case PatcherStatus.Downloading:
                Status = LocalizationService.Instance.StatusDownloading;
                break;
            case PatcherStatus.Patching:
                Status = LocalizationService.Instance.StatusPatching;
                break;
            case PatcherStatus.PatchError:
                Status = LocalizationService.Instance.StatusPatchError;
                break;
            case PatcherStatus.PatchSuccess:
                Status = LocalizationService.Instance.StatusPatchSuccess;
                if (TargetPlatform == TargetPlatform.Linux && _launchOptionsStatus.HasValue)
                {
                    if (_launchOptionsStatus.Value == LaunchOptionsStatus.Applied ||
                        _launchOptionsStatus.Value == LaunchOptionsStatus.AlreadySet)
                    {
                        Status += $"{Environment.NewLine}{Environment.NewLine}{LocalizationService.Instance.SteamLaunchOptionsApplied}";
                    }
                    else if (_launchOptionsStatus.Value == LaunchOptionsStatus.SteamRunningSkipped)
                    {
                        Status += $"{Environment.NewLine}{Environment.NewLine}{LocalizationService.Instance.SteamRunningLaunchOptionsWarning}";
                    }
                }
                break;
        }
        OnPropertyChanged(nameof(ShowLaunchCommandCopy));
    }

    public string GamePath
    {
        get => gamePath;
        set
        {
            this.SetProperty(ref gamePath, value);

            if (string.IsNullOrEmpty(value))
            {
                PatcherStatus = PatcherStatus.NoFolder;
                CanPatch = false;
                return;
            }

            if (CheckValidGameFolder(value, true))
            {
                PatcherStatus = PatcherStatus.ValidFolder;
                if (!_isShuttingDown)
            {
                CanPatch = true;
            }
                return;
            }

            PatcherStatus = PatcherStatus.InvalidFolder;
            CanPatch = false;
        }
    }
    
    public string ProgressText
    {
        get => progressText;
        set
        {
            this.SetProperty(ref progressText, value);
            UpdateProgress();
        }
    }

    public string TotalText
    {
        get => totalText;
        set
        {
            this.SetProperty(ref totalText, value);
            UpdateProgress();
        }
    }

    private enum ConfirmationPromptKind
    {
        None,
        SteamRestart,
        LaunchGame
    }

    private PatcherStatus patcherStatus;
    private LaunchOptionsStatus? _launchOptionsStatus;
    private bool _copiedCommand;
    private ConfirmationPromptKind _promptKind = ConfirmationPromptKind.None;
    private TaskCompletionSource<bool>? _confirmationTcs;
    private readonly Action? _navigateToMain;
    private bool _isShuttingDown = false;
    private string gamePath = string.Empty;
    private string progressText = string.Empty;
    private string totalText = string.Empty;
    private bool updateMode = false;

    [ObservableProperty]
    private string status = string.Empty;

    [ObservableProperty]
    private bool canPatch;

    partial void OnCanPatchChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowPostPatchBackButton));
    }

    [ObservableProperty]
    private bool isPromptingConfirmation;

    partial void OnIsPromptingConfirmationChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowPostPatchBackButton));
    }

    [ObservableProperty]
    private bool startedPatch;

    [ObservableProperty]
    private GamePlatform gamePlatform;

    [ObservableProperty]
    private TargetPlatform targetPlatform;

    [ObservableProperty]
    private int selectedTargetIndex;

    partial void OnSelectedTargetIndexChanged(int value)
    {
        TargetPlatform = (TargetPlatform)value;
    }

    [ObservableProperty]
    private string headerStatus = string.Empty;

    public PatcherViewModel() : this(null)
    {
    }

    public PatcherViewModel(Action? navigateToMain)
    {
        _navigateToMain = navigateToMain;
        updateMode = App.UpdateMode;

        HeaderStatus = LocalizationService.Instance.HeaderSelectPath;
        LocalizationService.Instance.LanguageChanged += RefreshLocalizedStrings;

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            TargetPlatform = TargetPlatform.Linux;
            SelectedTargetIndex = 2;
        }
        else
        {
            TargetPlatform = TargetPlatform.Win32;
            SelectedTargetIndex = 0;
        }

        if (updateMode)
        {
            GamePath = !string.IsNullOrWhiteSpace(App.UpdateGameDir)
                ? App.UpdateGameDir
                : Directory.GetCurrentDirectory();

            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                var detectedWinTarget = DetectInstalledWindowsTarget(GetContentFolder(GamePath));
                TargetPlatform = detectedWinTarget;
                SelectedTargetIndex = detectedWinTarget == TargetPlatform.Win64 ? 1 : 0;
            }

            if (!didForcedUpdate)
            {
                didForcedUpdate = true;
                _ = StartPatch();
                return;
            }

            detectedPath = true;
        }
        else
        {
            var steamPath = SteamUtils.GetSteamPath();
            if (!string.IsNullOrWhiteSpace(steamPath))
            {
                var gamePath = SteamUtils.GetSteamGamePath(steamPath);
                if (!string.IsNullOrWhiteSpace(gamePath))
                {
                    GamePath = gamePath;
                    detectedPath = true;
                }
            }
        }

        if (detectedPath)
        {
            Status = $"{LocalizationService.Instance.StatusDetectedFolder}{Environment.NewLine}{Environment.NewLine}{Status}";
            return;
        }

        PatcherStatus = PatcherStatus.NoFolder;
    }

    private void RefreshLocalizedStrings()
    {
        HeaderStatus = LocalizationService.Instance.HeaderSelectPath;
        OnPropertyChanged(nameof(PathWatermark));
        OnPropertyChanged(nameof(VersionLabel));
        OnPropertyChanged(nameof(TargetVersions));
        OnPropertyChanged(nameof(PatchButtonText));
        OnPropertyChanged(nameof(BackButtonText));
        OnPropertyChanged(nameof(YesButtonText));
        OnPropertyChanged(nameof(NoButtonText));
        OnPropertyChanged(nameof(CopyButtonText));

        if (PatcherStatus == PatcherStatus.Downloading)
        {
            UpdateDownloadProgress();
        }
        else if (PatcherStatus == PatcherStatus.Patching)
        {
            UpdatePatchProgress();
        }
        else if (_promptKind == ConfirmationPromptKind.SteamRestart)
        {
            Status = LocalizationService.Instance.SteamRestartPrompt;
        }
        else
        {
            if (_navigateToMain != null)
            {
                LocalizationService.Instance.LanguageChanged -= RefreshLocalizedStrings;
                _navigateToMain.Invoke();
                return;
            }

            UpdateStatusMessage();
            if (_promptKind == ConfirmationPromptKind.LaunchGame)
            {
                Status += $"{Environment.NewLine}{Environment.NewLine}{LocalizationService.Instance.LaunchGamePrompt}";
            }
            if (detectedPath && PatcherStatus == PatcherStatus.ValidFolder)
            {
                Status = $"{LocalizationService.Instance.StatusDetectedFolder}{Environment.NewLine}{Environment.NewLine}{Status}";
            }
        }
    }

    [RelayCommand]
    private async Task OpenFolder()
    {
        var storageService = App.Current?.Services?.GetService<IStorageService>();
        if (storageService is null) return; // throw new NullReferenceException("Missing File Service instance.")

        var folder = await storageService.OpenFolderAsync();
        if (folder is null) return;

        GamePath = folder.TryGetLocalPath();
    }

    [RelayCommand]
    private async Task CopyLaunchCommand()
    {
        var storageService = App.Current?.Services?.GetService<IStorageService>();
        if (storageService is null) return;

        await storageService.CopyTextAsync(LaunchCommandText);
        _copiedCommand = true;
        OnPropertyChanged(nameof(CopyButtonText));
    }

    [RelayCommand]
    private void ConfirmYes()
    {
        _confirmationTcs?.TrySetResult(true);
    }

    [RelayCommand]
    private void ConfirmNo()
    {
        _confirmationTcs?.TrySetResult(false);
    }

    private async Task<bool> AskConfirmationAsync(ConfirmationPromptKind kind)
    {
        _promptKind = kind;
        _confirmationTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        IsPromptingConfirmation = true;
        try
        {
            return await _confirmationTcs.Task;
        }
        finally
        {
            IsPromptingConfirmation = false;
            _promptKind = ConfirmationPromptKind.None;
            _confirmationTcs = null;
        }
    }

    private bool isDecrypting = false;

    [RelayCommand]
    private async Task StartPatch()
    {
        CanPatch = false;
        StartedPatch = true;
        _isShuttingDown = false;
        _launchOptionsStatus = null;
        _copiedCommand = false;
        OnPropertyChanged(nameof(CopyButtonText));
        OnPropertyChanged(nameof(ShowLaunchCommandCopy));

        string? tempDecryptedZip = null;

        try
        {
            ProgressText = string.Empty;
            TotalText = string.Empty;

            var progress = new Progress<(string, string)>(value =>
            {
                ProgressText = value.Item1;
                TotalText = value.Item2;
            });

            if (updateMode && App.WaitForPid is int waitPid && waitPid > 0)
            {
                await WaitForProcessExitAsync(waitPid, TimeSpan.FromSeconds(8));
            }

            var gamePath = GetContentFolder(GamePath);
            string patchZipPath;

            if (EmbeddedPatchManager.HasEmbeddedPayload())
            {
                PatcherStatus = PatcherStatus.Patching;
                isDecrypting = true;
                Status = LocalizationService.Instance.StatusValidatingAndDecrypting;

                if (!EmbeddedPatchManager.TryDeriveKey(gamePath, out var key, out var validatedFile))
                {
                    throw new Exception(LocalizationService.Instance.OriginalExeNotFoundError);
                }

                tempDecryptedZip = Path.Combine(Path.GetTempPath(), $"patch_{Path.GetRandomFileName()}.zip");
                await EmbeddedPatchManager.DecryptPayloadAsync(key!, tempDecryptedZip, progress);
                isDecrypting = false;
                patchZipPath = tempDecryptedZip;
            }
            else
            {
                var platform = GetPlatformString();
                var assetName = $"Patch-{platform}.zip";
                string downloadPath = updateMode
                    ? Path.Combine(Path.GetTempPath(), $"Patch-{platform}_{Path.GetRandomFileName()}.zip")
                    : Path.Combine(Directory.GetCurrentDirectory(), assetName);

                if (updateMode || !File.Exists(downloadPath))
                {
                    var configuredUrl = UpdateConfigService.ResolveConfiguredUrl(gamePath);
                    if (string.IsNullOrWhiteSpace(configuredUrl))
                    {
                        throw new Exception("Update URL is not configured. Provide update_url.txt or set PWAAT_UPDATE_URL.");
                    }

                    PatcherStatus = PatcherStatus.Downloading;
                    var downloadUrl = await UpdateConfigService.ResolvePatchAssetDownloadUrlAsync(configuredUrl, assetName);
                    await GetFileAsync(downloadUrl, downloadPath, progress);
                    if (updateMode)
                    {
                        tempDecryptedZip = downloadPath;
                    }
                }

                patchZipPath = downloadPath;
            }

            PatcherStatus = PatcherStatus.Patching;
            Status = LocalizationService.Instance.StatusPatching;

            var patchProcess = new PatchProcessAsync(gamePath, gamePath, patchZipPath);

            var result = await patchProcess.ApplyTranslation(progress, TargetPlatform);
            if (result.Item1 != 0)
            {
                throw new Exception($"[Mara] {result.Item2}");
            }

            // Configure Steam launch options if applicable
            _launchOptionsStatus = null;
            string steamPath = string.Empty;
            try
            {
                if (GamePlatform == GamePlatform.Steam)
                {
                    steamPath = SteamUtils.GetSteamPath();
                    if (!string.IsNullOrWhiteSpace(steamPath))
                    {
                        _launchOptionsStatus = TargetPlatform == TargetPlatform.Linux
                            ? SteamUtils.SetSteamLaunchOptions(steamPath, "787480", LinuxSteamLaunchCommand)
                            : SteamUtils.ClearSteamLaunchOptions(steamPath, "787480");

                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) &&
                            !updateMode &&
                            _launchOptionsStatus == LaunchOptionsStatus.SteamRunningSkipped)
                        {
                            Status = LocalizationService.Instance.SteamRestartPrompt;
                            bool shouldRestartSteam = await AskConfirmationAsync(ConfirmationPromptKind.SteamRestart);
                            if (shouldRestartSteam)
                            {
                                Status = LocalizationService.Instance.StatusRestartingSteam;
                                bool stopped = await Task.Run(() => SteamUtils.ShutdownSteamAsync(steamPath, TimeSpan.FromSeconds(10)));
                                if (stopped)
                                {
                                    _launchOptionsStatus = TargetPlatform == TargetPlatform.Linux
                                        ? SteamUtils.SetSteamLaunchOptions(steamPath, "787480", LinuxSteamLaunchCommand)
                                        : SteamUtils.ClearSteamLaunchOptions(steamPath, "787480");
                                }
                                SteamUtils.LaunchSteamClient(steamPath);
                                await Task.Delay(1500);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SteamLaunchOptions] {ex.Message}");
            }

            if (updateMode)
            {
                if (!string.IsNullOrWhiteSpace(App.RelaunchExecutable) && File.Exists(App.RelaunchExecutable))
                {
                    Process.Start(new ProcessStartInfo(App.RelaunchExecutable)
                    {
                        WorkingDirectory = Path.GetDirectoryName(App.RelaunchExecutable) ?? gamePath,
                        UseShellExecute = false
                    });
                }
                else
                {
                    Process.Start(new ProcessStartInfo("steam://rungameid/787480") { UseShellExecute = true });
                }
                _isShuttingDown = true;
                App.Current?.Shutdown();
                return;
            }

            PatcherStatus = PatcherStatus.PatchSuccess;
            Status += $"{Environment.NewLine}{Environment.NewLine}{LocalizationService.Instance.LaunchGamePrompt}";

            bool shouldLaunchGame = await AskConfirmationAsync(ConfirmationPromptKind.LaunchGame);
            if (shouldLaunchGame)
            {
                SteamUtils.LaunchGame(
                    GamePlatform == GamePlatform.Steam,
                    TargetPlatform == TargetPlatform.Linux,
                    gamePath,
                    _launchOptionsStatus,
                    steamPath);
                _isShuttingDown = true;
                App.Current?.Shutdown();
                return;
            }

            if (_navigateToMain != null)
            {
                LocalizationService.Instance.LanguageChanged -= RefreshLocalizedStrings;
                _navigateToMain.Invoke();
                return;
            }

            UpdateStatusMessage();
        }
        catch (Exception e)
        {
            PatcherStatus = PatcherStatus.PatchError;

            var errorLogFile = $"{Directory.GetCurrentDirectory()}{Path.DirectorySeparatorChar}error.log";
            File.WriteAllText(errorLogFile, $"{e.Message}{Environment.NewLine}{e.StackTrace}");
        }
        finally
        {
            isDecrypting = false;
            if (!string.IsNullOrEmpty(tempDecryptedZip) && File.Exists(tempDecryptedZip))
            {
                try
                {
                    File.Delete(tempDecryptedZip);
                }
                catch {}
            }
            if (!_isShuttingDown)
            {
                CanPatch = true;
            }
        }
    }

    private static TargetPlatform DetectInstalledWindowsTarget(string contentFolder)
    {
        try
        {
            string exePath = Path.Combine(contentFolder, "PWAAT.exe");
            if (File.Exists(exePath))
            {
                using var fs = File.OpenRead(exePath);
                if (fs.Length >= 0x40)
                {
                    using var br = new BinaryReader(fs);
                    fs.Seek(0x3C, SeekOrigin.Begin);
                    int peOffset = br.ReadInt32();
                    if (peOffset > 0 && peOffset + 6 <= fs.Length)
                    {
                        fs.Seek(peOffset + 4, SeekOrigin.Begin);
                        ushort machine = br.ReadUInt16();
                        if (machine == 0x8664)
                        {
                            return TargetPlatform.Win64;
                        }
                    }
                }
            }
        }
        catch {}
        return TargetPlatform.Win32;
    }

    private void UpdateDownloadProgress()
    {
        Status = LocalizationService.Instance.GetDownloadingProgressStatus(ProgressText, TotalText);
    }

    private void UpdatePatchProgress()
    {
        if (isDecrypting)
        {
            Status = LocalizationService.Instance.GetDecryptingStatus(ProgressText, TotalText);
        }
        else
        {
            Status = LocalizationService.Instance.GetPatchingProgressStatus(ProgressText, TotalText);
        }
    }

    private void UpdateProgress()
    {
        if (PatcherStatus == PatcherStatus.Downloading)
        {
            UpdateDownloadProgress();
        }

        if (PatcherStatus == PatcherStatus.Patching)
        {
            UpdatePatchProgress();
        }
    }

    private string GetPlatformString()
    {
        switch(GamePlatform)
        {
            case GamePlatform.Steam:
                return "Steam";
            case GamePlatform.Xbox:
                return "Xbox";
        }

        return string.Empty;
    }

    private bool CheckRootFiles(string path)
    {
        var exeWin = Path.Combine(path, "PWAAT.exe");
        var exeLinux = Path.Combine(path, "PWAAT.x86_64");
        if (!File.Exists(exeWin) && !File.Exists(exeLinux)) return false;

        var dataPath = Path.Combine(path, "PWAAT_Data");
        if (!Directory.Exists(dataPath)) return false;

        return true;
    }

    private string GetContentFolder(string path)
    {
        var contentPath = Path.Combine(path, "Content");

        if (Directory.Exists(contentPath) && CheckRootFiles(contentPath))
        {
            return contentPath;
        }

        return path;
    }

    private bool CheckValidGameFolder(string path, bool setGamePlatform)
    {
        var gamePath = GetContentFolder(path);

        if (!CheckRootFiles(gamePath)) return false;

        var dataPath = Path.Combine(gamePath, "PWAAT_Data");

        var steamAssemblyPath = Path.Combine(dataPath, "Managed", "Assembly-CSharp.dll");
        if (File.Exists(steamAssemblyPath))
        {
            if (setGamePlatform)
            {
                GamePlatform = GamePlatform.Steam;
            }

            return true;
        }

        var metadataPath = Path.Combine(dataPath, "il2cpp_data", "Metadata", "global-metadata.dat");
        if (File.Exists(metadataPath))
        {
            if (setGamePlatform)
            {
                GamePlatform = GamePlatform.Xbox;
            }

            return true;
        }

        return false;
    }

    private static async Task WaitForProcessExitAsync(int pid, TimeSpan timeout)
    {
        try
        {
            using var proc = Process.GetProcessById(pid);
            using var cts = new System.Threading.CancellationTokenSource(timeout);
            await proc.WaitForExitAsync(cts.Token);
        }
        catch
        {
            // Already exited or timed out
        }
    }

    private async Task GetFileAsync(string url, string path, IProgress<(string, string)> progress)
    {
        using var client = new System.Net.Http.HttpClient();
        client.Timeout = TimeSpan.FromMinutes(15);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("PWTrilogy-xMod-Patcher");

        using var response = await client.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();

        var totalBytes = response.Content.Headers.ContentLength ?? -1L;
        await using var sourceStream = await response.Content.ReadAsStreamAsync();
        await using var destStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);

        var buffer = new byte[81920];
        long totalRead = 0;
        long lastReportedRead = -1;
        int read;
        while ((read = await sourceStream.ReadAsync(buffer.AsMemory(0, buffer.Length))) > 0)
        {
            await destStream.WriteAsync(buffer.AsMemory(0, read));
            totalRead += read;
            if (totalRead - lastReportedRead >= 512 * 1024 || totalRead == totalBytes)
            {
                lastReportedRead = totalRead;
                var dlMb = totalRead / (1024L * 1024L);
                var totMb = totalBytes > 0 ? totalBytes / (1024L * 1024L) : 0L;
                progress.Report((dlMb.ToString(), totMb.ToString()));
            }
        }
    }
}

public class DesignPatcherViewModel : PatcherViewModel
{
    public DesignPatcherViewModel() : base()
    {

    }
}

public class DesignPatcherViewModelDownloading : PatcherViewModel
{
    public DesignPatcherViewModelDownloading() : base()
    {
        CanPatch = false;
        StartedPatch = true;

        PatcherStatus = PatcherStatus.Downloading;
    }
}

public class DesignPatcherViewModelPatchingDone : PatcherViewModel
{
    public DesignPatcherViewModelPatchingDone() : base()
    {
        CanPatch = true;
        StartedPatch = true;

        PatcherStatus = PatcherStatus.PatchSuccess;
    }
}

public class DesignPatcherViewModelPatchingError : PatcherViewModel
{
    public DesignPatcherViewModelPatchingError() : base()
    {
        CanPatch = true;
        StartedPatch = true;

        PatcherStatus = PatcherStatus.PatchError;
    }
}
