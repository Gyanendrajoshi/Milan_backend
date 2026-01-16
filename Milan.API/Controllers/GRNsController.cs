using Microsoft.AspNetCore.Mvc;
using Milan.API.Models.DTOs;
using Milan.API.Services;

namespace Milan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GRNsController : ControllerBase
    {
        private readonly IGRNService _service;
        private readonly ILogger<GRNsController> _logger;

        public GRNsController(IGRNService service, ILogger<GRNsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all GRNs
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GRNDto>>> GetAll()
        {
            try
            {
                var grns = await _service.GetAllAsync();
                return Ok(grns);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all GRNs");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get GRN by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<GRNDto>> GetById(int id)
        {
            try
            {
                var grn = await _service.GetByIdAsync(id);
                if (grn == null)
                {
                    return NotFound($"GRN with ID {id} not found");
                }
                return Ok(grn);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting GRN {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create new GRN
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<GRNDto>> Create([FromBody] CreateGRNDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating GRN");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update existing GRN
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateGRNDto dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    return BadRequest("ID mismatch");
                }

                var result = await _service.UpdateAsync(dto);
                if (!result)
                {
                    return NotFound($"GRN with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating GRN {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete GRN
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);
                if (!result)
                {
                    return NotFound($"GRN with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting GRN {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all GRN items across all GRNs (for stock register)
        /// </summary>
        [HttpGet("items")]
        public async Task<ActionResult<IEnumerable<GRNItemWithContextDto>>> GetAllItems()
        {
            try
            {
                var items = await _service.GetAllItemsAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all GRN items");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get GRN item by batch number (for QR code scanning)
        /// </summary>
        [HttpGet("items/batch/{batchNo}")]
        public async Task<ActionResult<GRNItemWithGRNIdDto>> GetItemByBatch(string batchNo)
        {
            try
            {
                var item = await _service.GetItemByBatchAsync(batchNo);
                if (item == null)
                {
                    return NotFound($"Item with batch number {batchNo} not found");
                }
                return Ok(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item by batch {BatchNo}", batchNo);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update stock (deduct quantity after material issue)
        /// </summary>
        [HttpPost("stock/update")]
        public async Task<ActionResult> UpdateStock([FromBody] UpdateStockDto dto)
        {
            try
            {
                var result = await _service.UpdateStockAsync(dto);
                if (!result)
                {
                    return NotFound("GRN or Item not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Restore stock (add quantity back after deleting material issue)
        /// </summary>
        [HttpPost("stock/restore")]
        public async Task<ActionResult> RestoreStock([FromBody] RestoreStockDto dto)
        {
            try
            {
                var result = await _service.RestoreStockAsync(dto);
                if (!result)
                {
                    return NotFound("Item not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring stock");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
