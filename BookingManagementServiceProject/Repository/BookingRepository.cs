using BookingManagementServiceProject.Data;
using BookingManagementServiceProject.Models;
using BookingManagementServiceProject.Repository.IRepository;

namespace BookingManagementServiceProject.Repository
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        private readonly BookingDbContext _db;
        public BookingRepository(BookingDbContext db) : base(db)
        {
            _db = db;
        }
        public async Task<Booking> UpdateAsync(Booking entity)
        {
             _db.Update(entity);
            await SaveAsync();
            return entity;
        }
    }
}
