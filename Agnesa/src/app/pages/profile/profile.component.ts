import { Component, inject, resource } from '@angular/core';
import { CommonModule } from '@angular/common';
import { firstValueFrom } from 'rxjs';
import { MATERIAL_MODULES } from '../../shared';
import { UsersService } from '../../services/users.service';
import { OrdersService } from '../../services/orders.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, ...MATERIAL_MODULES],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.css'
})
export class ProfileComponent {
  private readonly usersService = inject(UsersService);
  private readonly ordersService = inject(OrdersService);
  protected readonly authService = inject(AuthService);

  protected readonly profileResource = resource({
    params: () => this.authService.isLoggedIn() ? true : null,
    loader: ({ params }) => params ? firstValueFrom(this.usersService.getMyProfile()) : Promise.resolve(null)
  });

  protected readonly ordersResource = resource({
    params: () => this.authService.isLoggedIn() ? true : null,
    loader: ({ params }) => params ? firstValueFrom(this.ordersService.getMyOrders()) : Promise.resolve(null)
  });
}
