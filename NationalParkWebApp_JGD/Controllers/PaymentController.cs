using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NationalParkWebApp_JGD.Models;
using NationalParkWebApp_JGD.Repository.IRepository;
using NationalParkWebApp_JGD.Services;
using Newtonsoft.Json.Linq;
using Razorpay.Api;
using System.Text.Json;

namespace NationalParkWebApp_JGD.Controllers
{
    public class PaymentController
        : Controller
    {
        private readonly IConfiguration
            _configuration;

        private readonly
            IBookingRepositoryF
            _bookingRepo;

        public PaymentController(
            IConfiguration configuration,
            IBookingRepositoryF bookingRepo)
        {
            _configuration =
                configuration;

            _bookingRepo =
                bookingRepo;
        }

        public IActionResult CreateOrder(
            decimal amount)
        {
            string key =
                _configuration["Razorpay:Key"];

            string secret =
                _configuration["Razorpay:Secret"];

            RazorpayClient client =
                new RazorpayClient(
                    key,
                    secret);

            Dictionary<string, object>
                options =
                new Dictionary<string, object>();

            options.Add(
                "amount",
                amount * 100);

            options.Add(
                "currency",
                "INR");

            options.Add(
                "payment_capture",
                1);

            Order order =
                client.Order.Create(
                    options);

            ViewBag.OrderId =
                order["id"].ToString();

            ViewBag.Amount =
                amount;

            ViewBag.Key =
                key;

            return View();
        }

        /*
        [HttpGet]
        public async Task<IActionResult>
            PaymentSuccess()
        {
            return Content(
                "PAYMENT SUCCESS METHOD HIT");
        }
        */

        [HttpGet]
        public async Task<IActionResult>
   PaymentSuccess()
        {
            string bookingJson =
                HttpContext.Session
                .GetString("Booking");

            if (bookingJson == null)
            {
                return Content(
                    "SESSION NULL");
            }

            BookingF booking =
                JsonSerializer.Deserialize<BookingF>(
                    bookingJson);

            // ADD THESE
            booking.PaymentStatus =
                "Paid";

            booking.PaymentMethod =
                "Razorpay";

            booking.BookingStatus =
                "Confirmed";

            bool result =
                await _bookingRepo
                .CreateAsync(
                    "https://localhost:7298/api/Booking",
                    booking);

            if (!result)
            {
                return Content(
                    "API SAVE FAILED");
            }

            return View(
                "~/Views/Booking/Success.cshtml",
                booking);
        }



    }
}