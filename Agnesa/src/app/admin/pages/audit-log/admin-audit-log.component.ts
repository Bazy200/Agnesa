import { Component, computed, inject, resource, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { PageEvent } from '@angular/material/paginator';
import { MATERIAL_MODULES } from '../../../shared';
import { AdminTableComponent, AdminTableAction, AdminTableColumn, TableRow } from '../../shared';
import { AuditLogService } from '../../../services/audit-log.service';
import { IAuditLog } from '../../../interfaces/i-audit-log';
import { IPagedResult } from '../../../interfaces/i-paged-result';

@Component({
  selector: 'app-admin-audit-log',
  standalone: true,
  imports: [AdminTableComponent, ...MATERIAL_MODULES],
  templateUrl: './admin-audit-log.component.html',
})
export class AdminAuditLogComponent {
  private readonly auditLogService = inject(AuditLogService);

  protected readonly pageIndex    = signal(0);
  protected readonly page         = signal(1);
  protected readonly perPage      = signal(10);
  protected readonly userEmail    = signal('');
  protected readonly useCaseName  = signal('');
  protected readonly dateFrom     = signal('');
  protected readonly dateTo       = signal('');

  protected readonly hasFilters = computed(() =>
    !!this.userEmail() || !!this.useCaseName() || !!this.dateFrom() || !!this.dateTo()
  );

  protected readonly columns: AdminTableColumn[] = [
    { key: 'userEmail',    label: 'Korisnik',    type: 'bold' },
    { key: 'useCaseName',  label: 'Akcija' },
    { key: 'executedAt',   label: 'Vreme',       type: 'muted' },
    { key: 'isAuthorized', label: 'Autorizovan' },
    { key: 'isSuccessful', label: 'Uspešan' },
  ];

  protected readonly tableActions: AdminTableAction[] = [
    { icon: 'delete', tooltip: 'Obriši', cssClass: 'action-icon-delete', event: 'delete' },
  ];

  protected readonly logsResource = resource<IPagedResult<IAuditLog>, ReturnType<typeof this.buildParams>>({
    params: () => this.buildParams(),
    loader: ({ params }) => firstValueFrom(this.auditLogService.getAuditLogs(params)),
  });

  protected readonly totalCount = computed(() => this.logsResource.value()?.totalCount ?? 0);

  protected readonly tableData = computed(() =>
    (this.logsResource.value()?.items ?? []).map(l => ({
      id:           l.id,
      userEmail:    l.userEmail,
      useCaseName:  l.useCaseName,
      executedAt:   l.executedAt.slice(0, 19).replace('T', ' '),
      isAuthorized: l.isAuthorized ? 'Da' : 'Ne',
      isSuccessful: l.isSuccessful ? 'Da' : 'Ne',
    } as TableRow))
  );

  protected onPageChanged(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.page.set(event.pageIndex + 1);
    this.perPage.set(event.pageSize);
  }

  protected onUserEmailFilter(value: string): void {
    setTimeout(() => { this.resetPage(); this.userEmail.set(value.trim()); }, 300);
  }

  protected onUseCaseNameFilter(value: string): void {
    setTimeout(() => { this.resetPage(); this.useCaseName.set(value.trim()); }, 300);
  }

  protected onDateFromFilter(value: string): void {
    this.resetPage();
    this.dateFrom.set(value);
  }

  protected onDateToFilter(value: string): void {
    this.resetPage();
    this.dateTo.set(value);
  }

  protected resetFilters(): void {
    this.resetPage();
    this.userEmail.set('');
    this.useCaseName.set('');
    this.dateFrom.set('');
    this.dateTo.set('');
  }

  protected onAction(event: { event: string; row: TableRow }): void {
    if (event.event === 'delete') {
      this.auditLogService.deleteAuditLog(event.row['id'] as number).subscribe({
        next: () => this.logsResource.reload(),
      });
    }
  }

  private resetPage(): void {
    this.pageIndex.set(0);
    this.page.set(1);
  }

  private buildParams() {
    return {
      page:        this.page(),
      perPage:     this.perPage(),
      userEmail:   this.userEmail()   || undefined,
      useCaseName: this.useCaseName() || undefined,
      dateFrom:    this.dateFrom()    || undefined,
      dateTo:      this.dateTo()      || undefined,
    };
  }
}
