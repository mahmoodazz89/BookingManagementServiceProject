using BookingManagementServiceProject.Common.Helper;
using BookingManagementServiceProject.DTOs.Request;
using BookingManagementServiceProject.DTOs.Response;
using BookingManagementServiceProject.Exception;
using BookingManagementServiceProject.Models;
using BookingManagementServiceProject.Repository.IRepository;
using BookingManagementServiceProject.Services.IService;
using Microsoft.AspNetCore.Server.HttpSys;

namespace BookingManagementServiceProject.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        public BookingService(IBookingRepository bookingRepository, IAuditLogRepository auditLogRepository)
        {
            _bookingRepository = bookingRepository;
            _auditLogRepository = auditLogRepository;
        }
        public async Task<BookingResponse> CreateAsync(BookingRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("");
            }
            if (string.IsNullOrEmpty(request.ResourceId))
            {
                throw new ApiException(StatusCodes.Status400BadRequest, "Resource ID is required");
            }
            if (string.IsNullOrEmpty(request.UserId))
            {
                throw new ApiException(StatusCodes.Status400BadRequest, "User ID is required");
            }
            if (request.StartDateTime.Kind != DateTimeKind.Utc)
            {
                throw new ApiException(StatusCodes.Status400BadRequest, "Start Date Time must be in UTC");
            }
            if (request.EndDateTime.Kind != DateTimeKind.Utc)
            {
                throw new ApiException(StatusCodes.Status400BadRequest, "End Date Time must be in UTC");
            }
            if (request.StartDateTime >= request.EndDateTime)
            {
                throw new ApiException(StatusCodes.Status400BadRequest, "Start Date Must Be Before End Date");
            }
            var hasOverlappingBooking = await _bookingRepository.GetAsync(b => b.ResourceId == request.ResourceId &&
              b.Status == BookingStatus.Active &&
              request.StartDateTime < b.EndDateTime &&
              request.EndDateTime > b.StartDateTime);
            if (hasOverlappingBooking != null)
            {
                throw new ApiException(StatusCodes.Status409Conflict, "This Resource Is Already Booked On This Time");
            }
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                ResourceId = request.ResourceId,
                UserId = request.UserId,
                StartDateTime = request.StartDateTime,
                EndDateTime = request.EndDateTime,
                Status = BookingStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            await _bookingRepository.CreateAsync(booking);
            await _auditLogRepository.CreateAsync(new AuditLog
            {
                BookingId = booking.Id,
                Action = "Create Booking",
                CreatedAt = DateTime.UtcNow
            });
            return MapToResponse(booking);
        }



        public async Task<List<BookingResponse>> GetByResourceAsync(string resourceId, DateTime? from, DateTime? to)
        {
            var bookings = await _bookingRepository.GetAllAsync(b =>
            b.ResourceId == resourceId &&
            b.Status == BookingStatus.Active &&
            (!from.HasValue || b.EndDateTime > from.Value) &&
            (!to.HasValue || b.StartDateTime < to.Value));

            if (!bookings.Any())
            {
                throw new ApiException(StatusCodes.Status404NotFound, "No Bookings Found For This Resource And Time Range");
            }

            return bookings
                .OrderBy(b => b.StartDateTime)
                .Select(MapToResponse)
                .ToList();
        }

        public async Task<bool> CancelAsync(Guid Id)
        {
            var booking = await _bookingRepository.GetAsync(b => b.Id == Id);
            if (booking == null)
            {
                return false;
            }
            if (booking.Status == BookingStatus.Cancelled)
            {
                return false;
            }
            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAt = DateTime.UtcNow;
            await _bookingRepository.UpdateAsync(booking);
            await _auditLogRepository.CreateAsync(new AuditLog
            {
                BookingId = booking.Id,
                Action = "Cancel Booking",
                CreatedAt = DateTime.UtcNow
            });
            return true;
        }

        private static BookingResponse MapToResponse(Booking booking)
        {
            var reponse = new BookingResponse
            {
                Id = booking.Id,
                UserId = booking.UserId,
                ResourceId = booking.ResourceId,
                StartDateTime = booking.StartDateTime,
                EndDateTime = booking.EndDateTime,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt,
                CancelledAt = booking.CancelledAt
            };
            return reponse;
        }
    }
}
