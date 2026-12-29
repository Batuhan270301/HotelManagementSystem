using Microsoft.EntityFrameworkCore;
using HotelManagement.API.Models;

namespace HotelManagement.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Request> Requests { get; set; }
        
        public DbSet<Guest> Guests { get; set; }

        public DbSet<Staff> Staffs { get; set; }

        public DbSet<RequestHistory> RequestHistories { get; set; }
    }
}
