
using System;
using System.Collections.Generic;

namespace Milan.API.Models.DTOs
{
    public class MaterialIssueDto
    {
        public int Id { get; set; }
        public string? IssueNumber { get; set; } // Computed MI00001
        public DateTime IssueDate { get; set; }
        public string IssueType { get; set; }
        public string? JobId { get; set; }
        public string? JobCardNo { get; set; }
        public string? Department { get; set; }
        public string IssuedBy { get; set; }
        public List<MaterialIssueItemDto> Items { get; set; } = new List<MaterialIssueItemDto>();
    }

    public class MaterialIssueItemDto
    {
        public int GRNItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string BatchNo { get; set; }
        public decimal IssuedQty { get; set; }
        public string UOM { get; set; }
        public decimal? RollWidth { get; set; }
        public decimal? RollGSM { get; set; }
        public string? Remark { get; set; }
    }

    public class MaterialReturnDto
    {
        public int Id { get; set; }
        public DateTime ReturnDate { get; set; }
        public int IssueId { get; set; }
        public string ReturnedBy { get; set; }
        public string? Remarks { get; set; }

        // Denormalized fields from MaterialIssue (for display)
        public DateTime IssueDate { get; set; }
        public string? JobCardNo { get; set; }
        public string? Department { get; set; }

        public List<MaterialReturnItemDto> Items { get; set; } = new List<MaterialReturnItemDto>();
    }

    public class MaterialReturnItemDto
    {
        public int GRNItemId { get; set; }
        public decimal ReturnedQty { get; set; }
        public string QualityStatus { get; set; }
        public string ReturnReason { get; set; }
        public string? Remark { get; set; }

        // Denormalized fields from MaterialIssueItems (for display)
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? BatchNo { get; set; }
        public decimal IssuedQty { get; set; }
        public string? UOM { get; set; }
        public decimal? RollWidth { get; set; }
        public decimal? RollGSM { get; set; }
    }
}
