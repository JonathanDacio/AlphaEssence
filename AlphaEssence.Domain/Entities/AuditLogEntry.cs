using System;

namespace AlphaEssence.Domain.Entities
{
    public class AuditLogEntry
    {
        public long Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string? UserName { get; set; }
        public string? Role { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string? Details { get; set; }
    }
}
