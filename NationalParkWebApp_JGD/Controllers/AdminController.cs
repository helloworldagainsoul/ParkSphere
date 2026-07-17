using Microsoft.AspNetCore.Mvc;
using NationalParkWebApp_JGD.Repository.IRepository;
using Razorpay.Api;

namespace NationalParkWebApp_JGD.Controllers
{
    public class AdminController
        : Controller
    {
        private readonly
            IBookingRepositoryF
            _bookingRepo;

        public AdminController(
            IBookingRepositoryF bookingRepo)
        {
            _bookingRepo =
                bookingRepo;
        }

        public async Task<IActionResult>
            Dashboard()
        {
            var bookings =
                await _bookingRepo
                .GetAllAsync(
                "https://localhost:7298/api/Booking");

            return View(
                bookings);
        }

        public async Task<IActionResult>
      CancelBooking(int id)
        {
            var booking =
                await _bookingRepo
                .GetAsync(
                "https://localhost:7298/api/Booking",
                id);

            booking.BookingStatus =
                "Cancelled";

            booking.PaymentStatus =
                "Refunded";

            booking.IsCancelled =
                true;

            booking.CancelledAt =
                DateTime.Now;

            await _bookingRepo
                .UpdateAsync(
                "https://localhost:7298/api/Booking",
                booking);

            return RedirectToAction(
                "Dashboard");
        }

        public async Task<IActionResult>
       ViewBooking(int id)
        {
            var booking =
                await _bookingRepo
                .GetAsync(
                "https://localhost:7298/api/Booking",
                id);

            if (booking == null)
            {
                return Content(
                    "Booking not found");
            }

            return View(booking);
        }
    }
}