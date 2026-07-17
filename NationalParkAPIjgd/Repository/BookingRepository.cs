using NationalParkAPIjgd.Data;
using NationalParkAPIjgd.Models;
using NationalParkAPIjgd.Repository.IRepository;

namespace NationalParkAPIjgd.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _db;

        public BookingRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public bool CreateBooking(Booking booking)
        {
            _db.Bookings.Add(booking);
            return Save();
        }

        public bool DeleteBooking(Booking booking)
        {
            _db.Bookings.Remove(booking);
            return Save();
        }

        public Booking GetBooking(int bookingId)
        {
            return _db.Bookings
                .FirstOrDefault(b => b.BookingId == bookingId);
        }

        public ICollection<Booking> GetBookings()
        {
            return _db.Bookings
                .OrderBy(b => b.BookingDate)
                .ToList();
        }

        public bool UpdateBooking(Booking booking)
        {
            _db.Bookings.Update(booking);
            return Save();
        }

        public bool Save()
        {
            return _db.SaveChanges() >= 0;
        }

      

           
        
    }
}