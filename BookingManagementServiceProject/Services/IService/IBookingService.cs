using BookingManagementServiceProject.DTOs.Request;
using BookingManagementServiceProject.DTOs.Response;

namespace BookingManagementServiceProject.Services.IService
{
    public interface IBookingService
    {
        Task<BookingResponse> CreateAsync(BookingRequest request);
        Task <List<BookingResponse>> GetByResourceAsync(string resourceId,DateTime? from , DateTime? to);
        Task<bool> CancelAsync(Guid Id);
    }
}
