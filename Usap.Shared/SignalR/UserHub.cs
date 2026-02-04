
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Usap.Client.Helper;
using Usap.Shared.Data;
using Usap.Shared.Entity;
using Usap.Shared.Helper;
using UsapV2.Shared.Data.DTO;
using UsapV2.Shared.Interface;
using static System.Net.WebRequestMethods;

public class UserHub : Hub , IUserHub
{

    private readonly ApplicationDbContext _context;
    private ILogger<UserHub> _logger;
    public UserHub(ApplicationDbContext context, ILogger<UserHub> logger)
    {

        _context = context;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var anonId = Context.GetHttpContext()?.Request.Query["anonId"].ToString();

        if (!string.IsNullOrEmpty(anonId))
        {
          
            var old_connections = UserTracker.ConnectedUsers
                .Where(s => s.Value.anonymous_id == anonId)
                .Select(s => s.Key)
                .ToList();

            foreach (var old in old_connections)
            {
                UserTracker.ConnectedUsers.TryRemove(old, out _);
            }
        
            UserTracker.ConnectedUsers[Context.ConnectionId] = new ConnectedUser
            {
                anonymous_id = anonId,
                connection_id = Context.ConnectionId,
                is_searching = false,   
                is_matched = false,
                current_match_id = null
            };
        }
        await base.OnConnectedAsync();
    }

    public async Task SendMessageAsync(string content) => await Clients.All.SendAsync("ReceivedMessage", content);
    

    public async Task FindingAsync()
    {
        var http = Context.GetHttpContext();

        var anonId = Context.GetHttpContext()?.Request.Query["anonId"].ToString();
        _logger.LogInformation($"User Anonymous ID:{anonId}");


        if (string.IsNullOrEmpty(anonId))
        {
            _logger.LogError($"Current User dont have Anonymous Id stored in Cookies");
            return;
        }

        var old_connections = UserTracker.ConnectedUsers.Where(s=> s.Value.anonymous_id == anonId).Select(s=> s.Key).ToList();
        foreach(var old_connect in old_connections)
        {
            if (UserTracker.ConnectedUsers.TryRemove(old_connect, out var _)) 
            {
                _logger.LogInformation($"🗑️ Removed old connection {old_connect} for anonId {anonId}");
            }

        }

        var user = new ConnectedUser
        {
            anonymous_id = anonId,
            connection_id = Context.ConnectionId,
            is_searching = true,
            is_matched = false,
            current_match_id = null
        };

            UserTracker.ConnectedUsers[Context.ConnectionId] = user;
        

        _logger.LogInformation($"Current User {anonId} addded to tracker. Total users:{UserTracker.ConnectedUsers.Count}");
        await DisplayAllUser();
    }

    public async Task FoundMatch(string targetAnonId)
    {
        var matchId = Guid.NewGuid().ToString();

        _logger.LogInformation($"Found Match with {targetAnonId}");


        if (!UserTracker.ConnectedUsers.TryGetValue(Context.ConnectionId, out var currentUser))
        {
            _logger.LogError($"Current user not found in tracker. {Context.ConnectionId}");
            return;
        }

        var targetUser = UserTracker.ConnectedUsers.Values
            .FirstOrDefault(u => u.anonymous_id == targetAnonId && u.is_searching && u.is_matched is false);

        if (targetUser == null)
        {
            _logger.LogError($"Target user {targetAnonId} not found or not available");
            return;
        }

        currentUser.is_matched = true;
        currentUser.is_searching = false;
        currentUser.current_match_id = matchId;

        targetUser.is_matched = true;
        targetUser.is_searching = false;
        targetUser.current_match_id = matchId;


        var target_use_avatar = await _context.users
            .Where(s => s.anonymous_id == targetAnonId)
            .Select(s => s.avatar_id).FirstOrDefaultAsync();

        var entity = new MatchSession
        {
            match_id = matchId,
            current_user = currentUser.anonymous_id,
            other_user = targetUser.anonymous_id,
            is_active = true,
            started_at = DateTime.UtcNow,
            avatar_id = target_use_avatar,

        };

        var find_if_exists = await _context.match_sessions
            .FirstOrDefaultAsync(s => s.current_user == currentUser.anonymous_id && s.other_user == targetUser.anonymous_id);
        
        if(find_if_exists is null)
        {
            _context.match_sessions.Add(entity);
        }
        else
        {
            matchId = find_if_exists.match_id;

        }
            await _context.SaveChangesAsync();

        _logger.LogInformation($"✓ Match created: {currentUser.anonymous_id} <-> {targetUser.anonymous_id} (MatchId: {matchId})");
        await DisplayAllUser();

        await Clients.Client(currentUser.connection_id).SendAsync("MatchFound", matchId);
        await Clients.Client(targetUser.connection_id).SendAsync("MatchFound", matchId);
    }

    public async Task DisplayAllUser()
    {
        var users = UserTracker.ConnectedUsers
            .Where(u => u.Value.is_searching && !u.Value.is_matched)
            .Select(u => new SearchingUserDto
            {
                AnonymousId = u.Value.anonymous_id
            })
            .ToList();

        _logger.LogInformation($"Display all users {users.Count}");
        foreach (var user in users)
        {
            _logger.LogInformation($"User Anonymous Id: {user.AnonymousId}");
        }
        await Clients.All.SendAsync("ReceiveAllUsers", users);
    }

    public async Task StopSearching()
    {
        _logger.LogInformation($"[Stop Searching] ConnectionId: {Context.ConnectionId}");

        if (UserTracker.ConnectedUsers.TryRemove(Context.ConnectionId, out var removedUser))
        {
            _logger.LogInformation($"Removed user {removedUser.anonymous_id} from tracker");
        }
        else
        {
            _logger.LogInformation("User not found in tracker");
        }

        await DisplayAllUser();
        await Clients.All.SendAsync("UpdateActiveUsers", UserTracker.ConnectedUsers.Count);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation($"[OnDisconnectedAsync] ConnectionId: {Context.ConnectionId}, Exception: {exception?.Message}");

        if (UserTracker.ConnectedUsers.TryRemove(Context.ConnectionId, out var removedUser))
        {
            _logger.LogInformation($"Removed disconnected user {removedUser.anonymous_id} from tracker");
        }

        await DisplayAllUser();
        await Clients.All.SendAsync("UpdateActiveUsers", UserTracker.ConnectedUsers.Count);
        await base.OnDisconnectedAsync(exception);
    }


   
}