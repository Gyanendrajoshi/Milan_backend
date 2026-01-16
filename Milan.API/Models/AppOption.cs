using System;

namespace Milan.API.Models
{
    public class AppOption
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public required string Category { get; set; }
        public required string Value { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
