import { Component, effect, inject, resource, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { toSignal } from '@angular/core/rxjs-interop';
import { firstValueFrom } from 'rxjs';
import { MATERIAL_MODULES } from '../../../../shared';
import { BooksService } from '../../../../services/books.service';
import { CategoryService } from '../../../../services/category.service';
import { AuthorsService } from '../../../../services/authors.service';
import { PublishersService } from '../../../../services/publishers.service';
import { UploadService } from '../../../../services/upload.service';
import { handleApiError } from '../../../shared/handle-api-error';

@Component({
  selector: 'app-edit-book',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './edit-book.component.html',
  styleUrl: './edit-book.component.css',
})
export class EditBookComponent {
  private readonly fb                = inject(FormBuilder);
  private readonly router            = inject(Router);
  private readonly route             = inject(ActivatedRoute);
  private readonly booksService      = inject(BooksService);
  private readonly categoryService   = inject(CategoryService);
  private readonly authorsService    = inject(AuthorsService);
  private readonly publishersService = inject(PublishersService);
  private readonly snackBar          = inject(MatSnackBar);
  private readonly uploadService     = inject(UploadService);

  private readonly bookId = Number(this.route.snapshot.paramMap.get('id'));

  protected readonly isLoading    = signal(false);
  protected readonly isUploading  = signal(false);
  protected readonly imagePreview = signal<string | null>(null);

  protected readonly categories = toSignal(this.categoryService.getCategories(),   { initialValue: [] });
  protected readonly authors    = toSignal(this.authorsService.getAuthors(),        { initialValue: [] });
  protected readonly publishers = toSignal(this.publishersService.getPublishers(),  { initialValue: [] });

  protected readonly form = this.fb.nonNullable.group({
    name:            ['', Validators.required],
    articleCode:     ['', Validators.required],
    isbn:            ['', Validators.required],
    description:     ['', Validators.required],
    authorId:        [0, [Validators.required, Validators.min(1)]],
    publisherId:     [0, [Validators.required, Validators.min(1)]],
    categoryId:      [0, [Validators.required, Validators.min(1)]],
    price:           [0, [Validators.required, Validators.min(0.01)]],
    numberOfPages:   [1, Validators.min(1)],
    publicationYear: [new Date().getFullYear()],
    quantity:        [1, [Validators.required, Validators.min(1)]],
    image:           [''],
  });

  protected readonly bookResource = resource({
    params: () => this.bookId,
    loader: ({ params }) => firstValueFrom(this.booksService.getBookDetail(params)),
  });

  constructor() {
    effect(() => {
      const b = this.bookResource.value();
      if (!b) return;
      this.form.patchValue({
        name:            b.bookName,
        articleCode:     b.articleCode,
        isbn:            b.isbn,
        description:     b.description,
        numberOfPages:   b.numberOfPages,
        publicationYear: b.publicationYear,
        categoryId:      b.categoryId,
        publisherId:     b.publisherId,
        authorId:        b.authorId,
        price:           b.price,
        quantity:        b.quantity,
        image:           b.image ?? '',
      });
      this.imagePreview.set(b.image ? 'books/' + b.image : null);
    });
  }

  protected errorFor(field: string, defaultMsg: string): string {
    return this.form.get(field)?.getError('api') ?? defaultMsg;
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    this.isUploading.set(true);
    this.uploadService.upload('books', file).subscribe({
      next: ({ fileName }) => {
        this.form.controls.image.setValue(fileName);
        this.imagePreview.set('books/' + fileName);
        this.isUploading.set(false);
      },
      error: () => {
        this.isUploading.set(false);
        this.snackBar.open('Greška pri otpremanju slike.', 'Zatvori', { duration: 4000 });
      },
    });
  }

  clearImage(): void {
    this.form.controls.image.setValue('');
    this.imagePreview.set(null);
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isLoading.set(true);
    const { image, ...rest } = this.form.getRawValue();
    this.booksService.editBook(this.bookId, { ...rest, image: image || null }).subscribe({
      next: () => this.router.navigate(['/admin/books']),
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        handleApiError(err, this.form, this.snackBar);
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/books']);
  }
}
