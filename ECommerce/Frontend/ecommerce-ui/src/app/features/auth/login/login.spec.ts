import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { Login } from './login';
import { AuthService } from '../../../services/auth.service';

describe('Login Component', () => {
  let component: Login;
  let fixture: ComponentFixture<Login>;
  let authServiceMock: { login: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    authServiceMock = {
      login: vi.fn().mockReturnValue(of({ token: 'jwt', role: 'Customer' }))
    };

    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        provideRouter([])
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should mark form invalid when fields are empty or email is malformed', () => {
    expect(component.loginForm.invalid).toBe(true);

    component.loginForm.setValue({ email: 'not-an-email', password: '123' });
    expect(component.loginForm.get('email')?.hasError('email')).toBe(true);
    expect(component.loginForm.get('password')?.hasError('minlength')).toBe(true);
    expect(component.loginForm.invalid).toBe(true);
  });

  it('should call AuthService.login when form is valid', () => {
    component.loginForm.setValue({
      email: 'customer@ecommerce.com',
      password: 'Customer@123'
    });

    expect(component.loginForm.valid).toBe(true);
    component.onSubmit();

    expect(authServiceMock.login).toHaveBeenCalledWith({
      email: 'customer@ecommerce.com',
      password: 'Customer@123'
    });
  });
});
