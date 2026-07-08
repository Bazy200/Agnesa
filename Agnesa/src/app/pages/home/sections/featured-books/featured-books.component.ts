import { Component, inject } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { map, startWith } from 'rxjs';
import { BooksService } from '../../../../services/books.service';
import { BookCardComponent } from '../../../../shared/components/book-card/book-card.component';
import { NgxScrollAnimationsDirective } from 'ngx-scroll-animations';
import { MATERIAL_MODULES } from '../../../../shared';

@Component({
  selector: 'app-featured-books',
  standalone: true,
  imports: [AsyncPipe, ...MATERIAL_MODULES, BookCardComponent, NgxScrollAnimationsDirective],
  templateUrl: './featured-books.component.html',
  styleUrl: './featured-books.component.css'
})
export class FeaturedBooksComponent {
  protected readonly featuredBooks$ = inject(BooksService).getBooks().pipe(
    map(res => ({ loading: false, books: res.items.slice(0, 4) })),
    startWith({ loading: true, books: [] as any[] })
  );
}
