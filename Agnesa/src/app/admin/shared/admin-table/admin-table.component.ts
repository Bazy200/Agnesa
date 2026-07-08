import { Component, computed, input, output } from '@angular/core';
import { NgClass } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';
import { MATERIAL_MODULES } from '../../../shared';

export type TableRow = Record<string, string | number | boolean | null>;

export interface AdminTableColumn {
  key: string;
  label: string;
  type?: 'text' | 'id' | 'bold' | 'badge' | 'muted';
  sortable?: boolean;
}

export interface AdminTableAction {
  icon: string;
  tooltip: string;
  cssClass: string;
  event: string;
  link?: string;
}

@Component({
  selector: 'app-admin-table',
  standalone: true,
  imports: [NgClass, RouterLink, ...MATERIAL_MODULES],
  templateUrl: './admin-table.component.html',
  styleUrl: './admin-table.component.css'
})
export class AdminTableComponent {
  readonly columns         = input.required<AdminTableColumn[]>();
  readonly data            = input.required<TableRow[]>();
  readonly actions         = input<AdminTableAction[]>([]);
  readonly loading         = input<boolean>(false);
  readonly totalCount      = input<number>(0);
  readonly perPage         = input<number>(10);
  readonly page            = input<number>(1);
  readonly pageSizeOptions = input<number[]>([5, 10, 25]);

  readonly pageChanged   = output<PageEvent>();
  readonly sortChanged   = output<Sort>();
  readonly actionClicked = output<{ event: string; row: TableRow }>();

  protected readonly displayedColumns = computed(() => [
    ...this.columns().map(c => c.key),
    ...(this.actions().length ? ['actions'] : []),
  ]);
}
