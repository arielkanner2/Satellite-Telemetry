using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SatellitesController : ControllerBase
    {
        ISatelliteRepository SatelliteRepository;
        public SatellitesController(ISatelliteRepository satelliteRepository)
        {
            SatelliteRepository = satelliteRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Satellite>>> GetAll()
        {
            return Ok(await SatelliteRepository.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Satellite>> GetById(int id)
        {
            var existing = await SatelliteRepository.GetByIdAsync(id);

            if (existing == null)
            {
                return NotFound();
            }

            return Ok(existing);
        }

        [HttpPost]
        public async Task<ActionResult<Satellite>> Create(Satellite satellite)
        {
            return Ok(await SatelliteRepository.CreateAsync(satellite));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Satellite satellite)
        {
            var existing = await SatelliteRepository.UpdateAsync(id, satellite);
            if (existing == null)
            {
                return NotFound();
            }
            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await SatelliteRepository.DeleteAsync(id);

            if (existing == false)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}