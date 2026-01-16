
using System;
using System.Collections.Generic;

namespace Milan.API.Models.Domain
{
    public class MaterialIssue
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public DateTime IssueDate { get; set; }
        public string IssueType { get; set; } // 'JOB' or 'DEPT'
        public string? JobId { get; set; }
        public string? JobCardNo { get; set; }
        public string? Department { get; set; }
        public string IssuedBy { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<MaterialIssueItem> Items { get; set; } = new List<MaterialIssueItem>();
    }

    public class MaterialIssueItem
    {
        public int Id { get; set; }
        public int MaterialIssueId { get; set; }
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
}
