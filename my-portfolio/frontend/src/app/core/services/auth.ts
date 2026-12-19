import { Service, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse } from '../../shared/models/auth.model';

const ACCESS_TOKEN_KEY = 'portfolio.accessToken';
const EXPIRES_AT_KEY = 'portfolio.expiresAtUtc';
const EMAIL_KEY = 'portfolio.email';

@Service()
export class Auth {
  private readonly httpClient = inject(HttpClient);

  private readonly accessTokenSignal = signal<string | null>(this.readStorage(ACCESS_TOKEN_KEY));
  private readonly expiresAtSignal = signal<string | null>(this.readStorage(EXPIRES_AT_KEY));
  private readonly emailSignal = signal<string | null>(this.readStorage(EMAIL_KEY));

  readonly isAuthenticated = computed(() => {
    const token = this.accessTokenSignal();
    const expiresAt = this.expiresAtSignal();
    if (!token || !expiresAt) {
      return false;
    }
    return new Date(expiresAt).getTime() > Date.now();
  });

  readonly email = this.emailSignal.asReadonly();

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.httpClient
      .post<LoginResponse>(`${environment.apiBaseUrl}/auth/login`, request)
      .pipe(tap((response) => this.setSession(response)));
  }

  logout(): void {
    this.accessTokenSignal.set(null);
    this.expiresAtSignal.set(null);
    this.emailSignal.set(null);
    this.removeStorage(ACCESS_TOKEN_KEY);
    this.removeStorage(EXPIRES_AT_KEY);
    this.removeStorage(EMAIL_KEY);
  }

  getAccessToken(): string | null {
    return this.accessTokenSignal();
  }

  private setSession(response: LoginResponse): void {
    this.accessTokenSignal.set(response.accessToken);
    this.expiresAtSignal.set(response.expiresAtUtc);
    this.emailSignal.set(response.email);
    this.writeStorage(ACCESS_TOKEN_KEY, response.accessToken);
    this.writeStorage(EXPIRES_AT_KEY, response.expiresAtUtc);
    this.writeStorage(EMAIL_KEY, response.email);
  }

  private readStorage(key: string): string | null {
    if (typeof localStorage === 'undefined') {
      return null;
    }
    return localStorage.getItem(key);
  }

  private writeStorage(key: string, value: string): void {
    if (typeof localStorage === 'undefined') {
      return;
    }
    localStorage.setItem(key, value);
  }

  private removeStorage(key: string): void {
    if (typeof localStorage === 'undefined') {
      return;
    }
    localStorage.removeItem(key);
  }
}
