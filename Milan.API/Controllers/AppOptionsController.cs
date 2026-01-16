using Microsoft.AspNetCore.Mvc;
using Milan.API.Models;
using Milan.API.Services;
using System.Threading.Tasks;

namespace Milan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppOptionsController : ControllerBase
    {
        private readonly IAppOptionService _service;

        public AppOptionsController(IAppOptionService service)
        {
            _service = service;
        }

        [HttpGet("{category}")]
        public async Task<IActionResult> GetByCategory(string category)
        {
            var options = await _service.GetByCategoryAsync(category);
            return Ok(options);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddOptionRequest request)
        {
            try
            {
                var result = await _service.AddAsync(request.Category, request.Value);
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class AddOptionRequest
    {
        public required string Category { get; set; }
        public required string Value { get; set; }
    }
}
