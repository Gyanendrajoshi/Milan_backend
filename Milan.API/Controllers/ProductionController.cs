using Microsoft.AspNetCore.Mvc;
using Milan.API.Models;
using Milan.API.Services;
using System.Threading.Tasks;

namespace Milan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductionController : ControllerBase
    {
        private readonly IProductionService _service;

        public ProductionController(IProductionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entries = await _service.GetAllAsync();
            return Ok(entries);
        }

        [HttpGet("job/{jobId}")]
        public async Task<IActionResult> GetByJobId(string jobId)
        {
            // Standard binding is sufficient, decoding handled by robust 'find' endpoint if needed
            var entry = await _service.GetByJobIdAsync(jobId);
            return Ok(entry);
        }

        [HttpGet("find")]
        public async Task<IActionResult> FindByJobId([FromQuery] string jobId)
        {
            var entry = await _service.GetByJobIdAsync(jobId);
            return Ok(entry);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEntry(ProductionEntry entry)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                                        .SelectMany(x => x.Errors)
                                        .Select(x => x.ErrorMessage));
                var logPath = @"C:\Users\hp\.gemini\antigravity\brain\98a54ade-cdba-44cf-bae5-a297e3d26784\error_log.txt";
                await System.IO.File.AppendAllTextAsync(logPath, $"{DateTime.Now}: [CreateEntry] Validation Failed: {errors}\nPayload: {System.Text.Json.JsonSerializer.Serialize(entry)}\n--------------------------------------------------\n");
                return BadRequest(ModelState);
            }

            try
            {
                var id = await _service.CreateEntryAsync(entry);
                return Ok(id);
            }
            catch (Exception ex)
            {
                var logPath = @"C:\Users\hp\.gemini\antigravity\brain\98a54ade-cdba-44cf-bae5-a297e3d26784\error_log.txt";
                await System.IO.File.AppendAllTextAsync(logPath, $"{DateTime.Now}: [CreateEntry] Exception: {ex.ToString()}\n--------------------------------------------------\n");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEntry(int id, ProductionEntry entry)
        {
            if (id != entry.Id) return BadRequest();
            await _service.UpdateEntryAsync(entry);
            return Ok();
        }

        [HttpPost("log")]
        public async Task<IActionResult> AddLog(ProductionLog log)
        {
            var id = await _service.AddLogAsync(log);
            return Ok(id);
        }

        [HttpPut("log/{id}")]
        public async Task<IActionResult> UpdateLog(int id, ProductionLog log)
        {
            if (id != log.Id) return BadRequest();
            await _service.UpdateLogAsync(log);
            return Ok();
        }

        [HttpDelete("log/{id}")]
        public async Task<IActionResult> DeleteLog(int id)
        {
            await _service.DeleteLogAsync(id);
            return Ok();
        }
    }
}
