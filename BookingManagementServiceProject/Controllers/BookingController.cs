using BookingManagementServiceProject.DTOs.Request;
using BookingManagementServiceProject.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace BookingManagementServiceProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookingRequest request)
        {
            var result = await _bookingService.CreateAsync(request);
            return Ok(result);
        }

        [HttpGet("{resourceId}")]
        public async Task<IActionResult> GetByResource(string resourceId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var result = await _bookingService.GetByResourceAsync(resourceId, from, to);
            return Ok(result);
        }

        [HttpPatch("{Id}/cancel")]
        public async Task<IActionResult> Cancel(Guid Id)
        {

            var result = await _bookingService.CancelAsync(Id);
            if (!result)
            {
                return NotFound(new { Message = "Booking Not Found Or Already Cancelled" });
            }
            return Ok(new { Message = "Booking Cancelled Successfully" });
        }
    }
}
