import { Component, computed, inject, resource, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { PageEvent } from '@angular/material/paginator';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MATERIAL_MODULES } from '../../../shared';
import { AdminTableComponent, AdminTableColumn, AdminTableAction, TableRow } from '../../shared';
import { AuthorsService } from '../../../services/authors.service';
import { IAuthor } from '../../../interfaces/i-author';
import { IPagedResult } from '../../../interfaces/i-paged-result';

@Component({
  selector: 'app-admin-authors',
  standalone: true,
  imports: [RouterLink, AdminTableComponent, ...MATERIAL_MODULES],
  templateUrl: './admin-authors.component.html',
  styleUrl: './admin-authors.component.css'
})
export class AdminAuthorsComponent {
  private readonly authorsService = inject(AuthorsService);
  private readonly snackBar = inject(MatSnackBar);

  protected readonly keyword   = signal('');
  protected readonly pageIndex = signal(0);
  protected readonly page      = signal(1);
  protected readonly perPage   = signal(10);

  protected readonly columns: AdminTableColumn[] = [
    { key: 'firstName',   label: 'Ime' },
    { key: 'lastName',    label: 'Prezime',      type: 'bold' },
    { key: 'nationality', label: 'Nacionalnost' },
    { key: 'birthYear',   label: 'God. rodjenja' },
  ];

  protected readonly tableActions: AdminTableAction[] = [
    { icon: 'edit',   tooltip: 'Izmeni', cssClass: 'action-icon-edit',   event: 'edit',   link: '/admin/authors/edit-author/{id}' },
    { icon: 'delete', tooltip: 'Obriši', cssClass: 'action-icon-delete', event: 'delete' },
  ];

  protected readonly authorsResource = resource<IPagedResult<IAuthor>, { keyword: string; page: number; perPage: number }>({
    params: () => ({ keyword: this.keyword(), page: this.page(), perPage: this.perPage() }),
    loader: ({ params }) => firstValueFrom(this.authorsService.getAuthorsPaged(params.keyword, params.page, params.perPage))
  });

  protected readonly totalCount = computed(() => this.authorsResource.value()?.totalCount ?? 0);

  protected readonly tableData = computed(() =>
    (this.authorsResource.value()?.items ?? []).map(a => ({
      id:          a.id,
      firstName:   a.firstName,
      lastName:    a.lastName,
      nationality: a.nationality ?? '—',
      birthYear:   a.birthYear,
    } as TableRow))
  );

  onSearch(value: string): void {
    setTimeout(() => {
      this.pageIndex.set(0);
      this.page.set(1);
      this.keyword.set(value.trim());
    }, 400);
  }

  onPageChanged(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.page.set(event.pageIndex + 1);
    this.perPage.set(event.pageSize);
  }

  onAction({ event, row }: { event: string; row: TableRow }): void {
    if (event === 'delete') {
      this.authorsService.deleteAuthor(row['id'] as number).subscribe({
        next: () => this.authorsResource.reload(),
        error: (err: HttpErrorResponse) => {
          const msg = err.status === 422 && Array.isArray(err.error)
            ? (err.error[0]?.error ?? 'Greška pri brisanju')
            : 'Greška pri brisanju autora';
          this.snackBar.open(msg, 'Zatvori', { duration: 4000 });
        },
      });
    }
  }
}
