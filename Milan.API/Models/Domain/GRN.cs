namespace Milan.API.Models.Domain
{
    public class GRN
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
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

        public string Status { get; set; } = "Draft"; // Draft, Submitted

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation Property
        public List<GRNItem> Items { get; set; } = new();
    }
}
