using Microsoft.AspNetCore.Mvc;
using Milan.API.Models;
using Milan.API.Services;
using System.Threading.Tasks;

namespace Milan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsumptionController : ControllerBase
    {
        private readonly IConsumptionService _service;

        public ConsumptionController(IConsumptionService service)
        {
            _service = service;
        }

        [HttpGet("job/{jobCardNo}")]
        public async Task<IActionResult> GetByJobCard(string jobCardNo)
        {
            // Note: Decoding purely because URLs might encode slashes in job cards
            var decoded = System.Web.HttpUtility.UrlDecode(jobCardNo); 
            var list = await _service.GetByJobCardAsync(decoded);
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MaterialConsumption consumption)
        {
            var id = await _service.CreateAsync(consumption);
            return Ok(id);
        }
        
        [HttpGet("qty/{issueItemId}")]
        public async Task<IActionResult> GetConsumedQty(string issueItemId)
        {
             var qty = await _service.GetConsumedQtyAsync(issueItemId);
             return Ok(qty);
        }
        
        [HttpGet("qty/batch")]
        public async Task<IActionResult> GetTotalConsumedByBatch([FromQuery] string itemCode, [FromQuery] string batchNo)
        {
             var qty = await _service.GetTotalConsumedByBatchAsync(itemCode, batchNo);
             return Ok(qty);
        }
    }
}
