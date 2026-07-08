import { Component, computed, inject, resource, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MATERIAL_MODULES } from '../../../shared';
import { AdminTableComponent, AdminTableColumn, AdminTableAction, TableRow } from '../../shared';
import { BooksService } from '../../../services/books.service';
import { IBook } from '../../../interfaces/i-book';
import { IBookFilter, DEFAULT_FILTER } from '../../../interfaces/i-book-filter';
import { IPagedResult } from '../../../interfaces/i-paged-result';

@Component({
  selector: 'app-admin-books',
  standalone: true,
  imports: [RouterLink, AdminTableComponent, ...MATERIAL_MODULES],
  providers: [CurrencyPipe],
  templateUrl: './admin-books.component.html',
  styleUrl: './admin-books.component.css'
})
export class AdminBooksComponent {
  private readonly booksService = inject(BooksService);
  private readonly currencyPipe = inject(CurrencyPipe);
  private readonly snackBar = inject(MatSnackBar);

  protected readonly columns: AdminTableColumn[] = [
    { key: 'bookName', label: 'Naslov',  type: 'bold', sortable: true },
    { key: 'author',   label: 'Autor',                 sortable: true },
    { key: 'price',    label: 'Cena',                  sortable: true },
    { key: 'rating',   label: 'Ocena',                 sortable: true },
    { key: 'discount', label: 'Popust',  type: 'badge', sortable: true },
  ];

  protected readonly tableActions: AdminTableAction[] = [
    { icon: 'edit',   tooltip: 'Izmeni', cssClass: 'action-icon-edit',   event: 'edit', link: '/admin/books/edit-book/{id}' },
    { icon: 'delete', tooltip: 'Obriši', cssClass: 'action-icon-delete', event: 'delete' },
  ];

  protected readonly activeFilter = signal<IBookFilter>({ ...DEFAULT_FILTER });

  protected readonly booksResource = resource<IPagedResult<IBook>, IBookFilter>({
    params: () => this.activeFilter(),
    loader: ({ params: filter }) => firstValueFrom(this.booksService.getBooks(filter))
  });

  protected readonly totalCount = computed(() => this.booksResource.value()?.totalCount ?? 0);

  protected readonly tableData = computed(() =>
    (this.booksResource.value()?.items ?? []).map(b => ({
      id: b.id,
      bookName: b.bookName,
      author: b.author,
      price: this.currencyPipe.transform(b.price, 'RSD', 'code', '1.0-2') ?? '—',
      rating: b.rating != null ? `${b.rating} ★` : '—',
      discount: b.discount > 0 ? `${b.discount}%` : null,
    } as TableRow))
  );

  onSortChange(sort: Sort): void {
    const sortBy = sort.direction ? `${sort.active}${sort.direction === 'desc' ? '_desc' : ''}` : '';
    this.activeFilter.update(f => ({ ...f, sortBy, page: 1 }));
  }

  onPageChange(e: PageEvent): void {
    this.activeFilter.update(f => ({ ...f, page: e.pageIndex + 1, perPage: e.pageSize }));
  }

  onSearch(keyword: string): void {
    setTimeout(() => this.activeFilter.update(f => ({ ...f, keyword: keyword.trim(), page: 1 })), 400);
  }

  onAction({ event, row }: { event: string; row: TableRow }): void {
    if (event === 'delete') {
      this.booksService.deleteBook(row['id'] as number).subscribe({
        next: () => this.booksResource.reload(),
        error: (err: HttpErrorResponse) => {
          const msg = err.status === 422 && Array.isArray(err.error)
            ? (err.error[0]?.error ?? 'Greška pri brisanju')
            : 'Greška pri brisanju knjige';
          this.snackBar.open(msg, 'Zatvori', { duration: 4000 });
        },
      });
    }
  }
}
