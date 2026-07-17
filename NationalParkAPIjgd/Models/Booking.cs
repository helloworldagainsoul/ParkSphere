using System.ComponentModel.DataAnnotations;

namespace NationalParkAPIjgd.Models
{
    public class Booking
    {

        [Key]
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

        [Range(1, 10)]
        public int TotalPersons { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int TotalAmount { get; set; }

        public int NationalParkId { get; set; }

        // NEW (important for slot booking)
        public string? TimeSlot { get; set; }

        // NEW (important for Stripe refund)
        public string PaymentStatus { get; set; } = "Pending";

        public string BookingStatus { get; set; } = "Pending";

        // NEW (important for email confirmation)
        public string? UniqueBookingId { get; set; }

        

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [StringLength(300)]
        public string? SpecialRequest { get; set; }

      
        [Required]
        public string PaymentMethod { get; set; } = "Pending";





        public string? TransactionId { get; set; }

        public bool IsCancelled { get; set; } = false;

        public DateTime? CancelledAt { get; set; }
    }
}
