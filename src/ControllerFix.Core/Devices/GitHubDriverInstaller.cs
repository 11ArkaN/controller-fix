using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;
using ControllerFix.Core.HidHide;
using ControllerFix.Core.Storage;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Exceptions;

namespace ControllerFix.Core.Devices;

public sealed class GitHubDriverInstaller
{
    private static readonly HttpClient HttpClient = CreateHttpClient();
    private readonly IHidHideCoordinator _hidHideCoordinator;
    private readonly string _downloadDirectory;
    private readonly SimpleFileLogger? _logger;

    public GitHubDriverInstaller(IHidHideCoordinator hidHideCoordinator, string downloadDirectory, SimpleFileLogger? logger = null)
    {
        _hidHideCoordinator = hidHideCoordinator;
        _downloadDirectory = downloadDirectory;
        _logger = logger;
    }

    public DriverInstallStatus GetStatus()
    {
        bool viGemInstalled = IsViGEmAvailable(out string viGemMessage);
        HidHideStatus hidHide = _hidHideCoordinator.GetStatus();
        string hidHideMessage = hidHide.IsOperational
            ? $"HidHide {hidHide.DriverVersion}"
            : hidHide.Message;

        return new DriverInstallStatus(viGemInstalled, hidHide.IsOperational, viGemMessage, hidHideMessage);
    }

    public async Task<DriverInstallStatus> InstallMissingAsync(IProgress<string>? progress = null, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_downloadDirectory);
        DeleteStaleTemporaryDownloads();

        DriverInstallStatus before = GetStatus();

        if (!before.IsViGEmInstalled)
        {
            await DownloadAndRunAsync(
                "ViGEmBus",
                "ViGEm/ViGEmBus",
                assetName => assetName.StartsWith("ViGEmBus_", StringComparison.OrdinalIgnoreCase)
                    && assetName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase),
                progress,
                cancellationToken).ConfigureAwait(false);
        }

        DriverInstallStatus middle = GetStatus();

        if (!middle.IsHidHideInstalled)
        {
            await DownloadAndRunAsync(
                "HidHide",
                "nefarius/HidHide",
                assetName => assetName.StartsWith("HidHide_", StringComparison.OrdinalIgnoreCase)
                    && assetName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase),
                progress,
                cancellationToken).ConfigureAwait(false);
        }

        progress?.Report("Odswiezam status sterownikow");
        return GetStatus();
    }

    private static bool IsViGEmAvailable(out string message)
    {
        try
        {
            using ViGEmClient client = new();
            message = "ViGEmBus gotowy";
            return true;
        }
        catch (Exception ex)
        {
            message = ex switch
            {
                VigemBusNotFoundException => "ViGEmBus nie jest zainstalowany",
                VigemBusAccessFailedException => "ViGEmBus jest zainstalowany, ale brak dostepu do sterownika",
                _ => $"ViGEmBus niedostepny: {ex.Message}"
            };
            return false;
        }
    }

    private async Task<DriverInstallerResult> DownloadAndRunAsync(
        string displayName,
        string repository,
        Func<string, bool> assetPredicate,
        IProgress<string>? progress,
        CancellationToken cancellationToken)
    {
        progress?.Report($"Szukam najnowszego instalatora {displayName}");

        ReleaseAsset asset = await GetLatestAssetAsync(repository, assetPredicate, cancellationToken).ConfigureAwait(false);
        string installerPath = Path.Combine(_downloadDirectory, asset.Name);

        if (!File.Exists(installerPath))
        {
            progress?.Report($"Pobieram {asset.Name}");
            await DownloadFileAsync(asset.DownloadUrl, installerPath, cancellationToken).ConfigureAwait(false);
        }

        progress?.Report($"Instaluje {displayName} w trybie cichym");
        int? exitCode = await RunElevatedAsync(installerPath, "/quiet /norestart", cancellationToken).ConfigureAwait(false);
        _logger?.Info($"{displayName} silent installer exit code: {exitCode}");

        if (exitCode is not 0)
        {
            progress?.Report($"{displayName}: tryb cichy zwrocil kod {exitCode}, uruchamiam kreator");
            exitCode = await RunElevatedAsync(installerPath, string.Empty, cancellationToken).ConfigureAwait(false);
            _logger?.Info($"{displayName} interactive installer exit code: {exitCode}");
        }

        progress?.Report($"{displayName}: instalator zakonczyl prace");
        return new DriverInstallerResult(displayName, installerPath, exitCode);
    }

    private async Task<int?> RunElevatedAsync(string installerPath, string arguments, CancellationToken cancellationToken)
    {
        using Process process = Process.Start(new ProcessStartInfo(installerPath)
        {
            Arguments = arguments,
            UseShellExecute = true,
            Verb = "runas",
            WorkingDirectory = _downloadDirectory
        }) ?? throw new InvalidOperationException($"Nie udalo sie uruchomic instalatora {Path.GetFileName(installerPath)}.");

        await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        return process.HasExited ? process.ExitCode : null;
    }

    private static async Task<ReleaseAsset> GetLatestAssetAsync(
        string repository,
        Func<string, bool> assetPredicate,
        CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await HttpClient.GetAsync(
            $"https://api.github.com/repos/{repository}/releases/latest",
            cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);

        foreach (JsonElement asset in document.RootElement.GetProperty("assets").EnumerateArray())
        {
            string name = asset.GetProperty("name").GetString() ?? string.Empty;
            if (!assetPredicate(name))
            {
                continue;
            }

            string? downloadUrl = asset.GetProperty("browser_download_url").GetString();
            if (!string.IsNullOrWhiteSpace(downloadUrl))
            {
                return new ReleaseAsset(name, downloadUrl);
            }
        }

        throw new InvalidOperationException($"Brak pasujacego instalatora w repozytorium {repository}.");
    }

    private static async Task DownloadFileAsync(string url, string destinationPath, CancellationToken cancellationToken)
    {
        string temporaryPath = Path.Combine(
            Path.GetDirectoryName(destinationPath)!,
            $"{Path.GetFileName(destinationPath)}.{Guid.NewGuid():N}.download");

        await using (Stream source = await HttpClient.GetStreamAsync(url, cancellationToken).ConfigureAwait(false))
        await using (FileStream destination = new(
                         temporaryPath,
                         FileMode.CreateNew,
                         FileAccess.Write,
                         FileShare.None,
                         bufferSize: 1024 * 128,
                         useAsync: true))
        {
            await source.CopyToAsync(destination, cancellationToken).ConfigureAwait(false);
        }

        if (File.Exists(destinationPath))
        {
            File.Delete(destinationPath);
        }

        File.Move(temporaryPath, destinationPath);
    }

    private void DeleteStaleTemporaryDownloads()
    {
        foreach (string path in Directory.EnumerateFiles(_downloadDirectory, "*.download"))
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception ex)
            {
                _logger?.Error($"Could not delete stale installer download {path}", ex);
            }
        }
    }

    private static HttpClient CreateHttpClient()
    {
        HttpClient client = new();
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("ControllerFix", "1.0"));
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        return client;
    }

    private sealed record ReleaseAsset(string Name, string DownloadUrl);
}
