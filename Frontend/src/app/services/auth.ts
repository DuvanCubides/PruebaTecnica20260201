import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { interval, Subscription, tap } from 'rxjs';
import { environment } from '../../environments/environment';

export interface LoginData {
  email: string;
  password: string;
}

export interface AuthResponse {
  userId: string;
  name: string;
  email: string;
  token: string;
  refreshToken: string;
  roles: string[];
}

export interface RegisterData {
  email: string;
  name: string;
  lastName: string;
  password: string;
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private api = `${environment.apiUrl}/auth`;
  private refreshSub?: Subscription;
  private http = inject(HttpClient);

  login(data: LoginData) {
    return this.http.post<AuthResponse>(`${this.api}/login`, data).pipe(
      tap((res) => {
        this.saveSession(res);
        this.startAutoRefresh();
      }),
    );
  }

  register(data: RegisterData) {
    return this.http.post(`${this.api}/signin`, data);
  }

  refresh() {
    return this.http
      .post<AuthResponse>(`${this.api}/refreshToken`, {
        token: this.getToken(),
        refreshToken: this.getRefreshToken(),
      })
      .pipe(tap((res) => this.saveSession(res)));
  }

  startAutoRefresh() {
    this.refreshSub = interval(300000).subscribe(() => {
      if (this.getRefreshToken()) {
        this.refresh().subscribe({
          error: (err) => {
            console.error('Error refrescando token', err);
            this.logout();
          },
        });
      }
    });
  }

  stopAutoRefresh() {
    this.refreshSub?.unsubscribe();
  }

  logout() {
    localStorage.clear();
    this.stopAutoRefresh();
  }

  private saveSession(res: AuthResponse) {
    localStorage.setItem('token', res.token);
    localStorage.setItem('refreshToken', res.refreshToken);
    localStorage.setItem(
      'user',
      JSON.stringify({
        userId: res.userId,
        name: res.name,
        email: res.email,
        role: res.roles[0],
      }),
    );
  }

  getUser() {
    return JSON.parse(localStorage.getItem('user') || 'null');
  }

  getToken() {
    return localStorage.getItem('token');
  }

  getRefreshToken() {
    return localStorage.getItem('refreshToken');
  }

  isLoggedIn() {
    return !!this.getToken();
  }
}
