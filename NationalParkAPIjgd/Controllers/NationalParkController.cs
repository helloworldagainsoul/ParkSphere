using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NationalParkAPIjgd.Models;
using NationalParkAPIjgd.Models.DTOs;
using NationalParkAPIjgd.Repository.IRepository;
using YourProjectName.Repository;


namespace NationalParkAPIjgd.Controllers
{
    [Route("api/NationalPark")]
    [ApiController]
    
    public class NationalParkController : Controller
    {

        private readonly INationalParkRepository _nationalParkRepository;
        private readonly IMapper _mapper;

        public NationalParkController(INationalParkRepository nationalParkRepository,
                                      IMapper mapper)
        {
            _nationalParkRepository = nationalParkRepository;

            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetNationalParks()
        {
            var nationalParkDtoList = _nationalParkRepository.GetNationalParks()
                .Select(_mapper.Map<NationalParkDto>);

            return Ok(nationalParkDtoList); //200


        }
        [HttpGet("{nationalParkId:int}", Name = "GetNationalPark")]
        public IActionResult GetNationalPark(int nationalParkId)
        {
            var nationalPark = _nationalParkRepository.GetNationalPark(nationalParkId);

            if (nationalPark == null)
                return NotFound(); // 404

            var nationalParkDto = _mapper.Map<NationalPark, NationalParkDto>(nationalPark);

            if (nationalParkDto == null)
                return NotFound(); // 404

            return Ok(nationalParkDto); // 200
        }
        [HttpPost]
        public IActionResult CreateNationalPark([FromBody] NationalParkDto nationalParkDto)
        {
            if (nationalParkDto == null)
                return BadRequest(); // 400

            if (!ModelState.IsValid)
                return BadRequest(); // 400

            var nationalPark = _mapper.Map<NationalParkDto, NationalPark>(nationalParkDto);

            if (_nationalParkRepository.NationalParkExists(nationalPark.Name))
            {
                ModelState.AddModelError("", "National Park In DB !!!");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            if (!_nationalParkRepository.CreateNationalPark(nationalPark))
            {
                ModelState.AddModelError("", "Something went wrong while create NP !!! " + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            //return Ok(); //200
            return CreatedAtRoute("GetNationalPark", new { nationalParkId = nationalPark.Id }, nationalPark);
        }

        [HttpPut]

        public IActionResult UpdateNationalPark
            ([FromBody] NationalParkDto nationalParkDto)
        {
            if (nationalParkDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            var nationalPark = _mapper.Map<NationalPark>(nationalParkDto);

            if (!_nationalParkRepository.UpdateNationalPark(nationalPark))
            {
                ModelState.AddModelError("", "Something went wrong while updating NP !!! " + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            return NoContent(); // 204
        }
        [HttpDelete("{nationalParkId:int}")] 
        public IActionResult DeleteNationalPark(int nationalParkId)
        {
            // Step 1: Check if park exists
            if (!_nationalParkRepository.NationalParkExists(nationalParkId))
                return NotFound(); // 404

            // Step 2: Get the park from DB
            var nationalPark = _nationalParkRepository.GetNationalPark(nationalParkId);

            // Step 3: Extra safety check
            if (nationalPark == null)
                return NotFound(); // 404

            // Step 4: Try deleting
            if (!_nationalParkRepository.DeleteNationalPark(nationalPark))
            {
                ModelState.AddModelError("", "Something went wrong while deleting NP !!! " + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            // Step 5: Success
            return Ok(); // 200
        }

    }
}
