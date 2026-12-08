namespace ChestCounter;

/// <summary>Version, GitHub repository and names shared by the tool's processes.</summary>
public static class AppInfo
{
    public static Version Version { get; } = typeof(AppInfo).Assembly.GetName().Version ?? new Version(1, 0, 0);

    public static string VersionText => $"{Version.Major}.{Version.Minor}.{Math.Max(0, Version.Build)}";

    /// <summary>
    /// This fork (AFTERMATCH): where the updater looks for new versions of the exe (its GitHub releases) and where
    /// problems are reported. It was named Leocm123/Fortnite-ChestCounter until 2.0.2: GitHub redirects the old name,
    /// so the versions already installed still find their updates.
    /// </summary>
    public const string Repo = "Leocm123/AFTERMATCH";
    public static string RepoUrl => "https://github.com/" + Repo;
    public static string IssuesUrl => RepoUrl + "/issues";

    /// <summary>The original project (LED-N): it keeps the treasure hunt data (content.json, treasure pictures) up to date.</summary>
    public const string UpstreamRepo = "LED-N/Fortnite-ChestCounter";

    /// <summary>Name of the exe in the releases. Until 2.0.2 it was ChestCounter.exe: the releases still carry a copy under
    /// that name (<see cref="LegacyExeName"/>), the one the updater of those versions looks for.</summary>
    public const string ExeName = "AFTERMATCH.exe";
    public const string LegacyExeName = "ChestCounter.exe";

    /// <summary>
    /// Path of the exe when running as the published exe, whatever its file name (AFTERMATCH.exe, an older
    /// ChestCounter.exe, "AFTERMATCH (1).exe" from a browser…); null under "dotnet AFTERMATCH.dll".
    /// </summary>
    public static string? ExePath
    {
        get
        {
            var p = Environment.ProcessPath;
            return p != null && p.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                && !Path.GetFileNameWithoutExtension(p).Equals("dotnet", StringComparison.OrdinalIgnoreCase) ? p : null;
        }
    }

    // Names of the per-user kernel objects that let the processes find each other.
    /// <summary>One instance per data folder (the normal folder, or a test folder given with --data).</summary>
    public static string InstanceMutexFor(string dataDir)
    {
        var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Path.GetFullPath(dataDir).TrimEnd('\\', '/').ToLowerInvariant()));
        return @"Local\ChestCounter.Instance." + Convert.ToHexString(hash, 0, 8);
    }
    /// <summary>Set by a second launch: the instance already open comes to the front.</summary>
    public static string ShowEventFor(string dataDir) => InstanceMutexFor(dataDir).Replace(".Instance.", ".Show.");

    public const string StandbyMutex = @"Local\ChestCounter.Standby";
    public const string StandbyStopEvent = @"Local\ChestCounter.StandbyStop";
}
