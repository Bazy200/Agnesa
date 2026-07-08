import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { NgxScrollAnimationsDirective } from 'ngx-scroll-animations';
import { MATERIAL_MODULES } from '../../../shared';
import { PageBannerComponent } from '../../../shared/components/page-banner/page-banner.component';
import { AuthService } from '../../../services/auth.service';
import { ILoginRequest } from '../../../interfaces/i-auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, NgxScrollAnimationsDirective, PageBannerComponent, ...MATERIAL_MODULES],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  form = this.fb.group({
    email:    ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });

  hidePassword = signal(true);
  isLoading = signal(false);
  errorMessage = signal('');

  get email()    { return this.form.get('email'); }
  get password() { return this.form.get('password'); }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    const data: ILoginRequest = {
      email:    this.form.value.email!,
      password: this.form.value.password!
    };

    this.authService.login(data).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.router.navigate(['/home']);
      },
      error: (er: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(er.error);
      }
    });
  }
}
