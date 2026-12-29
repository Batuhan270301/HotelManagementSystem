
namespace HotelManagement.API.Models
{
    public class Request
    {
        public int Id { get; set; }

        public int GuestId { get; set; }

        public Guest? Guest { get; set; }

        public string GuestName { get; set; } = string.Empty;

        public string RoomNumber { get; set; } = string.Empty;

        public string RequestType { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Beklemede";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<RequestHistory> Histories { get; set; } = new List<RequestHistory>();
    }
}

