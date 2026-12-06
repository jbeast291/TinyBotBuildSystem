using Core;
using Discord.Interactions;

namespace GaryBotServer.Discord;

public class BuildCommand(IBuildQueue buildQueue) : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("qbuild", "Queue a new build of Beneath The Waves")]
    public async Task BuildAsync()
    {
        await DeferAsync(ephemeral: false);

        var request = new BuildRequest
        {
            RequestedBy = $"<@{Context.User.Id}> ({Context.User.Username})"
        };
        Console.WriteLine($"Queued build by {request.RequestedBy}");

        await buildQueue.EnqueueAsync(request);

        await FollowupAsync(
            $"Queued build `{request.Id}` requested by {Context.User.Mention}.",
            ephemeral: false);
    }
}