import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { AuthResponse } from './models';

const STORAGE_KEY = 'splitmate.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  // Saved in localStorage, so refreshing the page does not log the user out.
  private session = signal<AuthResponse | null>(JSON.parse(localStorage.getItem(STORAGE_KEY) ?? 'null'));
  readonly user = this.session.asReadonly();

  register(name: string, email: string, password: string) {
    return this.http
      .post<AuthResponse>('/api/auth/register', { name, email, password })
      .pipe(tap(session => this.save(session)));
  }

  login(email: string, password: string) {
    return this.http
      .post<AuthResponse>('/api/auth/login', { email, password })
      .pipe(tap(session => this.save(session)));
  }

  logout() {
    this.clearSession();
    this.router.navigateByUrl('/login');
  }

  clearSession() {
    localStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
  }

  isLoggedIn(): boolean {
    const session = this.session();
    return session !== null && new Date(session.expiresAt) > new Date();
  }

  private save(session: AuthResponse) {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    this.session.set(session);
  }
}
