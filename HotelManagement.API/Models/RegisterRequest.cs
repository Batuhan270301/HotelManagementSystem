namespace HotelManagement.API.Models
{
    public class RegisterRequest
    {
        public string FullName { get; set; } = string.Empty;

        public string RoomNumber { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}