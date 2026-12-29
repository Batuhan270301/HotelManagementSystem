
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelManagement.API.Services;
using HotelManagement.API.DTOs;
using System.Security.Claims;
using HotelManagement.API.Models;
using FluentValidation;
using HotelManagement.API.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace HotelManagement.API.Controllers
{
    [ApiController]
    [Route("api/requests")]
    public class RequestsController : ControllerBase
    {
        private readonly RequestService _requestService;
        private readonly IHubContext<RequestHub> _hubContext;

        public RequestsController(
            RequestService requestService,
            IHubContext<RequestHub> hubContext)
        {
            _requestService = requestService;
            _hubContext = hubContext;
        }

        // Bütün talepleri listeleme
        [HttpGet]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetAll(
            int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 50)
            {
                return BadRequest("Geçersiz sayfa numarası veya sayfa boyutu.");
            }

            var pagedRequests = await _requestService.GetPagedRequestsAsync(
                pageNumber, pageSize);

            var result = new PagedResult<RequestResponseDto>
            {
                PageNumber = pagedRequests.PageNumber,
                PageSize = pagedRequests.PageSize,
                TotalCount = pagedRequests.TotalCount,
                TotalPages = pagedRequests.TotalPages,

                Items = pagedRequests.Items.Select(r => new RequestResponseDto
                {
                    Id = r.Id,
                    GuestName = r.GuestName,
                    RoomNumber = r.RoomNumber,
                    RequestType = r.RequestType,
                    Description = r.Description,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt
                }).ToList()
            };

            return Ok(result);
        }

        // ID ile talep getirme
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _requestService.GetRequestByIdAsync(id);

            if (request == null)
                return NotFound("Talep bulunamadı.");

            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (role == "Guest" && request.GuestId.ToString() != userId)
                return Forbid();

            var result = new RequestResponseDto
            {
                Id = request.Id,
                GuestName = request.GuestName,
                RoomNumber = request.RoomNumber,
                RequestType = request.RequestType,
                Description = request.Description,
                Status = request.Status,
                CreatedAt = request.CreatedAt
            };

            return Ok(result);
        }

        // Yeni talep oluşturma
        [HttpPost]
        [Authorize(Roles = "Guest")]
        public async Task<IActionResult> Create(CreateRequestDto newRequest)
        {
            var validator = HttpContext.RequestServices
                 .GetRequiredService<IValidator<CreateRequestDto>>();

            var validationResult = await validator.ValidateAsync(newRequest);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors
                       .Select(error => error.ErrorMessage));
            }

            var guestId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (guestId == null)
                return Unauthorized();

            bool hasActiveRequest = await _requestService.HasActiveRequestAsync(
                int.Parse(guestId), newRequest.RequestType);

            if (hasActiveRequest)
            {
                return BadRequest("Bu türde tamamlanmamış bir talebiniz zaten bulunuyor.");
            }

            var request = await _requestService.CreateRequestAsync(
                newRequest, int.Parse(guestId));

            if (request == null)
                return NotFound("Misafir bulunamadı.");

            var result = new RequestResponseDto
            {
                Id = request.Id,
                GuestName = request.GuestName,
                RoomNumber = request.RoomNumber,
                RequestType = request.RequestType,
                Description = request.Description,
                Status = request.Status,
                CreatedAt = request.CreatedAt
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = request.Id },
                result
            );
        }

        // Talep durumunu güncelleme
        [HttpPut("{id}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> Update(int id, string newStatus)
        {
            var request = await _requestService.GetRequestByIdAsync(id);

            if (request == null)
                return NotFound("Talep bulunamadı.");

            bool updated = await _requestService.UpdateRequestAsync(
                request, newStatus);

            if (!updated)
                return BadRequest("Geçersiz talep durumu.");

            var result = new RequestResponseDto
            {
                Id = request.Id,
                GuestName = request.GuestName,
                RoomNumber = request.RoomNumber,
                RequestType = request.RequestType,
                Description = request.Description,
                Status = request.Status,
                CreatedAt = request.CreatedAt
            };

            // İlgili misafire anlık durum bildirimi gönder
            await _hubContext.Clients
                .Group($"request-{id}")
                .SendAsync("ReceiveStatusUpdate", result);

            return Ok(result);
        }

        // Talep silme
        [HttpDelete("{id}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _requestService.GetRequestByIdAsync(id);

            if (request == null)
                return NotFound("Talep bulunamadı.");

            await _requestService.DeleteRequestAsync(request);

            return Ok("Talep başarıyla silindi.");
        }
    }
}
