namespace Milan.API.Models.DTOs
{
    public class GRNItemDto
    {
        public int Id { get; set; }

        // PO Linkage
        public int? POId { get; set; }
        public int? POItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;

        // Optional denormalized fields
        public string? PONumber { get; set; }
        public DateTime? PODate { get; set; }

        // Original PO Details
        public decimal OrderedQty { get; set; }
        public string UOM { get; set; } = string.Empty;

        // Receipt Details
        public decimal ReceivedQty { get; set; }

        // Roll Specifics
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
        public string Status { get; set; } = "Available";
    }

    public class GRNDto
    {
        public int Id { get; set; }
        public string GRNNumber { get; set; } = string.Empty;
        public DateTime GRNDate { get; set; }

        // Supplier Details
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;

        // Challan Details
        public string SupplierChallanNo { get; set; } = string.Empty;
        public DateTime ChallanDate { get; set; }
        public string? VehicleNo { get; set; }

        // QC
        public string? QCReferenceNo { get; set; }
        public string? ReceivedBy { get; set; }
        public string? Remarks { get; set; }

        public string Status { get; set; } = "Draft";

        public List<GRNItemDto> Items { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateGRNDto
    {
        public string? GRNNumber { get; set; }
        public DateTime GRNDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierChallanNo { get; set; } = string.Empty;
        public DateTime ChallanDate { get; set; }
        public string? VehicleNo { get; set; }
        public string? QCReferenceNo { get; set; }
        public string? ReceivedBy { get; set; }
        public string? Remarks { get; set; }
        public string Status { get; set; } = "Draft";
        public List<GRNItemDto> Items { get; set; } = new();
    }

    public class UpdateGRNDto
    {
        public int Id { get; set; }
        public DateTime GRNDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierChallanNo { get; set; } = string.Empty;
        public DateTime ChallanDate { get; set; }
        public string? VehicleNo { get; set; }
        public string? QCReferenceNo { get; set; }
        public string? ReceivedBy { get; set; }
        public string? Remarks { get; set; }
        public string Status { get; set; } = "Draft";
        public List<GRNItemDto> Items { get; set; } = new();
    }

    public class GRNItemWithContextDto : GRNItemDto
    {
        public DateTime GRNDate { get; set; }
        public string SupplierName { get; set; } = string.Empty;
    }

    public class GRNItemWithGRNIdDto : GRNItemDto
    {
        public int GRNId { get; set; }
    }

    public class UpdateStockDto
    {
        public int GRNId { get; set; }
        public int ItemId { get; set; }
        public decimal QtyDeducted { get; set; }
    }

    public class RestoreStockDto
    {
        public int ItemId { get; set; }
        public decimal QtyRestored { get; set; }
    }
}
