import { Component, inject } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { combineLatest, switchMap, map, startWith, of } from 'rxjs';
import { AuthorsService } from '../../services/authors.service';
import { BooksService } from '../../services/books.service';
import { PageBannerComponent } from '../../shared/components/page-banner/page-banner.component';
import { IAuthor } from '../../interfaces/i-author';
import { IBook } from '../../interfaces/i-book';
import { NgxScrollAnimationsDirective } from 'ngx-scroll-animations';
import { MATERIAL_MODULES } from '../../shared';
import { AuthorSidebarComponent } from './sections/author-sidebar/author-sidebar.component';
import { AuthorBioComponent } from './sections/author-bio/author-bio.component';
import { AuthorBooksComponent } from './sections/author-books/author-books.component';

@Component({
  selector: 'app-author-detail',
  standalone: true,
  imports: [AsyncPipe, PageBannerComponent, ...MATERIAL_MODULES, NgxScrollAnimationsDirective, AuthorSidebarComponent, AuthorBioComponent, AuthorBooksComponent],
  templateUrl: './author-detail.component.html'
})
export class AuthorDetailComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly authorsService = inject(AuthorsService);
  private readonly booksService = inject(BooksService);

  protected readonly pageData$ = this.route.paramMap.pipe(
    map((params) => Number(params.get('id'))),
    switchMap((id) =>
      this.authorsService.getAuthorById(id).pipe(
        switchMap((author) => {
          const authorName = author ? `${author.firstName} ${author.lastName}` : '';
          return combineLatest([
            of(author),
            this.booksService.getBooksByAuthor(authorName)
          ]);
        }),
        map(([author, books]) => ({ loading: false, author, books })),
        startWith({ loading: true, author: undefined as IAuthor | undefined, books: [] as IBook[] })
      )
    )
  );
}
