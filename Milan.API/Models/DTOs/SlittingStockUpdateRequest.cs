using System.Collections.Generic;

namespace Milan.API.Models.DTOs
{
    public class SlittingStockUpdateRequest
    {
        public string ParentStockId { get; set; } = string.Empty;
        public decimal ConsumedMtr { get; set; }
        public decimal ConsumedKg { get; set; }
        public List<ChildRollData> ChildRolls { get; set; } = new();
    }

    public class ChildRollData
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string BatchNo { get; set; } = string.Empty;
        public decimal Width { get; set; }
        public decimal Gsm { get; set; }
        public decimal LengthMtr { get; set; }
        public decimal WeightKg { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Uom { get; set; } = string.Empty;
        public decimal? FaceGSM { get; set; }
        public decimal? ReleaseGSM { get; set; }
        public decimal? AdhesiveGSM { get; set; }
        public string? Mill { get; set; }
    }
}
