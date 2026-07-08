import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { NgxScrollAnimationsDirective } from 'ngx-scroll-animations';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CartService } from '../../services/cart.service';
import { ICartItem } from '../../interfaces/i-cart';
import { CurrencyPipe } from '@angular/common';
import { MATERIAL_MODULES } from '../../shared';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [RouterLink, CurrencyPipe, ...MATERIAL_MODULES, NgxScrollAnimationsDirective],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.css'
})
export class CartComponent {
  protected readonly cartService = inject(CartService);
  private readonly router        = inject(Router);
  private readonly snackBar      = inject(MatSnackBar);

  protected readonly isCheckingOut  = signal(false);
  protected readonly updatingItemId = signal<number | null>(null);
  protected readonly removingItemId = signal<number | null>(null);
  protected readonly isClearingCart = signal(false);

  private apiError(err: HttpErrorResponse, fallback: string): string {
    if (err.status === 422 && Array.isArray(err.error) && err.error.length > 0)
      return err.error[0]?.error ?? fallback;
    if (err.status === 404) return 'Stavka nije pronađena.';
    if (err.status === 403) return 'Nemate dozvolu za ovu akciju.';
    return fallback;
  }

  protected onUpdateQuantity(item: ICartItem, delta: number): void {
    const newQty = item.quantity + delta;
    if (newQty < 1) return;
    this.updatingItemId.set(item.id);
    this.cartService.updateQuantity(item.id, newQty).subscribe({
      next: () => { this.cartService.reload(); this.updatingItemId.set(null); },
      error: (err: HttpErrorResponse) => {
        this.updatingItemId.set(null);
        this.snackBar.open(this.apiError(err, 'Greška pri ažuriranju količine.'), 'Zatvori', { duration: 4000 });
      },
    });
  }

  protected onRemoveItem(item: ICartItem): void {
    this.removingItemId.set(item.id);
    this.cartService.removeItem(item.id).subscribe({
      next: () => { this.cartService.reload(); this.removingItemId.set(null); },
      error: (err: HttpErrorResponse) => {
        this.removingItemId.set(null);
        this.snackBar.open(this.apiError(err, 'Greška pri uklanjanju stavke.'), 'Zatvori', { duration: 4000 });
        this.cartService.reload();
      },
    });
  }

  protected onClearCart(): void {
    this.isClearingCart.set(true);
    this.cartService.clearCart().subscribe({
      next: () => { this.cartService.reload(); this.isClearingCart.set(false); },
      error: (err: HttpErrorResponse) => {
        this.isClearingCart.set(false);
        this.snackBar.open(this.apiError(err, 'Greška pri pražnjenju korpe.'), 'Zatvori', { duration: 4000 });
      },
    });
  }

  protected onCheckout(): void {
    this.isCheckingOut.set(true);
    this.cartService.checkout().subscribe({
      next: () => {
        this.cartService.reload();
        this.snackBar.open('Narudžbina uspešno kreirana', 'Zatvori', { duration: 5000 });
        this.router.navigate(['/']);
      },
      error: (err: HttpErrorResponse) => {
        this.isCheckingOut.set(false);
        this.snackBar.open(this.apiError(err, 'Greška pri kreiranju narudžbine.'), 'Zatvori', { duration: 5000 });
      },
    });
  }
}
