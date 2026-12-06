using CliWrap;
using CliWrap.Buffered;
using Core;
using Microsoft.Extensions.Options;

namespace GaryBotServer.Steps;

public class FmodCliBuild(IOptions<FmodCliStudioOptions> options) : IBuildStep
{
    public string Name => "Build Fmod Cli banks";
    public async Task ExecuteAsync(BuildRequest request, CancellationToken ct)
    {
        string scriptPath = Path.GetFullPath(
            Path.Combine(
                Path.GetDirectoryName(options.Value.FmodProjectPath)!,
                "scripts",
                options.Value.FmodScriptPathWithinProjectScriptsFolder
            )
        );
        try
        {
            var result = await Cli.Wrap(options.Value.FmodCLIExecutablePath)
                .WithArguments(args => args
                    .Add("-script")
                    .Add(scriptPath)
                    .Add(options.Value.FmodProjectPath)
                )
                .ExecuteBufferedAsync(ct);

            if (result.ExitCode != 0)
                throw new Exception($"Fmod cli export failed with exit code: {result.ExitCode}.");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            request.Status = "Canceled";
            Console.WriteLine("Fmod cli build canceled.");
            throw;
        }
    }
}