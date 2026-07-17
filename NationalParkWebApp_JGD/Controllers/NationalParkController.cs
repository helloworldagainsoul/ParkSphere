using Microsoft.AspNetCore.Mvc;
using NationalParkAPIjgd;
using NationalParkWebApp_JGD.Models;
using NationalParkWebApp_JGD.Repository.IRepository;

namespace NationalParkWebApp_JGD.Controllers
{
    public class NationalParkController : Controller
    {
        private readonly INationalParkRepository _nationalParkRepository;
        public NationalParkController(INationalParkRepository nationalParkRepository)
        {
            _nationalParkRepository = nationalParkRepository;
        }
      public async Task<IActionResult> Index()
{
    return View();
}
        #region APIs
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //IEnumerable<NationalPark> list = await _nationalParkRepository.GetAllAsync(SD.NationalParkAPIPath);

            return Json(new
            {
                data = await _nationalParkRepository.GetAllAsync
                (SD.NationalParkAPIPath)
            });
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var status = await _nationalParkRepository.DeleteAsync(SD.NationalParkAPIPath, id);

            if (status == false)
            {
                return Json(new { success = false, message = "Unable to delete data" });
            }

            return Json(new { success = true, message = "Delete successful" });
    
        }
        #endregion                   

        public async Task<IActionResult> Upsert(int? id)
        {
            NationalPark nationalPark = new NationalPark();

            if (id == null)
                return View(nationalPark);

            nationalPark = await _nationalParkRepository.GetAsync(
                SD.NationalParkAPIPath,
                id.GetValueOrDefault()
            ); if (nationalPark == null)
                return NotFound();
          return View(nationalPark);
        }
    
        [HttpPost]
        public async Task<IActionResult> Upsert(NationalPark nationalPark)
        {
            if (nationalPark == null) return BadRequest();
            if (!ModelState.IsValid) return View(nationalPark);
            //***

            // if (!ModelState.IsValid) return View(nationalPark);

            
        
            if (nationalPark.Id == 0)
                await _nationalParkRepository.CreateAsync(SD.NationalParkAPIPath, nationalPark);
            else
                await _nationalParkRepository.UpdateAsync(SD.NationalParkAPIPath, nationalPark);

            return RedirectToAction(nameof(Index));
        }
      
    }
}
