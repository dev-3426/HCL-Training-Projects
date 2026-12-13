import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';
import { vi } from 'vitest';
import { AuthService } from './auth.service';
import { TokenService } from './token.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  let tokenServiceMock: {
    getToken: ReturnType<typeof vi.fn>;
    setToken: ReturnType<typeof vi.fn>;
    removeToken: ReturnType<typeof vi.fn>;
    isTokenExpired: ReturnType<typeof vi.fn>;
    getUserName: ReturnType<typeof vi.fn>;
    getUserEmail: ReturnType<typeof vi.fn>;
    getUserRole: ReturnType<typeof vi.fn>;
  };
  let router: Router;

  beforeEach(() => {
    tokenServiceMock = {
      getToken: vi.fn().mockReturnValue(null),
      setToken: vi.fn(),
      removeToken: vi.fn(),
      isTokenExpired: vi.fn().mockReturnValue(true),
      getUserName: vi.fn().mockReturnValue(null),
      getUserEmail: vi.fn().mockReturnValue(null),
      getUserRole: vi.fn().mockReturnValue(null)
    };

    TestBed.configureTestingModule({
      providers: [
        AuthService,
        { provide: TokenService, useValue: tokenServiceMock },
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should register a customer and store the token', () => {
    const payload = { name: 'Jane', email: 'jane@example.com', password: 'Password123' };

    service.register(payload).subscribe((res) => {
      expect(res.token).toBe('jwt-123');
      expect(res.role).toBe('Customer');
    });

    const req = httpMock.expectOne('http://localhost:5118/api/Auth/register');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);

    req.flush({
      token: 'jwt-123',
      userId: 1,
      name: 'Jane',
      email: 'jane@example.com',
      role: 'Customer',
      expiresAt: new Date(Date.now() + 3600000).toISOString()
    });

    expect(tokenServiceMock.setToken).toHaveBeenCalledWith('jwt-123');
  });

  it('should login and update authentication state', () => {
    const credentials = { email: 'admin@ecommerce.com', password: 'Admin@123' };

    service.login(credentials).subscribe((res) => {
      expect(res.role).toBe('Admin');
    });

    const req = httpMock.expectOne('http://localhost:5118/api/Auth/login');
    expect(req.request.method).toBe('POST');
    req.flush({
      token: 'admin-jwt',
      userId: 1,
      name: 'Admin User',
      email: 'admin@ecommerce.com',
      role: 'Admin',
      expiresAt: new Date(Date.now() + 3600000).toISOString()
    });

    expect(tokenServiceMock.setToken).toHaveBeenCalledWith('admin-jwt');

    tokenServiceMock.getToken.mockReturnValue('admin-jwt');
    tokenServiceMock.isTokenExpired.mockReturnValue(false);

    expect(service.isLoggedIn()).toBe(true);
    expect(service.isAdmin()).toBe(true);
    expect(service.isCustomer()).toBe(false);
  });

  it('should logout, remove token, and navigate to login', () => {
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    service.logout();

    expect(tokenServiceMock.removeToken).toHaveBeenCalled();
    expect(navigateSpy).toHaveBeenCalledWith(['/login']);
  });
});
