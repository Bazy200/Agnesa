import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { IBook } from '../interfaces/i-book';
import { IBookDetail } from '../interfaces/i-book-detail';
import { IBookFilter } from '../interfaces/i-book-filter';
import { IPagedResult } from '../interfaces/i-paged-result';
import { ICreateBook } from '../interfaces/i-create-book';
import { IEditBook } from '../interfaces/i-edit-book';

@Injectable({ providedIn: 'root' })
export class BooksService {
  private readonly http = inject(HttpClient);

  getBooks(filter: Partial<IBookFilter> = {}): Observable<IPagedResult<IBook>> {
    let params = new HttpParams();
    if (filter.keyword)              params = params.set('Keyword',    filter.keyword);
    if (filter.category)             params = params.set('Category',   filter.category);
    if (filter.publisher)            params = params.set('Publisher',  filter.publisher);
    if (filter.rating    != null)    params = params.set('Rating',     String(filter.rating));
    if (filter.priceFrom != null)    params = params.set('Price_from', String(filter.priceFrom));
    if (filter.priceTo   != null)    params = params.set('Price_to',   String(filter.priceTo));
    if (filter.isDiscounted)         params = params.set('isDiscounted', 'true');
    if (filter.sortBy)               params = params.set('SortBy',     filter.sortBy);
    if (filter.page    != null)      params = params.set('Page',       String(filter.page));
    if (filter.perPage != null)      params = params.set('PerPage',    String(filter.perPage));
    return this.http.get<IPagedResult<IBook>>('/api/books', { params });
  }

  getBooksByAuthor(authorName: string): Observable<IBook[]> {
    return this.getBooks().pipe(
      map(res => res.items.filter(b => b.author === authorName))
    );
  }

  getBookDetail(id: number): Observable<IBookDetail> {
    return this.http.get<IBookDetail>(`/api/books/${id}`);
  }

  createBook(data: ICreateBook): Observable<void> {
    return this.http.post<void>('/api/books', data);
  }

  editBook(id: number, data: IEditBook): Observable<void> {
    return this.http.put<void>(`/api/books/${id}`, data);
  }

  deleteBook(id: number): Observable<void> {
    return this.http.delete<void>(`/api/books/${id}`);
  }
}
