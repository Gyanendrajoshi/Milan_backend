using System;
using System.Collections.Generic;

namespace Milan.API.Models
{
    public partial class ProductionEntry
    {
        public int Id { get; set; }
        public string JobId { get; set; }
        public string JobCardNo { get; set; }
        public string JobName { get; set; }
        public string ClientName { get; set; }
        public decimal OrderQty { get; set; }
        public string DeliveryDate { get; set; }
        public string Status { get; set; }
        public decimal TotalProduced { get; set; }
        public decimal TotalWastage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ProductionLog
    {
        public int Id { get; set; }
        public int ProductionEntryId { get; set; }
        public DateTime Date { get; set; }
        public string OperationName { get; set; }
        public string MachineId { get; set; }
        public string MachineName { get; set; }
        public string OperatorName { get; set; }
        public decimal QtyProduced { get; set; }
        public decimal WastageQty { get; set; }
        public string Unit { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ProcessId { get; set; }
        public int? ContentId { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
