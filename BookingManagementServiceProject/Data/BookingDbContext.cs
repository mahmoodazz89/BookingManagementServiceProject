using Microsoft.EntityFrameworkCore;
using BookingManagementServiceProject.Models;

namespace BookingManagementServiceProject.Data
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options) { }

        public DbSet<Booking> Bookings { get; set; }      
        public DbSet<AuditLog> AuditLogs { get; set; }
    }
}
