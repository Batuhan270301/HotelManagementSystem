
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelManagement.API.Services;
using HotelManagement.API.DTOs;
using HotelManagement.API.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace HotelManagement.API.Controllers
{
    [ApiController]
    [Route("api/requests/{requestId}/history")]
    [Authorize(Roles = "Staff")]
    public class RequestHistoryController : ControllerBase
    {
        private readonly RequestService _requestService;
        private readonly IHubContext<RequestHub> _hubContext;

        public RequestHistoryController(
            RequestService requestService,
            IHubContext<RequestHub> hubContext)
        {
            _requestService = requestService;
            _hubContext = hubContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddHistory(
            int requestId, CreateHistoryDto newHistory)
        {
            if (string.IsNullOrWhiteSpace(newHistory.Description))
            {
                return BadRequest("Açıklama boş bırakılamaz.");
            }

            bool added = await _requestService.AddHistoryAsync(
                requestId, newHistory.Description);

            if (!added)
            {
                return NotFound("Talep bulunamadı.");
            }

            // Eklenen geçmiş kayıtlarını al
            var histories = await _requestService.GetHistoryAsync(requestId);
            var latestHistory = histories.LastOrDefault();

            // İlgili talep grubuna anlık bildirim gönder
            await _hubContext.Clients
                .Group($"request-{requestId}")
                .SendAsync("ReceiveHistory", latestHistory);

            return Ok("İşlem geçmişi başarıyla eklendi.");
        }

        [HttpGet]
        public async Task<IActionResult> GetHistory(int requestId)
        {
            var histories = await _requestService.GetHistoryAsync(requestId);

            return Ok(histories);
        }
    }
}
