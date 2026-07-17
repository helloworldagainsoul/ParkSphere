using NationalParkWebApp_JGD.Models;

namespace NationalParkWebApp_JGD.Repository.IRepository
{
    public interface IBookingRepositoryF
        : IRepository<BookingF>
    {
        Task<IEnumerable<BookingF>>
            GetAllAsync(
            string url);

        Task<bool> DeleteAsync(
    string url,
    int id);
    }
}