namespace Domain
{
    public class AuditLog : BaseEntity
    {
        public int UserId { get; set; }
        public string UserEmail { get; set; }
        public string UseCaseId { get; set; }
        public string UseCaseName { get; set; }
        public DateTime ExecutedAt { get; set; }
        public bool IsAuthorized { get; set; }
        public bool IsSuccessful { get; set; }
        public string? ExceptionType { get; set; }
        public string? ExceptionMessage { get; set; }
    }
}
