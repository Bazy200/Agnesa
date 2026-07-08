import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { MATERIAL_MODULES } from '../../../../shared';
import { StatusesService } from '../../../../services/statuses.service';
import { OrdersService } from '../../../../services/orders.service';

@Component({
  selector: 'app-edit-order',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_MODULES],
  templateUrl: './edit-order.component.html',
})
export class EditOrderComponent {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly statusesService = inject(StatusesService);
  private readonly ordersService = inject(OrdersService);

  private readonly orderId = Number(this.route.snapshot.paramMap.get('id'));

  protected readonly statuses = toSignal(
    this.statusesService.getStatuses()
  );

  protected readonly isLoading = signal(false);

  protected readonly form = this.fb.nonNullable.group({
    statusId: [0, [Validators.required, Validators.min(1)]],
  });

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isLoading.set(true);
    this.ordersService.editOrder(this.orderId, this.form.getRawValue().statusId).subscribe({
      next: () => this.router.navigate(['/admin/orders']),
      error: () => this.isLoading.set(false),
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/orders']);
  }
}
