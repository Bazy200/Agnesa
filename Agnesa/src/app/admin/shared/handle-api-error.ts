import { HttpErrorResponse } from '@angular/common/http';
import { FormGroup } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';

export function handleApiError(
  err: HttpErrorResponse,
  form: FormGroup,
  snackBar: MatSnackBar
): void {
  if (err.status !== 422) {
    snackBar.open('Greška pri čuvanju. Pokušajte ponovo.', 'Zatvori', { duration: 4000 });
    return;
  }

  const validationErrors = err.error as { error: string; property: string }[];

  for (const item of validationErrors) {
    const fieldName = item.property[0].toLowerCase() + item.property.slice(1);
    form.get(fieldName)?.setErrors({ api: item.error });
  }
}
