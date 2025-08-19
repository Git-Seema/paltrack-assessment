import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { LoginResponse } from './shared/models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly base = '/api/auth';
  private readonly key = 'paltrack.jwt';

  constructor(private http: HttpClient) {}

  login(email: string, password: string) {
    return this.http
      .post<LoginResponse>(`${this.base}/login`, { email, password })
      .pipe(tap((res) => localStorage.setItem(this.key, res.token)));
  }

  logout() {
    localStorage.removeItem(this.key);
  }
  get token(): string | null {
    return localStorage.getItem(this.key);
  }
  get isAuthed(): boolean {
    return !!this.token;
  }
}
