import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, provideRouter } from '@angular/router';
import { vi } from 'vitest';
import { authGuard } from './auth.guard';
import { roleGuard } from './role.guard';
import { AuthService } from '../services/auth.service';

describe('Route Guards', () => {
  let authServiceMock: {
    isLoggedIn: ReturnType<typeof vi.fn>;
    getRole: ReturnType<typeof vi.fn>;
  };
  let router: Router;

  beforeEach(() => {
    authServiceMock = {
      isLoggedIn: vi.fn(),
      getRole: vi.fn()
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        provideRouter([])
      ]
    });

    router = TestBed.inject(Router);
  });

  it('authGuard should allow authenticated users', () => {
    authServiceMock.isLoggedIn.mockReturnValue(true);

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as ActivatedRouteSnapshot, { url: '/products/add' } as RouterStateSnapshot)
    );

    expect(result).toBe(true);
  });

  it('authGuard should redirect unauthenticated users to /login', () => {
    authServiceMock.isLoggedIn.mockReturnValue(false);
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as ActivatedRouteSnapshot, { url: '/products/add' } as RouterStateSnapshot)
    );

    expect(result).toBe(false);
    expect(navigateSpy).toHaveBeenCalledWith(['/login'], { queryParams: { returnUrl: '/products/add' } });
  });

  it('roleGuard should allow Admin when Admin role is required', () => {
    authServiceMock.isLoggedIn.mockReturnValue(true);
    authServiceMock.getRole.mockReturnValue('Admin');

    const route = { data: { roles: ['Admin'] } } as unknown as ActivatedRouteSnapshot;
    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as RouterStateSnapshot)
    );

    expect(result).toBe(true);
  });

  it('roleGuard should block Customer when Admin role is required', () => {
    authServiceMock.isLoggedIn.mockReturnValue(true);
    authServiceMock.getRole.mockReturnValue('Customer');
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    const route = { data: { roles: ['Admin'] } } as unknown as ActivatedRouteSnapshot;
    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as RouterStateSnapshot)
    );

    expect(result).toBe(false);
    expect(navigateSpy).toHaveBeenCalledWith(['/']);
  });
});
