import { Component, inject, output, signal } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { MATERIAL_MODULES } from '../../material.modules';
import { PublishersService } from '../../../services/publishers.service';
import { CategoryService } from '../../../services/category.service';
import { IBookFilter, DEFAULT_FILTER } from '../../../interfaces/i-book-filter';

@Component({
  selector: 'app-filter-sidebar',
  standalone: true,
  imports: [...MATERIAL_MODULES, AsyncPipe],
  templateUrl: './filter-sidebar.component.html',
  styleUrl: './filter-sidebar.component.css'
})
export class FilterSidebarComponent {
  private readonly publishersService = inject(PublishersService);
  private readonly categoryService = inject(CategoryService);

  readonly filterApplied = output<IBookFilter>();

  readonly publishers$ = this.publishersService.getPublishers();
  readonly categories$ = this.categoryService.getCategories();

  readonly sortOptions = [
    { value: '',               label: 'Podrazumevano' },
    { value: 'name_asc',       label: 'Naziv A–Z' },
    { value: 'price_asc',      label: 'Cena rastuća' },
    { value: 'price_desc',     label: 'Cena opadajuća' },
    { value: 'rating',         label: 'Ocena' },
    { value: 'publicationYear',label: 'Godina izdanja' },
  ];

  readonly ratingOptions = [
    { value: null, label: 'Sve' },
    { value: 3,    label: '3 i više' },
    { value: 4,    label: '4 i više' },
    { value: 5,    label: '5' },
  ];

  pending = signal<IBookFilter>({ ...DEFAULT_FILTER });

  set<T extends keyof IBookFilter>(key: T, value: IBookFilter[T]): void {
    this.pending.update(f => ({ ...f, [key]: value }));
  }

  setPrice(key: 'priceFrom' | 'priceTo', raw: string): void {
    const value = parseFloat(raw);
    this.set(key, isNaN(value) || value <= 0 ? null : value);
  }

  apply(): void {
    console.log('applying filter', this.pending());
    this.filterApplied.emit(this.pending());
  }

  reset(): void {
    this.pending.set({ ...DEFAULT_FILTER });
    this.filterApplied.emit({ ...DEFAULT_FILTER });
  }
}
