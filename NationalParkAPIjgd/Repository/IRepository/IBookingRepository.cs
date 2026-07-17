using NationalParkAPIjgd.Models;

namespace NationalParkAPIjgd.Repository.IRepository
{
    public interface IBookingRepository
    {
        ICollection<Booking> GetBookings();

        Booking GetBooking(int bookingId);

        bool CreateBooking(Booking booking);

        bool UpdateBooking(Booking booking);

        bool DeleteBooking(Booking booking);

    
        bool Save();
    }
}