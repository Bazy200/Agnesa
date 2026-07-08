import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { IAuthor } from '../interfaces/i-author';
import { ICreateAuthor } from '../interfaces/i-create-author';
import { IPagedResult } from '../interfaces/i-paged-result';

@Injectable({ providedIn: 'root' })
export class AuthorsService {
  private readonly http = inject(HttpClient);

  createAuthor(data: ICreateAuthor): Observable<void> {
    return this.http.post<void>('/api/authors', data);
  }

  getAuthors(): Observable<IAuthor[]> {
    return this.http.get<IPagedResult<IAuthor>>('/api/authors').pipe(map(r => r.items));
  }

  getAuthorsPaged(keyword: string, page: number, perPage: number): Observable<IPagedResult<IAuthor>> {
    const params: Record<string, string | number> = { page, perPage };
    if (keyword) params['keyword'] = keyword;
    return this.http.get<IPagedResult<IAuthor>>('/api/authors', { params });
  }

  getAuthorById(id: number): Observable<IAuthor> {
    return this.http.get<IAuthor>(`/api/authors/${id}`);
  }

  editAuthor(id: number, data: ICreateAuthor): Observable<void> {
    return this.http.put<void>(`/api/authors/${id}`, data);
  }

  deleteAuthor(id: number): Observable<void> {
    return this.http.delete<void>(`/api/authors/${id}`);
  }
}
