import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class OwnerSession {
  private readonly http = inject(HttpClient);
  private readonly accessToken = signal<string | null>(null);

  readonly token = this.accessToken.asReadonly();
  readonly signedIn = computed(() => this.token() !== null);

  login(username: string, password: string) {
    return this.http
      .post<{ accessToken: string }>('/api/auth/login', { username, password })
      .pipe(tap(({ accessToken }) => this.accessToken.set(accessToken)));
  }

  logout() {
    return this.http.post<void>('/api/auth/logout', null).pipe(tap(() => this.clear()));
  }

  clear(): void {
    this.accessToken.set(null);
  }
}
