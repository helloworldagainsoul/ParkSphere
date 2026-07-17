using Microsoft.AspNetCore.Mvc;
using NationalParkWebApp_JGD.Models;
using NationalParkWebApp_JGD.Repository.IRepository;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using NationalParkWebApp_JGD.Services;

namespace NationalParkWebApp_JGD.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingRepositoryF
            _bookingRepo;

        private readonly EmailService
            _emailService;

        public BookingController(
            IBookingRepositoryF bookingRepo,
            EmailService emailService)
        {
            _bookingRepo =
                bookingRepo;

            _emailService =
                emailService;
        }

        [HttpPost]
        public async Task<IActionResult>
SendOTP(string email)
        {
            Random random =
                new Random();

            string otp =
                random.Next(
                    100000,
                    999999)
                .ToString();

            HttpContext.Session
                .SetString(
                    "OTP",
                    otp);

            HttpContext.Session
                .SetString(
                    "Email",
                    email);

            await _emailService
                .SendEmailAsync(
                    email,
                    "National Park OTP Verification",
                    $"Your OTP is: {otp}");

            return Json(
                new
                {
                    success = true
                });
        }


        [HttpPost]
        public IActionResult
        VerifyOTP(string otp)
        {
            string sessionOTP =
                HttpContext.Session
                .GetString("OTP");

            if (otp == sessionOTP)
            {
                HttpContext.Session
                    .SetString(
                        "Verified",
                        "true");

                return Json(
                    new
                    {
                        success = true
                    });
            }

            return Json(
                new
                {
                    success = false
                });
        }

        // TEST EMAIL
        public async Task<IActionResult>
            TestEmail()
        {
            await _emailService
                .SendEmailAsync(
                    "vsharma50_be23@thapar.edu",
                    "National Park Test",
                    "Hello 😭 Email is working!");

            return Content(
                "EMAIL SENT");
        }

        // GET
        public IActionResult Create(
            int nationalParkId)
        {
            BookingF booking =
                new BookingF();

            booking.NationalParkId =
                nationalParkId;

            return View(booking);
        }

        // SUCCESS PAGE
        public IActionResult Success()
        {
            var bookingJson =
                HttpContext.Session
                .GetString("Booking");



            if (bookingJson == null)
            {
                return RedirectToAction(
                    "Create");
            }

            BookingF booking =
                JsonSerializer
                .Deserialize<BookingF>(
                    bookingJson);

            return View(booking);
        }

        // POST
        [HttpPost]
        public IActionResult Create(
            BookingF booking)


        {


            if (!booking.IsEmailVerified)
            {
                ModelState.AddModelError(
                    "",
                    "Please verify email first.");

                return View(booking);
            }
            if (booking.BookingDate < DateTime.Today)
            {
                ModelState.AddModelError(
                    "",
                    "Past dates are not allowed.");

                return View(booking);
            }

            if (booking.TotalPersons > 10)
            {
                ModelState.AddModelError(
                    "",
                    "Maximum 10 visitors allowed.");

                return View(booking);
            }

            if (booking.Adults < 1)
            {
                ModelState.AddModelError(
                    "",
                    "At least one adult required.");

                return View(booking);
            }

            if (!ModelState.IsValid)
                return View(booking);


            // Generate booking ID FIRST
            booking.UniqueBookingId =
                Guid.NewGuid()
                .ToString()
                .Substring(0, 8)
                .ToUpper();

            // THEN save in session
            HttpContext.Session.SetString(
                "Booking",
                JsonSerializer.Serialize(booking));

            return RedirectToAction(
                "CreateOrder",
                "Payment",
                new
                {
                    amount = booking.TotalAmount
                });
        }
    }
}