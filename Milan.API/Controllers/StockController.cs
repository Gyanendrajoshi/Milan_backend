using Microsoft.AspNetCore.Mvc;
using Milan.API.Services;
using Milan.API.Models.DTOs;

namespace Milan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ControllerBase
    {
        private readonly IStockService _service;

        public StockController(IStockService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all stock items (from GRNItems with remaining quantity)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStock()
        {
            try
            {
                var stock = await _service.GetStockAsync();
                return Ok(stock);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[StockController Error]: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get stock item by batch number (QR code scanning)
        /// </summary>
        [HttpGet("batch/{batchNo}")]
        public async Task<IActionResult> GetStockByBatch(string batchNo)
        {
            try
            {
                var item = await _service.GetStockByBatchAsync(batchNo);
                if (item == null)
                    return NotFound($"Stock item with batch number {batchNo} not found");

                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get FIFO batches for an item code (for material issue)
        /// </summary>
        [HttpGet("fifo/{itemCode}")]
        public async Task<IActionResult> GetFIFOBatches(string itemCode)
        {
            try
            {
                var batches = await _service.GetFIFOBatchesAsync(itemCode);
                return Ok(batches);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get low stock items (remaining quantity < threshold)
        /// </summary>
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock([FromQuery] decimal threshold = 10)
        {
            try
            {
                var items = await _service.GetLowStockAsync(threshold);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get items expiring soon (within specified days)
        /// </summary>
        [HttpGet("expiring-soon")]
        public async Task<IActionResult> GetExpiringSoon([FromQuery] int days = 30)
        {
            try
            {
                var items = await _service.GetExpiringSoonAsync(days);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get stock summary by item code
        /// </summary>
        [HttpGet("summary")]
        public async Task<IActionResult> GetStockSummary()
        {
            try
            {
                var summary = await _service.GetStockSummaryAsync();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update stock after slitting operation
        /// Reduces parent roll stock and adds child rolls to inventory
        /// </summary>
        [HttpPost("slitting-update")]
        public async Task<IActionResult> UpdateStockForSlitting([FromBody] SlittingStockUpdateRequest request)
        {
            try
            {
                await _service.UpdateStockForSlittingAsync(request);
                return Ok(new { message = "Stock updated successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[StockController Slitting Update Error]: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return StatusCode(500, $"Stock update failed: {ex.Message}");
            }
        }
    }
}
