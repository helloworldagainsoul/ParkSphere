using System.ComponentModel.DataAnnotations;

namespace NationalParkAPIjgd.Models.Dtos
{
    public class BookingDto
    {
        public int BookingId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public string VisitorName { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public int TotalPersons { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int TotalAmount { get; set; }

        public int NationalParkId { get; set; }

        public string? TimeSlot { get; set; }

        public string BookingStatus { get; set; }

        public string PaymentStatus { get; set; }

        public string? UniqueBookingId { get; set; }

        public string? TransactionId { get; set; }

        public bool IsCancelled { get; set; }

        public DateTime? CancelledAt { get; set; }

        public string PaymentMethod { get; set; }

        public string? SpecialRequest { get; set; }
    }
}