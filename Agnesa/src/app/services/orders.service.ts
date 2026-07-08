import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IOrder } from '../interfaces/i-order';
import { IPagedResult } from '../interfaces/i-paged-result';

@Injectable({ providedIn: 'root' })
export class OrdersService {
  private readonly http = inject(HttpClient);

  getOrders(keyword?: string): Observable<IPagedResult<IOrder>> {
    return keyword
      ? this.http.get<IPagedResult<IOrder>>('/api/orders', { params: { keyword } })
      : this.http.get<IPagedResult<IOrder>>('/api/orders');
  }

  getMyOrders(): Observable<IPagedResult<IOrder>> {
    return this.http.get<IPagedResult<IOrder>>('/api/orders/my');
  }

  editOrder(id: number, statusId: number): Observable<void> {
    return this.http.put<void>(`/api/orders/${id}`, { statusId });
  }
}
