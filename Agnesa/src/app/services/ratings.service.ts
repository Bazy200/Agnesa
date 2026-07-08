import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ICreateRating } from '../interfaces/i-create-rating';
import { IRatingResponse } from '../interfaces/i-rating-response';

@Injectable({ providedIn: 'root' })
export class RatingsService {
  private readonly http = inject(HttpClient);

  createRating(data: ICreateRating): Observable<void> {
    return this.http.post<void>('/api/ratings', data);
  }

  getRatings(bookId: number): Observable<IRatingResponse[]> {
    return this.http.get<IRatingResponse[]>('/api/ratings', { params: { bookId } });
  }
}
