using Microsoft.AspNetCore.Http;
using NationalParkWebApp_JGD.Models;
using NationalParkWebApp_JGD.Repository.IRepository;

namespace NationalParkWebApp_JGD.Repository
{
    public class NationalParkRepository :
        Repository<NationalPark>, INationalParkRepository
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NationalParkRepository(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
        }
    }
}