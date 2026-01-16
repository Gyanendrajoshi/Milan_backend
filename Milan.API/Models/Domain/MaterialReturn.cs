
using System;
using System.Collections.Generic;

namespace Milan.API.Models.Domain
{
    public class MaterialReturn
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public DateTime ReturnDate { get; set; }
        public int IssueId { get; set; }
        public string ReturnedBy { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }

        // Denormalized fields from MaterialIssue (populated via JOIN)
        public DateTime IssueDate { get; set; }
        public string? JobCardNo { get; set; }
        public string? Department { get; set; }

        public List<MaterialReturnItem> Items { get; set; } = new List<MaterialReturnItem>();
    }

    public class MaterialReturnItem
    {
        public int Id { get; set; }
        public int MaterialReturnId { get; set; }
        public int GRNItemId { get; set; }
        public decimal ReturnedQty { get; set; }
        public string QualityStatus { get; set; } // 'OK', 'DAMAGED'
        public string ReturnReason { get; set; }
        public string? Remark { get; set; }

        // Denormalized fields from MaterialIssueItems (populated via JOIN)
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? BatchNo { get; set; }
        public decimal IssuedQty { get; set; }
        public string? UOM { get; set; }
        public decimal? RollWidth { get; set; }
        public decimal? RollGSM { get; set; }
    }
}
