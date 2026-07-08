import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IPublisher } from '../interfaces/i-publisher';

@Injectable({ providedIn: 'root' })
export class PublishersService {
  private readonly http = inject(HttpClient);

  createPublisher(name: string): Observable<void> {
    return this.http.post<void>('/api/publishers', { name });
  }

  getPublishers(keyword?: string): Observable<IPublisher[]> {
    return keyword
      ? this.http.get<IPublisher[]>('/api/publishers', { params: { name: keyword } })
      : this.http.get<IPublisher[]>('/api/publishers');
  }

  getPublisherById(id: number): Observable<IPublisher> {
    return this.http.get<IPublisher>(`/api/publishers/${id}`);
  }

  editPublisher(id: number, name: string): Observable<void> {
    return this.http.put<void>(`/api/publishers/${id}`, { name });
  }

  deletePublisher(id: number): Observable<void> {
    return this.http.delete<void>(`/api/publishers/${id}`);
  }
}
