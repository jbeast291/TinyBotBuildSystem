namespace Core;

public class DiscordOptions
{
    public required string Token { get; set; } = string.Empty;
    public required ulong GuildId { get; set; }
    public required ulong BuildChannelId { get; set; }
    public required ulong RoleId { get; set; }
    public required string ModAcronym { get; set; }
}

public sealed class GitHubOptions
{
    public required string CodeRepoPath { get; init; }
    public required string AssetsRepoPath { get; init; }
}

public sealed class PathOptions
{
    public required string UnityExePath { get; init; }
    public required string WorkspacePath { get; init; }
    public required string UnityProjectPath { get; init; } 
    public required string SolutionDirectory { get; init; } 
    public required string BuildOutputPath { get; init; } 
    public required string LogFilePath { get; init; } 
}

public class PlatformOptions
{
    public required string Platform { get; init; }
}

public sealed class ScheduleOptions
{
    public required bool BuildOnStartUp { get; init; } = true;
    public required int StartUpBuildDelaySeconds { get; init; } = 3;
    public required int BuildIntervalMinutes { get; init; } = 1440;
}

public sealed class FmodCliStudioOptions
{
    public required string FmodCLIExecutablePath { get; init; }
    public required string FmodScriptPathWithinProjectScriptsFolder { get; init; }
    public required string FmodProjectPath { get; init; }
}

public sealed class UploadOptions
{
    public required string[] FolderNames { get; init; }
    public required string uploadUrl { get; init; } = "http://localhost:8080";
}