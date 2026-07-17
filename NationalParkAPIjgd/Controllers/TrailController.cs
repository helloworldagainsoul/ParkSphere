using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NationalParkAPIjgd.Models;
using NationalParkAPIjgd.Models.DTOs;
using NationalParkAPIjgd.Repository.IRepository;

namespace NationalParkAPIjgd.Controllers
{
    [Route("api/trail")]
    [ApiController]
   
    public class TrailController : Controller
    {
        private readonly ITrailRepository _trailRepository;
        private readonly IMapper _mapper;

        public TrailController(ITrailRepository trailRepository, IMapper mapper)
        {
            _mapper = mapper;
            _trailRepository = trailRepository;
        }


        [HttpGet]
        public IActionResult GetTrails()
        {
            return Ok(_trailRepository.GetTrails().ToList().Select(_mapper.Map<TrailDto>));
        }

        [HttpGet("{trailId:int}", Name ="GetTrail")]

        public IActionResult GetTrail(int trailId)
        {
            //find karo then dto meh convert karnegey fir dto meh convert karngey
            var trail = _trailRepository.GetTrail(trailId);
            if (trail == null) return NotFound(); //agr null nhi hai toh trail dto meh convert karengey
            var trailDto = _mapper.Map<TrailDto>(trail);
            return Ok(trailDto);
        }

        [HttpPost]
      
        public IActionResult CreateTrail([FromBody] TrailDto trailDto)
        {
            if (trailDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            var trail = _mapper.Map<Trail>(trailDto);
            if (_trailRepository.TrailExists(trail.Name))
            {
                ModelState.AddModelError("", "Trail in DB!!! ");
                return StatusCode(StatusCodes.Status500InternalServerError);

            }
            if (! _trailRepository.CreateTrail(trail))
                    {
                ModelState.AddModelError("", "Unable to create trail :" + trail.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return CreatedAtRoute("GetTrail", new { trailId = trail.Id }, trail);
        }
        [HttpPut]
        public IActionResult UpdateTrail([FromBody] TrailDto trailDto)
        {
            if (trailDto == null)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest();

            var trail = _mapper.Map<TrailDto, Trail>(trailDto);

            if (!_trailRepository.UpdateTrail(trail))
            {
                ModelState.AddModelError("", "Unable to update trail : " + trail.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return NoContent();

          
        }
        [HttpDelete("{trailId:int}")]
        public IActionResult DeleteTrail(int trailId)
        {
            // Step 1: Check if trail exists
            if (!_trailRepository.TrailExists(trailId))
                return NotFound(); // 404

            // Step 2: Get the trail from DB
            var trail = _trailRepository.GetTrail(trailId);

            // Step 3: If somehow null → return 404
            if (trail == null)
                return NotFound();

            // Step 4: Try deleting
            if (!_trailRepository.DeleteTrail(trail))
            {
                ModelState.AddModelError("", "Unable to delete trail : " + trail.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
              
            // Step 5: Success
            return Ok(); // 200
        }

    }
}
 