using BookingManagementServiceProject.Common.Helper;

namespace BookingManagementServiceProject.DTOs.Response
{
    public class BookingResponse
    {
        public Guid Id { get; set; }
        public string ResourceId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
    }
}
