using Application.DTO;
using Application.Extensions;
using Application.Queries.AuthLog;
using ASPKnjizara.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Queries.AuditLog
{
  public class EfGetAuditLogQuery : EfUseCase, IGetAuditLogQuery
  {
    public EfGetAuditLogQuery(ASPContext context)
      : base(context)
    {

    }

    public string Id => "get-auditlog";

    public string Name => "Get auditlog";

    public PagedResponse<AuditLogDTO> Execute(AuditLogSearchDTO request)
    {
      var query = _context.AuditLogs.AsQueryable();

      if (!string.IsNullOrWhiteSpace(request.UserEmail))
        query = query.Where(x => x.UserEmail.Contains(request.UserEmail));

      if (!string.IsNullOrWhiteSpace(request.UseCaseName))
        query = query.Where(x => x.UseCaseName.Contains(request.UseCaseName));

      if (request.DateFrom.HasValue)
        query = query.Where(x => x.ExecutedAt >= request.DateFrom.Value);

      if (request.DateTo.HasValue)
        query = query.Where(x => x.ExecutedAt <= request.DateTo.Value);

      return query.OrderByDescending(x => x.ExecutedAt).Paginate(request, x => new AuditLogDTO
      {
        Id = x.Id,
        ExceptionMessage = x.ExceptionMessage,
        ExceptionType = x.ExceptionType,
        ExecutedAt = x.ExecutedAt,
        IsAuthorized = x.IsAuthorized,
        IsSuccessful = x.IsSuccessful,
        UserEmail = x.UserEmail,
        UseCaseName = x.UseCaseName,
        UseCaseId = x.UseCaseId,

      });
    }
  }
}
