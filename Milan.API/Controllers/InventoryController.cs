
using Microsoft.AspNetCore.Mvc;
using Milan.API.Models.DTOs;
using Milan.API.Services;

namespace Milan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;

        public InventoryController(IInventoryService service)
        {
            _service = service;
        }

        // ==================== MATERIAL ISSUE ENDPOINTS ====================

        /// <summary>
        /// Create a new material issue
        /// </summary>
        [HttpPost("issue")]
        public async Task<IActionResult> CreateIssue([FromBody] MaterialIssueDto dto)
        {
            try
            {
                var id = await _service.CreateIssueAsync(dto);
                return CreatedAtAction(nameof(GetIssueById), new { id }, new { id });
            }
            catch (Exception ex)
            {
                var logPath = @"C:\Users\hp\.gemini\antigravity\brain\98a54ade-cdba-44cf-bae5-a297e3d26784\error_log.txt";
                await System.IO.File.AppendAllTextAsync(logPath, $"{DateTime.Now}: Inventory Issue Error: {ex.ToString()}\n--------------------------------------------------\n");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get all material issues
        /// </summary>
        [HttpGet("issues")]
        public async Task<IActionResult> GetIssues()
        {
            try
            {
                var issues = await _service.GetIssuesAsync();
                return Ok(issues);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get material issue by ID
        /// </summary>
        [HttpGet("issue/{id}")]
        public async Task<IActionResult> GetIssueById(int id)
        {
            try
            {
                var issue = await _service.GetIssueByIdAsync(id);
                if (issue == null)
                    return NotFound($"Issue with ID {id} not found");

                return Ok(issue);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update material issue
        /// </summary>
        [HttpPut("issue/{id}")]
        public async Task<IActionResult> UpdateIssue(int id, [FromBody] MaterialIssueDto dto)
        {
            try
            {
                dto.Id = id;
                await _service.UpdateIssueAsync(dto);
                return Ok(new { message = "Issue updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete material issue
        /// </summary>
        [HttpDelete("issue/{id}")]
        public async Task<IActionResult> DeleteIssue(int id)
        {
            try
            {
                await _service.DeleteIssueAsync(id);
                return Ok(new { message = "Issue deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // ==================== MATERIAL RETURN ENDPOINTS ====================

        /// <summary>
        /// Create a new material return
        /// </summary>
        [HttpPost("return")]
        public async Task<IActionResult> CreateReturn([FromBody] MaterialReturnDto dto)
        {
            try
            {
                var id = await _service.CreateReturnAsync(dto);
                return CreatedAtAction(nameof(GetReturnById), new { id }, new { id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get all material returns
        /// </summary>
        [HttpGet("returns")]
        public async Task<IActionResult> GetReturns()
        {
            try
            {
                var returns = await _service.GetReturnsAsync();
                return Ok(returns);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get material return by ID
        /// </summary>
        [HttpGet("return/{id}")]
        public async Task<IActionResult> GetReturnById(int id)
        {
            try
            {
                var materialReturn = await _service.GetReturnByIdAsync(id);
                if (materialReturn == null)
                    return NotFound($"Return with ID {id} not found");

                return Ok(materialReturn);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get total returned quantity for an issue item
        /// </summary>
        [HttpGet("returned-qty/{issueId}/{grnItemId}")]
        public async Task<IActionResult> GetReturnedQty(int issueId, int grnItemId)
        {
            try
            {
                var returnedQty = await _service.GetReturnedQtyAsync(issueId, grnItemId);
                return Ok(new { returnedQty });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete material return
        /// </summary>
        [HttpDelete("return/{id}")]
        public async Task<IActionResult> DeleteReturn(int id)
        {
            try
            {
                await _service.DeleteReturnAsync(id);
                return Ok(new { message = "Return deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
