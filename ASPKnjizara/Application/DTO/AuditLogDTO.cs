using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
  public class AuditLogDTO
  {
    public int Id { get; set; }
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
