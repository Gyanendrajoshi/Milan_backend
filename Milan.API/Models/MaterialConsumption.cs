using System;
using System.Collections.Generic;

namespace Milan.API.Models
{
    public partial class MaterialConsumption
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int JobId { get; set; }
        public string JobCardNo { get; set; }
        public string Department { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class MaterialConsumptionItem
    {
        public int Id { get; set; }
        public int MaterialConsumptionId { get; set; }
        public int IssueItemId { get; set; }
        public string ItemCode { get; set; }
        public string BatchNo { get; set; }
        public decimal ConsumedQty { get; set; }
        public string UOM { get; set; }
        public string Remarks { get; set; }
    }
}
