namespace Usap.Api.Endpoints.Chats;

internal static class ChatsModule
{
    public static void MapChatEndpoints(this IEndpointRouteBuilder app)
    {
        var conversations = app.MapGroup("/api/conversations").WithTags("Conversations");

        ListConversationsEndpoint.Map(conversations);
        GetConversationEndpoint.Map(conversations);

        var messages = app.MapGroup("/api/messages").WithTags("Messages");

        SendMessageEndpoint.Map(messages);
    }
}
