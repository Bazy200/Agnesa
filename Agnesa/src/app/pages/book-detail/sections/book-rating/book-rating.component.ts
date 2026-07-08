import { Component, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MATERIAL_MODULES } from '../../../../shared';
import { RatingsService } from '../../../../services/ratings.service';

@Component({
  selector: 'app-book-rating',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './book-rating.component.html',
  styleUrl: './book-rating.component.css'
})
export class BookRatingComponent {
  private readonly fb             = inject(FormBuilder);
  private readonly ratingsService = inject(RatingsService);
  private readonly snackBar       = inject(MatSnackBar);

  readonly bookId         = input.required<number>();
  readonly userBoughtBook = input.required<boolean>();
  readonly userHasRated   = input.required<boolean>();

  protected readonly stars = [1, 2, 3, 4, 5];

  protected readonly selectedValue = signal(0);
  protected readonly hoverValue    = signal(0);
  protected readonly isSubmitting  = signal(false);
  protected readonly submitted     = signal(false);

  protected readonly form = this.fb.nonNullable.group({
    comment: ['', Validators.maxLength(500)],
  });

  protected selectStar(value: number): void {
    this.selectedValue.set(value);
  }

  protected onSubmit(): void {
    if (this.selectedValue() === 0 || this.form.invalid) return;

    this.isSubmitting.set(true);
    const comment = this.form.getRawValue().comment.trim();

    this.ratingsService.createRating({
      bookId: this.bookId(),
      value: this.selectedValue(),
      comment: comment || null,
    }).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.submitted.set(true);
        this.snackBar.open('Hvala na recenziji!', 'Zatvori', { duration: 4000 });
      },
      error: (err: HttpErrorResponse) => {
        this.isSubmitting.set(false);
        const msg = err.status === 422 && Array.isArray(err.error) && err.error.length > 0
          ? err.error[0]?.error
          : 'Greška pri slanju recenzije.';
        this.snackBar.open(msg, 'Zatvori', { duration: 4000 });
      },
    });
  }
}
