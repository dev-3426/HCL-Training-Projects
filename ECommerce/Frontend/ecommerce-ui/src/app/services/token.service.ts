import { Injectable } from '@angular/core';

const TOKEN_KEY = 'ecommerce_jwt_token';

@Injectable({
  providedIn: 'root'
})
export class TokenService {
  setToken(token: string): void {
    localStorage.setItem(TOKEN_KEY, token);
  }

  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  removeToken(): void {
    localStorage.removeItem(TOKEN_KEY);
  }

  decodeToken(): Record<string, unknown> | null {
    const token = this.getToken();
    if (!token) {
      return null;
    }

    const parts = token.split('.');
    if (parts.length !== 3) {
      return null;
    }

    try {
      const base64Url = parts[1];
      const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
      const padded = base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), '=');
      const jsonPayload = atob(padded);
      return JSON.parse(jsonPayload) as Record<string, unknown>;
    } catch {
      return null;
    }
  }

  isTokenExpired(): boolean {
    const payload = this.decodeToken();
    if (!payload) {
      return true;
    }

    const exp = payload['exp'];
    if (typeof exp !== 'number') {
      return false;
    }

    const nowSeconds = Math.floor(Date.now() / 1000);
    return exp <= nowSeconds;
  }

  getUserRole(): string | null {
    const payload = this.decodeToken();
    if (!payload) {
      return null;
    }

    const role =
      payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
      payload['role'];

    return typeof role === 'string' ? role : null;
  }

  getUserName(): string | null {
    const payload = this.decodeToken();
    if (!payload) {
      return null;
    }

    const name =
      payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ??
      payload['unique_name'] ??
      payload['name'];

    return typeof name === 'string' ? name : null;
  }

  getUserEmail(): string | null {
    const payload = this.decodeToken();
    if (!payload) {
      return null;
    }

    const email =
      payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] ??
      payload['email'];

    return typeof email === 'string' ? email : null;
  }
}
