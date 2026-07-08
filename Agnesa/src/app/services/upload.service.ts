import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class UploadService {
  private readonly http = inject(HttpClient);

  upload(folder: 'books' | 'authors', file: File): Observable<{ fileName: string }> {
    const fd = new FormData();
    fd.append('file', file);
    return this.http.post<{ fileName: string }>(`/api/upload/${folder}`, fd);
  }
}
