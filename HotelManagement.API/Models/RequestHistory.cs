
namespace HotelManagement.API.Models
{
    public class RequestHistory
    {
        public int Id { get; set; }

        public int RequestId { get; set; }

        public Request? Request { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
