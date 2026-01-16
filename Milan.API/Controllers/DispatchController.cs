using Microsoft.AspNetCore.Mvc;
using Milan.API.Models;
using Milan.API.Services;
using System.Threading.Tasks;

namespace Milan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DispatchController : ControllerBase
    {
        private readonly IDispatchService _service;

        public DispatchController(IDispatchService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DispatchEntry entry)
        {
            try
            {
                var id = await _service.CreateAsync(entry);
                return Ok(id);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DispatchEntry entry)
        {
            if (id != entry.Id) return BadRequest("ID mismatch");
            await _service.UpdateAsync(entry);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }

        [HttpGet("generate-challan")]
        public async Task<IActionResult> GenerateChallanNo()
        {
            var challanNo = await _service.GenerateChallanNoAsync();
            return Ok(new { challanNo });
        }

        [HttpGet("job/{jobId}/summary")]
        public async Task<IActionResult> GetJobDispatchSummary(string jobId)
        {
            var summary = await _service.GetJobDispatchSummaryAsync(jobId);
            return Ok(summary);
        }
    }
}
