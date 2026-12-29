
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using HotelManagement.API.Data;
using Microsoft.AspNetCore.Authorization;

namespace HotelManagement.API.Hubs
{
    [Authorize]
    public class RequestHub : Hub
    {
        private readonly AppDbContext _context;

        public RequestHub(AppDbContext context)
        {
            _context = context;
        }

        // Kullanıcı ilgili talep grubuna katılır
        public async Task JoinRequestGroup(int requestId)
        {
            var userId = Context.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var role = Context.User?
                .FindFirst(ClaimTypes.Role)?.Value;

            if (userId == null || role == null)
            {
                throw new HubException("Kimlik doğrulaması gerekli.");
            }

            var request = await _context.Requests
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
            {
                throw new HubException("Talep bulunamadı.");
            }

            // Misafir sadece kendi talebine katılabilir
            if (role == "Guest" && request.GuestId != int.Parse(userId))
            {
                throw new HubException("Bu talebe erişim izniniz yok.");
            }

            if (role != "Guest" && role != "Staff")
            {
                throw new HubException("Yetkiniz bulunmuyor.");
            }

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                $"request-{requestId}"
            );
        }
    }
}
