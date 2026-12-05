using Core;
using Discord.Interactions;

namespace GaryBotServer.Discord;

public class BuildCommand(IBuildQueue buildQueue) : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("buildbtw", "Queue a new build of Beneath The Waves")]
    public async Task BuildAsync()
    {
        var request = new BuildRequest
        {
            RequestedBy = $"<@{Context.User.Id}> ({Context.User.Username})"
        };
        Console.WriteLine($"Queued build by {request.RequestedBy}");

        await buildQueue.EnqueueAsync(request);

        await RespondAsync(
            $"Queued build `{request.Id}` requested by {Context.User.Mention}.",
            ephemeral: false);
    }
}