import { Component, effect, inject, resource, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { firstValueFrom } from 'rxjs';
import { MATERIAL_MODULES } from '../../../../shared';
import { AuthorsService } from '../../../../services/authors.service';
import { UploadService } from '../../../../services/upload.service';
import { handleApiError } from '../../../shared/handle-api-error';

@Component({
  selector: 'app-edit-author',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './edit-author.component.html',
  styleUrl: './edit-author.component.css',
})
export class EditAuthorComponent {
  private readonly fb             = inject(FormBuilder);
  private readonly router         = inject(Router);
  private readonly route          = inject(ActivatedRoute);
  private readonly authorsService = inject(AuthorsService);
  private readonly snackBar       = inject(MatSnackBar);
  private readonly uploadService  = inject(UploadService);

  private readonly authorId = Number(this.route.snapshot.paramMap.get('id'));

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

  protected readonly authorResource = resource({
    params: () => this.authorId,
    loader: ({ params }) => firstValueFrom(this.authorsService.getAuthorById(params)),
  });

  constructor() {
    effect(() => {
      const a = this.authorResource.value();
      if (a) {
        this.form.patchValue({
          firstName:   a.firstName,
          lastName:    a.lastName,
          birthYear:   a.birthYear,
          deathYear:   a.deathYear ?? null,
          nationality: a.nationality ?? '',
          biography:   a.biography,
          image:       a.image ?? '',
        });
        this.imagePreview.set(a.image ? 'authors/' + a.image : null);
      }
    });
  }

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
    this.authorsService.editAuthor(this.authorId, this.form.getRawValue()).subscribe({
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
