import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MATERIAL_MODULES } from '../../../shared/material.modules';

@Component({
  selector: 'app-admin-header',
  standalone: true,
  imports: [RouterLink, ...MATERIAL_MODULES],
  templateUrl: './admin-header.component.html',
  styleUrl: './admin-header.component.css'
})
export class AdminHeaderComponent {
  isMobile = input(false);
  toggleSidenav = output<void>();
}
