import { TestBed } from '@angular/core/testing';
import { TokenService } from './token.service';

function createMockJwt(payload: Record<string, unknown>): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload));
  return `${header}.${body}.signature`;
}

describe('TokenService', () => {
  let service: TokenService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({});
    service = TestBed.inject(TokenService);
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should store, retrieve, and remove JWT token', () => {
    const token = createMockJwt({ role: 'Customer', exp: Math.floor(Date.now() / 1000) + 3600 });
    service.setToken(token);
    expect(service.getToken()).toBe(token);

    service.removeToken();
    expect(service.getToken()).toBeNull();
  });

  it('should decode user role, name, and email from token claims', () => {
    const token = createMockJwt({
      'http://schemas.microsoft.com/ws/2008/06/identity/claims/role': 'Admin',
      'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name': 'Admin User',
      'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress': 'admin@ecommerce.com',
      exp: Math.floor(Date.now() / 1000) + 3600
    });
    service.setToken(token);

    expect(service.getUserRole()).toBe('Admin');
    expect(service.getUserName()).toBe('Admin User');
    expect(service.getUserEmail()).toBe('admin@ecommerce.com');
    expect(service.isTokenExpired()).toBe(false);
  });

  it('should detect expired tokens', () => {
    const expiredToken = createMockJwt({
      role: 'Customer',
      exp: Math.floor(Date.now() / 1000) - 60
    });
    service.setToken(expiredToken);

    expect(service.isTokenExpired()).toBe(true);
  });
});
