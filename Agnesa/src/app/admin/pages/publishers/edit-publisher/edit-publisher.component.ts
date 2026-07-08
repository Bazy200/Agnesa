import { Component, effect, inject, resource, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { firstValueFrom } from 'rxjs';
import { MATERIAL_MODULES } from '../../../../shared';
import { PublishersService } from '../../../../services/publishers.service';
import { handleApiError } from '../../../shared/handle-api-error';

@Component({
  selector: 'app-edit-publisher',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './edit-publisher.component.html',
})
export class EditPublisherComponent {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly publishersService = inject(PublishersService);
  private readonly snackBar = inject(MatSnackBar);

  private readonly publisherId = Number(this.route.snapshot.paramMap.get('id'));

  protected readonly isLoading = signal(false);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
  });

  private readonly publisherResource = resource({
    params: () => this.publisherId,
    loader: ({ params }) => firstValueFrom(this.publishersService.getPublisherById(params)),
  });

  constructor() {
    effect(() => {
      const p = this.publisherResource.value();
      if (p) {
        this.form.patchValue({ name: p.name });
      }
    });
  }

  protected errorFor(field: string, defaultMsg: string): string {
    return this.form.get(field)?.getError('api') ?? defaultMsg;
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isLoading.set(true);
    this.publishersService.editPublisher(this.publisherId, this.form.getRawValue().name).subscribe({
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
