using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace NationalParkWebApp_JGD.Models
{
    public class BookingF
    {
        [JsonProperty("bookingId")]
        public int BookingId { get; set; }

        [Required]
        [JsonProperty("bookingDate")]
        public DateTime BookingDate { get; set; }

        [Required]
        [JsonProperty("visitorName")]
        public string VisitorName { get; set; }

        [Required]
        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [Required]
        [JsonProperty("email")]
        public string Email { get; set; }
        public bool IsEmailVerified
        {
            get; set;
        }

        public string? OTP
        {
            get; set;
        }
        [JsonProperty("totalPersons")]
        public int TotalPersons { get; set; }

        [JsonProperty("adults")]
        public int Adults { get; set; }

        [JsonProperty("children")]
        public int Children { get; set; }

        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }

        [JsonProperty("nationalParkId")]
        public int NationalParkId { get; set; }

        [JsonProperty("timeSlot")]
        public string TimeSlot { get; set; }

        [JsonProperty("paymentMethod")]
        public string PaymentMethod { get; set; }

        [JsonProperty("specialRequest")]
        public string SpecialRequest { get; set; }
        public string UniqueBookingId { get; set; }

        public string PaymentStatus
        {
            get; set;
        }

        public string BookingStatus
        {
            get; set;
        }

        public bool IsCancelled
        {
            get;
            set;
        }

        public DateTime? CancelledAt
        {
            get;
            set;
        }
    }
}