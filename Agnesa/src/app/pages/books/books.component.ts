import { Component, computed, inject, resource, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { PageEvent } from '@angular/material/paginator';
import { BookCardComponent } from '../../shared/components/book-card/book-card.component';
import { BooksService } from '../../services/books.service';
import { NgxScrollAnimationsDirective } from 'ngx-scroll-animations';
import { PageBannerComponent } from '../../shared/components/page-banner/page-banner.component';
import { FilterSidebarComponent } from '../../shared/components/filter-sidebar/filter-sidebar.component';
import { MATERIAL_MODULES } from '../../shared';
import { IPagedResult } from '../../interfaces/i-paged-result';
import { IBook } from '../../interfaces/i-book';
import { IBookFilter, DEFAULT_FILTER } from '../../interfaces/i-book-filter';

@Component({
  selector: 'app-books',
  standalone: true,
  imports: [BookCardComponent, ...MATERIAL_MODULES, NgxScrollAnimationsDirective, PageBannerComponent, FilterSidebarComponent],
  templateUrl: './books.component.html',
  styleUrl: './books.component.css'
})
export class BooksComponent {
  private readonly booksService = inject(BooksService);

  protected sidebarOpen = signal(false);
  protected activeFilter = signal<IBookFilter>({ ...DEFAULT_FILTER });

  protected readonly booksResource = resource<IPagedResult<IBook>, IBookFilter>({
    params: () => this.activeFilter(),
    loader: ({ params: filter }) => firstValueFrom(this.booksService.getBooks(filter))
  });

  protected readonly totalCount = computed(() => this.booksResource.value()?.totalCount ?? 0);

  onFilterApplied(f: IBookFilter): void {
    this.activeFilter.set({ ...f, page: 1, perPage: this.activeFilter().perPage });
  }

  onPageChange(e: PageEvent): void {
    this.activeFilter.update(f => ({ ...f, page: e.pageIndex + 1, perPage: e.pageSize }));
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }
}
