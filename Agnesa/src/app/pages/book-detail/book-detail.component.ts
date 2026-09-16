import { Component, inject, signal } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { switchMap, map, startWith } from 'rxjs';
import { MatSnackBar } from '@angular/material/snack-bar';
import { BooksService } from '../../services/books.service';
import { CartService } from '../../services/cart.service';
import { AuthService } from '../../services/auth.service';
import { PageBannerComponent } from '../../shared/components/page-banner/page-banner.component';
import { IBookDetail } from '../../interfaces/i-book-detail';
import { NgxScrollAnimationsDirective } from 'ngx-scroll-animations';
import { MATERIAL_MODULES } from '../../shared';
import { BookCoverComponent } from './sections/book-cover/book-cover.component';
import { BookInfoComponent } from './sections/book-info/book-info.component';
import { BookRatingComponent } from './sections/book-rating/book-rating.component';
import { BookRatingsListComponent } from './sections/book-ratings-list/book-ratings-list.component';

@Component({
  selector: 'app-book-detail',
  standalone: true,
  imports: [
    AsyncPipe,
    RouterLink,
    PageBannerComponent,
    ...MATERIAL_MODULES,
    NgxScrollAnimationsDirective,
    BookCoverComponent,
    BookInfoComponent,
    BookRatingComponent,
    BookRatingsListComponent,
  ],
  templateUrl: './book-detail.component.html',
  styleUrl: './book-detail.component.css',
})
export class BookDetailComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly booksService = inject(BooksService);
  private readonly cartService = inject(CartService);
  private readonly snackBar = inject(MatSnackBar);
  protected readonly authService = inject(AuthService);

  protected readonly isAddingToCart = signal(false);

  protected readonly pageData$ = this.route.paramMap.pipe(
    map((params) => Number(params.get('id'))),
    switchMap((id) =>
      this.booksService.getBookDetail(id).pipe(
        map((book) => ({ loading: false, book })),
        startWith({ loading: true, book: undefined as IBookDetail | undefined }),
      ),
    ),
  );

  protected addToCart(bookId: number): void {
    this.isAddingToCart.set(true);
    this.cartService.addToCart(bookId).subscribe({
      next: () => {
        this.cartService.reload();
        this.isAddingToCart.set(false);
        this.snackBar.open('Knjiga dodana u korpu', 'Korpa', { duration: 3000 });
      },
      error: (err: HttpErrorResponse) => {
        this.isAddingToCart.set(false);
        const msg =
          err.status === 422 && Array.isArray(err.error) && err.error.length > 0
            ? err.error[0]?.error
            : 'Greška pri dodavanju u korpu.';
        this.snackBar.open(msg, 'Zatvori', { duration: 4000 });
      },
    });
  }
}
