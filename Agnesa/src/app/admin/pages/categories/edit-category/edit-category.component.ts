import { Component, effect, inject, resource, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { firstValueFrom } from 'rxjs';
import { MATERIAL_MODULES } from '../../../../shared';
import { CategoryService } from '../../../../services/category.service';
import { handleApiError } from '../../../shared/handle-api-error';

@Component({
  selector: 'app-edit-category',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './edit-category.component.html',
})
export class EditCategoryComponent {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly categoryService = inject(CategoryService);
  private readonly snackBar = inject(MatSnackBar);

  private readonly categoryId = Number(this.route.snapshot.paramMap.get('id'));

  protected readonly isLoading = signal(false);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
  });

  private readonly categoryResource = resource({
    params: () => this.categoryId,
    loader: ({ params }) => firstValueFrom(this.categoryService.getCategoryById(params)),
  });

  constructor() {
    effect(() => {
      const c = this.categoryResource.value();
      if (c) {
        this.form.patchValue({ name: c.name });
      }
    });
  }

  protected errorFor(field: string, defaultMsg: string): string {
    return this.form.get(field)?.getError('api') ?? defaultMsg;
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isLoading.set(true);
    this.categoryService.editCategory(this.categoryId, this.form.getRawValue().name).subscribe({
      next: () => this.router.navigate(['/admin/categories']),
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        handleApiError(err, this.form, this.snackBar);
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/categories']);
  }
}
