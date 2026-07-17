using Microsoft.AspNetCore.Mvc;
using NationalParkAPIjgd.Models;
using NationalParkAPIjgd.Repository.IRepository;

namespace NationalParkAPIjgd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingController(
            IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        [HttpGet]
        public IActionResult GetBookings()
        {
            var bookingList =
                _bookingRepository.GetBookings();

            return Ok(bookingList);
        }

        [HttpGet("{bookingId:int}")]
        public IActionResult GetBooking(int bookingId)
        {
            var booking =
                _bookingRepository.GetBooking(bookingId);

            if (booking == null)
                return NotFound();

            return Ok(booking);
        }

        [HttpPost]
        public IActionResult CreateBooking(
            [FromBody] Booking booking)
        {
            if (booking == null)
                return BadRequest();

            booking.UniqueBookingId =
                Guid.NewGuid()
                .ToString()
                .Substring(0, 8)
                .ToUpper();

            if (!_bookingRepository
                .CreateBooking(booking))
            {
                return StatusCode(500);
            }

            return Ok(booking);
        }

        [HttpPut]
        public IActionResult
      UpdateBooking(
      [FromBody] Booking booking)
        {
            if (booking == null)
            {
                return BadRequest();
            }

            bool updated =
                _bookingRepository
                .UpdateBooking(
                    booking);

            if (!updated)
            {
                return NotFound();
            }

            return Ok(booking);
        }

    }
}