using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repositories;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TelemetryController : ControllerBase
    {
        public ITelemetryService TelemetryService;
        public TelemetryController(ITelemetryService telemetryService)
        {
            TelemetryService = telemetryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TelemetryReport>>> GetAll()
        {
            return Ok(await TelemetryService.GetAllReportsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TelemetryReport?>> GetById(int id)
        {
            var existing = await TelemetryService.GetReportByIdAsync(id);

            if (existing == null)
            {
                return NotFound();
            }
            return Ok(existing);
        }

        [HttpGet("satellite/{satelliteId}")]
        public async Task<ActionResult<IEnumerable<TelemetryReport>>> GetAllBySatelliteId(int satelliteId)
        {
            return Ok(await TelemetryService.GetAllBySatelliteIdAsync(satelliteId));
        }

        [HttpPost]
        public async Task<ActionResult<TelemetryReport>> Create(SubmitTelemetryRequest submitTelemetryRequest)
        {
            var existing = await TelemetryService.SubmitTelemetryAsync(submitTelemetryRequest);

            if (existing == null)
            {
                return BadRequest();
            }
            return CreatedAtAction(nameof(GetById), new {id = existing.Id}, existing);
        }
    }
}
