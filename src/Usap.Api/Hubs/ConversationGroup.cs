namespace Usap.Api.Hubs;

internal static class ConversationGroup
{
    public static string For(Guid matchId) => $"conversation:{matchId}";
}
