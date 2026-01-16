using Microsoft.AspNetCore.Mvc;
using Milan.API.Services;

namespace Milan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RollMasterController : ControllerBase
    {
        private readonly IRollService _service;

        public RollMasterController(IRollService service)
        {
            _service = service;
        }

        // GET: api/RollMaster
        [HttpGet]
        public async Task<IActionResult> GetAllRollMasters()
        {
            try
            {
                var rolls = await _service.GetAllAsync();
                
                var response = rolls.Select(r => new
                {
                    id = r.RollId.ToString(),
                    itemCode = r.ItemCode,
                    itemName = r.ItemName,
                    itemType = r.ItemType,
                    rollWidthMM = r.RollWidthMM,
                    totalGSM = r.TotalGSM,
                    faceGSM = r.FaceGSM,
                    releaseGSM = r.ReleaseGSM,
                    adhesiveGSM = r.AdhesiveGSM,
                    thicknessMicron = r.ThicknessMicron,
                    density = r.Density,
                    quality = r.Quality,
                    mill = r.Mill,
                    purchaseUnit = r.PurchaseUnit,
                    stockUnit = r.StockUnit
                });

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
