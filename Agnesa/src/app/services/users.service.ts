import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IUser } from '../interfaces/i-user';

@Injectable({ providedIn: 'root' })
export class UsersService {
  private readonly http = inject(HttpClient);

  getUsers(keyword?: string): Observable<IUser[]> {
    return keyword
      ? this.http.get<IUser[]>('/api/users', { params: { keyword } })
      : this.http.get<IUser[]>('/api/users');
  }

  getMyProfile(): Observable<IUser> {
    return this.http.get<IUser>('/api/users/me');
  }
}
