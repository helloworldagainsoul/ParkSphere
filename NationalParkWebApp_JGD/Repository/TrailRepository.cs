using Microsoft.AspNetCore.Http;
using NationalParkWebApp_JGD.Models;
using NationalParkWebApp_JGD.Repository.IRepository;

namespace NationalParkWebApp_JGD.Repository
{
    public class TrailRepository :
        Repository<Trail>, ITrailRepository
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TrailRepository(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
        }
    }
}