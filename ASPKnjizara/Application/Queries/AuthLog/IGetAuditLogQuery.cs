using Application.DTO;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace Application.Queries.AuthLog
{
  public interface IGetAuditLogQuery : IQuery<AuditLogSearchDTO, PagedResponse<AuditLogDTO>>
  {
  }
}
