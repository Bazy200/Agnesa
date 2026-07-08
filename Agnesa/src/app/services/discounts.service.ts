import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IDiscount } from '../interfaces/i-discount';
import { ICreateDiscount } from '../interfaces/i-create-discount';
import { IEditDiscount } from '../interfaces/i-edit-discount';
import { IPagedResult } from '../interfaces/i-paged-result';

@Injectable({ providedIn: 'root' })
export class DiscountsService {
  private readonly http = inject(HttpClient);

  createDiscount(data: ICreateDiscount): Observable<void> {
    return this.http.post<void>('/api/discounts', data);
  }

  getDiscounts(keyword?: string): Observable<IPagedResult<IDiscount>> {
    return keyword
      ? this.http.get<IPagedResult<IDiscount>>('/api/discounts', { params: { keyword } })
      : this.http.get<IPagedResult<IDiscount>>('/api/discounts');
  }

  getDiscountById(id: number): Observable<IEditDiscount & { id: number }> {
    return this.http.get<IEditDiscount & { id: number }>(`/api/discounts/${id}`);
  }

  editDiscount(id: number, data: IEditDiscount): Observable<void> {
    return this.http.put<void>(`/api/discounts/${id}`, data);
  }

  deleteDiscount(id: number): Observable<void> {
    return this.http.delete<void>(`/api/discounts/${id}`);
  }
}
