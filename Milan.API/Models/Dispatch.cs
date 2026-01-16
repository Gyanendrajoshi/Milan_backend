using System;
using System.Collections.Generic;

namespace Milan.API.Models
{
    public partial class DispatchEntry
    {
        public int Id { get; set; }
        public string ChallanNo { get; set; }
        public DateTime Date { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DispatchItem
    {
        public int Id { get; set; }
        public int DispatchEntryId { get; set; }
        public int JobId { get; set; }
        public string JobCardNo { get; set; }
        public string JobName { get; set; }
        public string ClientName { get; set; }
        public decimal OrderQty { get; set; }
        public decimal DispatchQty { get; set; }
    }
}
