import { Component, computed, input } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MATERIAL_MODULES } from '../..';

@Component({
  selector: 'app-book-card',
  standalone: true,
  imports: [RouterLink, CurrencyPipe, DatePipe, ...MATERIAL_MODULES],
  templateUrl: './book-card.component.html',
  styleUrl: './book-card.component.css'
})
export class BookCardComponent {
  bookId = input<number>(0);
  bookName = input<string>('');
  author = input<string>('');
  price = input<number>(0);
  rating = input<number | null>(null);
  imageUrl = input<string | null>(null);
  category = input<string>('');
  discount = input<number>(0);
  discountName = input<string | null>(null);
  discountDateTo = input<string | null>(null);

  readonly stars = [1, 2, 3, 4, 5];

  protected readonly discountedPrice = computed(() => {
    const d = this.discount();
    return d > 0 ? Math.round(this.price() * (1 - d / 100)) : null;
  });
}
