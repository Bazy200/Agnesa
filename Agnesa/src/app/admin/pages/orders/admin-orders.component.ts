import { Component, computed, inject, resource } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { firstValueFrom } from 'rxjs';
import { MATERIAL_MODULES } from '../../../shared';
import { AdminTableComponent, AdminTableColumn, AdminTableAction, TableRow } from '../../shared';
import { OrdersService } from '../../../services/orders.service';
import { IOrder } from '../../../interfaces/i-order';
import { IPagedResult } from '../../../interfaces/i-paged-result';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [AdminTableComponent, ...MATERIAL_MODULES],
  providers: [CurrencyPipe],
  templateUrl: './admin-orders.component.html',
  styleUrl: './admin-orders.component.css'
})
export class AdminOrdersComponent {
  private readonly ordersService = inject(OrdersService);
  private readonly currencyPipe = inject(CurrencyPipe);

  protected readonly columns: AdminTableColumn[] = [
    { key: 'user',       label: 'Korisnik',    type: 'bold' },
    { key: 'date',       label: 'Datum',       type: 'muted' },
    { key: 'price',      label: 'Ukupno',      type: 'bold' },
    { key: 'bookNumber', label: 'Br. knjiga' },
    { key: 'status',     label: 'Status' },
  ];

  protected readonly tableActions: AdminTableAction[] = [
    { icon: 'edit',       tooltip: 'Izmeni status', cssClass: 'action-icon-edit',   event: 'edit', link: '/admin/orders/edit-order/{id}' },
  ];

  protected readonly ordersResource = resource<IPagedResult<IOrder>, void>({
    loader: () => firstValueFrom(this.ordersService.getOrders())
  });

  protected readonly totalCount = computed(() => this.ordersResource.value()?.totalCount ?? 0);

  protected readonly tableData = computed(() =>
    (this.ordersResource.value()?.items ?? []).map(o => ({
      id: o.id,
      user: o.user,
      date: o.date.slice(0, 10),
      price: this.currencyPipe.transform(o.price, 'RSD', 'code', '1.0-2') ?? '—',
      bookNumber: o.bookNumber,
      status: o.status,
    } as TableRow))
  );
}
