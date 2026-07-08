import { Component, computed, inject, resource, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MATERIAL_MODULES } from '../../../shared/material.modules';
import { AdminTableComponent, AdminTableColumn, AdminTableAction, TableRow } from '../../shared';
import { CategoryService } from '../../../services/category.service';
import { ICategory } from '../../../interfaces/i-category';

@Component({
  selector: 'app-admin-categories',
  standalone: true,
  imports: [RouterLink, AdminTableComponent, ...MATERIAL_MODULES],
  templateUrl: './admin-categories.component.html',
  styleUrl: './admin-categories.component.css'
})
export class AdminCategoriesComponent {
  private readonly categoryService = inject(CategoryService);
  private readonly snackBar = inject(MatSnackBar);

  protected readonly columns: AdminTableColumn[] = [
    { key: 'name', label: 'Naziv',  type: 'bold' },
  ];

  protected readonly tableActions: AdminTableAction[] = [
    { icon: 'edit',   tooltip: 'Izmeni', cssClass: 'action-icon-edit',   event: 'edit',   link: '/admin/categories/edit-category/{id}' },
    { icon: 'delete', tooltip: 'Obriši', cssClass: 'action-icon-delete', event: 'delete' },
  ];

  protected readonly keyword = signal('');

  protected readonly categoriesResource = resource<ICategory[], string>({
    params: () => this.keyword(),
    loader: ({ params: keyword }) => firstValueFrom(this.categoryService.getCategories(keyword || undefined))
  });

  protected readonly tableData = computed(() =>
    (this.categoriesResource.value() ?? []).map(c => ({
      id: c.id,
      name: c.name,
    } as TableRow))
  );

  onSearch(value: string): void {
    this.keyword.set(value);
  }

  onAction({ event, row }: { event: string; row: TableRow }): void {
    if (event === 'delete') {
      this.categoryService.deleteCategory(row['id'] as number).subscribe({
        next: () => this.categoriesResource.reload(),
        error: (err: HttpErrorResponse) => {
          const msg = err.status === 422 && Array.isArray(err.error)
            ? (err.error[0]?.error ?? 'Greška pri brisanju')
            : 'Greška pri brisanju kategorije';
          this.snackBar.open(msg, 'Zatvori', { duration: 4000 });
        },
      });
    }
  }
}
