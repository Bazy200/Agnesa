using System;

namespace Application.DTO
{
    public class AuditLogSearchDTO : PageSearch
    {
        public string? UserEmail { get; set; }
        public string? UseCaseName { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}
