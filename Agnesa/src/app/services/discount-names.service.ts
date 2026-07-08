import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IDiscountName } from '../interfaces/i-discount-name';

@Injectable({ providedIn: 'root' })
export class DiscountNamesService {
  private readonly http = inject(HttpClient);

  getDiscountNames(): Observable<IDiscountName[]> {
    return this.http.get<IDiscountName[]>('/api/discountname');
  }
}
