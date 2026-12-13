import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { vi } from 'vitest';
import { authInterceptor } from './auth.interceptor';
import { TokenService } from '../services/token.service';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let tokenServiceMock: {
    getToken: ReturnType<typeof vi.fn>;
    isTokenExpired: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    tokenServiceMock = {
      getToken: vi.fn(),
      isTokenExpired: vi.fn()
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: TokenService, useValue: tokenServiceMock },
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting()
      ]
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should attach Authorization Bearer header when valid token exists', () => {
    tokenServiceMock.getToken.mockReturnValue('valid-jwt-token');
    tokenServiceMock.isTokenExpired.mockReturnValue(false);

    http.get('http://localhost:5118/api/Product').subscribe();

    const req = httpMock.expectOne('http://localhost:5118/api/Product');
    expect(req.request.headers.get('Authorization')).toBe('Bearer valid-jwt-token');
    req.flush([]);
  });

  it('should not attach Authorization header when token is missing or expired', () => {
    tokenServiceMock.getToken.mockReturnValue(null);
    tokenServiceMock.isTokenExpired.mockReturnValue(true);

    http.get('http://localhost:5118/api/Product').subscribe();

    const req = httpMock.expectOne('http://localhost:5118/api/Product');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush([]);
  });
});
