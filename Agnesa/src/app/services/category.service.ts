import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ICategory } from '../interfaces/i-category';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly http = inject(HttpClient);

  createCategory(name: string): Observable<void> {
    return this.http.post<void>('/api/category', { name });
  }

  getCategories(keyword?: string): Observable<ICategory[]> {
    return keyword
      ? this.http.get<ICategory[]>('/api/category', { params: { keyword } })
      : this.http.get<ICategory[]>('/api/category');
  }

  getCategoryById(id: number): Observable<ICategory> {
    return this.http.get<ICategory>(`/api/category/${id}`);
  }

  editCategory(id: number, name: string): Observable<void> {
    return this.http.put<void>(`/api/category/${id}`, { name });
  }

  deleteCategory(id: number): Observable<void> {
    return this.http.delete<void>(`/api/category/${id}`);
  }
}
