import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import { MATERIAL_MODULES } from '../../../../shared';
import { BooksService } from '../../../../services/books.service';
import { DiscountNamesService } from '../../../../services/discount-names.service';
import { DiscountsService } from '../../../../services/discounts.service';
import { handleApiError } from '../../../shared/handle-api-error';

@Component({
  selector: 'app-add-discount',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './add-discount.component.html',
  styleUrl: './add-discount.component.css'
})
export class AddDiscountComponent {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly booksService = inject(BooksService);
  private readonly discountNamesService = inject(DiscountNamesService);
  private readonly discountsService = inject(DiscountsService);
  private readonly snackBar = inject(MatSnackBar);

  protected readonly isLoading = signal(false);

  protected readonly books = toSignal(
    this.booksService.getBooks().pipe(map(r => r.items)),
    { initialValue: [] }
  );

  protected readonly discountNames = toSignal(
    this.discountNamesService.getDiscountNames(),
    { initialValue: [] }
  );

  protected readonly form = this.fb.nonNullable.group({
    bookId:         [0, [Validators.required, Validators.min(1)]],
    discountNameId: [0, [Validators.required, Validators.min(1)]],
    percentage:     [0, [Validators.required, Validators.min(1), Validators.max(100)]],
    dateFrom:       ['', Validators.required],
    dateTo:         ['', Validators.required],
  });

  protected errorFor(field: string, defaultMsg: string): string {
    return this.form.get(field)?.getError('api') ?? defaultMsg;
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isLoading.set(true);
    this.discountsService.createDiscount(this.form.getRawValue()).subscribe({
      next: () => this.router.navigate(['/admin/discounts']),
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        handleApiError(err, this.form, this.snackBar);
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/discounts']);
  }
}
