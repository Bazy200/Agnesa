import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IStatus } from '../interfaces/i-status';

@Injectable({ providedIn: 'root' })
export class StatusesService {
  private readonly http = inject(HttpClient);

  getStatuses(): Observable<IStatus[]> {
    return this.http.get<IStatus[]>('/api/statuses');
  }
}
