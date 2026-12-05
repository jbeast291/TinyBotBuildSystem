using CliWrap;
using Core;
using Microsoft.Extensions.Options;

namespace GaryBotServer.Steps;

public class PullAssetsStep(IOptions<GitHubOptions> options) 
    : PullRepositoryStep("Assets", options.Value.AssetsRepoPath);

public class PullCodeStep(IOptions<GitHubOptions> options) 
    : PullRepositoryStep("Code", options.Value.CodeRepoPath);

public abstract class PullRepositoryStep(string repoName, string repoPath) : IBuildStep
{
    public string Name => $"Pull from GitHub ({repoPath})";
    
    public async Task ExecuteAsync(BuildRequest request, CancellationToken ct)
    {
        request.Status = $"Fetching from {repoName} repository";
        
        await Cli.Wrap("git")
            .WithArguments(["fetch", "--all", "--prune"])
            .WithWorkingDirectory(repoPath)
            .ExecuteAsync(ct);

        request.Status = $"Pulling from {repoName} repository";
        
        await Cli.Wrap("git")
            .WithArguments(["pull"])
            .WithWorkingDirectory(repoPath)
            .ExecuteAsync(ct);
    }
}