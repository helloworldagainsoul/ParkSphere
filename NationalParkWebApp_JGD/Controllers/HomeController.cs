using Microsoft.AspNetCore.Mvc;
using NationalParkAPIjgd;
using NationalParkWebApp_JGD.Models;
using NationalParkWebApp_JGD.Models.ViewModels;
using NationalParkWebApp_JGD.Repository.IRepository;
using System.Diagnostics;

namespace NationalParkWebApp_JGD.Controllers
{
    public class HomeController : Controller
    { 
     
        private readonly INationalParkRepository _nationalParkRepository;

        private readonly ITrailRepository _trailRepository;

        public HomeController(
    INationalParkRepository nationalParkRepository,
    ITrailRepository trailRepository)
        {
            _nationalParkRepository = nationalParkRepository;

            _trailRepository = trailRepository;
        }
        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWToken")))
            {
                return RedirectToAction("Login", "Auth");
            }
            IndexVM indexVM = new IndexVM()
            {
                NationalParkList = await _nationalParkRepository
                    .GetAllAsync(SD.NationalParkAPIPath),

                TrailList = await _trailRepository
                    .GetAllAsync(SD.TrailAPIPath)
            };
            return View(indexVM);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
