import { Component, computed, inject, resource, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { MATERIAL_MODULES } from '../../../shared';
import { AdminTableComponent, AdminTableColumn, TableRow } from '../../shared';
import { UsersService } from '../../../services/users.service';
import { IUser } from '../../../interfaces/i-user';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [AdminTableComponent, ...MATERIAL_MODULES],
  templateUrl: './admin-users.component.html',
  styleUrl: './admin-users.component.css'
})
export class AdminUsersComponent {
  private readonly usersService = inject(UsersService);

  protected readonly columns: AdminTableColumn[] = [
    { key: 'firstName', label: 'Ime' },
    { key: 'lastName',  label: 'Prezime', type: 'bold' },
    { key: 'email',     label: 'Email',   type: 'muted' },
    { key: 'phone',     label: 'Telefon' },
    { key: 'city',      label: 'Grad' },
  ];

  protected readonly keyword = signal('');

  protected readonly usersResource = resource<IUser[], string>({
    params: () => this.keyword(),
    loader: ({ params: keyword }) => firstValueFrom(this.usersService.getUsers(keyword || undefined))
  });

  protected readonly tableData = computed(() =>
    (this.usersResource.value() ?? []).map(u => ({
      id: u.id,
      firstName: u.firstName,
      lastName: u.lastName,
      email: u.email,
      phone: u.phone,
      city: u.city,
    } as TableRow))
  );

  onSearch(value: string): void {
    this.keyword.set(value);
  }
}
