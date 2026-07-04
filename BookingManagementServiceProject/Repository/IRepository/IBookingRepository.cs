using BookingManagementServiceProject.Models;

namespace BookingManagementServiceProject.Repository.IRepository
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<Booking> UpdateAsync(Booking entity);
    }
}
