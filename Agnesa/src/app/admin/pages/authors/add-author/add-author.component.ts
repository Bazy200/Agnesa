import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MATERIAL_MODULES } from '../../../../shared';
import { AuthorsService } from '../../../../services/authors.service';
import { UploadService } from '../../../../services/upload.service';
import { handleApiError } from '../../../shared/handle-api-error';

@Component({
  selector: 'app-add-author',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './add-author.component.html',
  styleUrl: './add-author.component.css'
})
export class AddAuthorComponent {
  private readonly fb            = inject(FormBuilder);
  private readonly router        = inject(Router);
  private readonly authorsService = inject(AuthorsService);
  private readonly snackBar      = inject(MatSnackBar);
  private readonly uploadService = inject(UploadService);

  protected readonly isLoading    = signal(false);
  protected readonly isUploading  = signal(false);
  protected readonly imagePreview = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    firstName:   ['', Validators.required],
    lastName:    ['', Validators.required],
    birthYear:   [null as number | null, Validators.required],
    deathYear:   [null as number | null],
    nationality: [''],
    biography:   ['', Validators.required],
    image:       [''],
  });

  protected errorFor(field: string, defaultMsg: string): string {
    return this.form.get(field)?.getError('api') ?? defaultMsg;
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    this.isUploading.set(true);
    this.uploadService.upload('authors', file).subscribe({
      next: ({ fileName }) => {
        this.form.controls['image'].setValue(fileName);
        this.imagePreview.set('authors/' + fileName);
        this.isUploading.set(false);
      },
      error: () => {
        this.isUploading.set(false);
        this.snackBar.open('Greška pri otpremanju slike.', 'Zatvori', { duration: 4000 });
      },
    });
  }

  clearImage(): void {
    this.form.controls['image'].setValue('');
    this.imagePreview.set(null);
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isLoading.set(true);
    this.authorsService.createAuthor(this.form.getRawValue()).subscribe({
      next: () => this.router.navigate(['/admin/authors']),
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        handleApiError(err, this.form, this.snackBar);
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/authors']);
  }
}
