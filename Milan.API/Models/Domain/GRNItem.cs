namespace Milan.API.Models.Domain
{
    public class GRNItem
    {
        public int Id { get; set; }
        public int GRNId { get; set; }

        // PO Linkage
        public int? POId { get; set; }
        public int? POItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;

        // Optional denormalized fields for easy display
        public string? PONumber { get; set; }
        public DateTime? PODate { get; set; }

        // Original PO Details
        public decimal OrderedQty { get; set; }
        public string UOM { get; set; } = string.Empty;

        // Receipt Details
        public decimal ReceivedQty { get; set; }

        // Roll Specifics (The 3-Unit Logic + Extra)
        public decimal? ReceivedRM { get; set; }
        public decimal? ReceivedSqMtr { get; set; }
        public decimal? ReceivedKg { get; set; }

        public decimal? RollWidth { get; set; }
        public decimal? RollGSM { get; set; }

        public string BatchNo { get; set; } = string.Empty;
        public string? SupplierBatchNo { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public int? NoOfRolls { get; set; }

        // Additional
        public decimal? RejectedQty { get; set; }
        public decimal? AcceptedQty { get; set; }

        public string? Remarks { get; set; }

        // Stock Tracking
        public decimal? RemainingQty { get; set; }
        public string Status { get; set; } = "Available"; // Available, Issued, Consumed, Partially Issued

        // Denormalized fields for Stock/Issue views (populated via JOIN)
        public DateTime GRNDate { get; set; }
        public string? SupplierName { get; set; }

        // Extended Details from Master (populated via JOIN)
        public string? Mill { get; set; }
        public decimal? FaceGSM { get; set; }
        public decimal? ReleaseGSM { get; set; }
        public decimal? AdhesiveGSM { get; set; }
    }
}
