namespace HotelManagement.API.Models
{
    public class Guest
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string RoomNumber { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
    }
}