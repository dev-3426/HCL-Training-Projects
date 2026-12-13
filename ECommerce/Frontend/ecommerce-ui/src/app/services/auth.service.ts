import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { TokenService } from './token.service';

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  userId: number;
  name: string;
  email: string;
  role: string;
  expiresAt: string;
}

export interface AuthUser {
  name: string;
  email: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5118/api/Auth';
  private currentUserSubject = new BehaviorSubject<AuthUser | null>(null);
  currentUser$ = this.currentUserSubject.asObservable();

  constructor(
    private http: HttpClient,
    private tokenService: TokenService,
    private router: Router
  ) {
    this.restoreSession();
  }

  private restoreSession(): void {
    const token = this.tokenService.getToken();
    if (token && !this.tokenService.isTokenExpired()) {
      const name = this.tokenService.getUserName() ?? '';
      const email = this.tokenService.getUserEmail() ?? '';
      const role = this.tokenService.getUserRole() ?? '';
      if (role) {
        this.currentUserSubject.next({ name, email, role });
        return;
      }
    }
    this.tokenService.removeToken();
    this.currentUserSubject.next(null);
  }

  register(data: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, data).pipe(
      tap((res) => this.handleAuthSuccess(res))
    );
  }

  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, data).pipe(
      tap((res) => this.handleAuthSuccess(res))
    );
  }

  logout(): void {
    this.tokenService.removeToken();
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    const token = this.tokenService.getToken();
    return !!token && !this.tokenService.isTokenExpired();
  }

  getRole(): string | null {
    if (!this.isLoggedIn()) {
      return null;
    }
    return this.currentUserSubject.value?.role ?? this.tokenService.getUserRole();
  }

  isAdmin(): boolean {
    return this.getRole() === 'Admin';
  }

  isCustomer(): boolean {
    return this.getRole() === 'Customer';
  }

  getCurrentUser(): AuthUser | null {
    return this.isLoggedIn() ? this.currentUserSubject.value : null;
  }

  private handleAuthSuccess(response: AuthResponse): void {
    this.tokenService.setToken(response.token);
    this.currentUserSubject.next({
      name: response.name,
      email: response.email,
      role: response.role
    });
  }
}
