import { Injectable, computed, inject, resource } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom, Observable } from 'rxjs';
import { ICartItem } from '../interfaces/i-cart';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly http        = inject(HttpClient);
  private readonly authService = inject(AuthService);

  private readonly cartResource = resource({
    params: () => this.authService.isLoggedIn() ? true : null,
    loader: ({ params }) => params
      ? firstValueFrom(this.http.get<ICartItem[]>('/api/cart'))
      : Promise.resolve([] as ICartItem[]),
  });

  readonly items      = computed(() => this.cartResource.value() ?? []);
  readonly isLoading  = this.cartResource.isLoading;
  readonly totalItems = computed(() => this.items().reduce((s, i) => s + i.quantity, 0));
  readonly totalPrice = computed(() => this.items().reduce((s, i) => s + i.price * i.quantity, 0));

  reload(): void { this.cartResource.reload(); }

  addToCart(bookId: number, quantity = 1): Observable<void> {
    return this.http.post<void>('/api/cart', { bookId, quantity });
  }

  updateQuantity(cartItemId: number, quantity: number): Observable<void> {
    return this.http.put<void>(`/api/cart/${cartItemId}`, { quantity });
  }

  removeItem(cartItemId: number): Observable<void> {
    return this.http.delete<void>(`/api/cart/${cartItemId}`);
  }

  clearCart(): Observable<void> {
    return this.http.delete<void>('/api/cart');
  }

  checkout(): Observable<void> {
    return this.http.post<void>('/api/orders', {});
  }
}
