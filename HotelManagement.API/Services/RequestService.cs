
using HotelManagement.API.Models;
using HotelManagement.API.Repositories;
using HotelManagement.API.DTOs;

namespace HotelManagement.API.Services
{
    public class RequestService
    {
        private readonly IGenericRepository<Request> _repository;
        private readonly IGenericRepository<Guest> _guestRepository;
        private readonly IGenericRepository<RequestHistory> _historyRepository;

        public RequestService(
            IGenericRepository<Request> repository,
            IGenericRepository<Guest> guestRepository,
            IGenericRepository<RequestHistory> historyRepository)
        {
            _repository = repository;
            _guestRepository = guestRepository;
            _historyRepository = historyRepository;
        }

        // Talebi geçmiş kayıtlarıyla birlikte getirir
        public async Task<Request?> GetRequestByIdAsync(int id)
        {
            return await _repository.GetByIdWithIncludeAsync(
                id, request => request.Histories);
        }

        // Sayfalama işlemi
        public async Task<PagedResult<Request>> GetPagedRequestsAsync(
            int pageNumber, int pageSize)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            int totalCount = await _repository.CountAsync();

            var items = await _repository.GetPagedAsync(
                pageNumber, pageSize);

            return new PagedResult<Request>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(
                    (double)totalCount / pageSize)
            };
        }

        // Talebe geçmiş kaydı ekler
        public async Task<bool> AddHistoryAsync(
            int requestId, string description)
        {
            var request = await _repository.GetByIdAsync(requestId);

            if (request == null)
                return false;

            var history = new RequestHistory
            {
                RequestId = requestId,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            await _historyRepository.AddAsync(history);
            await _historyRepository.SaveAsync();

            return true;
        }

        // Talebin geçmiş kayıtlarını getirir
        public async Task<List<RequestHistory>> GetHistoryAsync(int requestId)
        {
            var histories = await _historyRepository.GetAllAsync();

            return histories
                .Where(h => h.RequestId == requestId)
                .OrderBy(h => h.CreatedAt)
                .ToList();
        }

        // Misafirin aynı türde aktif talebi var mı kontrol eder
        public async Task<bool> HasActiveRequestAsync(
            int guestId, string requestType)
        {
            var requests = await _repository.GetAllAsync();

            return requests.Any(r =>
                r.GuestId == guestId &&
                r.RequestType == requestType &&
                r.Status != "Tamamlandı");
        }

        // Yeni talep oluşturur
        public async Task<Request?> CreateRequestAsync(
            CreateRequestDto newRequest, int guestId)
        {
            var guest = await _guestRepository.GetByIdAsync(guestId);

            if (guest == null)
                return null;

            var request = new Request
            {
                GuestId = guest.Id,
                GuestName = guest.FullName,
                RoomNumber = guest.RoomNumber,
                RequestType = newRequest.RequestType,
                Description = newRequest.Description,
                Status = "Beklemede",
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(request);
            await _repository.SaveAsync();

            return request;
        }

        // Talep durumunu günceller
        public async Task<bool> UpdateRequestAsync(
            Request request, string newStatus)
        {
            bool validTransition = false;

            if (request.Status == "Beklemede" &&
                newStatus == "İşlem devam ediyor")
            {
                validTransition = true;
            }
            else if (request.Status == "İşlem devam ediyor" &&
                     newStatus == "Tamamlandı")
            {
                validTransition = true;
            }

            if (!validTransition)
                return false;

            request.Status = newStatus;

            _repository.Update(request);
            await _repository.SaveAsync();

            return true;
        }

        // Talebi siler
        public async Task DeleteRequestAsync(Request request)
        {
            _repository.Delete(request);
            await _repository.SaveAsync();
        }
    }
}
