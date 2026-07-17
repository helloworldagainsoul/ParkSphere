using NationalParkWebApp_JGD.Models;
using NationalParkWebApp_JGD.Repository.IRepository;

namespace NationalParkWebApp_JGD.Repository
{
    public class BookingRepositoryF :
        Repository<BookingF>,
        IBookingRepositoryF
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BookingRepositoryF(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
        }


     
    }
}