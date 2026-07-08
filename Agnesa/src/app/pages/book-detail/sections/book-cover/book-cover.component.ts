import { Component, input } from '@angular/core';
import { IBook } from '../../../../interfaces/i-book';
import { MATERIAL_MODULES } from '../../../../shared';

@Component({
  selector: 'app-book-cover',
  standalone: true,
  imports: [MATERIAL_MODULES],
  templateUrl: './book-cover.component.html',
  styleUrl: './book-cover.component.css'
})
export class BookCoverComponent {
  readonly book = input.required<IBook>();
}
