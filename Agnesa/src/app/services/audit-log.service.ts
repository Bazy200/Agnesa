import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IAuditLog } from '../interfaces/i-audit-log';
import { IAuditLogSearch } from '../interfaces/i-audit-log-search';
import { IPagedResult } from '../interfaces/i-paged-result';

@Injectable({ providedIn: 'root' })
export class AuditLogService {
  private readonly http = inject(HttpClient);

  getAuditLogs(search: IAuditLogSearch): Observable<IPagedResult<IAuditLog>> {
    const params: Record<string, string | number> = { page: search.page, perPage: search.perPage };
    if (search.userEmail)   params['userEmail']   = search.userEmail;
    if (search.useCaseName) params['useCaseName'] = search.useCaseName;
    if (search.dateFrom)    params['dateFrom']    = search.dateFrom;
    if (search.dateTo)      params['dateTo']      = search.dateTo;
    return this.http.get<IPagedResult<IAuditLog>>('/api/auditlog', { params });
  }

  deleteAuditLog(id: number): Observable<void> {
    return this.http.delete<void>(`/api/auditlog/${id}`);
  }
}
