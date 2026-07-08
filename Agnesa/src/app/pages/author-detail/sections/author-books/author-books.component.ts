import { Component, input } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { IBook } from '../../../../interfaces/i-book';

@Component({
  selector: 'app-author-books',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './author-books.component.html',
  styleUrl: './author-books.component.css'
})
export class AuthorBooksComponent {
  readonly books = input.required<IBook[]>();
}
