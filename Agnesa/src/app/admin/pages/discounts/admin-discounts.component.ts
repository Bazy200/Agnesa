import { Component, computed, inject, resource, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { MATERIAL_MODULES } from '../../../shared/material.modules';
import { AdminTableComponent, AdminTableColumn, AdminTableAction, TableRow } from '../../shared';
import { DiscountsService } from '../../../services/discounts.service';
import { IDiscount } from '../../../interfaces/i-discount';
import { IPagedResult } from '../../../interfaces/i-paged-result';

@Component({
  selector: 'app-admin-discounts',
  standalone: true,
  imports: [RouterLink, AdminTableComponent, ...MATERIAL_MODULES],
  templateUrl: './admin-discounts.component.html',
  styleUrl: './admin-discounts.component.css'
})
export class AdminDiscountsComponent {
  private readonly discountsService = inject(DiscountsService);

  protected readonly columns: AdminTableColumn[] = [
    { key: 'book',         label: 'Knjiga',          type: 'bold' },
    { key: 'discountName', label: 'Naziv popusta' },
    { key: 'percentage',   label: 'Popust',          type: 'badge' },
    { key: 'dateFrom',     label: 'Od',              type: 'muted' },
    { key: 'dateTo',       label: 'Do',              type: 'muted' },
  ];

  protected readonly tableActions: AdminTableAction[] = [
    { icon: 'edit',   tooltip: 'Izmeni', cssClass: 'action-icon-edit',   event: 'edit',   link: '/admin/discounts/edit-discount/{id}' },
    { icon: 'delete', tooltip: 'Obriši', cssClass: 'action-icon-delete', event: 'delete' },
  ];

  protected readonly keyword = signal('');

  protected readonly discountsResource = resource<IPagedResult<IDiscount>, string>({
    params: () => this.keyword(),
    loader: ({ params: keyword }) => firstValueFrom(this.discountsService.getDiscounts(keyword || undefined))
  });

  protected readonly totalCount = computed(() => this.discountsResource.value()?.totalCount ?? 0);

  protected readonly tableData = computed(() =>
    (this.discountsResource.value()?.items ?? []).map(d => ({
      id: d.id,
      book: d.book,
      discountName: d.discountName,
      percentage: `${d.percentage}%`,
      dateFrom: d.dateFrom.slice(0, 10),
      dateTo: d.dateTo.slice(0, 10),
    } as TableRow))
  );

  onSearch(value: string): void {
    this.keyword.set(value);
  }

  onAction(event: { event: string; row: TableRow }): void {
    if (event.event === 'delete') {
      this.discountsService.deleteDiscount(event.row['id'] as number).subscribe({
        next: () => this.discountsResource.reload(),
      });
    }
  }
}
