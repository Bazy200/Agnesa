import { Component, computed, inject, resource, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MATERIAL_MODULES } from '../../../shared/material.modules';
import { AdminTableComponent, AdminTableColumn, AdminTableAction, TableRow } from '../../shared';
import { PublishersService } from '../../../services/publishers.service';
import { IPublisher } from '../../../interfaces/i-publisher';

@Component({
  selector: 'app-admin-publishers',
  standalone: true,
  imports: [RouterLink, AdminTableComponent, ...MATERIAL_MODULES],
  templateUrl: './admin-publishers.component.html',
  styleUrl: './admin-publishers.component.css'
})
export class AdminPublishersComponent {
  private readonly publishersService = inject(PublishersService);
  private readonly snackBar = inject(MatSnackBar);

  protected readonly columns: AdminTableColumn[] = [
    { key: 'name', label: 'Naziv',  type: 'bold' },
  ];

  protected readonly tableActions: AdminTableAction[] = [
    { icon: 'edit',   tooltip: 'Izmeni', cssClass: 'action-icon-edit',   event: 'edit',   link: '/admin/publishers/edit-publisher/{id}' },
    { icon: 'delete', tooltip: 'Obriši', cssClass: 'action-icon-delete', event: 'delete' },
  ];

  protected readonly keyword = signal('');

  protected readonly publishersResource = resource<IPublisher[], string>({
    params: () => this.keyword(),
    loader: ({ params: keyword }) => firstValueFrom(this.publishersService.getPublishers(keyword || undefined))
  });

  protected readonly tableData = computed(() =>
    (this.publishersResource.value() ?? []).map(p => ({
      id: p.id,
      name: p.name,
    } as TableRow))
  );

  onSearch(value: string): void {
    this.keyword.set(value);
  }

  onAction({ event, row }: { event: string; row: TableRow }): void {
    if (event === 'delete') {
      this.publishersService.deletePublisher(row['id'] as number).subscribe({
        next: () => this.publishersResource.reload(),
        error: (err: HttpErrorResponse) => {
          const msg = err.status === 422 && Array.isArray(err.error)
            ? (err.error[0]?.error ?? 'Greška pri brisanju')
            : 'Greška pri brisanju izdavača';
          this.snackBar.open(msg, 'Zatvori', { duration: 4000 });
        },
      });
    }
  }
}
