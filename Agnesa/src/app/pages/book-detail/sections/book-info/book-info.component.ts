import { Component, input } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { IBook } from '../../../../interfaces/i-book';
import { MATERIAL_MODULES } from '../../../../shared';

@Component({
  selector: 'app-book-info',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, ...MATERIAL_MODULES],
  templateUrl: './book-info.component.html',
  styleUrl: './book-info.component.css'
})
export class BookInfoComponent {
  readonly book = input.required<IBook>();
  readonly stars = [1, 2, 3, 4, 5];

  protected discountedPrice() {
    return Math.round(this.book().price * (1 - this.book().discount / 100));
  }
}
