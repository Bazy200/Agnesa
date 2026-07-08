import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ICity } from '../interfaces/i-city';

@Injectable({ providedIn: 'root' })
export class CityService {
  private http = inject(HttpClient);

  getAll(): Observable<ICity[]> {
    return this.http.get<ICity[]>('/api/city');
  }
}
