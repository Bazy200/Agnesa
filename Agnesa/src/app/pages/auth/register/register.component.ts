import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AbstractControl, ReactiveFormsModule, FormBuilder, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { NgxScrollAnimationsDirective } from 'ngx-scroll-animations';
import { MATERIAL_MODULES } from '../../../shared';
import { PageBannerComponent } from '../../../shared/components/page-banner/page-banner.component';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuthService } from '../../../services/auth.service';
import { CityService } from '../../../services/city.service';
import { IRegisterRequest, IValidationError } from '../../../interfaces/i-auth';

function passwordMatchValidator(): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const pass    = group.get('password')?.value;
    const confirm = group.get('confirmPassword')?.value;
    return pass === confirm ? null : { passwordMismatch: true };
  };
}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, NgxScrollAnimationsDirective, PageBannerComponent, ...MATERIAL_MODULES],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private cityService = inject(CityService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  cities$ = this.cityService.getAll();

  form = this.fb.group({
    firstName:       ['', [Validators.required, Validators.minLength(3), Validators.maxLength(50)]],
    lastName:        ['', [Validators.required, Validators.minLength(3), Validators.maxLength(50)]],
    email:           ['', [Validators.required, Validators.email]],
    password:        ['', [Validators.required, Validators.pattern(/^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[\W_]).{8,}$/)]],
    confirmPassword: ['', Validators.required],
    phone:           ['', [Validators.required, Validators.pattern(/^06\d{1,14}$/)]],
    address:         ['', Validators.required],
    cityId:          [null as number | null, Validators.required]
  }, { validators: passwordMatchValidator() });

  hidePassword        = true;
  hideConfirmPassword = true;
  isLoading           = false;
  serverErrors: Record<string, string> = {};

  get firstName()       { return this.form.get('firstName'); }
  get lastName()        { return this.form.get('lastName'); }
  get email()           { return this.form.get('email'); }
  get password()        { return this.form.get('password'); }
  get confirmPassword() { return this.form.get('confirmPassword'); }
  get phone()           { return this.form.get('phone'); }
  get address()         { return this.form.get('address'); }
  get cityId()          { return this.form.get('cityId'); }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.serverErrors = {};

    const data: IRegisterRequest = {
      firstName: this.form.value.firstName!,
      lastName:  this.form.value.lastName!,
      email:     this.form.value.email!,
      password:  this.form.value.password!,
      phone:     this.form.value.phone!,
      address:   this.form.value.address!,
      cityId:    this.form.value.cityId!
    };

    this.authService.register(data).subscribe({
      next: () => {
        this.isLoading = false;
        this.snackBar.open('Uspešno registrovanje aktivirajte nalog putem mail-a.', 'Zatvori', { duration: 6000 });
        this.router.navigate(['/login']);
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading = false;
        if (err.status === 422 && Array.isArray(err.error)) {
          (err.error as IValidationError[]).forEach(e => {
            this.serverErrors[e.property.toLowerCase()] = e.error;
          });
        }
      }
    });
  }
}
