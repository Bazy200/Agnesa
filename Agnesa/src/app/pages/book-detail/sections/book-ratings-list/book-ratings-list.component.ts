import { Component, inject, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { resource } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { RatingsService } from '../../../../services/ratings.service';
import { MATERIAL_MODULES } from '../../../../shared';

@Component({
  selector: 'app-book-ratings-list',
  standalone: true,
  imports: [DatePipe, ...MATERIAL_MODULES],
  templateUrl: './book-ratings-list.component.html',
  styleUrl: './book-ratings-list.component.css'
})
export class BookRatingsListComponent {
  private readonly ratingsService = inject(RatingsService);

  readonly bookId = input.required<number>();

  protected readonly stars = [1, 2, 3, 4, 5];

  protected readonly ratingsResource = resource({
    params: () => this.bookId(),
    loader: ({ params }) => firstValueFrom(this.ratingsService.getRatings(params))
  });
}
