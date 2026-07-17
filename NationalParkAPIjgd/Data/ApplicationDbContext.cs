using Microsoft.EntityFrameworkCore;
using NationalParkAPIjgd.Models;

namespace NationalParkAPIjgd.Data
{

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<NationalPark> NationalParks { get; set; }

        public DbSet<Trail> Trails { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<User>  Users { get; set; }
    }
}
