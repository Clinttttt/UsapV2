using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.ExpressionTranslators.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Usap.Shared.Data;
using Usap.Shared.Entity;
using Usap.Shared.Interface;
using UsapV2.Domain.DTO;
using UsapV2.Shared.Common;
using UsapV2.Shared.Interface;

namespace Usap.Shared.Respository
{

    public class Respository : IRespository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<Respository> _logger;
        private readonly IHubContext<UserHub> _hubContext;

        public Respository(
            ApplicationDbContext context,
            ILogger<Respository> logger,
            IHubContext<UserHub> hubContext)
        {
            _context = context;
            _logger = logger;
            _hubContext = hubContext;
        }
        public async Task CreateChat(MessageRequestDto request, string anonymous_id, CancellationToken cancellationToken)
        {

            _logger.LogInformation($"User Anonymous Id: {anonymous_id}");
            if (string.IsNullOrEmpty(anonymous_id)) return;

            var entity = new ChatMessage
            {
                match_id = request.match_id,
                sender_anonymous_id = anonymous_id,
                content = request.content,
                created_at = DateTime.UtcNow.AddHours(8),
            };
            _context.chat_messages.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);


            await _hubContext.Clients.All.SendAsync("ReceivedMessage", request.content);

        }

        public async Task<Result<List<AnonymousDto>>> GetListingAnonymous(string anonymous_id)
        {
            IQueryable<MatchSession> matches = _context.match_sessions.AsNoTracking();

            var map = await matches
                .Include(s => s.chat_list)
                .Include(s => s.avatar)
                .Where(s => s.current_user == anonymous_id)
                .OrderByDescending(s => s.started_at)
                .Select(s => new AnonymousDto
                {
                    match_id = s.match_id,
                    last_message = s.chat_list.OrderByDescending(s => s.created_at).Select(s => s.content).First(),                   
                    avatar = new AvatarDto
                     {
                         name = s.avatar!.name,
                         avatar = s.avatar.avatar,
                         gradient_start = s.avatar.gradient_start,
                         gradient_end = s.avatar.gradient_end,
                     }
                  
                })
                .ToListAsync();

            if (!map.Any()) return Result<List<AnonymousDto>>.NoContent();
            return Result<List<AnonymousDto>>.Success(map);

        }

        public async Task<ChatDetailsDto> GetListingChat(string match_id, string anonymous_id)
        {


            var request = await _context.match_sessions
                .AsNoTracking()
                .Include(s => s.chat_list)
                .Where(s => s.match_id == match_id).ToListAsync();

            if (!request.Any())
                return new ChatDetailsDto();

            return request.Select(s => new ChatDetailsDto
            {
                chat_list = s.chat_list.Select(v => new ChatDto
                {
                    content = v.content,
                    created_at = v.created_at,
                    is_current_anonymous = anonymous_id == v.sender_anonymous_id ? true : false,
                }).ToList(),
                anonymous_id = s.current_user
            }).First();


        }
    }
}
