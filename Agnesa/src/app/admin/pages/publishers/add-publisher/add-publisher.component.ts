import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MATERIAL_MODULES } from '../../../../shared';
import { PublishersService } from '../../../../services/publishers.service';
import { handleApiError } from '../../../shared/handle-api-error';

@Component({
  selector: 'app-add-publisher',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './add-publisher.component.html',
  styleUrl: './add-publisher.component.css'
})
export class AddPublisherComponent {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly publishersService = inject(PublishersService);
  private readonly snackBar = inject(MatSnackBar);

  protected readonly isLoading = signal(false);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
  });

  protected errorFor(field: string, defaultMsg: string): string {
    return this.form.get(field)?.getError('api') ?? defaultMsg;
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isLoading.set(true);
    this.publishersService.createPublisher(this.form.getRawValue().name).subscribe({
      next: () => this.router.navigate(['/admin/publishers']),
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        handleApiError(err, this.form, this.snackBar);
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/publishers']);
  }
}
