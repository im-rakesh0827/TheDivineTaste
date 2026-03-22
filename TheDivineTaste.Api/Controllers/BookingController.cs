using Microsoft.AspNetCore.Mvc;
using TheDivineTaste.Core.Interfaces;
using TheDivineTaste.Core.Models;

namespace TheDivineTaste.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly ILogger<BookingController> _logger;

        public BookingController(IBookingService bookingService, ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }

        [HttpPost("bookTable")]
        public async Task<IActionResult> BookTable([FromBody] Booking request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (success, message) = await _bookingService.CreateBookingAsync(request);

            if (!success)
            {
                _logger.LogWarning("Booking failed: {Message}", message);
                return StatusCode(502, new { error = message ?? "Booking provider error" });
            }

            return CreatedAtAction(null, new { message });
        }

        [HttpGet("allBooking")]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _bookingService.GetAllBooking();

            if (!bookings.Any())
                return NotFound("No bookings found");

            return Ok(bookings);
        }


        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] Contact contact)
        {
            if (contact == null)
                return BadRequest(new { error = "Invalid contact data received!" });

            if (string.IsNullOrWhiteSpace(contact.Name) ||
                string.IsNullOrWhiteSpace(contact.Email) ||
                string.IsNullOrWhiteSpace(contact.Subject) ||
                string.IsNullOrWhiteSpace(contact.Message))
            {
                return BadRequest(new { error = "All fields are required!" });
            }
            var (success, message) = await _bookingService.SaveContactAsync(contact);

            if (!success)
                return BadRequest(new { error = message });

            return Ok(new { message = message ?? "Message sent successfully!" });
        }
        
    }
}