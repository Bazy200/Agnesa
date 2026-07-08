import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, finalize, tap } from 'rxjs';
import { ILoginRequest, IRegisterRequest, ILoginResponse } from '../interfaces/i-auth';

const TOKEN_KEY = 'auth_token';
const REFRESH_TOKEN_KEY = 'auth_refresh_token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);

  isLoggedIn = signal<boolean>(!!this.getToken());
  isAdmin = computed(() => this.isLoggedIn() && this.getRole() === 'Admin');

  login(data: ILoginRequest): Observable<ILoginResponse> {
    return this.http.post<ILoginResponse>('/api/auth', data).pipe(
      tap(res => {
        console.log('login response', res);
        this.saveTokens(res.token, res.refreshToken);
      })
    );
  }

  register(data: IRegisterRequest): Observable<void> {
    return this.http.post<void>('/api/register', data);
  }

  logout(): Observable<void> {
    return this.http.post<void>('/api/auth/logout', {}).pipe(
      finalize(() => this.clearTokens())
    );
  }

  refreshToken(): Observable<ILoginResponse> {
    return this.http.post<ILoginResponse>('/api/auth/refresh', {
      refreshToken: this.getRefreshToken()
    }).pipe(
      tap(res => this.saveTokens(res.token, res.refreshToken))
    );
  }

  logoutLocally(): void {
    this.clearTokens();
  }

  getRole(): string | null {
    const token = this.getToken();
    if (!token) return null;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload['Role'] ?? null;
    } catch {
      return null;
    }
  }

  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(REFRESH_TOKEN_KEY);
  }

  private saveTokens(token: string, refreshToken: string): void {
    localStorage.setItem(TOKEN_KEY, token);
    localStorage.setItem(REFRESH_TOKEN_KEY, refreshToken);
    this.isLoggedIn.set(true);
  }

  private clearTokens(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
    this.isLoggedIn.set(false);
  }
}
